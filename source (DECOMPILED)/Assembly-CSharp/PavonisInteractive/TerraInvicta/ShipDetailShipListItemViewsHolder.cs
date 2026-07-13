using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000823 RID: 2083
	public class ShipDetailShipListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x06004A8F RID: 19087 RVA: 0x001F0C6F File Offset: 0x001EEE6F
		public override void CollectViews()
		{
			base.CollectViews();
			this.ShipDetailShipListItem = this.root.GetComponent<ShipScreenShipListItemController>();
		}

		// Token: 0x06004A90 RID: 19088 RVA: 0x001F0C88 File Offset: 0x001EEE88
		public void UpdateFromModel(ShipDetailShipListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.ShipDetailShipListItem.SetListItem(model.ShipDetailShipListItemData.shipState, model.ShipDetailShipListItemData.controller);
		}

		// Token: 0x04002B25 RID: 11045
		public ShipScreenShipListItemController ShipDetailShipListItem;
	}
}
