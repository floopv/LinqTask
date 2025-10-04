using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LinqTask.Models;

[Table("logs")]
public partial class Log
{
    [Key]
    [Column("log_id")]
    public int LogId { get; set; }

    [Column("message")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Message { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }
}
