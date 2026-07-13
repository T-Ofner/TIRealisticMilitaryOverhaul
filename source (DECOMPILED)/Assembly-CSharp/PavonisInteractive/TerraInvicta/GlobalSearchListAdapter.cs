using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200080F RID: 2063
	public class GlobalSearchListAdapter : OSA<BaseParamsWithPrefab, GlobalSearchListItemViewsHolder>
	{
		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06004A45 RID: 19013 RVA: 0x001F0512 File Offset: 0x001EE712
		// (set) Token: 0x06004A46 RID: 19014 RVA: 0x001F051A File Offset: 0x001EE71A
		public SimpleDataHelper<GlobalSearchListItemModel> Data { get; private set; }

		// Token: 0x06004A47 RID: 19015 RVA: 0x001F0523 File Offset: 0x001EE723
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<GlobalSearchListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A48 RID: 19016 RVA: 0x001F0538 File Offset: 0x001EE738
		protected override GlobalSearchListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			GlobalSearchListItemViewsHolder globalSearchListItemViewsHolder = new GlobalSearchListItemViewsHolder();
			globalSearchListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return globalSearchListItemViewsHolder;
		}

		// Token: 0x06004A49 RID: 19017 RVA: 0x001F0560 File Offset: 0x001EE760
		protected override void UpdateViewsHolder(GlobalSearchListItemViewsHolder newOrRecycled)
		{
			GlobalSearchListItemModel globalSearchListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(globalSearchListItemModel, this._Params);
		}

		// Token: 0x06004A4A RID: 19018 RVA: 0x001F058C File Offset: 0x001EE78C
		public void SetItems(IList<GlobalSearchListItemModel> items)
		{
			this.Data.ResetItems(items, false);
		}
	}
}
