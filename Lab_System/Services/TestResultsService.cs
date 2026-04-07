using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Lab_System.Data;
using Lab_System.Models;

namespace Lab_System.Services;

public class TestResultsService : ITestResultsService
{
    private readonly LabSystemDbContext _context;

    public TestResultsService(LabSystemDbContext context)
    {
        _context = context;
    }

    #region البحث والتحميل (Search & Loading)

    public async Task<IEnumerable<Patient>> GetPatientsByDateAsync(DateTime date)
    {
        var startDate = date.Date;
        var endDate = startDate.AddDays(1);
        
        return await _context.Patients
            .Where(p => p.CreatedAt >= startDate && p.CreatedAt < endDate)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm)) return Enumerable.Empty<Patient>();

        return await _context.Patients
            .Where(p => p.PatientName.Contains(searchTerm) || p.PatientCode.Contains(searchTerm))
            .OrderByDescending(p => p.CreatedAt)
            .Take(50)
            .ToListAsync();
    }

    public async Task<IEnumerable<PatientTest>> GetPatientTestsWithResultsAsync(int patientId)
    {
        return await _context.PatientTests
            .Where(pt => pt.PatientId == patientId)
            .Include(pt => pt.TestType)
                .ThenInclude(tt => tt.Unit)
            .Include(pt => pt.SimpleTestResults)
            .Include(pt => pt.CompoundTestResults)
                .ThenInclude(ctr => ctr.Component)
                    .ThenInclude(c => c.Unit)
            .OrderBy(pt => pt.TestType.SortOrder)
            .ToListAsync();
    }

    #endregion

    #region المعدلات الطبيعية (Normal Range Engine)

    public async Task<NormalRange?> GetApplicableNormalRangeAsync(int? testTypeId, int? componentId, char gender, int ageInDays)
    {
        var query = _context.NormalRanges.AsQueryable();

        // تصفية حسب نوع التحليل أو المكون
        if (testTypeId.HasValue)
            query = query.Where(nr => nr.TestTypeId == testTypeId);
        else if (componentId.HasValue)
            query = query.Where(nr => nr.ComponentId == componentId);
        else
            return null;

        // تصفية حسب الجنس والعمر
        return await query
            .Where(nr => (nr.Gender == 'B' || nr.Gender == gender) &&
                         (ageInDays >= nr.AgeFromDays && ageInDays <= nr.AgeToDays))
            .FirstOrDefaultAsync();
    }

    #endregion

    #region الحفظ وإدارة الحالات (Saving & Status Management)

    public async Task SavingResultsAsync(int patientId, List<SimpleTestResult> simpleResults, List<CompoundTestResult> compoundResults)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // حفظ النتائج البسيطة
            foreach (var result in simpleResults)
            {
                result.UpdatedAt = DateTime.Now;
                if (result.ResultId == 0)
                {
                    result.CreatedAt = DateTime.Now;
                    _context.SimpleTestResults.Add(result);
                }
                else
                {
                    _context.SimpleTestResults.Update(result);
                }
            }

            // حفظ النتائج المركبة
            foreach (var result in compoundResults)
            {
                result.UpdatedAt = DateTime.Now;
                if (result.ResultId == 0)
                {
                    result.CreatedAt = DateTime.Now;
                    _context.CompoundTestResults.Add(result);
                }
                else
                {
                    _context.CompoundTestResults.Update(result);
                }
            }

            await _context.SaveChangesAsync();
            
            // تحديث حالة المريض تلقائياً
            await UpdatePatientStatusAsync(patientId);

            await transaction.CommitAsync();
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdatePatientStatusAsync(int patientId)
    {
        var patient = await _context.Patients
            .Include(p => p.PatientTests)
                .ThenInclude(pt => pt.SimpleTestResults)
            .Include(p => p.PatientTests)
                .ThenInclude(pt => pt.CompoundTestResults)
            .FirstOrDefaultAsync(p => p.PatientId == patientId);

        if (patient == null) return;

        // جلب جميع التحاليل المختارة
        var allPatientTests = patient.PatientTests.ToList();
        
        // التحقق من الإدخال
        bool anyResultEntered = allPatientTests.Any(pt => pt.SimpleTestResults.Any(r => !string.IsNullOrEmpty(r.ResultValue)) || 
                                                           pt.CompoundTestResults.Any(r => !string.IsNullOrEmpty(r.ResultValue)));
        
        bool allResultsEntered = allPatientTests.All(pt => 
            (pt.TestType.IsCompound && pt.CompoundTestResults.Any() && pt.CompoundTestResults.Where(r => r.IsIncluded).All(r => !string.IsNullOrEmpty(r.ResultValue))) ||
            (!pt.TestType.IsCompound && pt.SimpleTestResults.Any(r => !string.IsNullOrEmpty(r.ResultValue)))
        );

        // التحقق من الطباعة
        bool anyPrinted = allPatientTests.Any(pt => pt.IsPrinted);
        bool allPrinted = allPatientTests.All(pt => pt.IsPrinted);

        // منطق الحالات (حسب قواعد المستخدم)
        string newStatus = "waiting_results";

        if (allPrinted)
        {
            newStatus = "waiting_delivery";
        }
        else if (anyPrinted)
        {
            // "يتبع المستودى الأدنى": إذا كان هناك نقص في الإدخال يعود للانتظار
            newStatus = allResultsEntered ? "printing" : "waiting_results";
        }
        else if (allResultsEntered)
        {
            newStatus = "waiting_review";
        }
        else if (anyResultEntered)
        {
            newStatus = "entering_results";
        }
        
        // منع العودة من حالات منتهية (إذا كان قد تسلم النتائج)
        if (patient.PatientStatus == "completed") return;

        patient.PatientStatus = newStatus;
        patient.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
    }

    public async Task MarkTestAsPrintedAsync(int patientTestId)
    {
        var patientTest = await _context.PatientTests.FindAsync(patientTestId);
        if (patientTest != null)
        {
            patientTest.IsPrinted = true;
            patientTest.PrintedAt = DateTime.Now;
            _context.PatientTests.Update(patientTest);
            await _context.SaveChangesAsync();
            
            // تحديث حالة المريض بعد طباعة تحليل
            await UpdatePatientStatusAsync(patientTest.PatientId);
        }
    }

    public async Task MarkAsDeliveredAsync(int patientId)
    {
        var patient = await _context.Patients.FindAsync(patientId);
        if (patient != null)
        {
            patient.PatientStatus = "completed";
            patient.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    #endregion
}
