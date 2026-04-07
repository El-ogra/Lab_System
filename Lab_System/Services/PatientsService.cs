using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lab_System.Data;
using Lab_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Services;

public class PatientsService : IPatientsService
{
    private readonly LabSystemDbContext _context;

    public PatientsService(LabSystemDbContext context)
    {
        _context = context;
    }

    public async Task<string> GeneratePatientCodeAsync()
    {
        var todayPrefix = DateTime.Now.ToString("yyyyMMdd");
        
        // البحث عن آخر كود تم إنشاؤه اليوم
        var lastCode = await _context.Patients
            .Where(p => p.PatientCode.StartsWith(todayPrefix))
            .OrderByDescending(p => p.PatientCode)
            .Select(p => p.PatientCode)
            .FirstOrDefaultAsync();

        int nextSequence = 1;
        if (!string.IsNullOrEmpty(lastCode))
        {
            // استخراج الرقم التسلسلي من آخر كود (الجزء بعد التاريخ)
            if (int.TryParse(lastCode.Substring(8), out int lastSeq))
            {
                nextSequence = lastSeq + 1;
            }
        }

        // تنسيق الرقم التسلسلي ليكون على الأقل 3 خانات (001, 002...)
        return $"{todayPrefix}{nextSequence:D3}";
    }

    public async Task<Patient?> GetPatientByIdAsync(int patientId)
    {
        return await _context.Patients
            .Include(p => p.PatientTests)
                .ThenInclude(pt => pt.TestType)
            .Include(p => p.AccountType)
            .Include(p => p.ContractedEntity)
            .Include(p => p.ReferringDoctor)
            .Include(p => p.Title)
            .FirstOrDefaultAsync(p => p.PatientId == patientId);
    }

    public async Task<IEnumerable<Patient>> SearchPatientsAsync(string? name = null, string? code = null, int? doctorId = null, DateTime? date = null)
    {
        var query = _context.Patients.AsQueryable();

        if (!string.IsNullOrEmpty(name))
            query = query.Where(p => p.PatientName.Contains(name));

        if (!string.IsNullOrEmpty(code))
            query = query.Where(p => p.PatientCode == code);

        if (doctorId.HasValue)
            query = query.Where(p => p.ReferringDoctorId == doctorId);

        if (date.HasValue)
        {
            var startDate = date.Value.Date;
            var endDate = startDate.AddDays(1);
            query = query.Where(p => p.CreatedAt >= startDate && p.CreatedAt < endDate);
        }

        return await query
            .OrderByDescending(p => p.CreatedAt)
            .Take(100)
            .ToListAsync();
    }

    public async Task<Patient> SavePatientAsync(Patient patient)
    {
        if (patient.PatientId == 0)
        {
            patient.CreatedAt = DateTime.Now;
            _context.Patients.Add(patient);
        }
        else
        {
            patient.UpdatedAt = DateTime.Now;
            _context.Patients.Update(patient);
        }

        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<bool> DeletePatientAsync(int patientId)
    {
        var patient = await _context.Patients.FindAsync(patientId);
        if (patient == null) return false;

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<TestWithPrice>> GetAvailableTestsWithPricesAsync(int accountTypeId, int? entityId)
    {
        // جلب كافة التحاليل النشطة مع أسعارها
        var tests = await _context.TestTypes
            .Where(t => t.IsActive)
            .Include(t => t.Category)
            .Include(t => t.TestPrices)
            .ToListAsync();

        var result = new List<TestWithPrice>();

        foreach (var test in tests)
        {
            decimal price = 0;

            // 1. البحث عن سعر خاص بجهة التعاقد
            var entityPrice = test.TestPrices.FirstOrDefault(p => p.EntityId == entityId);
            if (entityPrice != null)
            {
                price = entityPrice.Price;
            }
            else
            {
                // 2. البحث عن سعر خاص بنوع الحساب
                var accountPrice = test.TestPrices.FirstOrDefault(p => p.AccountTypeId == accountTypeId);
                if (accountPrice != null)
                {
                    price = accountPrice.Price;
                }
                else
                {
                    // 3. البحث عن السعر النقدي الافتراضي (نفترض أن AccountTypeId = 1 هو النقدي)
                    var cashPrice = test.TestPrices.FirstOrDefault(p => p.AccountTypeId == 1);
                    if (cashPrice != null)
                    {
                        price = cashPrice.Price;
                    }
                    else
                    {
                        // 4. إذا لم يوجد أي سعر، نأخذ أول سعر متاح أو صفر
                        price = test.TestPrices.FirstOrDefault()?.Price ?? 0;
                    }
                }
            }

            result.Add(new TestWithPrice
            {
                TestTypeId = test.TestTypeId,
                TestName = test.NameList,
                CategoryName = test.Category?.CategoryName ?? "بدون فئة",
                Price = price
            });
        }

        return result;
    }

    public async Task<IEnumerable<Title>> GetTitlesAsync()
    {
        return await _context.Titles
            .Where(t => t.IsActive)
            .OrderBy(t => t.SortOrder)
            .ToListAsync();
    }

    public async Task<Title> SaveTitleAsync(Title title)
    {
        if (title.TitleId == 0)
        {
            title.CreatedAt = DateTime.Now;
            _context.Titles.Add(title);
        }
        else
        {
            _context.Titles.Update(title);
        }

        await _context.SaveChangesAsync();
        return title;
    }
}
