using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000806 RID: 2054
	public class BattleLogListAdapter : OSA<BaseParamsWithPrefab, BattleLogListItemViewsHolder>
	{
		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06004A1B RID: 18971 RVA: 0x001EFFAA File Offset: 0x001EE1AA
		// (set) Token: 0x06004A1C RID: 18972 RVA: 0x001EFFB2 File Offset: 0x001EE1B2
		public SimpleDataHelper<BattleLogListItemModel> Data { get; private set; }

		// Token: 0x06004A1D RID: 18973 RVA: 0x001EFFBB File Offset: 0x001EE1BB
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<BattleLogListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A1E RID: 18974 RVA: 0x001EFFD0 File Offset: 0x001EE1D0
		protected override BattleLogListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			BattleLogListItemViewsHolder battleLogListItemViewsHolder = new BattleLogListItemViewsHolder();
			battleLogListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return battleLogListItemViewsHolder;
		}

		// Token: 0x06004A1F RID: 18975 RVA: 0x001EFFF8 File Offset: 0x001EE1F8
		protected override void UpdateViewsHolder(BattleLogListItemViewsHolder newOrRecycled)
		{
			BattleLogListItemModel battleLogListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(battleLogListItemModel, this._Params);
		}

		// Token: 0x06004A20 RID: 18976 RVA: 0x001F0024 File Offset: 0x001EE224
		public void SetItems(IList<BattleLogListItemModel> items)
		{
			IList<BattleLogListItemModel> list = new List<BattleLogListItemModel>();
			foreach (BattleLogListItemModel battleLogListItemModel in items)
			{
				if (battleLogListItemModel.battleLogEntryData.showInList)
				{
					list.Add(battleLogListItemModel);
				}
			}
			this.Data.ResetItems(list, false);
		}
	}
}
