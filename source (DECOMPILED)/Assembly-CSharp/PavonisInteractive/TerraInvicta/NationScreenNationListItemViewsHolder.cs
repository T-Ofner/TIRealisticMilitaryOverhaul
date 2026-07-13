using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008DE RID: 2270
	public class NationScreenNationListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06005733 RID: 22323 RVA: 0x0027FCB0 File Offset: 0x0027DEB0
		public override void CollectViews()
		{
			base.CollectViews();
			this.nationScreenNationListItem = this.root.GetComponent<NationsScreenNationListItemController>();
		}

		// Token: 0x06005734 RID: 22324 RVA: 0x0027FCC9 File Offset: 0x0027DEC9
		public void UpdateFromModel(NationScreenNationListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.nationScreenNationListItem.UpdateNationItem(model.NationScreenNationListItemData);
		}

		// Token: 0x04003EBC RID: 16060
		public NationsScreenNationListItemController nationScreenNationListItem;
	}
}
