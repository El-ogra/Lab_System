using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab_System.Models;
using Lab_System.Services;

namespace Lab_System.ViewModels;

public partial class PatientEntryViewModel : ObservableObject
{
    private readonly IPatientsService _patientsService;
    private readonly ITestTypesService _testTypesService;

    public PatientEntryViewModel(IPatientsService patientsService, ITestTypesService testTypesService)
    {
        _patientsService = patientsService;
        _testTypesService = testTypesService;

        _selectedTests.CollectionChanged += (s, e) => RecalculateFinancials();
        
        // جلب البيانات الأساسية
        _ = InitializeAsync();
    }

    #region بيانات المريض (Patient Properties)

    [ObservableProperty]
    private string _patientName = string.Empty;

    [ObservableProperty]
    private int _ageValue;

    [ObservableProperty]
    private string _ageUnit = "year"; // القيمة الافتراضية (Lowercase as required by DB)

    [ObservableProperty]
    private int? _selectedTitleId;

    [ObservableProperty]
    private char _gender = 'M';

    #endregion

    #region البيانات الإدارية (Selection & Visibility)

    [ObservableProperty]
    private AccountType? _selectedAccountType;

    [ObservableProperty]
    private DoctorsEntity? _referringDoctor;

    [ObservableProperty]
    private DoctorsEntity? _contractedEntity;

    [ObservableProperty]
    private bool _isContractedEntityVisible;

    // القوائم المساعدة (Lookups)
    public ObservableCollection<Title> Titles { get; } = new();
    public ObservableCollection<AccountType> AccountTypes { get; } = new();
    public ObservableCollection<DoctorsEntity> AllEntities { get; } = new();

    #endregion

    #region سلة التحاليل والأسعار (Tests & Prices)

    public ObservableCollection<TestWithPrice> AvailableTests { get; } = new();
    
    [ObservableProperty]
    private ObservableCollection<TestWithPrice> _selectedTests = new();

    #endregion

    #region الحسابات المالية اللحظية (Financial Calculations)

    [ObservableProperty]
    private decimal _totalAmount;

    [ObservableProperty]
    private decimal _discountValue;

    [ObservableProperty]
    private string _discountType = "fixed"; // "fixed" or "percentage" (Matched with DB)

    [ObservableProperty]
    private decimal _netAmount;

    [ObservableProperty]
    private decimal _paidAmount;

    [ObservableProperty]
    private decimal _remainingAmount;

    #endregion

    #region المنطق البرمجي (Logic)

    private async Task InitializeAsync()
    {
        // جلب البيانات من الخدمات
        var titles = await _patientsService.GetTitlesAsync();
        foreach (var t in titles) Titles.Add(t);

        var accounts = await _testTypesService.GetAccountTypesAsync();
        foreach (var a in accounts) AccountTypes.Add(a);
        
        var entities = await _testTypesService.GetDoctorsAsync();
        foreach (var e in entities) AllEntities.Add(e);

        // تعيين القيم الافتراضية
        SelectedAccountType = AccountTypes.FirstOrDefault(a => a.AccountTypeName.Contains("اقتصادي")) ?? AccountTypes.FirstOrDefault();
    }

    // مراقبة تغيير نوع الحساب لتحديث رؤية الجهة وتحديث الأسعار
    partial void OnSelectedAccountTypeChanged(AccountType? value)
    {
        IsContractedEntityVisible = value?.RequiresEntity ?? false;
        if (!IsContractedEntityVisible) ContractedEntity = null;
        
        _ = ReloadAvailableTests();
    }

    partial void OnContractedEntityChanged(DoctorsEntity? value)
    {
        _ = ReloadAvailableTests();
    }

    private async Task ReloadAvailableTests()
    {
        if (SelectedAccountType == null) return;

        var tests = await _patientsService.GetAvailableTestsWithPricesAsync(SelectedAccountType.AccountTypeId, ContractedEntity?.EntityId);
        
        AvailableTests.Clear();
        foreach (var t in tests) AvailableTests.Add(t);

        // تحديث أسعار التحاليل المختارة حالياً لتتوافق مع النوع الجديد
        foreach (var selected in SelectedTests)
        {
            var updated = tests.FirstOrDefault(t => t.TestTypeId == selected.TestTypeId);
            if (updated != null)
            {
                selected.Price = updated.Price;
            }
        }
        RecalculateFinancials();
    }

    // مراقبة تغيير القيم المالية
    partial void OnDiscountValueChanged(decimal value) => RecalculateFinancials();
    partial void OnDiscountTypeChanged(string value) => RecalculateFinancials();
    partial void OnPaidAmountChanged(decimal value) => RecalculateFinancials();

    private void RecalculateFinancials()
    {
        TotalAmount = SelectedTests.Sum(t => t.Price);

        if (DiscountType == "percentage")
        {
            decimal discountAmount = TotalAmount * (DiscountValue / 100);
            NetAmount = TotalAmount - discountAmount;
        }
        else
        {
            NetAmount = Math.Max(0, TotalAmount - DiscountValue);
        }

        RemainingAmount = NetAmount - PaidAmount;
    }

    #region الأوامر (Commands)

    [RelayCommand]
    private void AddTest(TestWithPrice? test)
    {
        if (test == null) return;
        if (SelectedTests.Any(t => t.TestTypeId == test.TestTypeId)) return;

        SelectedTests.Add(test);
        // التحديث المالي يتم عبر CollectionChanged
    }

    [RelayCommand]
    private void RemoveTest(TestWithPrice? test)
    {
        if (test == null) return;
        SelectedTests.Remove(test);
    }

    [RelayCommand]
    private async Task SavePatient()
    {
        try
        {
            // 1. معالجة اللقب إذا كان جديداً (تبسيطاً: نفترض أن المستخدم اختار أو أدخل اسماً)
            // ملاحظة: في الواجهة سيتم ربط الـ Text والـ Value
            
            // 2. تجميع بيانات المريض
            var patient = new Patient
            {
                PatientName = PatientName,
                AgeValue = AgeValue,
                AgeUnit = AgeUnit,
                AgeInDays = CalculateAgeInDays(), // الحساب التلقائي للأيام
                Gender = Gender,
                TitleId = SelectedTitleId,
                AccountTypeId = SelectedAccountType?.AccountTypeId ?? 1,
                ContractedEntityId = ContractedEntity?.EntityId,
                ReferringDoctorId = ReferringDoctor?.EntityId,
                
                TotalAmount = TotalAmount,
                DiscountType = DiscountType,
                DiscountValue = DiscountValue,
                DiscountAmount = CalculateDiscountAmount(), // القيمة الفعلية للخصم
                NetAmount = NetAmount,
                PaidAmount = PaidAmount,
                RemainingAmount = RemainingAmount,
                
                PatientStatus = "waiting_results",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // توليد الكود التلقائي
            patient.PatientCode = await _patientsService.GeneratePatientCodeAsync();

            // إضافة التحاليل
            foreach (var t in SelectedTests)
            {
                patient.PatientTests.Add(new PatientTest
                {
                    TestTypeId = t.TestTypeId,
                    PriceAtTime = t.Price,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                });
            }

            // الحفظ عبر الخدمة
            await _patientsService.SavePatientAsync(patient);
            
            StatusMessage = $"✅ تم حفظ المريض بنجاح بكود: {patient.PatientCode}";
        }
        catch (Exception ex)
        {
            var innerMessage = ex.InnerException != null ? $"\nالسبب التقني: {ex.InnerException.Message}" : "";
            StatusMessage = $"❌ خطأ أثناء الحفظ: {ex.Message}{innerMessage}";
        }
    }

    private int CalculateAgeInDays()
    {
        return AgeUnit?.ToLower() switch
        {
            "year" => AgeValue * 365,
            "month" => AgeValue * 30,
            "day" => AgeValue,
            _ => AgeValue * 365
        };
    }

    private decimal CalculateDiscountAmount()
    {
        if (DiscountType == "percentage")
            return TotalAmount * (DiscountValue / 100);
        return DiscountValue;
    }

    [RelayCommand]
    private void PrintBarcode()
    {
        // سيتم ربطه بمحرك التقارير لاحقاً
    }

    [RelayCommand]
    private void SearchPatient()
    {
        // سيتم ربطه بشاشة البحث لاحقاً
    }

    #endregion

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    #endregion
}
