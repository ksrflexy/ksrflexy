# Auralis · Windows x64

Live microphone noise suppression with a learned noise profile, high-pass filter and adjustable gate.

**[Windows ZIP indir / Download](https://github.com/ksrflexy/ksrflexy/raw/refs/heads/main/Windows/Auralis/Auralis-win-x64.zip)** · [C#](Program.cs) · [SHA-256](../SHA256SUMS.txt)

![Auralis · WinForms preview](preview.png)

*Mono üzerinde gerçek arayüz, örnek veriler. Windows görünümü farklılık gösterebilir.*

## Başlangıç

Mikrofonda iki saniyelik ortam örneğiyle sabit gürültüyü azalt.

1. Kulaklığı tak. Windows’ta varsayılan mikrofonu seç. Filtrelenmiş sesi duymak için çıkış yönlendirmesini işaretle ve doğru çıkışı seç. Hoparlör kullanmak geri beslemeye neden olabilir.
2. Başlat’a bas. Ortamı öğren düğmesine tıkla ve iki saniye boyunca konuşma. Fan gibi sürekli seslerin spektrumu bellekte ölçülür. Eşik sağa gittikçe sessiz bölümler daha çok bastırılır.
3. Durdur mikrofonu serbest bırakır. Kayıt saklanmaz. Discord için ayrıca kurulu bir sanal ses kablosu gerekir. Kablonun oynatma ucunu çıkış, kayıt ucunu Discord girişi seç.

48 kHz mono PCM. Ani klavye darbeleri veya konuşmayla çakışan sesler tamamen kaybolmayabilir. Uygulama sanal sürücü kurmaz.

## English

Use headphones. Enable routing before Start, then learn two seconds of room noise in silence. A separate virtual cable is needed for chat apps. No recording is saved.

## Windows

Windows 10/11 x64 · .NET Framework 4.8 · Türkçe / English · 0.1.0 preview

ZIP’i tamamen ayıkla. Auralis.exe dosyasını normal kullanıcı olarak aç. Bu sürüm imzasızdır. Windows güvenlik ayarlarını açık tut. Dil değişikliği yeniden açınca geçerlidir.

Extract the whole ZIP. Run Auralis.exe as a standard user. Unsigned preview. Keep Windows protections enabled. Restart to switch languages. Local data is stored under %LOCALAPPDATA%\Auralis.

Batuhan Keser · https://github.com/ksrflexy


## Build and test

Open Auralis.csproj in Visual Studio 2022 with .NET desktop development or run the following in PowerShell with a .NET SDK and the .NET Framework 4.8 targeting pack.

```powershell
dotnet build Auralis.csproj -c Release
$p = Start-Process .\bin\Release\net48\Auralis.exe -ArgumentList '--test' -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Self-test failed" }
```

Checks 64-bit audio header size, gate response, attenuation of a learned tone and preservation of a different tone. Test device changes and latency with headphones.

Preview built with Roslyn against the .NET Framework 4.8 reference assemblies. Logic checks and UI smoke tests ran on Mono. Physical Windows testing is pending.

## Changes

0.1.0 · First public preview. [Report a problem](https://github.com/ksrflexy/ksrflexy/issues) with the app name and Windows version. Omit personal paths and data.
