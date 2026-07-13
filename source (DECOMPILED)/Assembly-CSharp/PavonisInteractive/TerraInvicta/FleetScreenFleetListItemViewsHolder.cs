using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200080E RID: 2062
	public class FleetScreenFleetListItemViewsHolder : BaseItemViewsHolder
	{
		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06004A3E RID: 19006 RVA: 0x001F0416 File Offset: 0x001EE616
		// (set) Token: 0x06004A3F RID: 19007 RVA: 0x001F041E File Offset: 0x001EE61E
		private ContentSizeFitter CSF { get; set; }

		// Token: 0x06004A40 RID: 19008 RVA: 0x001F0427 File Offset: 0x001EE627
		public override void CollectViews()
		{
			base.CollectViews();
			this.CSF = this.root.GetComponent<ContentSizeFitter>();
			this.CSF.enabled = false;
			this.FleetScreenFleetListItem = this.root.GetComponent<FleetsSceenFleetListItemController>();
		}

		// Token: 0x06004A41 RID: 19009 RVA: 0x001F045D File Offset: 0x001EE65D
		public override void MarkForRebuild()
		{
			base.MarkForRebuild();
			if (this.CSF)
			{
				this.CSF.enabled = true;
			}
		}

		// Token: 0x06004A42 RID: 19010 RVA: 0x001F047E File Offset: 0x001EE67E
		public override void UnmarkForRebuild()
		{
			if (this.CSF)
			{
				this.CSF.enabled = false;
			}
			base.UnmarkForRebuild();
		}

		// Token: 0x06004A43 RID: 19011 RVA: 0x001F04A0 File Offset: 0x001EE6A0
		public void UpdateFromModel(FleetScreenFleetListItemModel model, BaseParamsWithPrefab parameters)
		{
			this.FleetScreenFleetListItem.Init(model.FleetScreenFleetListItemData.controller);
			if (model.FleetScreenFleetListItemData.isGroupItem)
			{
				this.FleetScreenFleetListItem.CreateGroupItem(model.FleetScreenFleetListItemData.gameStateFleetOrShip.ref_faction);
			}
			else
			{
				this.FleetScreenFleetListItem.UpdateListItem(model.FleetScreenFleetListItemData.gameStateFleetOrShip);
			}
			model.HasPendingSizeChange = true;
		}

		// Token: 0x04002B0F RID: 11023
		public FleetsSceenFleetListItemController FleetScreenFleetListItem;
	}
}
