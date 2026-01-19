using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class ScrNotificationMst
{
    public int PkNotificationId { get; set; }

    public string? NotificationType { get; set; }

    public string? NotificationBody { get; set; }

    public int? NotificationOrder { get; set; }

    public DateTime? CreatedOn { get; set; }

    public bool? IsActive { get; set; }

    public string? FilePath { get; set; }
}
