using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200081E RID: 2078
	public class NotificationOptionListAdapter : OSA<BaseParamsWithPrefab, NotificationOptionListItemViewsHolder>
	{
		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06004A7C RID: 19068 RVA: 0x001F0AB4 File Offset: 0x001EECB4
		// (set) Token: 0x06004A7D RID: 19069 RVA: 0x001F0ABC File Offset: 0x001EECBC
		public SimpleDataHelper<NotificationOptionListItemModel> Data { get; private set; }

		// Token: 0x06004A7E RID: 19070 RVA: 0x001F0AC5 File Offset: 0x001EECC5
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<NotificationOptionListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A7F RID: 19071 RVA: 0x001F0ADA File Offset: 0x001EECDA
		protected override NotificationOptionListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			NotificationOptionListItemViewsHolder notificationOptionListItemViewsHolder = new NotificationOptionListItemViewsHolder();
			notificationOptionListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return notificationOptionListItemViewsHolder;
		}

		// Token: 0x06004A80 RID: 19072 RVA: 0x001F0B00 File Offset: 0x001EED00
		protected override void UpdateViewsHolder(NotificationOptionListItemViewsHolder newOrRecycled)
		{
			NotificationOptionListItemModel notificationOptionListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(notificationOptionListItemModel, this._Params);
		}

		// Token: 0x06004A81 RID: 19073 RVA: 0x001F0B2C File Offset: 0x001EED2C
		public void SetItems(IList<NotificationOptionListItemModel> items)
		{
			IList<NotificationOptionListItemModel> list = new List<NotificationOptionListItemModel>();
			foreach (NotificationOptionListItemModel notificationOptionListItemModel in items)
			{
				if (notificationOptionListItemModel.notificationOptionListItemData.showInList)
				{
					list.Add(notificationOptionListItemModel);
				}
			}
			this.Data.ResetItems(list, false);
		}
	}
}
