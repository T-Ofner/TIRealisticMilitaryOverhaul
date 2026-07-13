using System;
using System.Collections;
using System.Collections.Generic;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008D3 RID: 2259
	public class BasicListAdapter : OSA<BaseParamsWithPrefab, MyListItemViewsHolder>
	{
		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06005705 RID: 22277 RVA: 0x0027F50D File Offset: 0x0027D70D
		// (set) Token: 0x06005706 RID: 22278 RVA: 0x0027F515 File Offset: 0x0027D715
		public SimpleDataHelper<MyListItemModel> Data { get; private set; }

		// Token: 0x06005707 RID: 22279 RVA: 0x0027F51E File Offset: 0x0027D71E
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<MyListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06005708 RID: 22280 RVA: 0x0027F533 File Offset: 0x0027D733
		protected override MyListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			MyListItemViewsHolder myListItemViewsHolder = new MyListItemViewsHolder();
			myListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return myListItemViewsHolder;
		}

		// Token: 0x06005709 RID: 22281 RVA: 0x0027F55C File Offset: 0x0027D75C
		protected override void UpdateViewsHolder(MyListItemViewsHolder newOrRecycled)
		{
			MyListItemModel myListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(myListItemModel, this._Params);
		}

		// Token: 0x0600570A RID: 22282 RVA: 0x0027F588 File Offset: 0x0027D788
		public void AddItemsAt(int index, IList<MyListItemModel> items)
		{
			this.Data.InsertItems(index, items, false);
		}

		// Token: 0x0600570B RID: 22283 RVA: 0x0027F598 File Offset: 0x0027D798
		public void RemoveItemsFrom(int index, int count)
		{
			this.Data.RemoveItems(index, count, false);
		}

		// Token: 0x0600570C RID: 22284 RVA: 0x0027F5A8 File Offset: 0x0027D7A8
		public void SetItems(IList<MyListItemModel> items)
		{
			this.Data.ResetItems(items, false);
		}

		// Token: 0x0600570D RID: 22285 RVA: 0x0027F5B7 File Offset: 0x0027D7B7
		private void RetrieveDataAndUpdate(int count)
		{
			this.FetchMoreItemsFromDataSourceAndUpdate2(count);
		}

		// Token: 0x0600570E RID: 22286 RVA: 0x0027F5C0 File Offset: 0x0027D7C0
		private IEnumerator FetchMoreItemsFromDataSourceAndUpdate(int count)
		{
			yield return new WaitForSeconds(0.01f);
			MyListItemModel[] array = new MyListItemModel[count];
			this.OnDataRetrieved(array);
			yield break;
		}

		// Token: 0x0600570F RID: 22287 RVA: 0x0027F5D8 File Offset: 0x0027D7D8
		private void FetchMoreItemsFromDataSourceAndUpdate2(int count)
		{
			MyListItemModel[] array = new MyListItemModel[count];
			this.OnDataRetrieved(array);
		}

		// Token: 0x06005710 RID: 22288 RVA: 0x0027F5F3 File Offset: 0x0027D7F3
		private void OnDataRetrieved(MyListItemModel[] newItems)
		{
			this.Data.InsertItemsAtEnd(newItems, false);
		}

		// Token: 0x06005711 RID: 22289 RVA: 0x0027F602 File Offset: 0x0027D802
		public override void ChangeItemsCount(ItemCountChangeMode changeMode, int itemsCount, int indexIfInsertingOrRemoving = -1, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
		{
			base.ChangeItemsCount(changeMode, itemsCount, indexIfInsertingOrRemoving, contentPanelEndEdgeStationary, keepVelocity);
		}
	}
}
