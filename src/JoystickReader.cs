using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace FretDesk {
// WinMM supplies control numbers, not instrument-specific fret or pad names.
internal sealed class JoystickReader {
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    struct Caps {
        public ushort manufacturer,product;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string name;
        public uint xMin,xMax,yMin,yMax,zMin,zMax,buttons,periodMin,periodMax;
        public uint rMin,rMax,uMin,uMax,vMin,vMax,flags,maxAxes,axes,maxButtons;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)] public string registryKey;
        [MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)] public string driver;
    }
    [StructLayout(LayoutKind.Sequential)]
    struct Position {
        public uint size,flags,x,y,z,r,u,v,buttons,buttonNumber,pov,reserved1,reserved2;
    }
    [DllImport("winmm.dll")] static extern uint joyGetNumDevs();
    [DllImport("winmm.dll",ExactSpelling=true,CharSet=CharSet.Unicode)] static extern uint joyGetDevCapsW(UIntPtr id,out Caps caps,uint size);
    [DllImport("winmm.dll")] static extern uint joyGetPosEx(uint id,ref Position position);
    readonly Caps?[] known=new Caps?[16];
    DateTime nextScan;
    static void Axis(List<string> held,string name,uint value,uint min,uint max){
        if(max<=min)return;
        double normalized=((double)value-min)/(max-min);
        if(normalized<0.15)held.Add(name+" −");
        if(normalized>0.85)held.Add(name+" +");
    }
    static readonly string[] hat={"up","up-right","right","down-right","down","down-left","left","up-left"};
    static List<string> Controls(Caps c,Position p){
        var held=new List<string>();
        for(int i=0;i<Math.Min(32u,c.buttons);i++)if((p.buttons&(1u<<i))!=0)held.Add("Button "+(i+1));
        if((c.flags&16)!=0&&p.pov<36000)held.Add("Hat "+hat[((p.pov+2250)/4500)%8]);
        Axis(held,"X axis",p.x,c.xMin,c.xMax);Axis(held,"Y axis",p.y,c.yMin,c.yMax);
        if((c.flags&1)!=0)Axis(held,"Z axis",p.z,c.zMin,c.zMax);
        if((c.flags&2)!=0)Axis(held,"R axis",p.r,c.rMin,c.rMax);
        if((c.flags&4)!=0)Axis(held,"U axis",p.u,c.uMin,c.uMax);
        if((c.flags&8)!=0)Axis(held,"V axis",p.v,c.vMin,c.vMax);
        return held;
    }
    internal object[] Read(){
        lock(known){
            var devices=new List<object>();
            bool discover=DateTime.UtcNow>=nextScan;
            int slots=discover?(int)Math.Min(16u,joyGetNumDevs()):known.Length;
            if(discover)nextScan=DateTime.UtcNow.AddSeconds(2);
            for(int slot=0;slot<slots;slot++){
                if(!discover&&!known[slot].HasValue)continue;
                var p=new Position{size=(uint)Marshal.SizeOf(typeof(Position)),flags=0x2ff};
                if(joyGetPosEx((uint)slot,ref p)!=0){known[slot]=null;continue;}
                Caps c;
                if(!known[slot].HasValue||discover){
                    if(joyGetDevCapsW(new UIntPtr((uint)slot),out c,(uint)Marshal.SizeOf(typeof(Caps)))!=0){known[slot]=null;continue;}
                    known[slot]=c;
                }else c=known[slot].Value;
                string name=String.IsNullOrWhiteSpace(c.name)?"Windows joystick":c.name;
                devices.Add(new {key=slot+"|"+c.manufacturer+"|"+c.product+"|"+name,
                    name=name+" (Windows "+(slot+1)+")",held=Controls(c,p)});
            }
            return devices.ToArray();
        }
    }
}
}
