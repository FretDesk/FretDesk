using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

[assembly: AssemblyInformationalVersion("1.4.6-beta")]
[assembly: AssemblyTitle("FretDesk")]
[assembly: AssemblyProduct("FretDesk")]
[assembly: AssemblyDescription("Local controller and keyboard mapper for Stage Tour")]
[assembly: AssemblyVersion("1.4.6.0")]
[assembly: AssemblyFileVersion("1.4.6.0")]
namespace FretDesk {
internal static class Program {
    [STAThread] public static void Main(string[] args){
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        try{
            foreach(string name in new[]{"Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.WinForms.dll","WebView2Loader.dll","FretDesk.exe.config"}){
                if(File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name)))continue;
                MessageBox.Show("FretDesk could not find "+name+".\n\nRight-click the downloaded ZIP and choose Extract All. Open FretDesk.exe from the extracted folder.","Extract the full FretDesk ZIP",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }
            OpenEditor(Array.IndexOf(args,"--preview")>=0);
        }catch(Exception e){MessageBox.Show(e.Message,"FretDesk",MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }
    // Defer loading the WebView assemblies until the package check has run.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void OpenEditor(bool preview){Application.Run(new DeskWindow(null,preview,true));}
}
internal sealed class DeskWindow:Form {
    const string Origin="https://fretdesk.invalid";
    readonly WebView2 browser=new WebView2();
    readonly JavaScriptSerializer json=new JavaScriptSerializer();
    readonly JoystickReader joysticks=new JoystickReader();
    readonly ReceiverReader receiver=new ReceiverReader();
    readonly Timer captureExpiry=new Timer{Interval=1000};
    string captureId="";
    DateTime lastPoll, lastReceiverReport;
    void EndCapture(){captureId="";receiver.Dispose();lastReceiverReport=DateTime.MinValue;captureExpiry.Stop();}
    object ReadGuitar(string id,bool start){
        if(start){EndCapture();captureId=id;captureExpiry.Start();}
        if(id!=captureId)return new {available=true,connected=false,reports=new string[0]};
        lastPoll=DateTime.UtcNow;
        string[] direct=receiver.Read();
        if(direct.Length>0)lastReceiverReport=lastPoll;
        if(lastPoll-lastReceiverReport<TimeSpan.FromMilliseconds(500))
            return new {available=true,connected=true,receiver=true,reports=direct};
        try{
            var reports=StratReader.Read(start);
            return new {available=true,connected=StratReader.Connected,reports=reports};
        }catch(DllNotFoundException){}catch(EntryPointNotFoundException){}catch(BadImageFormatException){}
        return new {available=false,connected=false,reports=new string[0]};
    }
    readonly bool discover;
    GameFiles game;bool preview,ready,closing;
    string reason="";
    public DeskWindow(GameFiles files,bool startPreview,bool allowDiscovery){
        game=files;preview=startPreview;discover=allowDiscovery;
        Text="FretDesk";Icon=Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
        MinimumSize=new Size(680,510);ClientSize=new Size(1050,800);StartPosition=FormStartPosition.CenterScreen;
        BackColor=Color.FromArgb(23,25,26);browser.DefaultBackgroundColor=BackColor;
        var menu=new MenuStrip();var file=new ToolStripMenuItem("&File");var help=new ToolStripMenuItem("&Help");
        file.DropDownItems.Add("Open installed &bindings",null,async (s,e)=>await Switch(false));
        file.DropDownItems.Add("Open interactive &preview",null,async (s,e)=>await Switch(true));
        file.DropDownItems.Add(new ToolStripSeparator());file.DropDownItems.Add("E&xit",null,(s,e)=>Close());
        help.DropDownItems.Add("&About FretDesk",null,(s,e)=>MessageBox.Show(this,"FretDesk 1.4.6 beta\nController and keyboard bindings for Stage Tour\nSteam build "+GameFiles.Build+" · Windows x64\n\nPlayer-made and unaffiliated with RedOctane Games.","About FretDesk",MessageBoxButtons.OK,MessageBoxIcon.Information));
        menu.Items.Add(file);menu.Items.Add(help);MainMenuStrip=menu;
        browser.Dock=DockStyle.Fill;Controls.Add(browser);Controls.Add(menu);
        captureExpiry.Tick+=(s,e)=>{if(DateTime.UtcNow-lastPoll>TimeSpan.FromSeconds(2))EndCapture();};
        FormClosed+=(s,e)=>{EndCapture();captureExpiry.Dispose();};
        Shown+=async (s,e)=>{receiver.DiscoverAsync();await Initialize();};
        FormClosing+=async (s,e)=>{if(closing||!ready)return;e.Cancel=true;if(await MayDiscard()){closing=true;Close();}};
    }
    async Task<bool> MayDiscard(){
        try{if(await browser.CoreWebView2.ExecuteScriptAsync("typeof dirty !== 'undefined' && (dirty || document.querySelector('dialog[open]') !== null)")!="true")return true;}catch{return true;}
        return MessageBox.Show(this,"Discard the pending binding edits?","FretDesk",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;
    }
    async Task Switch(bool demo){if(!ready || !await MayDiscard())return;preview=demo;Navigate();}
    void Navigate(){
        reason="";
        if(!preview&&discover){try{game=GameFiles.Discover();}catch(Exception e){game=null;reason=e.Message;preview=true;}}
        Text=preview?"FretDesk · Preview":"FretDesk · Stage Tour";
        browser.CoreWebView2.Navigate(Origin+(preview?"/preview":"/editor"));
    }
    async Task Initialize(){
        try{
            CoreWebView2Environment.GetAvailableBrowserVersionString(null);
            string profile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FretDesk","WebView");
            var env=await CoreWebView2Environment.CreateAsync(null,profile);
            await browser.EnsureCoreWebView2Async(env);var core=browser.CoreWebView2;
            core.Settings.IsStatusBarEnabled=false;core.Settings.AreDevToolsEnabled=false;core.Settings.AreDefaultContextMenusEnabled=false;
            core.Settings.AreHostObjectsAllowed=false;core.Settings.IsWebMessageEnabled=false;
            core.NewWindowRequested+=(s,e)=>e.Handled=true;
            core.NavigationStarting+=(s,e)=>{if(e.Uri!=Origin+"/preview"&&e.Uri!=Origin+"/editor")e.Cancel=true;};
            core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All);
            core.WebResourceRequested+=HandleResource;
            ready=true;Navigate();
        }catch(WebView2RuntimeNotFoundException){
            const string url="https://developer.microsoft.com/microsoft-edge/webview2/#download-section";
            if(MessageBox.Show(this,"FretDesk needs Microsoft Edge WebView2 to display the mapper.\n\nOpen Microsoft’s download page? Choose Evergreen Bootstrapper, run it, then reopen FretDesk.","Install Microsoft Edge WebView2 Runtime",MessageBoxButtons.YesNo,MessageBoxIcon.Information)==DialogResult.Yes){
                try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
                catch{MessageBox.Show(this,"Open README.txt for the Microsoft download link.","FretDesk");}
            }
            Close();
        }catch(Exception e){
            MessageBox.Show(this,"FretDesk could not open the mapper.\n\n"+e.Message+"\n\nSee the startup help in README.txt.","FretDesk",MessageBoxButtons.OK,MessageBoxIcon.Error);Close();
        }
    }
    static byte[] Embedded(string name){
        using(var stream=typeof(DeskWindow).Assembly.GetManifestResourceStream(name))
        using(var buf=new MemoryStream()){stream.CopyTo(buf);return buf.ToArray();}
    }
    static byte[] Body(Stream stream){
        if(stream==null)return new byte[0];
        using(var buf=new MemoryStream()){
            if(stream.CanSeek){if(stream.Length>200L*1024*1024)throw new IOException("The mapping file is too large.");stream.Position=0;}
            var part=new byte[81920];int read;
            while((read=stream.Read(part,0,part.Length))>0){if(buf.Length+read>200L*1024*1024)throw new IOException("The mapping file is too large.");buf.Write(part,0,read);}
            return buf.ToArray();
        }
    }
    async void HandleResource(object sender,CoreWebView2WebResourceRequestedEventArgs e){
        var def=e.GetDeferral();
        try {
            var req=e.Request;var uri=new Uri(req.Uri);string method=req.Method,path=uri.AbsolutePath;
            if(uri.GetLeftPart(UriPartial.Authority)!=Origin)throw new IOException("External resource unavailable.");
            byte[] data;string mime="application/json";
            if(method=="GET"&&(path=="/preview"||path=="/editor")){
                var html=Encoding.UTF8.GetString(Embedded("FretDesk.html")).Replace("/*BOOT_NOTE*/",json.Serialize(reason).Replace("<","\\u003c"));
                data=Encoding.UTF8.GetBytes(html);mime="text/html; charset=utf-8";
            }else if(method=="GET"&&path=="/favicon.ico"){data=Embedded("FretDesk.ico");mime="image/x-icon";}
            else{
                if(method=="GET"&&path=="/record/joysticks"){
                    var devices=await Task.Run(()=>joysticks.Read());
                    data=Encoding.UTF8.GetBytes(json.Serialize(devices));
                }else if(method=="GET"&&path=="/record/strat"){
                    var state=ReadGuitar(req.Headers.GetHeader("X-Capture-Id"),req.Headers.GetHeader("X-Start-Capture")=="1");
                    data=Encoding.UTF8.GetBytes(json.Serialize(state));
                }else if(method=="POST"&&path=="/record/stop"){
                    if(captureId==req.Headers.GetHeader("X-Capture-Id"))EndCapture();
                    data=Encoding.UTF8.GetBytes("{}");
                }else{
                    if(preview||game==null||browser.Source==null||browser.Source.AbsoluteUri!=Origin+"/editor")throw new IOException("Open installed bindings first.");
                    var pair=path.TrimStart('/').Split('/');
                    if(pair.Length!=2||(pair[1]!="instruments"&&pair[1]!="gamepads"))throw new IOException("Unknown controller file.");
                    var files=game;string id=pair[1],op=pair[0];
                    if(method=="GET"&&op=="bundle"){data=await Task.Run(()=>files.Read(id));mime="application/octet-stream";}
                    else if(method=="GET"&&op=="state"){var state=await Task.Run(()=>files.State(id));data=Encoding.UTF8.GetBytes(json.Serialize(state));}
                    else if(method=="POST"&&op=="defaults"){
                        string before=req.Headers.GetHeader("X-Base-Hash");
                        await Task.Run(()=>files.RestoreDefaults(id,before));
                        data=Encoding.UTF8.GetBytes("{\"ok\":true}");
                    }
                    else if(method=="POST"&&(op=="install"||op=="restore"||op=="original")){
                        var body=Body(req.Content);
                        if(op=="original")await Task.Run(()=>files.Import(id,body));
                        else{
                            string before=req.Headers.GetHeader("X-Base-Hash"),after=op=="restore"?"":req.Headers.GetHeader("X-Result-Hash");
                            await Task.Run(()=>files.Apply(id,before,after,body,op=="restore"));
                        }
                        data=Encoding.UTF8.GetBytes("{\"ok\":true}");
                    }else throw new IOException("Unknown operation.");
                }
            }
            e.Response=browser.CoreWebView2.Environment.CreateWebResourceResponse(new MemoryStream(data,false),200,"OK","Content-Type: "+mime+"\r\nCache-Control: no-store\r\nX-Content-Type-Options: nosniff");
        } catch(Exception ex){if(!browser.IsDisposed&&browser.CoreWebView2!=null)e.Response=browser.CoreWebView2.Environment.CreateWebResourceResponse(new MemoryStream(Encoding.UTF8.GetBytes(ex.Message)),409,"Could not complete request","Content-Type: text/plain; charset=utf-8");}
        finally{def.Complete();}
    }
}
}

