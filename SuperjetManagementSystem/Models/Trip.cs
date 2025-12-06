using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SuperjetManagementSystem.Models;

[Table("Trip")]
public partial class Trip
{
    [Key]
    [Column("TripID")]
    public int TripId { get; set; }

    [Column("RouteID")]
    public int RouteId { get; set; }

    [Column("BusID")]
    public int BusId { get; set; }

    public DateTime ScheduledDeparture { get; set; }

    public DateTime ScheduledArrival { get; set; }

    public DateOnly TripDate { get; set; }

    [ForeignKey("BusId")]
    [InverseProperty("Trips")]
    public virtual Bus Bus { get; set; } = null!;

    [ForeignKey("RouteId")]
    [InverseProperty("Trips")]
    public virtual BusRoute Route { get; set; } = null!;

    [InverseProperty("Trip")]
    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
