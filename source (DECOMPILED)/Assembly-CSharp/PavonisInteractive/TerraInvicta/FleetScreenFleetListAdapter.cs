using System;
using System.Collections.Generic;
using System.Linq;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200080C RID: 2060
	public class FleetScreenFleetListAdapter : OSA<BaseParamsWithPrefab, FleetScreenFleetListItemViewsHolder>
	{
		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06004A31 RID: 18993 RVA: 0x001F0225 File Offset: 0x001EE425
		// (set) Token: 0x06004A32 RID: 18994 RVA: 0x001F022D File Offset: 0x001EE42D
		public SimpleDataHelper<FleetScreenFleetListItemModel> Data { get; private set; }

		// Token: 0x06004A33 RID: 18995 RVA: 0x001F0236 File Offset: 0x001EE436
		protected override void Start()
		{
			this.Data = new SimpleDataHelper<FleetScreenFleetListItemModel>(this, true);
			base.Start();
		}

		// Token: 0x06004A34 RID: 18996 RVA: 0x001F024B File Offset: 0x001EE44B
		protected override FleetScreenFleetListItemViewsHolder CreateViewsHolder(int itemIndex)
		{
			FleetScreenFleetListItemViewsHolder fleetScreenFleetListItemViewsHolder = new FleetScreenFleetListItemViewsHolder();
			fleetScreenFleetListItemViewsHolder.Init(this._Params.ItemPrefab, this._Params.Content, itemIndex, true, true);
			return fleetScreenFleetListItemViewsHolder;
		}

		// Token: 0x06004A35 RID: 18997 RVA: 0x001F0274 File Offset: 0x001EE474
		protected override void UpdateViewsHolder(FleetScreenFleetListItemViewsHolder newOrRecycled)
		{
			FleetScreenFleetListItemModel fleetScreenFleetListItemModel = this.Data[newOrRecycled.ItemIndex];
			newOrRecycled.UpdateFromModel(fleetScreenFleetListItemModel, this._Params);
			if (fleetScreenFleetListItemModel.HasPendingSizeChange)
			{
				base.ScheduleComputeVisibilityTwinPass(false);
			}
		}

		// Token: 0x06004A36 RID: 18998 RVA: 0x001F02AF File Offset: 0x001EE4AF
		protected override void OnItemHeightChangedPreTwinPass(FleetScreenFleetListItemViewsHolder vh)
		{
			base.OnItemHeightChangedPreTwinPass(vh);
			this.Data[vh.ItemIndex].HasPendingSizeChange = false;
		}

		// Token: 0x06004A37 RID: 18999 RVA: 0x001F02CF File Offset: 0x001EE4CF
		protected override void RebuildLayoutDueToScrollViewSizeChange()
		{
			this.SetAllModelsHavePendingSizeChange();
			base.RebuildLayoutDueToScrollViewSizeChange();
		}

		// Token: 0x06004A38 RID: 19000 RVA: 0x001F02DD File Offset: 0x001EE4DD
		public override void ChangeItemsCount(ItemCountChangeMode changeMode, int itemsCount, int indexIfInsertingOrRemoving = -1, bool contentPanelEndEdgeStationary = false, bool keepVelocity = false)
		{
			if (changeMode == ItemCountChangeMode.RESET)
			{
				this.SetAllModelsHavePendingSizeChange();
			}
			base.ChangeItemsCount(changeMode, itemsCount, indexIfInsertingOrRemoving, contentPanelEndEdgeStationary, keepVelocity);
		}

		// Token: 0x06004A39 RID: 19001 RVA: 0x001F02F8 File Offset: 0x001EE4F8
		private void SetAllModelsHavePendingSizeChange()
		{
			for (int i = 0; i < this.Data.Count; i++)
			{
				this.Data[i].HasPendingSizeChange = false;
			}
		}

		// Token: 0x06004A3A RID: 19002 RVA: 0x001F0330 File Offset: 0x001EE530
		public void SetItems(IList<FleetScreenFleetListItemModel> items)
		{
			if (this.thisRT == null)
			{
				this.thisRT = base.GetComponent<RectTransform>();
			}
			this.Data.ResetItems(items, false);
			FleetScreenFleetListItemModel fleetScreenFleetListItemModel = this.Data.List.FirstOrDefault<FleetScreenFleetListItemModel>((FleetScreenFleetListItemModel x) => x.FleetScreenFleetListItemData.gameStateFleetOrShip.ID == this.idToBringToView && x.FleetScreenFleetListItemData.isGroupItem == this.idToBringIsGroup);
			if (this.idToBringToView != -1 && fleetScreenFleetListItemModel != null)
			{
				this.ScrollTo(this.Data.List.IndexOf(fleetScreenFleetListItemModel), 1f - TIUtilities.GetMouseHeightRelativeToRectTransformBounds(base.GetComponent<RectTransform>()), 0.5f);
			}
			this.idToBringToView = -1;
		}

		// Token: 0x04002B0A RID: 11018
		public GameStateID idToBringToView;

		// Token: 0x04002B0B RID: 11019
		public bool idToBringIsGroup;

		// Token: 0x04002B0C RID: 11020
		private RectTransform thisRT;
	}
}
