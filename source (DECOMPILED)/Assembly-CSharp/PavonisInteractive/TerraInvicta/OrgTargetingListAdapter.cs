using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008DF RID: 2271
	public class OrgTargetingListAdapter : OSA<BaseParamsWithPrefab, OrgTargetingListItemViewsHolder>
	{
		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06005736 RID: 22326 RVA: 0x0027FCE4 File Offset: 0x0027DEE4
		// (set) Token: 0x06005737 RID: 22327 RVA: 0x0027FCEC File Offset: 0x0027DEEC
		public SimpleDataHelper<OrgTargetingListItemModel> Data { get; private set; }

		// Token: 0x06005738 RID: 22328 RVA: 0x0027FCF5 File Offset: 0x0027DEF5
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<OrgTargetingListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06005739 RID: 22329 RVA: 0x0027FD0A File Offset: 0x0027DF0A
		protected override OrgTargetingListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			OrgTargetingListItemViewsHolder orgTargetingListItemViewsHolder = new OrgTargetingListItemViewsHolder();
			orgTargetingListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return orgTargetingListItemViewsHolder;
		}

		// Token: 0x0600573A RID: 22330 RVA: 0x0027FD30 File Offset: 0x0027DF30
		protected override void UpdateViewsHolder(OrgTargetingListItemViewsHolder newOrRecycled)
		{
			OrgTargetingListItemModel orgTargetingListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(orgTargetingListItemModel, this._Params);
		}

		// Token: 0x0600573B RID: 22331 RVA: 0x0027FD5C File Offset: 0x0027DF5C
		public void SetItems(IList<OrgTargetingListItemModel> items)
		{
			IList<OrgTargetingListItemModel> list = new List<OrgTargetingListItemModel>();
			foreach (OrgTargetingListItemModel orgTargetingListItemModel in items)
			{
				if (orgTargetingListItemModel.targetOrgListItemData.showInList)
				{
					list.Add(orgTargetingListItemModel);
				}
			}
			this.Data.ResetItems(items, false);
		}
	}
}
