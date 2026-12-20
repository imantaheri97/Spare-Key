$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$fx="$env:WINDIR\Microsoft.NET\Framework\v4.0.30319"
New-Item -ItemType Directory -Force portable | Out-Null
& "$fx\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:key.ico /resource:Main.xaml /out:portable\SpareKey.exe /lib:"$fx\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,System.Windows.Forms.dll,System.Drawing.dll App.cs Mapper.cs
if($LASTEXITCODE){throw 'Compilation failed'}
& "$fx\csc.exe" /nologo /define:ENGLISH /target:winexe /platform:anycpu /optimize+ /win32icon:key.ico /resource:Main.xaml /out:portable\SpareKey-EN.exe /lib:"$fx\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,System.Windows.Forms.dll,System.Drawing.dll App.cs Mapper.cs
if($LASTEXITCODE){throw 'Compilation failed'}
Copy-Item LICENSE,Vazirmatn-*.ttf,OFL.txt -Destination portable
$files=@('SpareKey-EN.exe','LICENSE','SpareKey.exe','Vazirmatn-Regular.ttf','Vazirmatn-Bold.ttf','OFL.txt')
Copy-Item README.md,SpareKey-EN.png,SpareKey.png portable; $files+=@("README.md","SpareKey-EN.png","SpareKey.png")
Compress-Archive -Path ($files | ForEach-Object {"portable\$_"}) -DestinationPath SpareKey-Windows.zip -Force

