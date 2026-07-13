using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000809 RID: 2057
	public class FinderListAdapter : OSA<BaseParamsWithPrefab, FinderListItemViewsHolder>
	{
		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06004A26 RID: 18982 RVA: 0x001F00D8 File Offset: 0x001EE2D8
		// (set) Token: 0x06004A27 RID: 18983 RVA: 0x001F00E0 File Offset: 0x001EE2E0
		public SimpleDataHelper<FinderListItemModel> Data { get; private set; }

		// Token: 0x06004A28 RID: 18984 RVA: 0x001F00E9 File Offset: 0x001EE2E9
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<FinderListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A29 RID: 18985 RVA: 0x001F00FE File Offset: 0x001EE2FE
		protected override FinderListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			FinderListItemViewsHolder finderListItemViewsHolder = new FinderListItemViewsHolder();
			finderListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return finderListItemViewsHolder;
		}

		// Token: 0x06004A2A RID: 18986 RVA: 0x001F0124 File Offset: 0x001EE324
		protected override void UpdateViewsHolder(FinderListItemViewsHolder newOrRecycled)
		{
			FinderListItemModel finderListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(finderListItemModel, this._Params);
		}

		// Token: 0x06004A2B RID: 18987 RVA: 0x001F0150 File Offset: 0x001EE350
		public void SetItems(IList<FinderListItemModel> items)
		{
			IList<FinderListItemModel> list = new List<FinderListItemModel>();
			foreach (FinderListItemModel finderListItemModel in items)
			{
				if (finderListItemModel.finderListItemData.showInList)
				{
					list.Add(finderListItemModel);
				}
			}
			this.Data.ResetItems(list, false);
		}
	}
}
