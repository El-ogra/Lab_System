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

public partial class TestTypesViewModel : ObservableObject
{
    private readonly ITestTypesService _testTypesService;

    // القوائم المساعدة (Lookups)
    public ObservableCollection<TestCategory> Categories { get; } = new();
    public ObservableCollection<MeasurementUnit> Units { get; } = new();
    public ObservableCollection<TubeType> Tubes { get; } = new();
    public ObservableCollection<DoctorsEntity> Contractors { get; } = new();
    public ObservableCollection<AccountType> AccountTypes { get; } = new();

    // قائمة التحاليل والفلترة
    public ObservableCollection<TestType> AllTests { get; } = new();
    public ICollectionView FilteredTests { get; }

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    // خيارات الجنس للـ ComboBox باللغة العربية
    public List<GenderOption> GenderList { get; } = new()
    {
        new GenderOption { Id = 'M', Name = "ذكر (Male)" },
        new GenderOption { Id = 'F', Name = "أنثى (Female)" },
        new GenderOption { Id = 'B', Name = "كلاهما (Other/Both)" }
    };

    public List<string> AgeUnits { get; } = new() { "يوم", "شهر", "سنة" };

    [ObservableProperty]
    private TestType? _selectedTest;

    [ObservableProperty]
    private bool _isCompound;

    // المجموعات التفصيلية للتحليل المحدد
    public ObservableCollection<NormalRange> CurrentNormalRanges { get; } = new();
    public ObservableCollection<CompoundTestComponent> CurrentComponents { get; } = new();
    public ObservableCollection<TestPrice> CurrentPrices { get; } = new();

    public TestTypesViewModel(ITestTypesService testTypesService)
    {
        _testTypesService = testTypesService;
        
        // إعداد الفلترة
        FilteredTests = CollectionViewSource.GetDefaultView(AllTests);
        FilteredTests.Filter = FilterTests;

        // جلب البيانات تلقائياً عند الإنشاء
        _ = LoadDataAsync();
    }

    private bool FilterTests(object obj)
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        if (obj is TestType test)
        {
            return test.NameList.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                   test.Category.CategoryName.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    partial void OnSearchTextChanged(string value)
    {
        FilteredTests.Refresh();
    }

    // يتم استدعاؤه عند تغيير التحليل المختار لتحديث المجموعات المرتبطة
    partial void OnSelectedTestChanged(TestType? value)
    {
        CurrentNormalRanges.Clear();
        CurrentComponents.Clear();
        CurrentPrices.Clear();

        if (value != null)
        {
            IsCompound = value.IsCompound;

            // تعبئة البيانات المرتبطة
            foreach (var range in value.NormalRanges)
            {
                range.UpdateUIFromDays(); // تحويل الأيام المخزنة لوحدات الواجهة
                CurrentNormalRanges.Add(range);
            }
            foreach (var component in value.CompoundTestComponentTestTypes.OrderBy(c => c.SortOrder)) CurrentComponents.Add(component);
            foreach (var price in value.TestPrices) CurrentPrices.Add(price);
        }
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        try
        {
            // جلب البيانات المساعدة
            var categoriesList = await _testTypesService.GetCategoriesAsync();
            var unitsList = await _testTypesService.GetUnitsAsync();
            var tubesList = await _testTypesService.GetTubesAsync();
            var contractorsList = await _testTypesService.GetContractorsAsync();
            var accountTypesList = await _testTypesService.GetAccountTypesAsync();

            // جلب قائمة التحاليل
            var testsList = await _testTypesService.GetTestsAsync(includeInactive: true);

            // تعبئة القوائم المساعدة
            Categories.Clear();
            foreach (var item in categoriesList) Categories.Add(item);

            Units.Clear();
            foreach (var item in unitsList) Units.Add(item);

            Tubes.Clear();
            foreach (var item in tubesList) Tubes.Add(item);

            Contractors.Clear();
            foreach (var item in contractorsList) Contractors.Add(item);

            AccountTypes.Clear();
            foreach (var item in accountTypesList) AccountTypes.Add(item);

            // تعبئة قائمة التحاليل
            AllTests.Clear();
            foreach (var test in testsList) AllTests.Add(test);
        }
        catch (Exception)
        {
            // نظام تنبيه بالأخطاء
        }
    }

    #region أوامر إدارة التحليل (Test Management Commands)

    [RelayCommand]
    private void NewTest()
    {
        SelectedTest = new TestType
        {
            IsActive = true,
            IsCompound = IsCompound,
            CreatedAt = DateTime.Now
        };
    }

    [RelayCommand]
    private async Task SaveTest()
    {
        if (SelectedTest == null) return;

        try
        {
            // مزامنة المجموعات إلى الكائن قبل الحفظ
            SelectedTest.IsCompound = IsCompound;
            
            // تحديث الأيام من قيم الواجهة المختارة (سنوات/شهور) لكل معدل
            foreach (var range in CurrentNormalRanges)
            {
                range.UpdateDaysFromUI();
            }

            // في حالة التحليل البسيط نحفظ المعدلات، وفي المركب نحفظ المكونات
            SelectedTest.NormalRanges = CurrentNormalRanges.ToList();
            SelectedTest.CompoundTestComponentTestTypes = CurrentComponents.ToList();
            SelectedTest.TestPrices = CurrentPrices.ToList();

            await _testTypesService.SaveTestTypeAsync(SelectedTest);
            
            StatusMessage = "✅ تم حفظ بيانات التحليل بنجاح";
            
            // إعادة تحميل القائمة للتأكد من ظهور التعديلات
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ خطأ أثناء الحفظ: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task DeactivateTest()
    {
        if (SelectedTest == null || SelectedTest.TestTypeId == 0) return;

        try
        {
            await _testTypesService.SoftDeleteTestTypeAsync(SelectedTest.TestTypeId);
            StatusMessage = "⚠️ تم إيقاف تفعيل التحليل";
            await LoadDataAsync();
            SelectedTest = null;
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ خطأ: {ex.Message}";
        }
    }

    #endregion

    #region أوامر المجموعات التفصيلية (Detail Collections Commands)

    [RelayCommand]
    private void AddNormalRange()
    {
        CurrentNormalRanges.Add(new NormalRange 
        { 
            Gender = 'B', 
            ResultType = "numeric",
            AgeFromValue = 0,
            AgeFromUnit = "سنة",
            AgeToValue = 100,
            AgeToUnit = "سنة"
        });
    }

    [RelayCommand]
    private void RemoveNormalRange(NormalRange range)
    {
        CurrentNormalRanges.Remove(range);
    }

    [RelayCommand]
    private void AddComponent()
    {
        // إضافة مكون جديد مع تحديد الترتيب تلقائياً
        int nextOrder = CurrentComponents.Any() ? CurrentComponents.Max(c => c.SortOrder) + 1 : 1;
        CurrentComponents.Add(new CompoundTestComponent { SortOrder = nextOrder, IsActiveByDefault = true });
    }

    [RelayCommand]
    private void RemoveComponent(CompoundTestComponent component)
    {
        CurrentComponents.Remove(component);
    }

    [RelayCommand]
    private void AddPrice()
    {
        CurrentPrices.Add(new TestPrice());
    }

    [RelayCommand]
    private void RemovePrice(TestPrice price)
    {
        CurrentPrices.Remove(price);
    }

    #endregion

    #region أوامر الإضافة للبيانات المساعدة (Lookups Add Commands)

    [RelayCommand]
    private void AddCategory() { /* تفتح Dialog لاحقاً */ }

    [RelayCommand]
    private void AddUnit() { /* تفتح Dialog لاحقاً */ }

    [RelayCommand]
    private void AddTube() { /* تفتح Dialog لاحقاً */ }

    [RelayCommand]
    private void AddContractor() { /* تفتح Dialog لاحقاً */ }

    #endregion
}

public class GenderOption
{
    public char Id { get; set; }
    public string Name { get; set; } = null!;
}
