using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// مكونات التحاليل المركبة
/// </summary>
[Table("compound_test_components")]
[Index("TestTypeId", Name = "idx_components_test")]
public partial class CompoundTestComponent
{
    [Key]
    [Column("component_id")]
    public int ComponentId { get; set; }

    [Column("test_type_id")]
    public int TestTypeId { get; set; }

    [Column("component_name")]
    [StringLength(200)]
    public string ComponentName { get; set; } = null!;

    [Column("unit_id")]
    public int UnitId { get; set; }

    [Column("sort_order")]
    public int SortOrder { get; set; }

    /// <summary>
    /// القيمة الافتراضية لتفعيل إدخال نتيجة هذا المكون
    /// </summary>
    [Column("is_active_by_default")]
    public bool IsActiveByDefault { get; set; }

    /// <summary>
    /// إذا كان المكون نفسه تحليلاً مركباً
    /// </summary>
    [Column("sub_compound_test_id")]
    public int? SubCompoundTestId { get; set; }

    /// <summary>
    /// TRUE = يظهر اسم المركب الفرعي ثم مكوناته | FALSE = تظهر المكونات مباشرة
    /// </summary>
    [Column("show_sub_compound_header")]
    public bool ShowSubCompoundHeader { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("Component")]
    public virtual ICollection<CompoundTestResult> CompoundTestResults { get; set; } = new List<CompoundTestResult>();

    [InverseProperty("Component")]
    public virtual ICollection<NormalRange> NormalRanges { get; set; } = new List<NormalRange>();

    [ForeignKey("SubCompoundTestId")]
    [InverseProperty("CompoundTestComponentSubCompoundTests")]
    public virtual TestType? SubCompoundTest { get; set; }

    [ForeignKey("TestTypeId")]
    [InverseProperty("CompoundTestComponentTestTypes")]
    public virtual TestType TestType { get; set; } = null!;

    [ForeignKey("UnitId")]
    [InverseProperty("CompoundTestComponents")]
    public virtual MeasurementUnit Unit { get; set; } = null!;
}
