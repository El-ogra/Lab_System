using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// أنواع التحاليل البسيطة والمركبة
/// </summary>
[Table("test_types")]
[Index("IsActive", Name = "idx_test_types_active")]
[Index("CategoryId", Name = "idx_test_types_category")]
[Index("IsCompound", Name = "idx_test_types_compound")]
public partial class TestType
{
    [Key]
    [Column("test_type_id")]
    public int TestTypeId { get; set; }

    [Column("category_id")]
    public int CategoryId { get; set; }

    [Column("tube_type_id")]
    public int? TubeTypeId { get; set; }

    /// <summary>
    /// FALSE = تحليل بسيط | TRUE = تحليل مركب
    /// </summary>
    [Column("is_compound")]
    public bool IsCompound { get; set; }

    /// <summary>
    /// الاسم في قوائم الاختيار عند إضافة تحليل للمريض
    /// </summary>
    [Column("name_list")]
    [StringLength(200)]
    public string NameList { get; set; } = null!;

    /// <summary>
    /// الاسم في تقرير النتائج
    /// </summary>
    [Column("name_report")]
    [StringLength(200)]
    public string NameReport { get; set; } = null!;

    /// <summary>
    /// الاسم في إيصال الاستلام
    /// </summary>
    [Column("name_receipt")]
    [StringLength(200)]
    public string NameReceipt { get; set; } = null!;

    /// <summary>
    /// الاسم في الباركود الملصق على الأنبوبة
    /// </summary>
    [Column("name_barcode")]
    [StringLength(200)]
    public string NameBarcode { get; set; } = null!;

    /// <summary>
    /// الاسم في التقارير المالية والإحصائية
    /// </summary>
    [Column("name_financial")]
    [StringLength(200)]
    public string NameFinancial { get; set; } = null!;

    [Column("unit_id")]
    public int? UnitId { get; set; }

    [Column("sort_order")]
    public int SortOrder { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("TestTypes")]
    public virtual TestCategory Category { get; set; } = null!;

    [InverseProperty("SubCompoundTest")]
    public virtual ICollection<CompoundTestComponent> CompoundTestComponentSubCompoundTests { get; set; } = new List<CompoundTestComponent>();

    [InverseProperty("TestType")]
    public virtual ICollection<CompoundTestComponent> CompoundTestComponentTestTypes { get; set; } = new List<CompoundTestComponent>();

    [InverseProperty("TestType")]
    public virtual ICollection<NormalRange> NormalRanges { get; set; } = new List<NormalRange>();

    [InverseProperty("TestType")]
    public virtual ICollection<PatientTest> PatientTests { get; set; } = new List<PatientTest>();

    [InverseProperty("TestType")]
    public virtual ICollection<TestPrice> TestPrices { get; set; } = new List<TestPrice>();

    [ForeignKey("TubeTypeId")]
    [InverseProperty("TestTypes")]
    public virtual TubeType? TubeType { get; set; }

    [ForeignKey("UnitId")]
    [InverseProperty("TestTypes")]
    public virtual MeasurementUnit? Unit { get; set; }
}
