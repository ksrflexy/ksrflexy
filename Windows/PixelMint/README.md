# PixelMint · Windows x64

Local image cutouts and transparent PNG export with U²-Net and Windows ML.

**[Windows ZIP indir / Download](https://github.com/ksrflexy/ksrflexy/raw/refs/heads/main/Windows/PixelMint/PixelMint-win-x64.zip)** · [C#](Program.cs) · [SHA-256](../SHA256SUMS.txt)

![PixelMint · WinForms preview](preview.png)

*Mono üzerinde gerçek arayüz, örnek veriler. Windows görünümü farklılık gösterebilir.*

## Başlangıç

JPG veya PNG görsellerin arka planını yerel yapay zekâyla kaldır.

1. En fazla 24 megapiksellik bir JPG veya PNG seç. Arka planı kaldır düğmesine bas.
2. İlk işlemde onay verirsen GitHub’dan 4,4 MB u2netp.onnx indirilir. Uygulama SHA-256 değerini kontrol eder ve modeli sonraki kullanımlar için saklar. Görsel gönderilmez.
3. Önce / sonra ile karşılaştır. PNG kaydet ile yeni bir ad seç. Var olan dosyanın üzerine yazılmaz.

Windows 10 2004 veya üzeri gerekir. Maske 320 × 320 işlenir. İnce saç, cam ve karmaşık kenarlarda hata olabilir.

## English

Open a photo and select Remove background. Approve the one-time model download, compare the result and save to a new PNG. Images stay local.

## Windows

Windows 10/11 x64 · .NET Framework 4.8 · Türkçe / English · 0.1.0 preview

ZIP’i tamamen ayıkla. PixelMint.exe dosyasını normal kullanıcı olarak aç. Bu sürüm imzasızdır. Windows güvenlik ayarlarını açık tut. Dil değişikliği yeniden açınca geçerlidir.

Extract the whole ZIP. Run PixelMint.exe as a standard user. Unsigned preview. Keep Windows protections enabled. Restart to switch languages. Local data is stored under %LOCALAPPDATA%\PixelMint.

Model • [U²-Net](https://github.com/xuebinqin/U-2-Net) · [rembg u2netp.onnx](https://github.com/danielgatis/rembg/releases/download/v0.0.0/u2netp.onnx)

SHA-256 · `309c8469258dda742793dce0ebea8e6dd393174f89934733ecc8b14c76f4ddd8`

Batuhan Keser · https://github.com/ksrflexy


## Build and test

Open PixelMint.csproj in Visual Studio 2022 with .NET desktop development or run the following in PowerShell with a .NET SDK and the .NET Framework 4.8 targeting pack.

```powershell
dotnet build PixelMint.csproj -c Release
$p = Start-Process .\bin\Release\net48\PixelMint.exe -ArgumentList '--test' -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Self-test failed" }
```

Checks tensor shape and transparent and opaque mask endpoints. Verify actual Windows ML inference and a second run offline.

Preview built with Roslyn against the .NET Framework 4.8 reference assemblies. Logic checks and UI smoke tests ran on Mono. Physical Windows testing is pending.

## Changes

0.1.0 · First public preview. [Report a problem](https://github.com/ksrflexy/ksrflexy/issues) with the app name and Windows version. Omit personal paths and data.
