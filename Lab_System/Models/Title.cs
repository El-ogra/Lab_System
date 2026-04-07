using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// ألقاب المرضى مثل السيد والسيدة والطفل
/// </summary>
[Table("titles")]
public partial class Title
{
    [Key]
    [Column("title_id")]
    public int TitleId { get; set; }

    [Column("title_name")]
    [StringLength(50)]
    public string TitleName { get; set; } = null!;

    /// <summary>
    /// الجنس المرتبط باللقب للمساعدة في التعبئة التلقائية
    /// </summary>
    [Column("gender")]
    [MaxLength(1)]
    public char? Gender { get; set; }

    [Column("sort_order")]
    public int SortOrder { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("Title")]
    public virtual ICollection<Patient> Patients { get; set; } = new List<Patient>();
}
