using System;
using System.Runtime.InteropServices;
using System.Diagnostics;

sealed class Mapper {
    delegate IntPtr Callback(int code, IntPtr message, IntPtr data);
    [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int type, Callback fn, IntPtr module, uint thread);
    [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string name);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr h,int code,IntPtr msg,IntPtr data);
    [DllImport("user32.dll")] static extern uint SendInput(uint count, Input[] inputs,int size);

    // The native INPUT union is sized by MOUSEINPUT on both architectures.
    [StructLayout(LayoutKind.Sequential)] struct Mouse {
        public int x,y; public uint data,flags,time; public UIntPtr extra;
    }
    [StructLayout(LayoutKind.Sequential)] struct Keyboard {
        public ushort vk,scan; public uint flags,time; public UIntPtr extra;
    }
    [StructLayout(LayoutKind.Explicit)] struct Payload {
        [FieldOffset(0)] public Keyboard key;
        [FieldOffset(0)] public Mouse mouse;
    }
    [StructLayout(LayoutKind.Sequential)] struct Input {
        public uint type; public Payload payload;
    }
    readonly Callback callback;
    readonly Input[] tap = new Input[2];
    readonly int size = Marshal.SizeOf(typeof(Input));
    IntPtr handle;
    int source;
    public bool Active { get; private set; }
    public Action Failed;
    public Mapper(){ callback = Filter; }

    public bool Start(int from,int to) {
        if (Active || from == to || from <= 0 || to <= 0) return false;
        source = from;
        for(int i=0;i<2;i++){
            tap[i].type=1;
            tap[i].payload.key.vk=(ushort)to;
            tap[i].payload.key.flags=(uint)((to>=33 && to<=46 ? 1 : 0) | (i*2));
        }
        if(handle==IntPtr.Zero) handle=SetWindowsHookEx(13,callback,GetModuleHandle(null),0);
        return Active=handle!=IntPtr.Zero;
    }
    public void Stop(){
        Active=false;
        if(handle!=IntPtr.Zero && UnhookWindowsHookEx(handle)) handle=IntPtr.Zero;
    }
    IntPtr Filter(int code,IntPtr msg,IntPtr data){
        if(code==0 && Active && Marshal.ReadInt32(data)==source){
            // One complete tap per press or auto-repeat. No held target on exit.
            if(msg.ToInt32()==0x100 || msg.ToInt32()==0x104){
                if(SendInput(2,tap,size)!=2){
                    Active=false;
                    Failed();
                }
            }
            return new IntPtr(1);
        }
        return CallNextHookEx(IntPtr.Zero,code,msg,data);
    }
}
