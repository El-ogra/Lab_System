using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Lab_System.Models;

/// <summary>
/// نتائج مكونات التحاليل المركبة
/// </summary>
[Table("compound_test_results")]
[Index("ComponentId", Name = "idx_compound_results_component")]
[Index("PatientTestId", Name = "idx_compound_results_patient_test")]
[Index("PatientTestId", "ComponentId", Name = "uq_compound_result", IsUnique = true)]
public partial class CompoundTestResult : ObservableObject
{
    [Key]
    [Column("result_id")]
    public int ResultId { get; set; }

    [Column("patient_test_id")]
    public int PatientTestId { get; set; }

    [Column("component_id")]
    public int ComponentId { get; set; }

    /// <summary>
    /// هل يُدخل ويُطبع نتيجة هذا المكون لهذا المريض بالتحديد
    /// </summary>
    [Column("is_included")]
    public bool IsIncluded { get; set; }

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
    [Column("abnormal_flag")]
    [MaxLength(1)]
    public char? AbnormalFlag
    {
        get => _abnormalFlag;
        set => SetProperty(ref _abnormalFlag, value);
    }

    [Column("applied_range_id")]
    public int? AppliedRangeId { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("AppliedRangeId")]
    [InverseProperty("CompoundTestResults")]
    public virtual NormalRange? AppliedRange { get; set; }

    [ForeignKey("ComponentId")]
    [InverseProperty("CompoundTestResults")]
    public virtual CompoundTestComponent Component { get; set; } = null!;

    [ForeignKey("PatientTestId")]
    [InverseProperty("CompoundTestResults")]
    public virtual PatientTest PatientTest { get; set; } = null!;
}
