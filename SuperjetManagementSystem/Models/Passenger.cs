using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SuperjetManagementSystem.Models;

[Table("Passenger")]
public partial class Passenger
{
    [Key]
    [Column("PassengerID")]
    public int PassengerId { get; set; }

    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [StringLength(50)]
    public string LastName { get; set; } = null!;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [StringLength(100)]
    public string? EmailAddress { get; set; }

    [InverseProperty("Passenger")]
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
