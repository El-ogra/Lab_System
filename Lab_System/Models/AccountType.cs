using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// أنواع الحساب مثل مجاني واقتصادي وحر وطبيب متعاقد
/// </summary>
[Table("account_types")]
public partial class AccountType
{
    [Key]
    [Column("account_type_id")]
    public int AccountTypeId { get; set; }

    [Column("account_type_name")]
    [StringLength(100)]
    public string AccountTypeName { get; set; } = null!;

    /// <summary>
    /// هل يتطلب هذا النوع اختيار جهة متعاقدة محددة
    /// </summary>
    [Column("requires_entity")]
    public bool RequiresEntity { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("sort_order")]
    public int SortOrder { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("AccountType")]
    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();

    [InverseProperty("AccountType")]
    public virtual ICollection<TestPrice> TestPrices { get; set; } = new List<TestPrice>();
}
