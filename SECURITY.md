# Security and file access

**Account risk:** This tool is unofficial. Unauthorized client modifications violate Rule 10 of the [Ultima Online Rules of Conduct](https://uo.com/support/rules-of-conduct/); Rule 23 also restricts unauthorized utility use and distribution. Account suspension or termination is possible. See the warning in [README.md](README.md). Technical safeguards and file restoration do not grant permission or prevent disciplinary action.

The application operates locally on the three selected definition files and its own backup directory. It may create temporary files in the client directory during atomic file replacement, and an exclusive lock file while applying. No game binaries, animation archives, account credentials, network traffic or running process memory are accessed. It does not request administrator privileges automatically. Protected installation folders may require the user to explicitly run the executable as administrator. Use normal permissions when the selected folder is writable.

Original files are copied before any patch writes. SHA-256 hashes detect changed client files or damaged backups. Each replacement is staged separately; on a caught write failure the tool attempts to roll back changes. A crash or power loss may still interrupt a multi-file update. Always close the game and launcher and retain your backups. Hashes are integrity checks, not protection against a malicious person with write access to both the backup and manifest.

The build workflow uses GitHub-hosted runners and official GitHub Actions with read-only source-code permissions and narrowly scoped permissions to generate build attestations; the application has no external NuGet package dependencies. The executable is not Authenticode-signed. GitHub build provenance attestations verify the origin and integrity of the built executable, not its safety or authorization. Review the source and build workflow before running it, or build it locally.

For a security issue, use GitHub's private vulnerability reporting if enabled; otherwise open an issue describing the problem without including credentials, personal paths, or proprietary game files.
