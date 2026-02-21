using Notify.Domain.Common;

namespace Notify.Domain.Entities;

public class SystemSetting : BaseEntity
{
    public string SettingKey { get; set; } = string.Empty;
    public string? SettingValue { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
