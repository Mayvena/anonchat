using AnonChat.SecurityInterop;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: NativeLoad <path-to-security-core-native-library>");
            return 2;
        }

        try
        {
            using SecurityCoreLibrary library = SecurityCoreLibrary.Load(args[0]);
            Console.WriteLine($"Loaded security-core ABI version {library.AbiVersion}.");
            return 0;
        }
        catch (SecurityCoreLoadException exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 3;
        }
    }
}
