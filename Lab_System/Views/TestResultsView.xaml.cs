using System.Windows;
using System.Windows.Controls;
using Lab_System.ViewModels;

namespace Lab_System.Views;

public partial class TestResultsView : UserControl
{
    public TestResultsView()
    {
        InitializeComponent();
        this.DataContextChanged += TestResultsView_DataContextChanged;
    }

    private void TestResultsView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is TestResultsViewModel vm)
        {
            // الاشتراك في حدث فتح النافذة المنبثقة
            vm.OnRequestCompoundDialog += Vm_OnRequestCompoundDialog;
        }
    }

    private void Vm_OnRequestCompoundDialog(object? sender, TestResultRowViewModel row)
    {
        if (row == null) return;

        // إنشاء نافذة جديدة وتمرير المعطيات لها
        var patient = ((TestResultsViewModel)this.DataContext).SelectedPatient;
        if (patient == null) return;

        var service = App.ServiceProvider.GetService(typeof(Lab_System.Services.ITestResultsService)) as Lab_System.Services.ITestResultsService;
        if (service == null) return;

        var dialogVm = new CompoundResultsViewModel(row.PatientTest, patient, service);
        var dialog = new CompoundResultsWindow
        {
            DataContext = dialogVm,
            Owner = Window.GetWindow(this)
        };

        // فتح النافذة كـ Modal
        dialog.ShowDialog();
    }
}
