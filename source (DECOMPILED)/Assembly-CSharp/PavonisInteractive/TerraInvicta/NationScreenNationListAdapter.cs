using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008DC RID: 2268
	public class NationScreenNationListAdapter : OSA<BaseParamsWithPrefab, NationScreenNationListItemViewsHolder>
	{
		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x0600572B RID: 22315 RVA: 0x0027FBBF File Offset: 0x0027DDBF
		// (set) Token: 0x0600572C RID: 22316 RVA: 0x0027FBC7 File Offset: 0x0027DDC7
		public SimpleDataHelper<NationScreenNationListItemModel> Data { get; private set; }

		// Token: 0x0600572D RID: 22317 RVA: 0x0027FBD0 File Offset: 0x0027DDD0
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<NationScreenNationListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x0600572E RID: 22318 RVA: 0x0027FBE5 File Offset: 0x0027DDE5
		protected override NationScreenNationListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			NationScreenNationListItemViewsHolder nationScreenNationListItemViewsHolder = new NationScreenNationListItemViewsHolder();
			nationScreenNationListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return nationScreenNationListItemViewsHolder;
		}

		// Token: 0x0600572F RID: 22319 RVA: 0x0027FC0C File Offset: 0x0027DE0C
		protected override void UpdateViewsHolder(NationScreenNationListItemViewsHolder newOrRecycled)
		{
			NationScreenNationListItemModel nationScreenNationListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(nationScreenNationListItemModel, this._Params);
		}

		// Token: 0x06005730 RID: 22320 RVA: 0x0027FC38 File Offset: 0x0027DE38
		public void SetItems(IList<NationScreenNationListItemModel> items)
		{
			IList<NationScreenNationListItemModel> list = new List<NationScreenNationListItemModel>();
			foreach (NationScreenNationListItemModel nationScreenNationListItemModel in items)
			{
				if (nationScreenNationListItemModel.NationScreenNationListItemData.showInList)
				{
					list.Add(nationScreenNationListItemModel);
				}
			}
			this.Data.ResetItems(list, false);
		}
	}
}
