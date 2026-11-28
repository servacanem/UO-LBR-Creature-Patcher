# Changelog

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
