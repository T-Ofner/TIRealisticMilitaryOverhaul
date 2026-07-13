using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000820 RID: 2080
	public class NotificationOptionListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06004A84 RID: 19076 RVA: 0x001F0BA4 File Offset: 0x001EEDA4
		public override void CollectViews()
		{
			base.CollectViews();
			this.notificationOptionListItem = this.root.GetComponent<NotificationOptionListItem>();
		}

		// Token: 0x06004A85 RID: 19077 RVA: 0x001F0BBD File Offset: 0x001EEDBD
		public void UpdateFromModel(NotificationOptionListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.notificationOptionListItem.UpdateListItem(model.notificationOptionListItemData);
		}

		// Token: 0x04002B22 RID: 11042
		public NotificationOptionListItem notificationOptionListItem;
	}
}
