using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SuperjetManagementSystem.Models;

[Table("Bus")]
[Index("LicensePlate", Name = "UQ__Bus__026BC15C27202D07", IsUnique = true)]
public partial class Bus
{
    [Key]
    [Column("BusID")]
    public int BusId { get; set; }

    [StringLength(20)]
    public string LicensePlate { get; set; } = null!;

    [StringLength(50)]
    public string BusModel { get; set; } = null!;

    public int SeatCapacity { get; set; }

    [StringLength(50)]
    public string OperationalStatus { get; set; } = null!;

    public DateOnly? LastMaintenanceDate { get; set; }

    [InverseProperty("Bus")]
    public virtual ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
