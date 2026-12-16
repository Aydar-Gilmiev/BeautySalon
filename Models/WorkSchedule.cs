using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BeautySalon.Models;

[Table("work_schedule")]
[Index("EmployeeId", "WorkDate", Name = "work_schedule_employee_id_work_date_key", IsUnique = true)]
public partial class WorkSchedule
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("employee_id")]
    public int EmployeeId { get; set; }

    [Column("work_date")]
    public DateOnly WorkDate { get; set; }

    [Column("start_time")]
    public TimeOnly StartTime { get; set; }

    [Column("end_time")]
    public TimeOnly EndTime { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("WorkSchedules")]
    public virtual Employee Employee { get; set; } = null!;
}
