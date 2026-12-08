# Native loading spike

This console probe verifies that a 64-bit C# process can load the Windows
security-core library and call its scalar `anonchat_security_abi_version`
entry point. The probe passes no application data or secrets across the ABI.

From the repository root, build and run on Windows x64:

```powershell
cargo build --manifest-path client/security-core/Cargo.toml --target x86_64-pc-windows-msvc --release
dotnet publish client/windows/spikes/NativeLoad/NativeLoad.csproj --configuration Release --runtime win-x64 --self-contained true
client\windows\spikes\NativeLoad\bin\Release\net8.0\win-x64\publish\NativeLoad.exe client\security-core\target\x86_64-pc-windows-msvc\release\security_core.dll
```

The typed `SecurityCoreLibrary` wrapper owns the native handle and releases it
when disposed. Any future security operation requires a separately reviewed
ABI contract for errors, input validation, output ownership, cleanup, and
zeroization before it is added.
