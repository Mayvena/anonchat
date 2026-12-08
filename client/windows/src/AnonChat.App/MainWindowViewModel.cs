namespace AnonChat.App;

public sealed class MainWindowViewModel
{
    public string ConnectionStatus => "Not connected";

    public string SecurityStatus =>
        "Encrypted sending is disabled until a reviewed Rust security ABI is implemented.";
}
