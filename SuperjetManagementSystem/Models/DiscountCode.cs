using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SuperjetManagementSystem.Models;

[Table("DiscountCode")]
[Index("CodeString", Name = "UQ__Discount__64DD98FD39CDF0C2", IsUnique = true)]
public partial class DiscountCode
{
    [Key]
    [Column("DiscountCodeID")]
    public int DiscountCodeId { get; set; }

    [StringLength(20)]
    public string CodeString { get; set; } = null!;

    [Column(TypeName = "decimal(5, 2)")]
    public decimal DiscountPercentage { get; set; }

    public DateOnly? ExpirationDate { get; set; }

    public bool IsCodeActive { get; set; }

    [InverseProperty("DiscountCode")]
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
