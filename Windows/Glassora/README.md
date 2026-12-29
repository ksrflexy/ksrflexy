# Glassora · Windows x64

A draggable desktop dock with a clock, custom palette, opacity and up to eight shortcut icons.

**[Windows ZIP indir / Download](https://github.com/ksrflexy/ksrflexy/raw/refs/heads/main/Windows/Glassora/Glassora-win-x64.zip)** · [C#](Program.cs) · [SHA-256](../SHA256SUMS.txt)

![Glassora · WinForms preview](preview.png)

*Mono üzerinde gerçek arayüz, örnek veriler. Windows görünümü farklılık gösterebilir.*

## Başlangıç

Masaüstünü renkli, saydam bir saat ve kısayol çubuğuyla düzenle.

1. Dört renk paletinden birini seç. Çubuğun üstte veya altta açılmasını, saydamlığını ve diğer pencerelerin üzerinde kalmasını ayarla.
2. Güvendiğin en fazla sekiz EXE veya LNK ekle. Çubuğu uygula düğmesi düzeni kaydeder. Kaldırmak yalnızca kısayolu listeden çıkarır.
3. Saati sürükleyerek çubuğu taşı. Gizle ile paneli kapat. Uygulamayı yeniden açtığında kaydedilen düzeni uygulayabilirsin.

Bu sürüm yalnızca kendi panelini özelleştirir. Windows görev çubuğunu ve sistem temasını değiştirmez.

## English

Choose a palette, position and opacity. Add trusted shortcuts and click Apply dock. Drag the clock to move it. The Windows shell stays unchanged.

## Windows

Windows 10/11 x64 · .NET Framework 4.8 · Türkçe / English · 0.1.0 preview

ZIP’i tamamen ayıkla. Glassora.exe dosyasını normal kullanıcı olarak aç. Bu sürüm imzasızdır. Windows güvenlik ayarlarını açık tut. Dil değişikliği yeniden açınca geçerlidir.

Extract the whole ZIP. Run Glassora.exe as a standard user. Unsigned preview. Keep Windows protections enabled. Restart to switch languages. Local data is stored under %LOCALAPPDATA%\Glassora.

Batuhan Keser · https://github.com/ksrflexy


## Build and test

Open Glassora.csproj in Visual Studio 2022 with .NET desktop development or run the following in PowerShell with a .NET SDK and the .NET Framework 4.8 targeting pack.

```powershell
dotnet build Glassora.csproj -c Release
$p = Start-Process .\bin\Release\net48\Glassora.exe -ArgumentList '--test' -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Self-test failed" }
```

Checks layout bounds and link extension filtering. Check drag, opacity, launch confirmation and multiple monitors on Windows.

Preview built with Roslyn against the .NET Framework 4.8 reference assemblies. Logic checks and UI smoke tests ran on Mono. Physical Windows testing is pending.

## Changes

0.1.0 · First public preview. [Report a problem](https://github.com/ksrflexy/ksrflexy/issues) with the app name and Windows version. Omit personal paths and data.
