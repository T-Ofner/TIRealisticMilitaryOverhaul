using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200081B RID: 2075
	public class NationInfoRegionListAdapter : OSA<BaseParamsWithPrefab, NationInfoRegionListItemViewsHolder>
	{
		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06004A71 RID: 19057 RVA: 0x001F098D File Offset: 0x001EEB8D
		// (set) Token: 0x06004A72 RID: 19058 RVA: 0x001F0995 File Offset: 0x001EEB95
		public SimpleDataHelper<NationInfoRegionListItemModel> Data { get; private set; }

		// Token: 0x06004A73 RID: 19059 RVA: 0x001F099E File Offset: 0x001EEB9E
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<NationInfoRegionListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A74 RID: 19060 RVA: 0x001F09B3 File Offset: 0x001EEBB3
		protected override NationInfoRegionListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			NationInfoRegionListItemViewsHolder nationInfoRegionListItemViewsHolder = new NationInfoRegionListItemViewsHolder();
			nationInfoRegionListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return nationInfoRegionListItemViewsHolder;
		}

		// Token: 0x06004A75 RID: 19061 RVA: 0x001F09DC File Offset: 0x001EEBDC
		protected override void UpdateViewsHolder(NationInfoRegionListItemViewsHolder newOrRecycled)
		{
			NationInfoRegionListItemModel nationInfoRegionListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(nationInfoRegionListItemModel, this._Params);
		}

		// Token: 0x06004A76 RID: 19062 RVA: 0x001F0A08 File Offset: 0x001EEC08
		public void SetItems(IList<NationInfoRegionListItemModel> items)
		{
			IList<NationInfoRegionListItemModel> list = new List<NationInfoRegionListItemModel>();
			foreach (NationInfoRegionListItemModel nationInfoRegionListItemModel in items)
			{
				if (nationInfoRegionListItemModel.regionListItemData.showInList)
				{
					list.Add(nationInfoRegionListItemModel);
				}
			}
			this.Data.ResetItems(list, false);
		}
	}
}
