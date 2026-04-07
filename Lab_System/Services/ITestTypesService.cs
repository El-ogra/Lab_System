using System.Collections.Generic;
using System.Threading.Tasks;
using Lab_System.Models;

namespace Lab_System.Services;

public interface ITestTypesService
{
    // 1- البيانات المساعدة (Auxiliary Data)
    Task<IEnumerable<TestCategory>> GetCategoriesAsync(bool includeInactive = false);
    Task SaveCategoryAsync(TestCategory category);
    Task SoftDeleteCategoryAsync(int id);

    Task<IEnumerable<MeasurementUnit>> GetUnitsAsync(bool includeInactive = false);
    Task SaveUnitAsync(MeasurementUnit unit);
    Task SoftDeleteUnitAsync(int id);

    Task<IEnumerable<TubeType>> GetTubesAsync(bool includeInactive = false);
    Task SaveTubeAsync(TubeType tube);
    Task SoftDeleteTubeAsync(int id);

    Task<IEnumerable<DoctorsEntity>> GetContractorsAsync(bool includeInactive = false);
    Task SaveContractorAsync(DoctorsEntity entity);
    Task SoftDeleteContractorAsync(int id);

    Task<IEnumerable<AccountType>> GetAccountTypesAsync(bool includeInactive = false);
    Task<IEnumerable<DoctorsEntity>> GetDoctorsAsync(bool includeInactive = false);

    // 2- التحاليل (Simple & Compound Tests)
    Task<IEnumerable<TestType>> GetTestsAsync(bool? isCompound = null, bool includeInactive = false);
    Task<TestType?> GetTestByIdWithDetailsAsync(int id);
    Task SaveTestTypeAsync(TestType testType);
    Task SoftDeleteTestTypeAsync(int id);
}
