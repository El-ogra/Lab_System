using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// التحاليل المختارة لكل مريض
/// </summary>
[Table("patient_tests")]
[Index("PatientId", Name = "idx_patient_tests_patient")]
[Index("TestTypeId", Name = "idx_patient_tests_test")]
[Index("PatientId", "TestTypeId", Name = "uq_patient_test", IsUnique = true)]
public partial class PatientTest
{
    [Key]
    [Column("patient_test_id")]
    public int PatientTestId { get; set; }

    [Column("patient_id")]
    public int PatientId { get; set; }

    [Column("test_type_id")]
    public int TestTypeId { get; set; }

    /// <summary>
    /// السعر وقت الإضافة محفوظ لأن الأسعار قد تتغير
    /// </summary>
    [Column("price_at_time")]
    [Precision(10, 2)]
    public decimal PriceAtTime { get; set; }

    [Column("is_printed")]
    public bool IsPrinted { get; set; }

    [Column("printed_at", TypeName = "timestamp without time zone")]
    public DateTime? PrintedAt { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("PatientTest")]
    public virtual ICollection<CompoundTestResult> CompoundTestResults { get; set; } = new List<CompoundTestResult>();

    [ForeignKey("PatientId")]
    [InverseProperty("PatientTests")]
    public virtual Patient Patient { get; set; } = null!;

    [InverseProperty("PatientTest")]
    public virtual ICollection<SimpleTestResult> SimpleTestResults { get; set; } = new List<SimpleTestResult>();

    [ForeignKey("TestTypeId")]
    [InverseProperty("PatientTests")]
    public virtual TestType TestType { get; set; } = null!;
}
