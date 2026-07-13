using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200080B RID: 2059
	public class FinderListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06004A2E RID: 18990 RVA: 0x001F01C8 File Offset: 0x001EE3C8
		public override void CollectViews()
		{
			base.CollectViews();
			this.FinderListItemController = this.root.GetComponent<FinderListItemController>();
		}

		// Token: 0x06004A2F RID: 18991 RVA: 0x001F01E1 File Offset: 0x001EE3E1
		public void UpdateFromModel(FinderListItemModel model, BaseParamsWithPrefab parameters)
		{
			if (GameControl.gameStartedUnloading)
			{
				return;
			}
			this.FinderListItemController.Initialize(model.finderListItemData.gameState, model.finderListItemData.controller);
			this.FinderListItemController.UpdateListItem(model.finderListItemData);
		}

		// Token: 0x04002B08 RID: 11016
		public FinderListItemController FinderListItemController;
	}
}
