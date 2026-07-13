using System;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008E4 RID: 2276
	public class TIListAdapter : OSA<BaseParamsWithPrefab, TIListItemViewsHolder>
	{
		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x0600574E RID: 22350 RVA: 0x00280287 File Offset: 0x0027E487
		// (set) Token: 0x0600574F RID: 22351 RVA: 0x0028028F File Offset: 0x0027E48F
		public SimpleDataHelper<TIListItemModel> Data { get; private set; }

		// Token: 0x06005750 RID: 22352 RVA: 0x00280298 File Offset: 0x0027E498
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<TIListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06005751 RID: 22353 RVA: 0x002802AD File Offset: 0x0027E4AD
		protected override TIListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			TIListItemViewsHolder tilistItemViewsHolder = new TIListItemViewsHolder();
			tilistItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return tilistItemViewsHolder;
		}

		// Token: 0x06005752 RID: 22354 RVA: 0x002802D4 File Offset: 0x0027E4D4
		protected override void UpdateViewsHolder(TIListItemViewsHolder newOrRecycled)
		{
			TIListItemModel tilistItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(tilistItemModel, this._Params);
		}

		// Token: 0x06005753 RID: 22355 RVA: 0x00280300 File Offset: 0x0027E500
		public void AddItemsAt(int index, IList<TIListItemModel> items)
		{
			this.Data.InsertItems(index, items, false);
		}

		// Token: 0x06005754 RID: 22356 RVA: 0x00280310 File Offset: 0x0027E510
		public void RemoveItemsFrom(int index, int count)
		{
			this.Data.RemoveItems(index, count, false);
		}

		// Token: 0x06005755 RID: 22357 RVA: 0x00280320 File Offset: 0x0027E520
		public void SetItems(IList<TIListItemModel> items)
		{
			this.Data.ResetItems(items, false);
		}

		// Token: 0x06005756 RID: 22358 RVA: 0x0028032F File Offset: 0x0027E52F
		public override void ChangeItemsCount(ItemCountChangeMode changeMode, int itemsCount, int indexIfInsertingOrRemoving = -1, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
		{
			base.ChangeItemsCount(changeMode, itemsCount, indexIfInsertingOrRemoving, contentPanelEndEdgeStationary, keepVelocity);
		}
	}
}
