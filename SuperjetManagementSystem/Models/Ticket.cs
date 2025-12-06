using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SuperjetManagementSystem.Models;

[Table("Ticket")]
public partial class Ticket
{
    [Key]
    [Column("TicketID")]
    public int TicketId { get; set; }

    [Column("TripID")]
    public int TripId { get; set; }

    [Column("PassengerID")]
    public int PassengerId { get; set; }

    [StringLength(10)]
    public string? SeatNumber { get; set; }

    public DateTime PurchaseDate { get; set; }

    [StringLength(20)]
    public string TicketStatus { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal FinalPricePaid { get; set; }

    [Column("DiscountCodeID")]
    public int? DiscountCodeId { get; set; }

    [ForeignKey("DiscountCodeId")]
    [InverseProperty("Tickets")]
    public virtual DiscountCode? DiscountCode { get; set; }

    [ForeignKey("PassengerId")]
    [InverseProperty("Tickets")]
    public virtual Passenger Passenger { get; set; } = null!;

    [ForeignKey("TripId")]
    [InverseProperty("Tickets")]
    public virtual Trip Trip { get; set; } = null!;
}
