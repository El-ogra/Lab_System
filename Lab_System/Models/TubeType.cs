using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// أنواع أنابيب سحب الدم لطباعة الباركود
/// </summary>
[Table("tube_types")]
public partial class TubeType
{
    [Key]
    [Column("tube_type_id")]
    public int TubeTypeId { get; set; }

    [Column("tube_name")]
    [StringLength(100)]
    public string TubeName { get; set; } = null!;

    /// <summary>
    /// لون الأنبوبة للتمييز البصري
    /// </summary>
    [Column("tube_color")]
    [StringLength(50)]
    public string? TubeColor { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("sort_order")]
    public int SortOrder { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("TubeType")]
    public virtual ICollection<TestType> TestTypes { get; set; } = new List<TestType>();
}
