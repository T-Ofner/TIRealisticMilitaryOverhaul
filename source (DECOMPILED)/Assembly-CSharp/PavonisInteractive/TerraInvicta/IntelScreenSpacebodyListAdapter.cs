using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000818 RID: 2072
	public class IntelScreenSpacebodyListAdapter : OSA<BaseParamsWithPrefab, IntelScreenSpacebodyListItemViewsHolder>
	{
		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06004A66 RID: 19046 RVA: 0x001F0854 File Offset: 0x001EEA54
		// (set) Token: 0x06004A67 RID: 19047 RVA: 0x001F085C File Offset: 0x001EEA5C
		public SimpleDataHelper<IntelScreenSpacebodyListItemModel> Data { get; private set; }

		// Token: 0x06004A68 RID: 19048 RVA: 0x001F0865 File Offset: 0x001EEA65
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<IntelScreenSpacebodyListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A69 RID: 19049 RVA: 0x001F087A File Offset: 0x001EEA7A
		protected override IntelScreenSpacebodyListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			IntelScreenSpacebodyListItemViewsHolder intelScreenSpacebodyListItemViewsHolder = new IntelScreenSpacebodyListItemViewsHolder();
			intelScreenSpacebodyListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return intelScreenSpacebodyListItemViewsHolder;
		}

		// Token: 0x06004A6A RID: 19050 RVA: 0x001F08A0 File Offset: 0x001EEAA0
		protected override void UpdateViewsHolder(IntelScreenSpacebodyListItemViewsHolder newOrRecycled)
		{
			IntelScreenSpacebodyListItemModel intelScreenSpacebodyListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(intelScreenSpacebodyListItemModel, this._Params);
		}

		// Token: 0x06004A6B RID: 19051 RVA: 0x001F08CC File Offset: 0x001EEACC
		public void SetItems(IList<IntelScreenSpacebodyListItemModel> items)
		{
			IList<IntelScreenSpacebodyListItemModel> list = new List<IntelScreenSpacebodyListItemModel>();
			foreach (IntelScreenSpacebodyListItemModel intelScreenSpacebodyListItemModel in items)
			{
				if (intelScreenSpacebodyListItemModel.IntelScreenSpacebodyListItemData.showInList)
				{
					list.Add(intelScreenSpacebodyListItemModel);
				}
			}
			this.Data.ResetItems(list, false);
		}
	}
}
