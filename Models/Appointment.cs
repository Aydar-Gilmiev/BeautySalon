using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Models;

[Table("appointments")]
[Index("ClientId", Name = "appointments_client_idx")]
[Index("EmployeeId", "StartsAt", "EndsAt", Name = "appointments_employee_time_idx")]
[Index("ServiceId", Name = "appointments_service_idx")]
public partial class Appointment
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("client_id")]
    public int ClientId { get; set; }

    [Column("employee_id")]
    public int EmployeeId { get; set; }

    [Column("service_id")]
    public int ServiceId { get; set; }

    [Column("starts_at", TypeName = "timestamp without time zone")]
    public DateTime StartsAt { get; set; }

    [Column("ends_at", TypeName = "timestamp without time zone")]
    public DateTime EndsAt { get; set; }

    [Column("price")]
    [Precision(12, 2)]
    public decimal Price { get; set; }

    [Column("status")]
    [StringLength(20)]
    public string Status { get; set; } = null!;

    [Column("notes")]
    public string Notes { get; set; } = null!;

    [ForeignKey("ClientId")]
    [InverseProperty("Appointments")]
    public virtual Client Client { get; set; } = null!;

    [ForeignKey("EmployeeId")]
    [InverseProperty("Appointments")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("ServiceId")]
    [InverseProperty("Appointments")]
    public virtual Service Service { get; set; } = null!;
}
