using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SuperjetManagementSystem.Models;

[Table("BusRoute")]
public partial class BusRoute
{
    [Key]
    [Column("RouteID")]
    public int RouteId { get; set; }

    [StringLength(100)]
    public string RouteName { get; set; } = null!;

    [StringLength(100)]
    public string OriginCity { get; set; } = null!;

    [StringLength(100)]
    public string DestinationCity { get; set; } = null!;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal BaseTicketFare { get; set; }

    public bool IsRouteActive { get; set; }

    [InverseProperty("Route")]
    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
