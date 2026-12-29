# SaveHaven · Windows x64

Versioned local game saves with optional scheduled snapshots and non-overwriting recovery.

**[Windows ZIP indir / Download](https://github.com/ksrflexy/ksrflexy/raw/refs/heads/main/Windows/SaveHaven/SaveHaven-win-x64.zip)** · [C#](Program.cs) · [SHA-256](../SHA256SUMS.txt)

![SaveHaven · WinForms preview](preview.png)

*Mono üzerinde gerçek arayüz, örnek veriler. Windows görünümü farklılık gösterebilir.*

## Başlangıç

Oyun kayıtlarını sürümlü ZIP dosyalarına yedekle.

1. Oyunu kapat ve yalnızca kayıt klasörünü seç. Şimdi yedekle ile ilk kopyayı oluştur. Yedekleri göster ile arşivi kontrol et.
2. İstersen otomatik yedeklemeyi işaretle. Uygulama açık kaldıkça 30 dakikada bir tam kopya oluşturur. Başlangıçta otomatik açılmaz.
3. Bir sürümü seç ve başka bir konuma geri yükle. Yeni bir alt klasör oluşur. Dosyaları kontrol etmeden oyunun kayıtlarını değiştirme.

Bir sürüm en fazla 2 GiB ve 10.000 dosya içerebilir. Bağlantılar atlanır. Eski sürümler otomatik silinmez. Disk alanını izle. Yedekler ayar dizinindeki Backups altında bulunur. Ayar dizinini silmeden önce kopyala.

## English

Pick a game save folder and create a snapshot. Optional automatic snapshots require the app to stay open. Restore to a fresh folder, check the files and keep a second copy on another drive.

## Windows

Windows 10/11 x64 · .NET Framework 4.8 · Türkçe / English · 0.1.0 preview

ZIP’i tamamen ayıkla. SaveHaven.exe dosyasını normal kullanıcı olarak aç. Bu sürüm imzasızdır. Windows güvenlik ayarlarını açık tut. Dil değişikliği yeniden açınca geçerlidir.

Extract the whole ZIP. Run SaveHaven.exe as a standard user. Unsigned preview. Keep Windows protections enabled. Restart to switch languages. Local data is stored under %LOCALAPPDATA%\SaveHaven.

Batuhan Keser · https://github.com/ksrflexy


## Build and test

Open SaveHaven.csproj in Visual Studio 2022 with .NET desktop development or run the following in PowerShell with a .NET SDK and the .NET Framework 4.8 targeting pack.

```powershell
dotnet build SaveHaven.csproj -c Release
$p = Start-Process .\bin\Release\net48\SaveHaven.exe -ArgumentList '--test' -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Self-test failed" }
```

Checks restore after source changes, path traversal rejection and nested backup prevention on temporary files. Check the 30-minute schedule with disposable saves.

Preview built with Roslyn against the .NET Framework 4.8 reference assemblies. Logic checks and UI smoke tests ran on Mono. Physical Windows testing is pending.

## Changes

0.1.0 · First public preview. [Report a problem](https://github.com/ksrflexy/ksrflexy/issues) with the app name and Windows version. Omit personal paths and data.
