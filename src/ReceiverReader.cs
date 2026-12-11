using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FretDesk {
// Windows exposes the Xbox receiver as a network adapter. Only open a receiver
// whose PnP child is the supported guitar, and filter by both hardware addresses.
internal sealed class ReceiverReader : IDisposable {
    sealed class Target { internal string Device, Filter; }
    [StructLayout(LayoutKind.Sequential)] struct ProgramFilter { internal uint count; internal IntPtr instructions; }
    [DllImport("cfgmgr32.dll", CharSet=CharSet.Unicode)] static extern uint CM_Locate_DevNodeW(out uint node,string id,uint flags);
    [DllImport("cfgmgr32.dll")] static extern uint CM_Get_Parent(out uint parent,uint node,uint flags);
    [DllImport("cfgmgr32.dll", CharSet=CharSet.Unicode)] static extern uint CM_Get_Device_IDW(uint node,StringBuilder id,uint length,uint flags);
    const string Lib="wpcap.dll";
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern IntPtr pcap_open_live(string name,int length,int promiscuous,int timeout,StringBuilder error);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern int pcap_compile(IntPtr capture,out ProgramFilter program,string filter,int optimize,uint mask);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern int pcap_setfilter(IntPtr capture,ref ProgramFilter program);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern void pcap_freecode(ref ProgramFilter program);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern int pcap_setnonblock(IntPtr capture,int enabled,StringBuilder error);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern int pcap_setmintocopy(IntPtr capture,int minimum);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern int pcap_next_ex(IntPtr capture,out IntPtr header,out IntPtr data);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32), DllImport(Lib,CallingConvention=CallingConvention.Cdecl)] static extern void pcap_close(IntPtr capture);
    static string AddressFilter(int offset,string mac){
        return String.Format(CultureInfo.InvariantCulture,"link[{0}:4] = 0x{1} and link[{2}:2] = 0x{3}",offset,mac.Substring(0,8),offset+4,mac.Substring(8));
    }
    static Target Discover(){
        if(!File.Exists(Path.Combine(Environment.SystemDirectory,Lib)))return null;
        using(var net=new ManagementObjectSearcher("SELECT GUID,MACAddress,PNPDeviceID FROM Win32_NetworkAdapter WHERE PNPDeviceID LIKE 'USB%'"))
        using(var adapters=net.Get())
        using(var pnp=new ManagementObjectSearcher("SELECT DeviceID FROM Win32_PnPEntity WHERE DeviceID LIKE 'USB%VID_0738&PID_4161%'"))
        using(var children=pnp.Get()){
            foreach(ManagementObject child in children){
                string id=Convert.ToString(child["DeviceID"]);
                var match=Regex.Match(id,@"^USB\\VID_0738&PID_4161&IG_00\\.*0000([0-9A-F]{12})$",RegexOptions.IgnoreCase);
                if(!match.Success)continue;
                uint node,parent;var parentId=new StringBuilder(512);
                if(CM_Locate_DevNodeW(out node,id,0)!=0||CM_Get_Parent(out parent,node,0)!=0||CM_Get_Device_IDW(parent,parentId,512,0)!=0)continue;
                foreach(ManagementObject adapter in adapters){
                    string dev=Convert.ToString(adapter["PNPDeviceID"]),mac=Convert.ToString(adapter["MACAddress"]).Replace(":","");
                    Guid guid;
                    if(!dev.Equals(parentId.ToString(),StringComparison.OrdinalIgnoreCase)||!Regex.IsMatch(dev,@"^USB\\VID_045E&PID_(02FE|02E6)\\",RegexOptions.IgnoreCase)||!Regex.IsMatch(mac,"^[0-9a-fA-F]{12}$")||!Guid.TryParse(Convert.ToString(adapter["GUID"]),out guid))continue;
                    var source=new StringBuilder(12);string suffix=match.Groups[1].Value;
                    for(int i=10;i>=0;i-=2)source.Append(suffix.Substring(i,2));
                    return new Target{Device=@"\Device\NPF_"+guid.ToString("B").ToUpperInvariant(),Filter="len = 40 and link[0] = 0x88 and link[26] = 0x20 and link[29] = 10 and "+AddressFilter(4,mac)+" and "+AddressFilter(10,source.ToString())};
                }
            }
        }
        return null;
    }
    Task<Target> discovery;
    DateTime refresh, retry;
    IntPtr capture;
    public void DiscoverAsync(){
        if(discovery!=null && (!discovery.IsCompleted || DateTime.UtcNow<refresh))return;
        refresh=DateTime.UtcNow.AddSeconds(12);
        discovery=Task.Run(()=>{try{return Discover();}catch(ManagementException){return null;}catch(UnauthorizedAccessException){return null;}});
    }
    void Open(Target target){
        var error=new StringBuilder(256);
        IntPtr h=pcap_open_live(target.Device,40,0,15,error);
        if(h==IntPtr.Zero)return;
        try{
            ProgramFilter program;
            if(pcap_compile(h,out program,target.Filter,1,uint.MaxValue)!=0)return;
            try{if(pcap_setfilter(h,ref program)!=0)return;}finally{pcap_freecode(ref program);}
            if(pcap_setnonblock(h,1,error)!=0)return;
            pcap_setmintocopy(h,1);
            capture=h;h=IntPtr.Zero;
        }finally{if(h!=IntPtr.Zero)pcap_close(h);}
    }
    public string[] Read(){
        var packets=new List<string>();
        try{
            if(capture==IntPtr.Zero && DateTime.UtcNow>=retry){
                DiscoverAsync();
                if(discovery.Status==TaskStatus.RanToCompletion){
                    retry=DateTime.UtcNow.AddSeconds(2);
                    if(discovery.Result!=null)Open(discovery.Result);
                }
            }
            if(capture==IntPtr.Zero)return packets.ToArray();
            for(int i=0;i<128;i++){
                IntPtr header,data;int result=pcap_next_ex(capture,out header,out data);
                if(result<0){Dispose();refresh=DateTime.MinValue;break;}
                if(result==0)break;
                if(Marshal.ReadInt32(header,8)!=40||Marshal.ReadInt32(header,12)!=40)continue;
                var report=new byte[7];Marshal.Copy(IntPtr.Add(data,30),report,0,7);
                packets.Add(Convert.ToBase64String(report));
            }
        }catch(DllNotFoundException){retry=DateTime.UtcNow.AddMinutes(1);}
        catch(EntryPointNotFoundException){retry=DateTime.UtcNow.AddMinutes(1);}
        catch(BadImageFormatException){retry=DateTime.UtcNow.AddMinutes(1);}
        return packets.ToArray();
    }
    public void Dispose(){if(capture!=IntPtr.Zero){pcap_close(capture);capture=IntPtr.Zero;}retry=DateTime.MinValue;}
}
}
