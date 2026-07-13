using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008D6 RID: 2262
	public class MyListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06005715 RID: 22293 RVA: 0x0027F629 File Offset: 0x0027D829
		public override void CollectViews()
		{
			base.CollectViews();
			this.targetListItem = this.root.GetComponent<TargetOrgListItemController>();
		}

		// Token: 0x06005716 RID: 22294 RVA: 0x0027F642 File Offset: 0x0027D842
		public void UpdateFromModel(MyListItemModel model, BaseParamsWithPrefab parameters)
		{
		}

		// Token: 0x04003EB0 RID: 16048
		public TargetOrgListItemController targetListItem;
	}
}
