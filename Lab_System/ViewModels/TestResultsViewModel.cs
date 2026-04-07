using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab_System.Models;
using Lab_System.Services;

namespace Lab_System.ViewModels;

public partial class TestResultsViewModel : ObservableObject
{
    private readonly ITestResultsService _testResultsService;

    [ObservableProperty]
    private DateTime _selectedDate = DateTime.Now;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private Patient? _selectedPatient;

    public ObservableCollection<Patient> Patients { get; } = new();
    public ObservableCollection<TestResultRowViewModel> PatientTests { get; } = new();

    public TestResultsViewModel(ITestResultsService testResultsService)
    {
        _testResultsService = testResultsService;
        
        // تحميل مرضى اليوم تلقائياً
        _ = LoadPatientsAsync();
    }

    [RelayCommand]
    private async Task LoadPatientsAsync()
    {
        try
        {
            var list = await _testResultsService.GetPatientsByDateAsync(SelectedDate);
            Patients.Clear();
            foreach (var p in list) Patients.Add(p);
            StatusMessage = $"تم تحميل {Patients.Count} مريض لتاريخ {SelectedDate:yyyy-MM-dd}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"خطأ: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task SearchPatientsAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadPatientsAsync();
            return;
        }

        try
        {
            var list = await _testResultsService.SearchPatientsAsync(SearchText);
            Patients.Clear();
            foreach (var p in list) Patients.Add(p);
            StatusMessage = $"نتائج البحث عن '{SearchText}': {Patients.Count}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"خطأ: {ex.Message}";
        }
    }

    partial void OnSelectedPatientChanged(Patient? value)
    {
        _ = LoadPatientTestsAsync(value);
    }

    private async Task LoadPatientTestsAsync(Patient? patient)
    {
        PatientTests.Clear();
        if (patient == null) return;

        try
        {
            var tests = await _testResultsService.GetPatientTestsWithResultsAsync(patient.PatientId);
            foreach (var pt in tests)
            {
                var row = new TestResultRowViewModel(pt, patient, _testResultsService);
                await row.InitializeAsync();
                PatientTests.Add(row);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"خطأ في تحميل التحاليل: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task SaveAllResultsAsync()
    {
        if (SelectedPatient == null) return;

        try
        {
            var simpleResults = new List<SimpleTestResult>();
            var compoundResults = new List<CompoundTestResult>();

            foreach (var row in PatientTests)
            {
                if (!row.IsCompound)
                {
                    var res = row.SimpleResult;
                    if (res != null) simpleResults.Add(res);
                }
                else
                {
                    compoundResults.AddRange(row.CompoundResults);
                }
            }

            await _testResultsService.SavingResultsAsync(SelectedPatient.PatientId, simpleResults, compoundResults);
            StatusMessage = "✅ تم حفظ جميع النتائج وتحديث حالة المريض بنجاح";
            
            // إعادة التحميل لتحديث الحالات
            await LoadPatientTestsAsync(SelectedPatient);
        }
        catch (Exception ex)
        {
            var innerMessage = ex.InnerException != null ? $"\nالسبب التقني: {ex.InnerException.Message}" : "";
            StatusMessage = $"❌ فشل الحفظ: {ex.Message}{innerMessage}";
        }
    }

    [RelayCommand]
    private async Task PrintSelectedAsync()
    {
        var toPrint = PatientTests.Where(t => t.IsSelectedForPrint).ToList();
        if (!toPrint.Any())
        {
            StatusMessage = "⚠️ يرجى تحديد تحليل واحد على الأقل للطباعة";
            return;
        }

        // 1. الحفظ التلقائي أولاً حسب المتطلبات
        await SaveAllResultsAsync();

        try
        {
            // 2. محاكاة الطباعة وتحديث العلم في قاعدة البيانات
            foreach (var row in toPrint)
            {
                await _testResultsService.MarkTestAsPrintedAsync(row.PatientTest.PatientTestId);
            }

            StatusMessage = "🖨️ تم إرسال التحاليل المختارة للطباعة وتحديث الحالات";
            
            // 3. إعادة التحميل
            await LoadPatientTestsAsync(SelectedPatient);
        }
        catch (Exception ex)
        {
            var innerMessage = ex.InnerException != null ? $"\nالسبب التقني: {ex.InnerException.Message}" : "";
            StatusMessage = $"❌ خطأ أثناء الطباعة: {ex.Message}{innerMessage}";
        }
    }

    [RelayCommand]
    private async Task DeliverResultsAsync()
    {
        if (SelectedPatient == null) return;

        try
        {
            await _testResultsService.MarkAsDeliveredAsync(SelectedPatient.PatientId);
            StatusMessage = "📦 تم تسليم النتائج للمريض وإغلاق الطلب";
            SelectedPatient.PatientStatus = "completed"; // تحديث محلي
        }
        catch (Exception ex)
        {
            var innerMessage = ex.InnerException != null ? $"\nالسبب التقني: {ex.InnerException.Message}" : "";
            StatusMessage = $"❌ خطأ: {ex.Message}{innerMessage}";
        }
    }

    [RelayCommand]
    private void OpenCompoundDialog(TestResultRowViewModel row)
    {
        if (row == null || !row.IsCompound || SelectedPatient == null) return;

        // سنستخدم مندوب (Delegate) أو واجهة بسيطة لفتح النافذة ليبقى الـ ViewModel مستقلاً
        OnRequestCompoundDialog?.Invoke(this, row);
    }

    public event EventHandler<TestResultRowViewModel>? OnRequestCompoundDialog;
}

/// <summary>
/// نموذج عرض مصغر لكل سطر تحليل في الجدول الرئيسي
/// </summary>
public partial class TestResultRowViewModel : ObservableObject
{
    private readonly ITestResultsService _testResultsService;
    private readonly Patient _patient;

    public PatientTest PatientTest { get; }
    public bool IsCompound => PatientTest.TestType.IsCompound;
    public string NameReport => PatientTest.TestType.NameReport;
    public string UnitName => PatientTest.TestType.Unit?.UnitName ?? "-";

    [ObservableProperty]
    private bool _isSelectedForPrint;

    // نتيجة التحليل البسيط
    [ObservableProperty]
    private SimpleTestResult? _simpleResult;

    // نتائج التحليل المركب (سيتم عرضها في نافذة منبثقة ولكن نحتفظ بها هنا للتبسيط والحفظ الجماعي)
    public ObservableCollection<CompoundTestResult> CompoundResults { get; } = new();

    private NormalRange? _applicableRange;
    public string NormalRangeText => _applicableRange?.NormalText ?? 
                                    (_applicableRange?.NormalFrom.HasValue == true ? $"{_applicableRange.NormalFrom} - {_applicableRange.NormalTo}" : "-");

    public TestResultRowViewModel(PatientTest patientTest, Patient patient, ITestResultsService testResultsService)
    {
        PatientTest = patientTest;
        _patient = patient;
        _testResultsService = testResultsService;
    }

    public async Task InitializeAsync()
    {
        if (!IsCompound)
        {
            // جلب النتيجة البسيطة أو إنشاء واحدة جديدة
            SimpleResult = PatientTest.SimpleTestResults.FirstOrDefault() ?? new SimpleTestResult
            {
                PatientTestId = PatientTest.PatientTestId
            };

            // جلب المعدل الطبيعي المناسب
            _applicableRange = await _testResultsService.GetApplicableNormalRangeAsync(
                PatientTest.TestTypeId, null, _patient.Gender, _patient.AgeInDays);
            
            if (SimpleResult.AppliedRangeId == null && _applicableRange != null)
                SimpleResult.AppliedRangeId = _applicableRange.RangeId;
                
            // تفعيل المراقبة للتغيرات
            SimpleResult.PropertyChanged += OnSimpleResultPropertyChanged;
        }
        else
        {
            // التحليل المركب: جلب النتائج الموجودة أو إنشاء نتائج افتراضية للمكونات
            foreach (var result in PatientTest.CompoundTestResults) CompoundResults.Add(result);
            
            // ملاحظة: المكونات التي ليس لها نتائج بعد سيتم معالجتها في نافذة الحوار (Dialog)
        }
    }

    private void OnSimpleResultPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SimpleTestResult.ResultValue))
        {
            UpdateAbnormalFlag();
        }
    }

    private void UpdateAbnormalFlag()
    {
        if (SimpleResult == null || _applicableRange == null || string.IsNullOrEmpty(SimpleResult.ResultValue))
        {
            if (SimpleResult != null) SimpleResult.AbnormalFlag = null;
            return;
        }

        if (decimal.TryParse(SimpleResult.ResultValue, out decimal val))
        {
            SimpleResult.ResultNumeric = val;
            if (_applicableRange.NormalFrom.HasValue && val < _applicableRange.NormalFrom)
                SimpleResult.AbnormalFlag = 'L';
            else if (_applicableRange.NormalTo.HasValue && val > _applicableRange.NormalTo)
                SimpleResult.AbnormalFlag = 'H';
            else
                SimpleResult.AbnormalFlag = null;
        }
        else
        {
            SimpleResult.ResultNumeric = null;
            SimpleResult.AbnormalFlag = null;
        }
    }
}
