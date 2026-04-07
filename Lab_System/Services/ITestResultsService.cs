using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Lab_System.Models;

namespace Lab_System.Services;

public interface ITestResultsService
{
    // البحث والتحميل (Search & Loading)
    Task<IEnumerable<Patient>> GetPatientsByDateAsync(DateTime date);
    Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm);
    Task<IEnumerable<PatientTest>> GetPatientTestsWithResultsAsync(int patientId);

    // المعدلات الطبيعية (Normal Ranges)
    Task<NormalRange?> GetApplicableNormalRangeAsync(int? testTypeId, int? componentId, char gender, int ageInDays);

    // الحفظ وإدارة الحالات (Saving & Status Management)
    Task SavingResultsAsync(int patientId, List<SimpleTestResult> simpleResults, List<CompoundTestResult> compoundResults);
    Task UpdatePatientStatusAsync(int patientId);
    Task MarkTestAsPrintedAsync(int patientTestId);
    Task MarkAsDeliveredAsync(int patientId);
}
