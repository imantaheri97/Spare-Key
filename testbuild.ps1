$fx="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319"
& "$fx\csc.exe" /nologo /target:exe /main:TrayTest /platform:anycpu /optimize+ /win32icon:key.ico /resource:Main.xaml /out:TrayTest.exe /lib:"$fx\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,System.Windows.Forms.dll,System.Drawing.dll App.cs Mapper.cs TrayTest.cs
& "$fx\csc.exe" /nologo /target:exe /main:TrayTest /platform:anycpu /optimize+ /win32icon:key.ico /resource:Main.xaml /out:TrayTestEN.exe /lib:"$fx\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,System.Windows.Forms.dll,System.Drawing.dll App.cs Mapper.cs /define:ENGLISH TrayTest.cs

