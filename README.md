# UO LBR Creature Graphics Patcher

An open-source Windows utility for restoring selected classic creature graphics in the Ultima Online Classic Client, including pre-LBR artwork and an optional set of early mountable-creature appearances.

**Version 1.0.0.** The C# implementation was manually tested by the project maintainer on the Classic Client, including both restoration options independently and restoration of the original files. No game definition files or animation archives are included. The application icon uses the supplied dog sprite; it is not covered by the source-code MIT license, and no rights to Ultima Online artwork are claimed. The Ancient Wyrm dual-redirect restoration was confirmed in-game. The Evil Mage human classification restored clothing in manual testing; the exact flag value used in this build (0) should be confirmed in-game before publication. See [Releases](https://github.com/servacanem/UO-LBR-Creature-Patcher/releases) for published executables.

## Project Motivation

This project was born out of nostalgia, an appreciation for Ultima Online's original artwork, and a desire to preserve a small piece of the game's visual history.

For many longtime players, the creature graphics that existed before the release of Lord Blackthorn's Revenge in 2002 are part of what made Britannia feel like Britannia. These familiar appearances carry decades of memories and represent an era of the game that many of us still hold dear.

Much of that original artwork remains within the Classic Client's data files, even though newer animations have since replaced it. The purpose of this project is to make restoring those familiar appearances simple, transparent, and reversible.

Ideally, Broadsword would someday introduce an official option within the Classic Client that allows players to experience these historical graphics again, eliminating the need for an unofficial utility altogether.

This is a non-commercial passion project motivated by nostalgia and historical preservation. It is not intended to provide any competitive gameplay advantage, but rather to recapture a little of the magic that made so many of us fall in love with Ultima Online in the first place.

## Important warning — Rules of Conduct and account risk

**Use entirely at your own risk.** This is an unofficial, independent utility. It modifies local Ultima Online Classic Client definition files, and no authorization from Broadsword Online Games is claimed. Unauthorized modifications of this kind violate Rule 10 of the [official Ultima Online Rules of Conduct](https://uo.com/support/rules-of-conduct/):

> You may not modify any part of the Ultima Online service, Ultima Online code, or Ultima Online web site that Broadsword Online Games does not specifically authorize you to modify.

Rule 23 also prohibits the posting, use and distribution of unauthorized software tools related to Ultima Online without express written permission from Broadsword. The cosmetic, client-side nature of the changes does not exempt them from these rules. The Rules of Conduct provide for disciplinary action, including account warnings, suspension or termination and loss of unused paid access time without refund.

This project is not affiliated with, endorsed by, or approved by Broadsword Online Games. The software is provided as-is under the MIT License, without warranty, to the extent permitted by applicable law. Users assume the risks of using it, including account penalties and client file problems. Restoring the original files does not guarantee protection from disciplinary action. This notice is not permission to violate the rules and does not override the Ultima Online service agreement. Obtain express written authorization before using or distributing the tool in connection with the official service.

The application displays a warning and requires affirmative acknowledgment before applying either graphics option. The warning includes a clickable link to the official Rules of Conduct, which opens in the default browser only when selected. Restoring originals remains available without accepting the warning.

## What changes

- Classic creatures: Daemon, Balron, Giant/Dread/Frost Spiders, Ice Fiend, Imp, Skeletal Mage, Fire and Stone Gargoyles, Orc Scout, Orc Bomber, Orc Brute, Wyvern, Kraken/Leviathan, Titan, Terathan Avenger, Mummy, Phoenix, Evil Mages (124–126), and Ancient Wyrm (46 and 798).
- Optional early mountable creatures: Ki-rin, Unicorn, Ridgebacks and Giant Beetle. These are world creature bodies; ethereal mount reward bodies are untouched.
- Succubus and other unselected creatures are left alone. Some old appearances were reused artwork rather than unique models. Phoenix uses the selected eagle appearance; it is not a claim that this is a verified pre-LBR Phoenix model.

Ancient Wyrm bodies 46 and 798 have their LBR redirects disabled while retaining the original dragon aliases and hues, including the unchanged mapping for body 105. Evil Mages retain their existing human-body aliases and hues; the patch changes their animation classification from `MONSTER 0` to `HUMAN 0` to allow equipment rendering. It does not attempt to enable their paperdoll windows.

## Usage

1. Close the Classic Client, UOAssist and the official patcher/launcher.
2. Ensure `Body.def`, `Bodyconv.def`, and `mobtypes.txt` are clean original client files. Do not use an already-patched installation as the initial backup. Select the directory containing all three files.
3. Select either or both options and click **Apply selected options**. The first successful apply creates `UO-LBR-Patcher-Backup` in the chosen directory. Keep it intact.
4. Restart the game. To remove only one option, close the game and launcher, uncheck that option, and apply again. **Restore originals** restores the exact backed-up files. Neither option modifies animation archives, executables or packets.

### Windows permissions

The patcher runs with your normal Windows permissions by default. If the selected client installation is protected (for example, `C:\Program Files (x86)`), Windows may deny write access to the definition files, backup directory or operation lock file. Close the patcher, right-click the executable and select **Run as administrator**, then select the same client folder and retry. Use normal permissions for installations that are already writable. The patcher does not request elevation automatically. Do not disable UAC or change system-wide folder permissions.

## Updates and recovery

Restore originals before running official client updates. The tool stores SHA-256 hashes of the baseline and expected current files. It refuses to patch or restore if those files differ from the recorded configuration. It also refuses unexpected targeted mappings, rather than guessing at new client formats. The known already-disabled Daemon (9) and Giant Spider (28) redirects are accepted and preserved exactly; restoring returns to your own original baseline, not a guessed stock configuration.

If an update or external edit causes a mismatch, do not force old files into a new client. Preserve the backup and ask for help if necessary. Once you have independently restored or repaired the three files to a known-clean version matching your updated client, move the old `UO-LBR-Patcher-Backup` directory outside the client folder. Reopen the patcher and establish a new baseline. Keep old backups until you confirm the new configuration works. If a write is interrupted, the original backup remains available for manual recovery; use only a backup from the matching client version.

## Build and verify

The GitHub Actions workflow runs synthetic-fixture tests, builds compressed self-contained Windows x64 and x86 executables using .NET 10, and generates SHA-256 checksums for both. The workflow also generates a signed build provenance attestation. Choose the x64 release executable for supported 64-bit Windows or the x86 executable for supported 32-bit Windows. Published executables and checksums are available from the Releases page; development builds are available from successful Actions runs to signed-in GitHub users. You can also compile it yourself with the .NET 10 SDK on Windows:

```powershell
dotnet run --project tests/Tests.csproj -c Release
dotnet publish src/UO-LBR-Creature-Patcher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -o publish
```

Verify a downloaded executable with `Get-FileHash .\UO-LBR-Creature-Patcher-x64.exe -Algorithm SHA256` and compare the result with `SHA256SUMS.txt` from the same build. A checksum verifies a file against the supplied hash; it is not a digital signature. The Windows executable is not Authenticode-signed and Windows may show a SmartScreen warning. A self-contained .NET executable may extract runtime components into a temporary directory.

To verify GitHub build provenance with the [GitHub CLI](https://cli.github.com/), run:

```powershell
gh attestation verify .\UO-LBR-Creature-Patcher-x64.exe -R servacanem/UO-LBR-Creature-Patcher
```

This establishes build origin and integrity, not that the software is free of bugs or authorized by Broadsword.

## Safety and scope

No application network requests, telemetry, updater, process injection, executable modification, or elevation request. See [SECURITY.md](SECURITY.md). The tool is unofficial and not affiliated with the Ultima Online publisher; see the Rules of Conduct warning above. Licensed under MIT (source code only).
