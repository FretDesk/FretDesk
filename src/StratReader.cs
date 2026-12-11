using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// GameInput v0, Microsoft.GameInput 0.2303.22621.3038. All device operations below are reads.
// The callback passes a native COM pointer, including when invoked outside the launcher's apartment.
public static class StratReader {
    [DllImport("GameInput.dll", ExactSpelling=true),DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int GameInputCreate(out IntPtr input);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int Current(IntPtr self,uint kind,IntPtr device,out IntPtr reading);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int Next(IntPtr self,IntPtr previous,uint kind,IntPtr device,out IntPtr reading);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate void Notice(ulong token,IntPtr context,IntPtr device,ulong timestamp,uint current,uint previous);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int Register(IntPtr self,IntPtr filter,uint kind,uint status,int enumeration,IntPtr ctx,Notice cb,out ulong token);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate byte Unregister(IntPtr self,ulong token,ulong timeout);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate IntPtr Info(IntPtr self);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate uint Status(IntPtr self);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate byte RawReport(IntPtr self,out IntPtr report);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate UIntPtr Size(IntPtr self);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate UIntPtr Copy(IntPtr self,UIntPtr size,IntPtr destination);
    private static T Method<T>(IntPtr obj,int slot) where T:class {
        return (T)(object)Marshal.GetDelegateForFunctionPointer(Marshal.ReadIntPtr(Marshal.ReadIntPtr(obj),slot*IntPtr.Size),typeof(T));
    }
    private static IntPtr input, guitar, cursor;
    public static bool Connected {get{return guitar!=IntPtr.Zero;}}
    private static void ReleaseCursor(){if(cursor!=IntPtr.Zero){Marshal.Release(cursor);cursor=IntPtr.Zero;}}
    private static DateTime nextSearch;
    private static readonly Notice FindGuitar=delegate(ulong token,IntPtr ctx,IntPtr d,ulong time,uint curr,uint prev){
        if(guitar!=IntPtr.Zero || d==IntPtr.Zero || (curr&1)==0)return;
        var p=Method<Info>(d,3)(d); // IGameInputDevice::GetDeviceInfo
        if(p==IntPtr.Zero || Marshal.ReadInt32(p)<8)return;
        var vid=(ushort)Marshal.ReadInt16(p,4);var pid=(ushort)Marshal.ReadInt16(p,6);
        if((vid==0x0738 && pid==0x4161)||(vid==0x0e6f && pid==0x0170)){Marshal.AddRef(d);guitar=d;}
    };
    public static string[] Read(bool reset){
        var packets=new List<string>();
        if(input==IntPtr.Zero && GameInputCreate(out input)<0)return packets.ToArray();
        if(reset)ReleaseCursor();
        if(guitar!=IntPtr.Zero && (Method<Status>(guitar,4)(guitar)&1)==0){ReleaseCursor();Marshal.Release(guitar);guitar=IntPtr.Zero;}
        if(guitar==IntPtr.Zero && DateTime.UtcNow>=nextSearch){
            nextSearch=DateTime.UtcNow.AddSeconds(3);
            ulong token;
            if(Method<Register>(input,9)(input,IntPtr.Zero,1,1,2,IntPtr.Zero,FindGuitar,out token)>=0)
                Method<Unregister>(input,13)(input,token,UInt64.MaxValue);
        }
        if(guitar==IntPtr.Zero)return packets.ToArray();
        for(int i=0;i<128;i++){
            IntPtr reading;
            if(cursor==IntPtr.Zero || Method<Next>(input,5)(input,cursor,1,guitar,out reading)<0 || reading==IntPtr.Zero){
                if(i!=0 || Method<Current>(input,4)(input,1,guitar,out reading)<0 || reading==IntPtr.Zero)break;
            }
            ReleaseCursor();cursor=reading;
            var packet=Decode(reading);
            if(packet.Length!=0)packets.Add(packet);
        }
        return packets.ToArray();
    }
    public static string Sample(){var reports=Read(true);return reports.Length==0?"":reports[reports.Length-1];}
    private static string Decode(IntPtr reading){
        IntPtr report=IntPtr.Zero,buffer=IntPtr.Zero;
        try {
            if(Method<RawReport>(reading,7)(reading,out report)==0 || report==IntPtr.Zero)return "";
            var ri=Method<Info>(report,4)(report);
            if(ri==IntPtr.Zero || Marshal.ReadInt32(ri,4)!=0x20)return "";
            var n=Method<Size>(report,5)(report);
            if(n.ToUInt64()<7 || n.ToUInt64()>256)return "";
            buffer=Marshal.AllocHGlobal((int)n.ToUInt64());
            if(Method<Copy>(report,6)(report,n,buffer).ToUInt64()<7)return "";
            byte[] data=new byte[7];Marshal.Copy(buffer,data,0,7);
            return Convert.ToBase64String(data);
        } finally {if(buffer!=IntPtr.Zero)Marshal.FreeHGlobal(buffer);if(report!=IntPtr.Zero)Marshal.Release(report);}
    }
}
