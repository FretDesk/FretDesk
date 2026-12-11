using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace FretDesk {
internal sealed class GameFiles {
    internal const string Build = "27266962";
    static readonly Dictionary<string,string[]> Groups = new Dictionary<string,string[]> {
        {"instruments",new[]{"groupb_assets_all_db895c31da3b6f92de335525be40dda0.bundle","0FA7F39A2D3A140CA1F6DB0875E7119069E2D739EF0532D969E07EC9F3D66B99"}},
        {"gamepads",new[]{"pcgroupb_assets_all_a2ad048c36aeadc8c10048cc789fa008.bundle","7F8E3EE75C736C90E9199464468BE966B7E481C82984FF073D9C9764A03F35C2"}}
    };
    readonly string manifest, directory, vault;
    readonly Func<bool> playing;
    internal GameFiles(string manifestPath,string gameDirectory,string backupDirectory,Func<bool> gameRunning) {
        manifest=manifestPath;directory=gameDirectory;vault=backupDirectory;playing=gameRunning;
    }
    internal static string BackupFolder { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Stage Tour Keybind Editor",Build); } }
    static bool IsPlaying() {
        var processes=Process.GetProcessesByName("StageTour");
        try {return processes.Length!=0;} finally {foreach(var p in processes)p.Dispose();}
    }
    internal static GameFiles Discover(){
        var steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
        if(String.IsNullOrEmpty(steam))steam=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam");
        var roots=new HashSet<string>(StringComparer.OrdinalIgnoreCase){steam};
        var list=Path.Combine(steam,"steamapps","libraryfolders.vdf");
        if(File.Exists(list))
            foreach(Match m in Regex.Matches(File.ReadAllText(list),@"""path""\s+""([^""]+)"""))
                roots.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
        foreach(var root in roots){
            var manifest=Path.Combine(root,"steamapps","appmanifest_4452700.acf");
            if(!File.Exists(manifest))continue;
            var m=Regex.Match(File.ReadAllText(manifest),@"""installdir""\s+""([^""/\\]+)""");
            if(!m.Success||m.Groups[1].Value==".."||m.Groups[1].Value==".")continue;
            var dir=Path.Combine(root,"steamapps","common",m.Groups[1].Value,"StageTour_Data","StreamingAssets","aa","StandaloneWindows64");
            if(Directory.Exists(dir)){var game=new GameFiles(manifest,dir,BackupFolder,IsPlaying);game.CheckBuild();return game;}
        }
        throw new InvalidOperationException("Stage Tour was not found in this account’s Steam libraries.");
    }
    void CheckBuild(){if(!Regex.IsMatch(File.ReadAllText(manifest),@"""buildid""\s+"""+Build+@""""))throw new InvalidOperationException("FretDesk supports Stage Tour Steam build "+Build+".");}
    static string Hex(byte[] h){return BitConverter.ToString(h).Replace("-","");}
    static string Digest(byte[] b){using(var sha=SHA256.Create())return Hex(sha.ComputeHash(b));}
    static string HashFile(string p){using(var s=File.OpenRead(p))using(var sha=SHA256.Create())return Hex(sha.ComputeHash(s));}
    string Target(string id){return Path.Combine(directory,Groups[id][0]);}
    string Original(string id){return Path.Combine(vault,Groups[id][0]+".original");}
    void SaveOnce(string path,byte[] bytes,string hash){
        Directory.CreateDirectory(vault);
        if(!File.Exists(path)){
            string temp=Path.Combine(vault,Guid.NewGuid()+".tmp");
            try{
                File.WriteAllBytes(temp,bytes);
                if(HashFile(temp)!=hash)throw new IOException("Backup verification failed.");
                try{File.Move(temp,path);}catch(IOException){if(!File.Exists(path))throw;}
            }finally{if(File.Exists(temp))File.Delete(temp);}
        }
        if(HashFile(path)!=hash)throw new IOException("Existing backup failed verification: "+path);
    }
    internal byte[] Read(string id){CheckBuild();return File.ReadAllBytes(Target(id));}
    internal object State(string id){
        var b=Read(id);string hash=Digest(b),stock=Groups[id][1],original=Original(id);
        if(hash==stock)SaveOnce(original,b,stock);
        if(!File.Exists(original)){
            var first=Path.Combine(vault,Groups[id][0]+".first-use");
            if(!File.Exists(first))SaveOnce(first,b,hash);
            var desktop=Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var candidate=Path.Combine(desktop,Groups[id][0]);
            if(desktop.Length>0&&File.Exists(candidate)&&HashFile(candidate)==stock)SaveOnce(original,File.ReadAllBytes(candidate),stock);
        }
        return new {path=Target(id),hash=hash,stock=hash==stock,original=File.Exists(original)&&HashFile(original)==stock};
    }
    internal void Import(string id,byte[] b){
        CheckBuild();string stock=Groups[id][1];
        if(Digest(b)!=stock)throw new IOException("Choose the untouched Steam backup for this controller file.");
        SaveOnce(Original(id),b,stock);
    }
    void CheckWritable(string path,string expected){
        CheckBuild();if(playing())throw new InvalidOperationException("Stage Tour is running. Quit normally, then try again. Your edits are still here.");
        if(HashFile(path)!=expected)throw new IOException("The mapping file changed. Reopen installed bindings before applying changes.");
    }
    static void WithLock(string id,Action action){
        using(var gate=new System.Threading.Mutex(false,@"Local\StageTourMapper-"+Build+"-"+id)){
            bool held=false;
            try{
                try{held=gate.WaitOne(0);}catch(System.Threading.AbandonedMutexException){held=true;}
                if(!held)throw new IOException("Another editor is applying a change.");
                action();
            }finally{if(held)gate.ReleaseMutex();}
        }
    }
    internal void RestoreDefaults(string selected,string expected){
        WithLock("instruments",()=>WithLock("gamepads",()=>RestoreBoth(selected,expected)));
    }
    void RestoreBoth(string selected,string expected){
        CheckWritable(Target(selected),expected);
        var before=new Dictionary<string,string>();
        var staged=new Dictionary<string,string>();
        var replaced=new List<string>();
        try{
            foreach(string id in new[]{"instruments","gamepads"}){
                string hash=HashFile(Target(id)),stock=Groups[id][1];
                if(id==selected&&hash!=expected)throw new IOException("Installed bindings changed. Reopen them before restoring defaults.");
                before.Add(id,hash);
                if(hash==stock)continue;
                string original=Original(id);
                if(!File.Exists(original)||HashFile(original)!=stock){
                    string profile=id=="instruments"?"a guitar or keyboard":"a gamepad";
                    throw new IOException("Select "+profile+" profile, choose its original Steam file, then try Restore Defaults again. Expected "+Groups[id][0]+".");
                }
                string temp=Path.Combine(directory,".keybind-"+Guid.NewGuid()+".tmp");
                staged.Add(id,temp);
                File.Copy(original,temp);
                if(HashFile(temp)!=stock)throw new IOException("Default file failed verification.");
            }
            foreach(var entry in staged){
                var id=entry.Key;
                CheckWritable(Target(id),before[id]);
                File.Replace(entry.Value,Target(id),entry.Value+".previous");
                replaced.Add(id);
                if(HashFile(entry.Value+".previous")!=before[id])throw new IOException("The installed bindings changed during restore.");
            }
            foreach(var id in before.Keys)
                if(HashFile(Target(id))!=Groups[id][1])throw new IOException("Installed defaults failed verification.");
        }catch{
            replaced.Reverse();
            foreach(string id in replaced){
                string previous=staged[id]+".previous";
                if(HashFile(Target(id))!=Groups[id][1])
                    throw new IOException("The file changed during restore. Your previous bindings are at "+previous);
                File.Replace(previous,Target(id),null);
            }
            throw;
        }finally{
            foreach(string path in staged.Values)if(File.Exists(path))File.Delete(path);
        }
        foreach(string id in replaced)File.Delete(staged[id]+".previous");
    }
    internal void Apply(string id,string before,string after,byte[] b,bool restore){
        WithLock(id,()=>{
                var path=Target(id);CheckWritable(path,before);
                var original=Original(id);var stock=Groups[id][1];
                if(!File.Exists(original)||HashFile(original)!=stock)throw new IOException("Choose a verified original backup first.");
                if(restore){b=File.ReadAllBytes(original);after=stock;}
                if(b.Length<48||System.Text.Encoding.ASCII.GetString(b,0,8)!="UnityFS\0"||Digest(b)!=after)throw new IOException("Bundle verification failed.");
                string temp=Path.Combine(directory,".keybind-"+Guid.NewGuid()+".tmp"),previous=temp+".previous";
                try{
                    File.WriteAllBytes(temp,b);
                    if(HashFile(temp)!=after)throw new IOException("Staged bundle verification failed.");
                    CheckWritable(path,before);File.Replace(temp,path,previous);
                    if(HashFile(previous)!=before||HashFile(path)!=after)throw new IOException("A disk or concurrent change was detected. Your previous file is at "+previous);
                    File.Delete(previous);
                }finally{if(File.Exists(temp))File.Delete(temp);}
        });
    }
}
}
