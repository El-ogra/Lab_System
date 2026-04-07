using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab_System.Models;
using Lab_System.Services;

namespace Lab_System.ViewModels;

public partial class CompoundResultsViewModel : ObservableObject
{
    private readonly ITestResultsService _testResultsService;
    private readonly Patient _patient;
    public PatientTest CompoundTest { get; }

    public ObservableCollection<ComponentResultViewModel> ComponentResults { get; } = new();

    [ObservableProperty]
    private string _testName;

    public CompoundResultsViewModel(PatientTest compoundTest, Patient patient, ITestResultsService testResultsService)
    {
        CompoundTest = compoundTest;
        _patient = patient;
        _testResultsService = testResultsService;
        _testName = compoundTest.TestType.NameReport;
        
        _ = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        // جلب جميع المكونات لهذا التحليل المركب من قاعدة البيانات أو الموديل
        var components = CompoundTest.TestType.CompoundTestComponentTestTypes.OrderBy(c => c.SortOrder).ToList();
        
        foreach (var comp in components)
        {
            // البحث عن نتيجة موجودة أو إنشاء واحدة
            var result = CompoundTest.CompoundTestResults.FirstOrDefault(r => r.ComponentId == comp.ComponentId);
            if (result == null)
            {
                result = new CompoundTestResult
                {
                    PatientTestId = CompoundTest.PatientTestId,
                    ComponentId = comp.ComponentId,
                    IsIncluded = comp.IsActiveByDefault
                };
                CompoundTest.CompoundTestResults.Add(result);
            }

            var vm = new ComponentResultViewModel(result, comp, _patient, _testResultsService);
            await vm.LoadRangeAsync();
            ComponentResults.Add(vm);
        }
    }

    [RelayCommand]
    private void Close(System.Windows.Window window)
    {
        if (window != null) window.DialogResult = true;
    }
}

/// <summary>
/// نموذج عرض مصغر لكل مكون داخل التحليل المركب
/// </summary>
public partial class ComponentResultViewModel : ObservableObject
{
    private readonly ITestResultsService _testResultsService;
    private readonly Patient _patient;
    private readonly CompoundTestComponent _component;
    public CompoundTestResult Result { get; }
    
    public string ComponentName => _component.ComponentName;
    public string UnitName => _component.Unit?.UnitName ?? "-";

    private NormalRange? _applicableRange;
    public string NormalRangeText => _applicableRange?.NormalText ?? 
                                    (_applicableRange?.NormalFrom.HasValue == true ? $"{_applicableRange.NormalFrom} - {_applicableRange.NormalTo}" : "-");

    public ComponentResultViewModel(CompoundTestResult result, CompoundTestComponent component, Patient patient, ITestResultsService testResultsService)
    {
        Result = result;
        _component = component;
        _patient = patient;
        _testResultsService = testResultsService;

        // مراقبة التغيرات في النتيجة (بناءً على التعديل السابق في الموديل)
        Result.PropertyChanged += OnResultPropertyChanged;
    }

    public async Task LoadRangeAsync()
    {
        _applicableRange = await _testResultsService.GetApplicableNormalRangeAsync(
            null, Result.ComponentId, _patient.Gender, _patient.AgeInDays);
            
        if (Result.AppliedRangeId == null && _applicableRange != null)
            Result.AppliedRangeId = _applicableRange.RangeId;
            
        OnPropertyChanged(nameof(NormalRangeText));
        UpdateAbnormalFlag();
    }

    private void OnResultPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CompoundTestResult.ResultValue))
        {
            UpdateAbnormalFlag();
        }
    }

    private void UpdateAbnormalFlag()
    {
        if (Result == null || _applicableRange == null || string.IsNullOrEmpty(Result.ResultValue))
        {
            if (Result != null) Result.AbnormalFlag = null; 
            return;
        }

        if (decimal.TryParse(Result.ResultValue, out decimal val))
        {
            Result.ResultNumeric = val;
            if (_applicableRange.NormalFrom.HasValue && val < _applicableRange.NormalFrom)
                Result.AbnormalFlag = 'L';
            else if (_applicableRange.NormalTo.HasValue && val > _applicableRange.NormalTo)
                Result.AbnormalFlag = 'H';
            else
                Result.AbnormalFlag = null;
        }
        else
        {
            Result.ResultNumeric = null;
            Result.AbnormalFlag = null;
        }
    }
}
