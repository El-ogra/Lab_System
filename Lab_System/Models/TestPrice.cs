using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab_System.Models;

/// <summary>
/// أسعار التحاليل لكل نوع حساب أو جهة متعاقدة
/// </summary>
[Table("test_prices")]
[Index("AccountTypeId", Name = "idx_prices_account")]
[Index("EntityId", Name = "idx_prices_entity")]
[Index("TestTypeId", Name = "idx_prices_test")]
public partial class TestPrice
{
    [Key]
    [Column("price_id")]
    public int PriceId { get; set; }

    [Column("test_type_id")]
    public int TestTypeId { get; set; }

    [Column("account_type_id")]
    public int? AccountTypeId { get; set; }

    [Column("entity_id")]
    public int? EntityId { get; set; }

    [Column("price")]
    [Precision(10, 2)]
    public decimal Price { get; set; }

    [Column("created_at", TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "timestamp without time zone")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("AccountTypeId")]
    [InverseProperty("TestPrices")]
    public virtual AccountType? AccountType { get; set; }

    [ForeignKey("EntityId")]
    [InverseProperty("TestPrices")]
    public virtual DoctorsEntity? Entity { get; set; }

    [ForeignKey("TestTypeId")]
    [InverseProperty("TestPrices")]
    public virtual TestType TestType { get; set; } = null!;
}
