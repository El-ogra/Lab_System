using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// الأطباء وجهات التحويل والتعاقد كيان موحد
/// </summary>
[Table("doctors_entities")]
public partial class DoctorsEntity
{
    [Key]
    [Column("entity_id")]
    public int EntityId { get; set; }

    [Column("entity_name")]
    [StringLength(200)]
    public string EntityName { get; set; } = null!;

    [Column("specialization")]
    [StringLength(100)]
    public string? Specialization { get; set; }

    /// <summary>
    /// تفاصيل الجهة لجهات التعاقد
    /// </summary>
    [Column("entity_details")]
    public string? EntityDetails { get; set; }

    [Column("phone_1")]
    [StringLength(20)]
    public string? Phone1 { get; set; }

    [Column("phone_2")]
    [StringLength(20)]
    public string? Phone2 { get; set; }

    [Column("phone_3")]
    [StringLength(20)]
    public string? Phone3 { get; set; }

    /// <summary>
    /// النسبة المئوية من إجمالي تحاليل المريض
    /// </summary>
    [Column("commission_rate")]
    [Precision(5, 2)]
    public decimal? CommissionRate { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("ContractedEntity")]
    public virtual ICollection<Patient> PatientContractedEntities { get; set; } = new List<Patient>();

    [InverseProperty("ReferringDoctor")]
    public virtual ICollection<Patient> PatientReferringDoctors { get; set; } = new List<Patient>();

    [InverseProperty("Entity")]
    public virtual ICollection<TestPrice> TestPrices { get; set; } = new List<TestPrice>();
}
