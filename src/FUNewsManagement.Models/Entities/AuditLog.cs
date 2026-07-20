using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FUNewsManagement.Models.Entities;

public class AuditLog
{
    [Key]
    public long LogID { get; set; }

    public short? AccountID { get; set; }

    [Required, MaxLength(100)]
    public string ActionName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? EntityName { get; set; }

    [MaxLength(50)]
    public string? EntityKey { get; set; }

    [MaxLength(1000)]
    public string? Details { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(AccountID))]
    public SystemAccount? Account { get; set; }
}
