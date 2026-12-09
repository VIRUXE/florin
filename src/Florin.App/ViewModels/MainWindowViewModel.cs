using CommunityToolkit.Mvvm.ComponentModel;

namespace Florin.App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "Florin";

    [ObservableProperty]
    private string _tagline = "Open-source personal finance — cross-platform.";

    // Placeholder surfaced in the UI until the ledger view is built.
    public int EntityCount => 53;
}
