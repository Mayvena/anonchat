using System.Runtime.InteropServices;

namespace AnonChat.SecurityInterop;

public sealed class SecurityCoreLibrary : IDisposable
{
    public const uint SupportedAbiVersion = 1;

    private readonly NativeLibraryHandle _handle;

    private SecurityCoreLibrary(NativeLibraryHandle handle, uint abiVersion)
    {
        _handle = handle;
        AbiVersion = abiVersion;
    }

    public uint AbiVersion { get; }

    public static SecurityCoreLibrary Load(string libraryPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(libraryPath);

        NativeLibraryHandle handle;
        try
        {
            handle = NativeLibraryHandle.Load(Path.GetFullPath(libraryPath));
        }
        catch (DllNotFoundException exception)
        {
            throw new SecurityCoreLoadException("The security-core native library could not be loaded.", exception);
        }
        catch (BadImageFormatException exception)
        {
            throw new SecurityCoreLoadException("The security-core native library has an incompatible format or architecture.", exception);
        }

        try
        {
            if (!NativeLibrary.TryGetExport(handle.DangerousGetHandle(), "anonchat_security_abi_version", out nint symbol))
            {
                throw new SecurityCoreLoadException("The security-core ABI version entry point is missing.");
            }

            var getAbiVersion = Marshal.GetDelegateForFunctionPointer<AbiVersionDelegate>(symbol);
            uint version = getAbiVersion();
            if (version != SupportedAbiVersion)
            {
                throw new SecurityCoreLoadException($"Unsupported security-core ABI version: {version}.");
            }

            return new SecurityCoreLibrary(handle, version);
        }
        catch
        {
            handle.Dispose();
            throw;
        }
    }

    public void Dispose() => _handle.Dispose();

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate uint AbiVersionDelegate();

    private sealed class NativeLibraryHandle : SafeHandle
    {
        private NativeLibraryHandle(nint handle)
            : base(IntPtr.Zero, ownsHandle: true)
        {
            SetHandle(handle);
        }

        public override bool IsInvalid => handle == IntPtr.Zero;

        public static NativeLibraryHandle Load(string libraryPath) =>
            new(NativeLibrary.Load(libraryPath));

        protected override bool ReleaseHandle()
        {
            NativeLibrary.Free(handle);
            return true;
        }
    }
}
