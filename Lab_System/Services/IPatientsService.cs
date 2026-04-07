using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Lab_System.Models;

namespace Lab_System.Services;

public interface IPatientsService
{
    // نظام التكويد
    Task<string> GeneratePatientCodeAsync();

    // إدارة المرضى (CRUD)
    Task<Patient?> GetPatientByIdAsync(int patientId);
    Task<IEnumerable<Patient>> SearchPatientsAsync(string? name = null, string? code = null, int? doctorId = null, DateTime? date = null);
    Task<Patient> SavePatientAsync(Patient patient);
    Task<bool> DeletePatientAsync(int patientId);

    // نظام الأسعار والتحاليل المتاحة
    Task<IEnumerable<TestWithPrice>> GetAvailableTestsWithPricesAsync(int accountTypeId, int? entityId);

    // إدارة الألقاب (Titles)
    Task<IEnumerable<Title>> GetTitlesAsync();
    Task<Title> SaveTitleAsync(Title title);
}

// كائن وسيط لنقل التحليل مع سعره المناسب للمريض
public class TestWithPrice
{
    public int TestTypeId { get; set; }
    public string TestName { get; set; } = null!;
    public string CategoryName { get; set; } = null!;
    public decimal Price { get; set; }
}
