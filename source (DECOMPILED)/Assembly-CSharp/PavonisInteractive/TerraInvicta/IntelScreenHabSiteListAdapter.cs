using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000815 RID: 2069
	public class IntelScreenHabSiteListAdapter : OSA<BaseParamsWithPrefab, IntelScreenHabSiteListItemViewsHolder>
	{
		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06004A5B RID: 19035 RVA: 0x001F071F File Offset: 0x001EE91F
		// (set) Token: 0x06004A5C RID: 19036 RVA: 0x001F0727 File Offset: 0x001EE927
		public SimpleDataHelper<IntelScreenHabSiteListItemModel> Data { get; private set; }

		// Token: 0x06004A5D RID: 19037 RVA: 0x001F0730 File Offset: 0x001EE930
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<IntelScreenHabSiteListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A5E RID: 19038 RVA: 0x001F0745 File Offset: 0x001EE945
		protected override IntelScreenHabSiteListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			IntelScreenHabSiteListItemViewsHolder intelScreenHabSiteListItemViewsHolder = new IntelScreenHabSiteListItemViewsHolder();
			intelScreenHabSiteListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return intelScreenHabSiteListItemViewsHolder;
		}

		// Token: 0x06004A5F RID: 19039 RVA: 0x001F076C File Offset: 0x001EE96C
		protected override void UpdateViewsHolder(IntelScreenHabSiteListItemViewsHolder newOrRecycled)
		{
			IntelScreenHabSiteListItemModel intelScreenHabSiteListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(intelScreenHabSiteListItemModel, this._Params);
		}

		// Token: 0x06004A60 RID: 19040 RVA: 0x001F0798 File Offset: 0x001EE998
		public void SetItems(IList<IntelScreenHabSiteListItemModel> items)
		{
			IList<IntelScreenHabSiteListItemModel> list = new List<IntelScreenHabSiteListItemModel>();
			foreach (IntelScreenHabSiteListItemModel intelScreenHabSiteListItemModel in items)
			{
				if (intelScreenHabSiteListItemModel.IntelScreenHabSiteListItemData.showInList)
				{
					list.Add(intelScreenHabSiteListItemModel);
				}
			}
			this.Data.ResetItems(list, false);
		}
	}
}
