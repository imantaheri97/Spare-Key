using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Media.Imaging;
using System.Reflection;
using System.IO;
using Forms=System.Windows.Forms;
using System.Runtime.InteropServices;

partial class SpareKey {
    [StructLayout(LayoutKind.Sequential)] struct Identity {
        public int size;
        public IntPtr window;
        public int id;
        public Guid guid;
    }
    [DllImport("shell32.dll")] static extern int Shell_NotifyIconGetRect(ref Identity icon,out System.Drawing.Rectangle rect);
    void InspectIcon(){
        var type=typeof(Forms.NotifyIcon);
        var flags=BindingFlags.NonPublic|BindingFlags.Instance;
        Identity item=new Identity();
        item.size=Marshal.SizeOf(item);
        item.id=(int)type.GetField("id",flags).GetValue(tray);
        item.window=((Forms.NativeWindow)type.GetField("window",flags).GetValue(tray)).Handle;
        System.Drawing.Rectangle r;
        Console.WriteLine("Shell icon result: "+Shell_NotifyIconGetRect(ref item,out r)+" "+r);
    }
    void Verify(bool ok,string label){
        if(!ok)throw new Exception(label);
        Console.WriteLine("PASS "+label);
    }
    void ActivateMapping(){
        Get<Button>("Start").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Verify(mapper.Active,"activate");
    }
    void Minimize(){
        w.WindowState=WindowState.Minimized;
        Verify(!w.IsVisible && tray.Visible && mapper.Active && stop.Enabled,"minimized with mapping active");
        InspectIcon();
        Console.WriteLine(status.Text);
    }
    void CheckTray(){
        try{
            ActivateMapping();
            w.UpdateLayout();
            var render=new RenderTargetBitmap((int)w.ActualWidth,(int)w.ActualHeight,96,96,System.Windows.Media.PixelFormats.Pbgra32);
            render.Render(w);
            var png=new PngBitmapEncoder();
            png.Frames.Add(BitmapFrame.Create(render));
            using(var f=File.Create(English?"SpareKey-EN.png":"TrayTest.png"))png.Save(f);
            Minimize();
            typeof(Forms.NotifyIcon).GetMethod("OnDoubleClick",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(tray,new object[]{EventArgs.Empty});
            Verify(w.IsVisible && w.WindowState==WindowState.Normal && !tray.Visible && mapper.Active,"double-click event restores active window");
            Minimize();
            var menu=tray.ContextMenuStrip;
            menu.Show(new System.Drawing.Point(100,100));
            Verify(menu.Visible,"open menu");
            menu.Items[1].PerformClick();
            Verify(!mapper.Active && !stop.Enabled && tray.Visible,"stop via tray");
            Console.WriteLine(status.Text);
            status.PerformClick();
            ActivateMapping();
            Minimize();
            menu.Show(new System.Drawing.Point(100,100));
            menu.Items[2].PerformClick();
            Verify(!mapper.Active && !tray.Visible && !w.IsVisible,"exit via tray during active mapping");
        }catch(Exception e){Console.WriteLine(e);Environment.ExitCode=1;mapper.Stop();if(w.IsVisible==false)w.Show();w.Close();}
    }
    public static void Test(){
        var app=new Application();
        var ui=new SpareKey();
        ui.w.ContentRendered+=delegate{ui.w.Dispatcher.BeginInvoke(new Action(ui.CheckTray),DispatcherPriority.ApplicationIdle);};
        try{app.Run(ui.w);} finally{ui.mapper.Stop();ui.tray.Dispose();}
        Console.WriteLine("Application loop exited");
    }
}
class TrayTest{
    [STAThread] static void Main(){SpareKey.Test();}
}

