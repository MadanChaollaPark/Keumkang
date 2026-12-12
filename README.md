# 금강장사 3.0 · Private recovery project

**Keep this repository private.** This is an offline recovery of the Windows desktop program. It preserves the original licensing requirements. It does not include a MySQL server, an activation, or the temple database. Keep using the existing installation for any authorized live work.

**원본 보존 및 복구용입니다.** 기존 프로그램의 인증 조건은 그대로 유지됩니다. 신도 자료와 데이터베이스는 별도 백업이 필요합니다. 새 빌드는 실제 업무용으로 검증되지 않았습니다.

## What was recovered

| Location | Contents |
| --- | --- |
| `private/original/` after restore | Exact copies of 363 selected program files. Includes the original executable, 29 libraries, 134 report files, images, icons and the startup config. |
| `src/` and `private/src/` | 399 C# files recovered from the executable. 316 files are reviewable in Git. The other 83 live inside the encrypted snapshot. |
| `private/resources/` | 249 unmodified embedded resources, including 130 Crystal Reports. Some installed reports differ from their embedded counterparts. Both sets are preserved. |
| `Keumkang.csproj` | Editable C# project for the recovered desktop application. |
| `evidence/` | SHA-256 inventory and static .NET metadata for the original and direct rebuild. |
| `build/` or `bin/Release/net452/` | Generated builds. These are separate from the exact original. |

The encrypted snapshot is `archive/desktop.sealed`. Its recovery key is kept **outside Git**. Store an offline backup of the key separately from the repository. The recovery key only decrypts the archive. It cannot activate the software. Never commit the key, restored directories, connection settings, database dumps or real records.

## Restore into a new checkout

Use Windows, PowerShell 7.4 or newer and a .NET SDK. Tested with PowerShell 7.6 and SDK 10.0.405 using the Windows .NET Framework 4.x libraries. Run the commands at the repository root. Pass the actual path of the separate key file.

```powershell
.\tools\Restore.ps1 -KeyFile 'E:\Keumkang-Recovery.key'
```

The restore authenticates the encrypted file, unpacks it into a temporary directory and checks each SHA-256 hash before creating `private/`. It refuses to overwrite an existing restored tree. A fresh clone needs the key only for this step. No files in Program Files are modified.

## Build and check

```powershell
dotnet build Keumkang.csproj -c Release
.\tools\Verify.ps1 -SdkBuild
.\tools\Compare-Api.ps1 -SdkBuild
```

The direct compiler build needs no package restore. If dotnet is outside PATH, pass its folder with `-SdkRoot`.

```powershell
.\tools\Build.ps1
.\tools\Verify.ps1
.\tools\Compare-Api.ps1
```

These commands do not start the recovered application. Build in a dedicated checkout. Keep the original installed program, USB key, database and machine configuration separate. Do not use the new build against production data.

### Recovery limits

- Preserved executable SHA-256 is `F223D7E269FD932FA157E6912FB6176CB03DC82F6728FF23B6FD5051A8C5C938`.
- Recompiled code is an approximation. Original source history, comments, many local names, the original build chain and vendor support are unavailable.
- A fresh GitHub clone passed an authenticated restore and a repeat direct build. The SHA-256 of the rebuilt EXE was identical across both direct builds. The archived original has its own, different SHA-256.
- Both builds compiled with 484 warnings and zero errors in the recovery environment. Matching resource hashes and type names do not establish runtime equivalence.
- A working copy also depends on a compatible authorized database, licensing, operating system components and integrations. No user files, INIs, generated exports, database backup scripts with credentials, user photos or SQL dumps were included.
- Changes inside `private/` are ignored by Git and will stay local. Preserve any later edits to those files in a separate secure backup. The encrypted archive represents the recovery baseline.

See [Recovery notes](docs/Recovery.md) for methods, coverage and remaining checks.
