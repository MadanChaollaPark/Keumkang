# Recovery and verification notes

## Scope

Work was performed on an isolated file copy. No data was requested from the live MySQL server. No code was executed from the installed or rebuilt application during the recovery. No original activation, licensing or hardware key behavior was intentionally changed.

The preserved set is selected application content. It excludes user and machine state, INI files, operational batch files, saved exports, photo directories, temporary XML, thumbnails, installers and the uninstaller. It cannot replace a server backup or a complete system image.

## Static recovery

1. Checked the copied executable against the installed executable using SHA-256.
2. Used [REA](https://github.com/morluto/rea) 7.1.0 through its local managed artifact and member inspectors. The reports contain metadata, type names, assembly references and resource hashes. Coverage refers to the PE and CLR metadata inspected. Method bodies were not exhaustively evaluated by REA.
3. Used ILSpyCmd 11.2.0.10050 to reconstruct C# 7.3 source. The managed SMS COM event projection had no interface GUID. Removed the invalid decompiler-generated ComImport annotation on that projection. Preserved its event interface declaration. Added the missing NPOI compile-time references and restored the target framework attribute.
4. Read the original 249 resources as raw bytes using the PE metadata reader. This avoids depending on lossy RESX conversion. The 134 external reports include 129 that match an embedded report under the same name. Five more have different content or no exact match, so the external copies are preserved separately.
5. Built for Windows using AnyCPU with 32-bit preferred. The executable metadata targets .NET Framework 4.5.2. The original startup file independently names v4.0 and is preserved exactly inside the archive.
6. The original startup config, executable, static dependencies and source selected for extra protection are stored in an encrypted ZIP envelope. The archive uses AES-256-CBC with a fresh IV and HMAC-SHA-256 over the header, IV and ciphertext. The MAC and encryption keys are independent. The recovery script verifies the MAC before decrypting and rejects paths outside the staging directory.

## Comparison

| Measurement | Preserved executable | Direct rebuild |
| --- | ---: | ---: |
| Type definitions, including compiler-generated types | 473 | 471 |
| Method definitions | 10,408 | 10,390 |
| Public top-level type names | 395 | 395 |
| Declared public member signatures | 5,920 | 5,920 |
| Assembly references, matching names and versions | 17 | 17 |
| Embedded resources matching name and SHA-256 | 249 | 249 |

The differences include compiler-generated classes and 16 one-byte type initializers absent from the build. Compilation produced 260 CS0219, 98 CS0649, 85 CS0414 and 41 CS0169 warnings. These involve unused local variables or fields, or fields without an explicit assignment. The checks do not prove behavior for the COM integration, database transactions, rendering, messaging or licensing.

The public member check uses the SDK's metadata-only reader. It compares exported type names, declared public member kinds and their displayed signatures, including overloads. It does not compare method bodies, default parameter values or custom attributes. The original and rebuilt programs were never launched for this check.

## Restore test

A fresh checkout of the baseline commit passed Git object validation. An intentionally wrong key failed before extraction. The correct key restored 695 protected files. All 363 preserved desktop files matched the separate local copy byte for byte. The 399 recovered sources compiled again and the direct compiler output matched the digest in `evidence/rebuild.json`. Git reported no changes after the restore and build.

To repeat the metadata check, use an extracted, integrity-verified copy of the npm package `rea-agents@7.1.0` with its `zod@4.6.7` dependency resolvable by Node. This optional step uses no REA agent server or online upload. Use a new report path.

```powershell
node tools/Inspect.mjs 'D:\tools\rea\package' 'private\original\New_KEUMKANG.exe' 'local-inspection.json'
```

## Before any deployment

- Confirm the entitlement for each workstation and get the service continuation or transfer details from the provider.
- Establish which machines share a database. Confirm the external backup contains current SQL data, then test it in an isolated database with the appropriate access restrictions. The desktop application snapshot contains no member records backup.
- Use a disposable test environment with approved licensing and synthetic records. Validate member lookup, registration, donations, reports and printer alignment against known examples. Disable outbound communications in the test environment.
- Reconcile one test transaction end to end before considering any deployment. Keep one authoritative record system and avoid entering the same transaction twice.
