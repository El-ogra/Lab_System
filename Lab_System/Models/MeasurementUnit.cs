using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// وحدات القياس مثل mg/dL و g/L و IU/L
/// </summary>
[Table("measurement_units")]
public partial class MeasurementUnit
{
    [Key]
    [Column("unit_id")]
    public int UnitId { get; set; }

    [Column("unit_name")]
    [StringLength(50)]
    public string UnitName { get; set; } = null!;

    [Column("sort_order")]
    public int SortOrder { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("Unit")]
    public virtual ICollection<CompoundTestComponent> CompoundTestComponents { get; set; } = new List<CompoundTestComponent>();

    [InverseProperty("Unit")]
    public virtual ICollection<TestType> TestTypes { get; set; } = new List<TestType>();
}
