using FlashyWorkbench.Core.Entities.Identity;
using FlashyWorkbench.Core.Enums;

namespace FlashyWorkbench.Core.Entities.Integrations;

public class GoogleSheetConnection
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string SpreadsheetId { get; set; } = string.Empty;

    public int SheetId { get; set; }

    public string SheetName { get; set; } = string.Empty;

    public string? SpreadsheetName { get; set; }

    public IntegrationStatus Status { get; set; }
        = IntegrationStatus.Pending;

    public bool IsAutoSyncEnabled { get; set; }

    public DateTime? LastSyncedAt { get; set; }

    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; }
        = DateTime.UtcNow;

    public User User { get; set; } = null!;

    public ICollection<GoogleSheetMapping> Mappings
        { get; set; } = new List<GoogleSheetMapping>();
}