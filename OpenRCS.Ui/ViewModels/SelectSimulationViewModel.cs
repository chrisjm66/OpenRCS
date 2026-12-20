using CommunityToolkit.Mvvm.Input;

namespace OpenRCS.ViewModels;

public partial class SelectSimulationViewModel : RouteBrowserViewModel
{
    private readonly MainViewModel _mainViewModel;

    public SelectSimulationViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    [RelayCommand]
    private void OnClickBack()
    {
        _mainViewModel.GoHome();
    }

    [RelayCommand]
    private void OnClickStartSimulation()
    {
        if (SelectedScenario is not null)
        {
            _mainViewModel.GoSimulation(SelectedScenario);
        }
    }
}