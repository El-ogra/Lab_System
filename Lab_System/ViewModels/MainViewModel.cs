using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace Lab_System.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableObject? _currentViewModel;

        public MainViewModel()
        {
            // Initial view
            CurrentViewModel = new HomeViewModel();
        }

        [RelayCommand]
        private void Navigate(string viewName)
        {
            switch (viewName)
            {
                case "Home":
                    CurrentViewModel = new HomeViewModel();
                    break;
                case "Patients":
                    CurrentViewModel = App.ServiceProvider.GetRequiredService<PatientEntryViewModel>();
                    break;
                case "Tests":
                    // جلب الـ ViewModel الحقيقي من حاوية الخدمات
                    CurrentViewModel = App.ServiceProvider.GetRequiredService<TestTypesViewModel>();
                    break;
                case "Results":
                    CurrentViewModel = App.ServiceProvider.GetRequiredService<TestResultsViewModel>();
                    break;
                case "Settings":
                    CurrentViewModel = new SettingsViewModel();
                    break;
            }
        }
    }
}
