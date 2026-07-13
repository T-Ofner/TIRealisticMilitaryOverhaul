using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008D8 RID: 2264
	public class LedgerListAdapter : OSA<BaseParamsWithPrefab, LedgerListItemViewsHolder>
	{
		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x0600571A RID: 22298 RVA: 0x0027F6A5 File Offset: 0x0027D8A5
		// (set) Token: 0x0600571B RID: 22299 RVA: 0x0027F6AD File Offset: 0x0027D8AD
		public SimpleDataHelper<LedgerListItemModel> Data { get; private set; }

		// Token: 0x0600571C RID: 22300 RVA: 0x0027F6B6 File Offset: 0x0027D8B6
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<LedgerListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x0600571D RID: 22301 RVA: 0x0027F6CB File Offset: 0x0027D8CB
		protected override LedgerListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			LedgerListItemViewsHolder ledgerListItemViewsHolder = new LedgerListItemViewsHolder();
			ledgerListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return ledgerListItemViewsHolder;
		}

		// Token: 0x0600571E RID: 22302 RVA: 0x0027F6F4 File Offset: 0x0027D8F4
		protected override void UpdateViewsHolder(LedgerListItemViewsHolder newOrRecycled)
		{
			LedgerListItemModel ledgerListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(ledgerListItemModel, this._Params);
		}

		// Token: 0x0600571F RID: 22303 RVA: 0x0027F720 File Offset: 0x0027D920
		public void SetItems(IList<LedgerListItemModel> items)
		{
			IList<LedgerListItemModel> list = new List<LedgerListItemModel>();
			foreach (LedgerListItemModel ledgerListItemModel in items)
			{
				if (!ledgerListItemModel.ledgerListItemData.collapsible || !ledgerListItemModel.ledgerListItemData.collapsed)
				{
					list.Add(ledgerListItemModel);
				}
			}
			this.Data.ResetItems(list, false);
		}
	}
}
