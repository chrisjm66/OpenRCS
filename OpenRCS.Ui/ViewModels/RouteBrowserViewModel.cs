using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Scenario;

namespace OpenRCS.ViewModels;

public abstract partial class RouteBrowserViewModel : ViewModelBase
{
    [ObservableProperty] private ICollection<Scenario> _scenarios = Array.Empty<Scenario>();
    [ObservableProperty] private Scenario? _selectedScenario;
    [ObservableProperty] private string _message = "Loading routes…";
    [ObservableProperty] private bool _loadFailed;

    protected RouteBrowserViewModel()
    {
        _ = LoadRoutesAsync();
    }

    [RelayCommand]
    private async Task LoadRoutesAsync()
    {
        LoadFailed = false;
        Message = "Loading routes…";
        try
        {
            Scenarios = await Task.Run(ScenarioTester.CreateTestScenarios);
            SelectedScenario = Scenarios.FirstOrDefault();
            Message = SelectedScenario is null ? "No routes are installed." : "Select a route to preview its track diagram.";
        }
        catch (Exception exception)
        {
            System.Diagnostics.Trace.TraceError(exception.ToString());
            Message = "Couldn’t load the route library.";
            LoadFailed = true;
        }
    }
}
