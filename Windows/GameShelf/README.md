# GameShelf · Windows x64

A searchable local launcher for Steam, Epic Games and manually selected Windows games.

**[Windows ZIP indir / Download](https://github.com/ksrflexy/ksrflexy/raw/refs/heads/main/Windows/GameShelf/GameShelf-win-x64.zip)** · [C#](Program.cs) · [SHA-256](../SHA256SUMS.txt)

![GameShelf · WinForms preview](preview.png)

*Mono üzerinde gerçek arayüz, örnek veriler. Windows görünümü farklılık gösterebilir.*

## Başlangıç

Steam, Epic Games ve kendi eklediğin oyunları tek listede ara.

1. Yeniden tara ile Steam kitaplık klasörlerini ve Epic Games kurulum kayıtlarını oku. Hesaba giriş bilgisi istenmez.
2. EXE ekle üzerinden güvendiğin bir oyunu ekle. Adıyla ara veya favoriye al. Favoriler uygulama kapanınca korunur.
3. Başlatmadan önce gösterilen yolu kontrol et. Steam ve Epic oyunları kendi başlatıcılarıyla açılır.

Yalnızca yerel kurulum kayıtları okunur. Bulut kütüphaneleri ve tüm mağazalar desteklenmez. Elle eklenen EXE ve favori yolları yerel ayarlarda kalır.

## English

Rescan installed games, add a trusted EXE or toggle favorites. Review the launch target before confirming. Store clients are still required.

## Windows

Windows 10/11 x64 · .NET Framework 4.8 · Türkçe / English · 0.1.0 preview

ZIP’i tamamen ayıkla. GameShelf.exe dosyasını normal kullanıcı olarak aç. Bu sürüm imzasızdır. Windows güvenlik ayarlarını açık tut. Dil değişikliği yeniden açınca geçerlidir.

Extract the whole ZIP. Run GameShelf.exe as a standard user. Unsigned preview. Keep Windows protections enabled. Restart to switch languages. Local data is stored under %LOCALAPPDATA%\GameShelf.

Batuhan Keser · https://github.com/ksrflexy


## Build and test

Open GameShelf.csproj in Visual Studio 2022 with .NET desktop development or run the following in PowerShell with a .NET SDK and the .NET Framework 4.8 targeting pack.

```powershell
dotnet build GameShelf.csproj -c Release
$p = Start-Process .\bin\Release\net48\GameShelf.exe -ArgumentList '--test' -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Self-test failed" }
```

Checks valid and invalid Steam app IDs, incomplete Epic entries and URI encoding. Check real store installation paths and launch prompts on Windows.

Preview built with Roslyn against the .NET Framework 4.8 reference assemblies. Logic checks and UI smoke tests ran on Mono. Physical Windows testing is pending.

## Changes

0.1.0 · First public preview. [Report a problem](https://github.com/ksrflexy/ksrflexy/issues) with the app name and Windows version. Omit personal paths and data.
