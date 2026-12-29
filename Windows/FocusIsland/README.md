# FocusIsland · Windows x64

Floating timer with media keys, battery status and a session completion alert.

**[Windows ZIP indir / Download](https://github.com/ksrflexy/ksrflexy/raw/refs/heads/main/Windows/FocusIsland/FocusIsland-win-x64.zip)** · [C#](Program.cs) · [SHA-256](../SHA256SUMS.txt)

![FocusIsland · WinForms preview](preview.png)

*Mono üzerinde gerçek arayüz, örnek veriler. Windows görünümü farklılık gösterebilir.*

## Başlangıç

Odağını korurken müziği ve süreyi yüzen panelden yönet.

1. 5, 15, 25 veya 50 dakika seç ve başlat. Süreyi değiştirmek sayacı sıfırlar.
2. Adayı aç ve ana pencereyi küçült. Saati sürükleyerek paneli taşı. Saat simgesi sayacı duraklatır veya devam ettirir.
3. Önceki, oynat / duraklat ve sonraki tuşları etkin oynatıcıya medya komutu gönderir. Süre bitince panel renk değiştirir ve sistem uyarı sesi çalar.

Pil yüzdesi desteklenen cihazlarda görünür. Sistem bildirimlerini okumaz. Ana pencere kapanınca sayaç durur.

## English

Choose a duration, start the timer, open the island and drag its clock. Media keys target the active player. Only timer completion alerts are shown.

## Windows

Windows 10/11 x64 · .NET Framework 4.8 · Türkçe / English · 0.1.0 preview

ZIP’i tamamen ayıkla. FocusIsland.exe dosyasını normal kullanıcı olarak aç. Bu sürüm imzasızdır. Windows güvenlik ayarlarını açık tut. Dil değişikliği yeniden açınca geçerlidir.

Extract the whole ZIP. Run FocusIsland.exe as a standard user. Unsigned preview. Keep Windows protections enabled. Restart to switch languages. Local data is stored under %LOCALAPPDATA%\FocusIsland.

Batuhan Keser · https://github.com/ksrflexy


## Build and test

Open FocusIsland.csproj in Visual Studio 2022 with .NET desktop development or run the following in PowerShell with a .NET SDK and the .NET Framework 4.8 targeting pack.

```powershell
dotnet build FocusIsland.csproj -c Release
$p = Start-Process .\bin\Release\net48\FocusIsland.exe -ArgumentList '--test' -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Self-test failed" }
```

Checks minute boundaries and clamping. Check media keys, focus completion and battery reporting on Windows.

Preview built with Roslyn against the .NET Framework 4.8 reference assemblies. Logic checks and UI smoke tests ran on Mono. Physical Windows testing is pending.

## Changes

0.1.0 · First public preview. [Report a problem](https://github.com/ksrflexy/ksrflexy/issues) with the app name and Windows version. Omit personal paths and data.
