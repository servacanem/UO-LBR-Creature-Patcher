# UO LBR Creature Graphics Patcher

An open-source Windows utility for restoring selected classic creature graphics in the Ultima Online Classic Client, including pre-LBR artwork and an optional set of early mountable-creature appearances.

**Development preview (0.1.1).** The original PowerShell prototype was manually tested for patching and restoration. This C# rewrite must pass the automated tests and be tested in the live Classic Client before a public stable release. No official game files or artwork are included.

## What changes

- Classic creatures: Daemon, Balron, Giant/Dread/Frost Spiders, Ice Fiend, Imp, Skeletal Mage, Fire and Stone Gargoyles, Orc Scout, Orc Bomber, Orc Brute, Wyvern, Kraken/Leviathan, Titan, Terathan Avenger, Mummy, and Phoenix.
- Optional early mountable creatures: Ki-rin, Unicorn, Ridgebacks and Giant Beetle. These are world creature bodies; ethereal mount reward bodies are untouched.
- Succubus and other unselected creatures are left alone. Some old appearances were reused artwork rather than unique models. Phoenix uses the selected eagle appearance; it is not a claim that this is a verified pre-LBR Phoenix model.

## Usage

1. Close the Classic Client, UOAssist and the official patcher/launcher.
2. Ensure `Body.def`, `Bodyconv.def`, and `mobtypes.txt` are clean original client files. Do not use an already-patched installation as the initial backup. Select the directory containing all three files.
3. Select either or both options and click **Apply selected options**. The first successful apply creates `UO-LBR-Patcher-Backup` in the chosen directory. Keep it intact.
4. Restart the game. To remove only one option, close the game and launcher, uncheck that option, and apply again. **Restore originals** restores the exact backed-up files. Neither option modifies animation archives, executables or packets.

## Updates and recovery

Restore originals before running official client updates. The tool stores SHA-256 hashes of the baseline and expected current files. It refuses to patch or restore if those files differ from the recorded configuration. It also refuses unexpected targeted mappings, rather than guessing at new client formats. The known already-disabled Daemon (9) and Giant Spider (28) redirects are accepted and preserved exactly; restoring returns to your own original baseline, not a guessed stock configuration.

If an update or external edit causes a mismatch, do not force old files into a new client. Preserve the backup and ask for help if necessary. Once you have independently restored or repaired the three files to a known-clean version matching your updated client, move the old `UO-LBR-Patcher-Backup` directory outside the client folder. Reopen the patcher and establish a new baseline. Keep old backups until you confirm the new configuration works. If a write is interrupted, the original backup remains available for manual recovery; use only a backup from the matching client version.

## Build and verify

The GitHub Actions workflow runs synthetic-fixture tests, builds a self-contained Windows x64 executable using .NET 10, and generates a SHA-256 checksum. A preview can be downloaded from a successful Actions run by a signed-in GitHub user. Stable releases will be published after manual testing. You can also compile it yourself with the .NET 10 SDK on Windows:

```powershell
dotnet run --project tests/Tests.csproj -c Release
dotnet publish src/UO-LBR-Creature-Patcher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o publish
```

Verify a downloaded executable with `Get-FileHash .\UO-LBR-Creature-Patcher.exe -Algorithm SHA256` and compare the result with `SHA256SUMS.txt` from the same build. A checksum verifies a file against the supplied hash; it is not a digital signature. The preview is unsigned and Windows may show a SmartScreen warning. A self-contained .NET executable may extract runtime components into a temporary directory.

## Safety and scope

No application network requests, telemetry, updater, process injection, executable modification, or elevation request. See [SECURITY.md](SECURITY.md). The tool is unofficial and not affiliated with the Ultima Online publisher; use at your discretion and review applicable game rules. Licensed under MIT (source code only).
