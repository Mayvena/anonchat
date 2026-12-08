# ANONCHAT Windows C# Client Plan

## Goal
Build a native Windows desktop client in C# using Visual Studio, preserving
ANONCHAT's existing router protocol, Rust-owned security behavior, and
ephemeral-message expectations.

## Proposed defaults
- .NET 8, WPF, and MVVM; develop and debug with Visual Studio 2022.
- x64 Windows build; begin with a self-contained executable.
- Keep the existing Tauri client available during development.
- Reuse the Rust security core through a small, versioned native C ABI. Do not
  reimplement encryption or key handling in C#.

## Proposed layout
- `client/windows/AnonChat.sln`
- `client/windows/src/AnonChat.App/` — WPF UI and view models.
- `client/windows/src/AnonChat.Core/` — chat state, router client, and models.
- `client/windows/src/AnonChat.SecurityInterop/` — typed wrapper for the Rust
  native library.
- `client/windows/tests/` — unit and contract tests.

Adjust names and layout to existing repository conventions before creating them.

## Architecture
WPF UI → C# chat/application layer → router WebSocket  
C# security wrapper → Rust security-core native library

Keep transport, UI, and security responsibilities separate. The native
boundary must return explicit errors, define buffer ownership and cleanup,
avoid exposing secret material, and preserve the 4096-byte onion packet
invariant.

## Implementation phases
1. **Contract discovery**
   - Confirm current router handshake, authentication, heartbeat, message
     envelopes, reconnect behavior, proxy registry, and packet flow from runtime
     code.
   - Document any differences between runtime behavior and existing docs.
2. **Windows build spike**
   - Build the Rust core for the intended Windows target.
   - Prove C# can load it and call a minimal harmless API.
   - Decide native library packaging and error/buffer ownership before adding
     security operations.
   - Initial spike verified: a self-contained .NET 8 x64 process loads the
     Windows `security-core` DLL and calls ABI v1. This proves library loading
     only; no security operations, secrets, or buffers cross the ABI yet.
3. **Core client**
   - Implement typed router envelopes and connection states.
   - Preserve session authentication, reconnect behavior, and current message
     size limits.
   - Keep session credentials in memory for the initial MVP.
   - Initial slice in place: typed `session`/`message` codecs, outgoing router
     message serialization, capped reconnect-delay policy, and contract tests;
     live WebSocket transport and reconnect integration remain pending.
4. **Security integration**
   - Expose only the Rust operations needed by the app through a narrow C ABI.
   - Preserve zeroization, fail-closed errors, and packet-size checks.
   - Do not log message bodies, identities, addresses, or keys.
5. **WPF user interface**
   - Implement connection status, chat, retry, and proxy-chain presentation.
   - Keep messages transient in memory and remove them on expiry.
   - Provide keyboard navigation and accessible labels.
6. **Packaging and release checks**
   - Produce a self-contained x64 Windows build.
   - Test clean-machine startup, native library loading, and uninstall/update
     behavior before choosing an installer format.

## Acceptance criteria
- Builds and launches on a clean supported Windows x64 environment.
- Router handshake, auth, heartbeat, reconnect, and `session`/`message`
  envelope behavior match the runtime implementation.
- Onion packet generation remains Rust-owned and produces exactly 4096 bytes.
- Chat messages are not persisted locally; secrets are not logged or written
  as plaintext.
- Unit/contract tests cover malformed envelopes, connection transitions,
  expiry, native errors, and buffer cleanup.
- Existing Tauri functionality remains unchanged unless migration is explicitly
  approved.

## Initial validation
- `dotnet build client/windows/AnonChat.sln -c Release`
- `dotnet test client/windows/AnonChat.sln -c Release`
- Build and test the Rust security core for the chosen Windows target.
- Run a two-client integration test against the existing local stack.