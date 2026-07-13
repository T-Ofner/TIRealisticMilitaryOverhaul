using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000812 RID: 2066
	public class HabScreenHabListAdapter : OSA<BaseParamsWithPrefab, HabScreenHabListItemViewsHolder>
	{
		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06004A50 RID: 19024 RVA: 0x001F05DF File Offset: 0x001EE7DF
		// (set) Token: 0x06004A51 RID: 19025 RVA: 0x001F05E7 File Offset: 0x001EE7E7
		public SimpleDataHelper<HabScreenHabListItemModel> Data { get; private set; }

		// Token: 0x06004A52 RID: 19026 RVA: 0x001F05F0 File Offset: 0x001EE7F0
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<HabScreenHabListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A53 RID: 19027 RVA: 0x001F0605 File Offset: 0x001EE805
		protected override HabScreenHabListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			HabScreenHabListItemViewsHolder habScreenHabListItemViewsHolder = new HabScreenHabListItemViewsHolder();
			habScreenHabListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return habScreenHabListItemViewsHolder;
		}

		// Token: 0x06004A54 RID: 19028 RVA: 0x001F062C File Offset: 0x001EE82C
		protected override void UpdateViewsHolder(HabScreenHabListItemViewsHolder newOrRecycled)
		{
			HabScreenHabListItemModel habScreenHabListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(habScreenHabListItemModel, this._Params);
		}

		// Token: 0x06004A55 RID: 19029 RVA: 0x001F0658 File Offset: 0x001EE858
		public void SetItems(IList<HabScreenHabListItemModel> items)
		{
			IList<HabScreenHabListItemModel> list = new List<HabScreenHabListItemModel>();
			foreach (HabScreenHabListItemModel habScreenHabListItemModel in items)
			{
				if (habScreenHabListItemModel.HabScreenHabListItemData.showInList)
				{
					list.Add(habScreenHabListItemModel);
				}
			}
			this.Data.ResetItems(list, false);
		}
	}
}
