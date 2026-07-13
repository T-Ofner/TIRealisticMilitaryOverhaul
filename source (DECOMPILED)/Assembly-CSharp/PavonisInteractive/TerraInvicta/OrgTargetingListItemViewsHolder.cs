using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008E1 RID: 2273
	public class OrgTargetingListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x0600573E RID: 22334 RVA: 0x0027FDD4 File Offset: 0x0027DFD4
		public override void CollectViews()
		{
			base.CollectViews();
			this.targetOrgListItemController = this.root.GetComponent<TargetOrgListItemController>();
		}

		// Token: 0x0600573F RID: 22335 RVA: 0x0027FDED File Offset: 0x0027DFED
		public void UpdateFromModel(OrgTargetingListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.targetOrgListItemController.SetListItem(model.targetOrgListItemData);
		}

		// Token: 0x04003EBF RID: 16063
		public TargetOrgListItemController targetOrgListItemController;
	}
}
