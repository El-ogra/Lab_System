using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// المعدلات الطبيعية للتحاليل والمكونات حسب الجنس والعمر
/// </summary>
[Table("normal_ranges")]
[Index("ComponentId", Name = "idx_ranges_component")]
[Index("Gender", "AgeFromDays", "AgeToDays", Name = "idx_ranges_gender_age")]
[Index("TestTypeId", Name = "idx_ranges_test")]
public partial class NormalRange
{
    [Key]
    [Column("range_id")]
    public int RangeId { get; set; }

    [Column("test_type_id")]
    public int? TestTypeId { get; set; }

    [Column("component_id")]
    public int? ComponentId { get; set; }

    /// <summary>
    /// M=ذكر | F=أنثى | B=كلاهما
    /// </summary>
    [Column("gender")]
    [MaxLength(1)]
    public char Gender { get; set; }

    /// <summary>
    /// العمر الأدنى بالأيام لتوحيد المقارنة
    /// </summary>
    [Column("age_from_days")]
    public int AgeFromDays { get; set; }

    /// <summary>
    /// العمر الأقصى بالأيام
    /// </summary>
    [Column("age_to_days")]
    public int AgeToDays { get; set; }

    /// <summary>
    /// numeric=رقمي | text=نصي | both=كلاهما | none=بدون معدل
    /// </summary>
    [Column("result_type")]
    [StringLength(10)]
    public string ResultType { get; set; } = null!;

    [Column("normal_from")]
    [Precision(10, 4)]
    public decimal? NormalFrom { get; set; }

    [Column("normal_to")]
    [Precision(10, 4)]
    public decimal? NormalTo { get; set; }

    [Column("normal_text")]
    [StringLength(200)]
    public string? NormalText { get; set; }

    [Column("notes")]
    public string? Notes { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("ComponentId")]
    [InverseProperty("NormalRanges")]
    public virtual CompoundTestComponent? Component { get; set; }

    [InverseProperty("AppliedRange")]
    public virtual ICollection<CompoundTestResult> CompoundTestResults { get; set; } = new List<CompoundTestResult>();

    [InverseProperty("AppliedRange")]
    public virtual ICollection<SimpleTestResult> SimpleTestResults { get; set; } = new List<SimpleTestResult>();

    [ForeignKey("TestTypeId")]
    [InverseProperty("NormalRanges")]
    public virtual TestType? TestType { get; set; }
}
