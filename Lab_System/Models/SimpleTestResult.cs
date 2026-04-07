using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Lab_System.Models;

/// <summary>
/// نتائج التحاليل البسيطة
/// </summary>
[Table("simple_test_results")]
[Index("PatientTestId", Name = "idx_simple_results_patient_test")]
public partial class SimpleTestResult : ObservableObject
{
    [Key]
    [Column("result_id")]
    public int ResultId { get; set; }

    [Column("patient_test_id")]
    public int PatientTestId { get; set; }

    private string? _resultValue;
    [Column("result_value")]
    [StringLength(500)]
    public string? ResultValue
    {
        get => _resultValue;
        set => SetProperty(ref _resultValue, value);
    }

    [Column("result_numeric")]
    [Precision(10, 4)]
    public decimal? ResultNumeric { get; set; }

    private char? _abnormalFlag;
    /// <summary>
    /// H = أعلى من الحد الأعلى | L = أقل من الحد الأدنى
    /// </summary>
    [Column("abnormal_flag")]
    [MaxLength(1)]
    public char? AbnormalFlag
    {
        get => _abnormalFlag;
        set => SetProperty(ref _abnormalFlag, value);
    }

    /// <summary>
    /// المعدل الطبيعي المُطبق محفوظ للتوثيق
    /// </summary>
    [Column("applied_range_id")]
    public int? AppliedRangeId { get; set; }

    [Column("interpretation")]
    public string? Interpretation { get; set; }

    [Column("notes")]
    public string? Notes { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("AppliedRangeId")]
    [InverseProperty("SimpleTestResults")]
    public virtual NormalRange? AppliedRange { get; set; }

    [ForeignKey("PatientTestId")]
    [InverseProperty("SimpleTestResults")]
    public virtual PatientTest PatientTest { get; set; } = null!;
}
