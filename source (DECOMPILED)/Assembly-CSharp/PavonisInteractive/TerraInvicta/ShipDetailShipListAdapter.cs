using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000821 RID: 2081
	public class ShipDetailShipListAdapter : OSA<BaseParamsWithPrefab, ShipDetailShipListItemViewsHolder>
	{
		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06004A87 RID: 19079 RVA: 0x001F0BD8 File Offset: 0x001EEDD8
		// (set) Token: 0x06004A88 RID: 19080 RVA: 0x001F0BE0 File Offset: 0x001EEDE0
		public SimpleDataHelper<ShipDetailShipListItemModel> Data { get; private set; }

		// Token: 0x06004A89 RID: 19081 RVA: 0x001F0BE9 File Offset: 0x001EEDE9
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<ShipDetailShipListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A8A RID: 19082 RVA: 0x001F0BFE File Offset: 0x001EEDFE
		protected override ShipDetailShipListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			ShipDetailShipListItemViewsHolder shipDetailShipListItemViewsHolder = new ShipDetailShipListItemViewsHolder();
			shipDetailShipListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return shipDetailShipListItemViewsHolder;
		}

		// Token: 0x06004A8B RID: 19083 RVA: 0x001F0C24 File Offset: 0x001EEE24
		protected override void UpdateViewsHolder(ShipDetailShipListItemViewsHolder newOrRecycled)
		{
			ShipDetailShipListItemModel shipDetailShipListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(shipDetailShipListItemModel, this._Params);
		}

		// Token: 0x06004A8C RID: 19084 RVA: 0x001F0C50 File Offset: 0x001EEE50
		public void SetItems(IList<ShipDetailShipListItemModel> items)
		{
			this.Data.ResetItems(items, false);
		}
	}
}
