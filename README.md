# کلید یدک | Spare Key

[**دانلود برای ویندوز • Download for Windows**](https://github.com/imantaheri97/Spare-Key/releases/download/v1.0.0/SpareKey-Windows.zip) · [English](#english) · [MIT](LICENSE)

Temporarily replace a broken key on Windows 10 or 11. Run **SpareKey-EN.exe** for English or **SpareKey.exe** for Persian.

<p align="center">
<img src="SpareKey.png" width="47%" alt="کلید یدک">
<img src="SpareKey-EN.png" width="47%" alt="Spare Key">
</p>

<div dir="rtl">

برای جایگزینی موقت یک کلید در ویندوز ۱۰ و ۱۱. در هر لحظه فقط یک نگاشت در نشست جاری ویندوز فعال می‌شود. برنامه آفلاین است و به حساب، نصب، دسترسی مدیر، تغییر رجیستری یا اجرای خودکار نیاز ندارد.

برای فارسی `SpareKey.exe` و برای انگلیسی `SpareKey-EN.exe` را اجرا کنید. برای تغییر زبان ابتدا از برنامه خارج شوید. هر دو نسخه انتخاب مشترک دارند.

## اجرا

۱. فایل `SpareKey-Windows.zip` را در پوشه‌ای قابل نوشتن استخراج کنید. فایل‌های فونت را کنار `SpareKey.exe` نگه دارید و برنامه را با دسترسی معمولی باز کنید. برنامه از ‎.NET Framework 4.x‎ و WPF ویندوز استفاده می‌کند.

۲. در «کلید سالم» مثلاً F9 و در «جای کدام کلید؟» Backspace را انتخاب کنید. لازم نیست کلید خراب را فشار دهید. یک کلید نمی‌تواند جای خودش باشد.

۳. «فعال‌سازی» را بزنید. در کادر آزمایش یا Notepad بنویسید و F9 را بزنید. با هر بار فشار، یک نویسه پیش از مکان‌نما پاک می‌شود. نگاشت در برنامه‌های عادی دیگر هم برقرار است.

۴. برای تغییر انتخاب‌ها ابتدا «توقف موقت» را بزنید. «حذف نگاشت» هر دو انتخاب را پاک می‌کند. کوچک کردن پنجره نگاشت را متوقف نمی‌کند. کنار ساعت، با دوبار کلیک روی نماد کلید پنجره را باز کنید یا با کلیک راست وضعیت، «توقف نگاشت» و «خروج» را ببینید. نماد ممکن است در بخش نمادهای مخفی باشد.

۵. بستن پنجره با × یا انتخاب «خروج» نگاشت را پایان می‌دهد. برنامه همیشه غیرفعال باز می‌شود. در اولین اجرا F9 و Backspace فقط نمونه‌اند.

## حریم خصوصی و محدودیت‌ها

- فقط نام دو گزینهٔ انتخابی در `selection.txt` کنار برنامه ذخیره می‌شود. برای بازگشت به نمونهٔ اولیه، این فایل را پس از خروج حذف کنید. متن کادر آزمایش فقط در حافظهٔ همان پنجره می‌ماند. برنامه ورودی‌ها را ضبط یا ارسال نمی‌کند.
- فقط هنگام فعال بودن، یک قلاب سطح پایین ویندوز کد کلید را مقایسه می‌کند. رویدادهای دیگر عبور می‌کنند. فشار و رها شدن کلید مبدأ مسدود می‌شود و هر فشار یا تکرار خودکار یک بار فشار و رها شدن کلید مقصد را می‌فرستد. برای بازی‌هایی که به نگه داشتن پیوستهٔ کلید نیاز دارند مناسب نیست.
- فقط کلیدهای تکی فهرست پشتیبانی می‌شوند. تعریف میانبر ترکیبی، کلیدهای تغییر‌دهنده و Fn در دسترس نیست. اگر Shift، Ctrl یا Alt را نگه دارید، ممکن است روی کلید مقصد اثر بگذارند. خروجی حروف تابع زبان صفحه‌کلید است.
- کلیدها و ترکیب‌های رزروشده، صفحهٔ ورود، محیط امن UAC و برنامه‌هایی با سطح دسترسی بالاتر یا ورودی خام ممکن است نگاشت را نپذیرند. برنامه این محدودیت‌ها را دور نمی‌زند. اگر ویندوز ارسال را رد کند، برنامه نگاشت را متوقف می‌کند. در صورت اختلال، توقف و فعال‌سازی دوباره را امتحان کنید.

## ساخت از منبع

در ویندوز با Windows PowerShell، کامپایلر ‎.NET Framework 4.x‎ و کتابخانه‌های WPF، در پوشهٔ منبع دستور زیر را اجرا کنید. به دریافت بسته از اینترنت نیازی نیست.

</div>

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

<div dir="rtl">

خروجی‌ها در پوشهٔ `portable` و فایل `SpareKey-Windows.zip` ساخته می‌شوند. گزینهٔ اجرای اسکریپت فقط برای همان فرایند است. فونت وزیرمتن تحت مجوز SIL OFL 1.1 است. متن مجوز در `OFL.txt` آمده است.

</div>



## English

Spare Key temporarily replaces one key across ordinary desktop apps on Windows 10 and 11. Both English and Persian interfaces are included. It runs offline without installation, accounts, ads, elevation, registry edits or automatic startup.

### Run

1. Extract **SpareKey-Windows.zip** to a writable folder. Keep the two Vazirmatn fonts beside the executables. Run **SpareKey-EN.exe** for English or **SpareKey.exe** for Persian. Exit before switching languages. Both share the same selection. Requires the Windows .NET Framework 4.x desktop runtime with WPF.
2. Choose the working key (Working key) and the key to replace (Replace which key?). The initial example is F9 → Backspace. Identical keys disable activation.
3. Click **Activate**. Type in the test box or Notepad. F9 should delete the character before the caret.
4. Click **Pause** before editing. **Remove** clears both choices. Minimizing keeps the current state. Double-click the tray key icon to restore, or right-click for status, **Stop mapping** and **Exit**. Check hidden icons if needed.
5. Closing the window or exiting from the tray ends the mapping. Every launch starts inactive. Only the selected key names persist in selection.txt beside the executable. Delete that file while closed to reset the example.

### Scope and privacy

The low-level Windows keyboard hook runs only while active. It compares virtual key codes, passes unrelated input through and suppresses both source down and up. Each down or repeat sends a complete target tap using SendInput. Continuous holds and custom chords are unsupported. Held modifiers can affect the target. Letters follow the active keyboard layout. The app keeps no keystroke history, saves no test text and sends no data over the network.

Reserved shortcuts, Fn, secure desktops, login screens, elevated apps and raw input are outside the supported scope. No protection is bypassed. A rejected injection stops the mapping. If the hook stops responding, pause and reactivate.

### Build

From the source directory on Windows, use Windows PowerShell with the .NET Framework 4.x C# compiler and WPF assemblies installed. No NuGet restore is needed. The execution policy option applies only to this process.

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

Outputs are **portable/** and **SpareKey-Windows.zip**. The ZIP excludes local selections. Vazirmatn is bundled under SIL OFL 1.1 (see OFL.txt).

### Verification / نتیجهٔ آزمون

Windows 11 build 26300, real Notepad, simulated F9 presses. A temporary F9 hotkey in the test harness counted unsuppressed presses. It is absent from the application.

| State / وضعیت | Notepad | F9 count |
| --- | --- | --- |
| Active / فعال | abc → ab | 0 |
| Paused / توقف | ab → ab | 1 |
| Exited while active / خروج هنگام فعالیت | ab → ab | 1 |
| Relaunched / اجرای دوباره | ab → ab | 1 |

A separate UI test verified self-mapping rejection, inactive restoration of F8 → Backspace and clearing both choices. Windows 10 and physical key presses were not tested.

<div dir="rtl">

آزمون در Notepad واقعی ویندوز ۱۱ با فشار شبیه‌سازی‌شدهٔ F9 انجام شد. شمارندهٔ موقت فقط در ابزار آزمون بود. نگاشت به خود رد شد و انتخاب F8 برای Backspace پس از اجرای مجدد غیرفعال باقی ماند. ویندوز ۱۰ و فشار فیزیکی کلید آزمایش نشدند.

</div>

### System tray tests / آزمون کنار ساعت

Both builds passed a Windows 11 integration test. Windows confirmed the tray icon was registered. Minimizing preserved the active mapping. Raising the icon's double-click event restored the window. Selecting Stop mapping disabled the mapping. Selecting Exit during an active mapping closed the app and stopped the mapping. The test used programmatic events, not a physical mouse.

<div dir="rtl">

در هر دو زبان ثبت آیکون در ویندوز، فعال ماندن نگاشت پس از کوچک کردن، بازگشت پنجره با رویداد دوبارکلیک، توقف از منو و خروج در حالت فعال آزمایش شد. رویدادهای آزمون به‌صورت نرم‌افزاری اجرا شدند.

</div>

### License / مجوز

[MIT](LICENSE) for Spare Key. Vazirmatn is distributed separately under [SIL OFL 1.1](OFL.txt).

کد کلید یدک با مجوز MIT و فونت وزیرمتن با مجوز جداگانهٔ SIL OFL 1.1 منتشر می‌شود.
