using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Collections.Generic;
using Forms=System.Windows.Forms;

partial class SpareKey {
#if ENGLISH
    static readonly bool English=true;
#else
    static readonly bool English=false;
#endif
    static string L(string fa,string en){return English?en:fa;}
    static readonly string root=AppDomain.CurrentDomain.BaseDirectory;
    readonly string file=Path.Combine(root,"selection.txt");
    readonly Mapper mapper=new Mapper();
    readonly Dictionary<string,int> keys=new Dictionary<string,int>();
    readonly Forms.NotifyIcon tray=new Forms.NotifyIcon();
    readonly Forms.ToolStripMenuItem status=new Forms.ToolStripMenuItem();
    readonly Forms.ToolStripMenuItem stop=new Forms.ToolStripMenuItem(L("توقف نگاشت","Stop mapping"));
    Window w;
    ComboBox from,to;
    TextBox test;
    bool ready, warned;
    T Get<T>(string name){return (T)w.FindName(name);}
    string A { get{return from.SelectedItem as string;} }
    string B { get{return to.SelectedItem as string;} }
    static Brush Color(string hex){return (Brush)new BrushConverter().ConvertFromString(hex);}

    [STAThread] static void Main(){
        bool owner;
        using(var guard=new System.Threading.Mutex(true,@"Local\SpareKey.4AE77814",out owner)){
            if(!owner){ MessageBox.Show(L("کلید یدک باز است. نماد کنار ساعت را بررسی کنید.","Spare Key is already open. Check the system tray.")); return; }
            var app=new Application();
            var ui=new SpareKey();
            try { app.Run(ui.w); }
            finally { ui.mapper.Stop(); ui.tray.Dispose(); }
        }
    }
    SpareKey(){
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Main.xaml"))
            w=(Window)XamlReader.Load(stream);
        w.FontFamily=new FontFamily(new Uri(root),"./#Vazirmatn, Segoe UI");
        var icon=System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
        w.Icon=Get<Image>("Logo").Source=System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(
            icon.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());
        if(English){
            w.Title="Spare Key";
            w.FontFamily=new FontFamily("Segoe UI");
            ((StackPanel)w.Content).FlowDirection=FlowDirection.LeftToRight;
            Get<TextBlock>("Heading").Text="Spare Key";
            Get<TextBlock>("Subtitle").Text="Temporary key mapping";
            Get<TextBlock>("Working").Text="Working key";
            Get<TextBlock>("Replacement").Text="Replace which key?";
            Get<Button>("Start").Content="Activate";
            Get<Button>("Pause").Content="Pause";
            Get<Button>("Clear").Content="Remove";
            Get<TextBlock>("TestTitle").Text="Test your key";
            Get<TextBlock>("Hint").Text="Type here and try the working key.";
            Get<TextBlock>("Limits").Text="Reserved keys and secure screens are unsupported. Mapping may not work in apps running as administrator.";
            System.Windows.Automation.AutomationProperties.SetName(Get<ComboBox>("Source"),"Working key");
            System.Windows.Automation.AutomationProperties.SetName(Get<ComboBox>("Target"),"Replace which key?");
            System.Windows.Automation.AutomationProperties.SetName(Get<TextBox>("Test"),"Test your key");
        }
        from=Get<ComboBox>("Source"); to=Get<ComboBox>("Target"); test=Get<TextBox>("Test");
        string[] names={"Backspace","Delete","Enter","Space","Tab","Escape","Home","End","Page Up","Page Down","Left","Right","Up","Down","Insert"};
        int[] codes={8,46,13,32,9,27,36,35,33,34,37,39,38,40,45};
        for(int i=0;i<names.Length;i++) keys.Add(names[i],codes[i]);
        for(int i=1;i<=12;i++) keys.Add("F"+i,111+i);
        foreach(char c in "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789") keys.Add(c.ToString(),c);
        from.ItemsSource=to.ItemsSource=keys.Keys;
        from.SelectedItem="F9"; to.SelectedItem="Backspace";
        try {
            if(File.Exists(file)){
                string[] saved=File.ReadAllLines(file);
                from.SelectedItem=saved.Length>0 && keys.ContainsKey(saved[0])?saved[0]:null;
                to.SelectedItem=saved.Length>1 && keys.ContainsKey(saved[1])?saved[1]:null;
            }
        } catch(IOException){} catch(UnauthorizedAccessException){}
        from.SelectionChanged+=Changed; to.SelectionChanged+=Changed;
        Get<Button>("Start").Click+=delegate{
            if(A==null || B==null || A==B) return;
            if(!mapper.Start(keys[A],keys[B])) { MessageBox.Show(w,L("فعال‌سازی ممکن نشد.","Could not activate the mapping.")); return; }
            Refresh(); test.Focus();
        };
        mapper.Failed=delegate{w.Dispatcher.BeginInvoke(new Action(delegate{
            Pause(); Show(); MessageBox.Show(w,L("ویندوز ورودی جایگزین را نپذیرفت. نگاشت متوقف شد.","Windows rejected the replacement input. Mapping stopped."));
        }));};
        Get<Button>("Pause").Click+=delegate{Pause();};
        Get<Button>("Clear").Click+=delegate{
            Pause(); ready=false; from.SelectedIndex=to.SelectedIndex=-1; ready=true; Save(); Refresh();
        };
        test.TextChanged+=delegate{Get<TextBlock>("Hint").Visibility=test.Text.Length==0?Visibility.Visible:Visibility.Hidden;};
        tray.Icon=icon;
        var menu=new Forms.ContextMenuStrip{RightToLeft=English?Forms.RightToLeft.No:Forms.RightToLeft.Yes};
        menu.Items.Add(status); status.Click+=delegate{Show();};
        menu.Items.Add(stop); stop.Click+=delegate{Pause();};
        menu.Items.Add(L("خروج","Exit"),null,delegate{w.Close();});
        tray.ContextMenuStrip=menu;
        tray.DoubleClick+=delegate{Show();};
        w.StateChanged+=delegate{ if(w.WindowState==WindowState.Minimized){tray.Visible=true;w.Hide();} };
        w.Closed+=delegate{ mapper.Stop(); tray.Visible=false; };
        ready=true; Refresh();
    }
    void Show(){w.Show(); w.WindowState=WindowState.Normal; w.Activate(); tray.Visible=false;}
    void Pause(){mapper.Stop(); Refresh();}
    void Changed(object sender,SelectionChangedEventArgs args){
        if(ready){ Refresh(); Save(); }
    }
    void Save(){
        try {File.WriteAllLines(file,new[]{A??"",B??""});return;}
        catch(IOException){} catch(UnauthorizedAccessException){}
        if(!warned){warned=true;MessageBox.Show(w,L("ذخیرهٔ انتخاب ممکن نیست. پوشه‌ای با امکان نوشتن انتخاب کنید.","Could not save the selection. Use a writable folder."));}
    }
    void Refresh(){
        bool on=mapper.Active, valid=A!=null && B!=null && A!=B;
        from.IsEnabled=to.IsEnabled=!on;
        Get<Button>("Start").IsEnabled=!on && valid;
        Get<Button>("Pause").IsEnabled=stop.Enabled=on;
        Get<Button>("Clear").IsEnabled=A!=null || B!=null;
        var state=Get<TextBlock>("State");
        state.Text=on?L("فعال","Active"):L("غیرفعال","Inactive");
        state.Foreground=Get<System.Windows.Shapes.Ellipse>("Dot").Fill=Color(on?"#087458":"#526372");
        Get<Border>("Badge").Background=Color(on?"#D4F4E6":"#E3E9EE");
        Get<TextBlock>("Preview").Text=valid?L("با زدن ‎"+A+"‎، کلید ‎"+B+"‎ اجرا می‌شود.","Press "+A+" to send "+B+"."):
            A==null || B==null?L("هر دو کلید را انتخاب کنید.","Select both keys."):L("دو کلید متفاوت انتخاب کنید.","Choose two different keys.");
        status.Text=tray.Text=L("کلید یدک | ","Spare Key | ")+state.Text+(valid?"   ‎"+A+" → "+B+"‎":"");
    }
}
