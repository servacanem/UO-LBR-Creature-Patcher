# Changelog

## 1.0.0 — initial stable release

- Retain the restoration rules and account-risk warnings from 0.1.2.
- Maintainer verified independent patch options and original-file restoration on the Classic Client.
- Add project motivation, release documentation and GitHub build provenance attestations.
- Make the official Rules of Conduct URL clickable in the confirmation dialog; retain No as the default and allow restoration without acknowledgment.

## 0.1.2 — development preview

- Add prominent Rules of Conduct and account-risk notices to the application and documentation.
- Require affirmative confirmation before applying either graphics option; default to No.
- Keep restoration available without risk acknowledgment.
- Preserve the 0.1.1 baseline compatibility fix and existing patch rules.

## 0.1.1 — development preview

- Accept known already-restored Daemon (9) and Giant Spider (28) redirects without changing them.
- Retain strict checks for unexpected redirects and duplicate active entries.
- Add regression tests for both baseline variants and exact restoration.

## 0.1.0 — development preview

- Reimplemented the tested PowerShell restoration rules in C# WinForms.
- Two independently selectable restoration sets.
- Exact original backups with SHA-256 validation, drift detection, and staged file replacements.
- Synthetic test fixtures and GitHub Actions Windows x64 preview build.
- Pending live-client validation of the C# implementation; not a stable public release.
