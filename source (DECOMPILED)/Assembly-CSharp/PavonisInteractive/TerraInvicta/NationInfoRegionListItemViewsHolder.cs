using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200081D RID: 2077
	public class NationInfoRegionListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06004A79 RID: 19065 RVA: 0x001F0A80 File Offset: 0x001EEC80
		public override void CollectViews()
		{
			base.CollectViews();
			this.regionListItem = this.root.GetComponent<RegionListItemController>();
		}

		// Token: 0x06004A7A RID: 19066 RVA: 0x001F0A99 File Offset: 0x001EEC99
		public void UpdateFromModel(NationInfoRegionListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.regionListItem.UpdateListItem(model.regionListItemData);
		}

		// Token: 0x04002B1F RID: 11039
		public RegionListItemController regionListItem;
	}
}
