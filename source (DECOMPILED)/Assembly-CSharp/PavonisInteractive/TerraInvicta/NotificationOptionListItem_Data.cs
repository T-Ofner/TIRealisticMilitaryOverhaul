using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008F8 RID: 2296
	public class NotificationOptionListItem_Data
	{
		// Token: 0x060057C3 RID: 22467 RVA: 0x00282A67 File Offset: 0x00280C67
		public void SetNotificationOptionData(TINotificationTemplate template, NotificationsOptionsController controller, TINotificationTemplateOverride notificationOverride = null)
		{
			this.notificationTemplate = template;
			this.notificationTemplateOverride = notificationOverride;
			this.controller = controller;
			this.categoryHeader = Loc.T("");
		}

		// Token: 0x04003F40 RID: 16192
		public bool showInList;

		// Token: 0x04003F41 RID: 16193
		public bool isCollapsibleHeader;

		// Token: 0x04003F42 RID: 16194
		public string categoryHeader;

		// Token: 0x04003F43 RID: 16195
		public TINotificationTemplate notificationTemplate;

		// Token: 0x04003F44 RID: 16196
		public TINotificationTemplateOverride notificationTemplateOverride;

		// Token: 0x04003F45 RID: 16197
		public NotificationsOptionsController controller;
	}
}
