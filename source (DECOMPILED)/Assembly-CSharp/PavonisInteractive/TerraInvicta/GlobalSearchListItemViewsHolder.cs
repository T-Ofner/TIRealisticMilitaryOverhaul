using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000811 RID: 2065
	public class GlobalSearchListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06004A4D RID: 19021 RVA: 0x001F05AB File Offset: 0x001EE7AB
		public override void CollectViews()
		{
			base.CollectViews();
			this.globalSearchListItemController = this.root.GetComponent<GlobalSearchListItemController>();
		}

		// Token: 0x06004A4E RID: 19022 RVA: 0x001F05C4 File Offset: 0x001EE7C4
		public void UpdateFromModel(GlobalSearchListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.globalSearchListItemController.UpdateListItem(model.globalSearchListItemData);
		}

		// Token: 0x04002B13 RID: 11027
		public GlobalSearchListItemController globalSearchListItemController;
	}
}
