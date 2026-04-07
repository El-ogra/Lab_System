using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// بيانات المرضى الرئيسية
/// </summary>
[Table("patients")]
[Index("PatientCode", Name = "idx_patients_code")]
[Index("CreatedAt", Name = "idx_patients_created")]
[Index("ContractedEntityId", Name = "idx_patients_entity")]
[Index("PatientName", Name = "idx_patients_name")]
[Index("ReferringDoctorId", Name = "idx_patients_referring")]
[Index("PatientStatus", Name = "idx_patients_status")]
[Index("PatientCode", Name = "patients_patient_code_key", IsUnique = true)]
public partial class Patient
{
    [Key]
    [Column("patient_id")]
    public int PatientId { get; set; }

    /// <summary>
    /// الرقم التعريفي بصيغة YYYYMMDDNNN مثل 20260406003
    /// </summary>
    [Column("patient_code")]
    [StringLength(20)]
    public string PatientCode { get; set; } = null!;

    [Column("title_id")]
    public int? TitleId { get; set; }

    [Column("patient_name")]
    [StringLength(200)]
    public string PatientName { get; set; } = null!;

    [Column("gender")]
    [MaxLength(1)]
    public char Gender { get; set; }

    [Column("age_value")]
    public int AgeValue { get; set; }

    [Column("age_unit")]
    [StringLength(10)]
    public string AgeUnit { get; set; } = null!;

    /// <summary>
    /// العمر بالأيام محسوب تلقائياً للمقارنة مع المعدلات الطبيعية
    /// </summary>
    [Column("age_in_days")]
    public int AgeInDays { get; set; }

    [Column("referring_doctor_id")]
    public int? ReferringDoctorId { get; set; }

    /// <summary>
    /// اسم الطبيب المحول إذا لم يكن مسجلاً في النظام
    /// </summary>
    [Column("referring_doctor_free_text")]
    [StringLength(200)]
    public string? ReferringDoctorFreeText { get; set; }

    [Column("account_type_id")]
    public int AccountTypeId { get; set; }

    [Column("contracted_entity_id")]
    public int? ContractedEntityId { get; set; }

    [Column("total_amount")]
    [Precision(10, 2)]
    public decimal TotalAmount { get; set; }

    [Column("discount_type")]
    [StringLength(10)]
    public string? DiscountType { get; set; }

    [Column("discount_value")]
    [Precision(10, 2)]
    public decimal? DiscountValue { get; set; }

    [Column("discount_amount")]
    [Precision(10, 2)]
    public decimal? DiscountAmount { get; set; }

    [Column("net_amount")]
    [Precision(10, 2)]
    public decimal NetAmount { get; set; }

    [Column("paid_amount")]
    [Precision(10, 2)]
    public decimal PaidAmount { get; set; }

    /// <summary>
    /// موجب = متبقي للمعمل على المريض | سالب = المعمل مدين للمريض
    /// </summary>
    [Column("remaining_amount")]
    [Precision(10, 2)]
    public decimal RemainingAmount { get; set; }

    /// <summary>
    /// waiting_results | entering_results | waiting_review | printing | waiting_delivery | completed
    /// </summary>
    [Column("patient_status")]
    [StringLength(30)]
    public string PatientStatus { get; set; } = null!;

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("AccountTypeId")]
    [InverseProperty("Patients")]
    public virtual AccountType AccountType { get; set; } = null!;

    [ForeignKey("ContractedEntityId")]
    [InverseProperty("PatientContractedEntities")]
    public virtual DoctorsEntity? ContractedEntity { get; set; }

    [InverseProperty("Patient")]
    public virtual ICollection<PatientTest> PatientTests { get; set; } = new List<PatientTest>();

    [ForeignKey("ReferringDoctorId")]
    [InverseProperty("PatientReferringDoctors")]
    public virtual DoctorsEntity? ReferringDoctor { get; set; }

    [ForeignKey("TitleId")]
    [InverseProperty("Patients")]
    public virtual Title? Title { get; set; }
}
