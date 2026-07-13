using System;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta.UI
{
	// Token: 0x02000916 RID: 2326
	public class CouncilorOrgsDragDestination : DragDestination
	{
		// Token: 0x060058BD RID: 22717 RVA: 0x0028A582 File Offset: 0x00288782
		public override void SetControllerBase(CanvasControllerBase canvasControllerBase)
		{
			this._councilorController = (CouncilGridController)canvasControllerBase;
		}

		// Token: 0x060058BE RID: 22718 RVA: 0x0028A590 File Offset: 0x00288790
		public void SetCouncilor(TICouncilorState councilor, CouncilGridController gridController)
		{
			this.councilor = councilor;
			this._councilorController = gridController;
		}

		// Token: 0x060058BF RID: 22719 RVA: 0x0028A5A0 File Offset: 0x002887A0
		public override void OnDrop(PointerEventData eventData)
		{
			if (!base.gameObject.activeInHierarchy || !DragManager.canDropCurrentItem)
			{
				return;
			}
			DragItem currentItem = DragManager.currentItem;
			if (currentItem == null)
			{
				return;
			}
			if (!this.organizer)
			{
				this._councilorController.StartOrgPurchase(currentItem.GetComponent<OrgItemView>().GetOrg());
			}
			else
			{
				TIOrgState org = DragManager.currentItem.GetComponent<OrganizerOrgListItem>().org;
				if (this._councilorController.tempFactionCouncilorOrgs.ContainsKey(org))
				{
					this._councilorController.tempFactionCouncilorOrgs.Remove(org);
				}
				else
				{
					if (this._councilorController.tempFactionOrgs.Contains(org))
					{
						this._councilorController.tempFactionOrgs.Remove(org);
					}
					if (this._councilorController.tempMarketPoolOrgs.Contains(org))
					{
						this._councilorController.tempMarketPoolOrgs.Remove(org);
					}
				}
				this._councilorController.tempFactionCouncilorOrgs.Add(org, this.councilor);
				this._councilorController.UpdateOrgManagementUI();
				DragManager.DestroyCurrentItem();
			}
			currentItem.gameObject.SetActive(false);
		}

		// Token: 0x060058C0 RID: 22720 RVA: 0x0028A6AC File Offset: 0x002888AC
		protected override bool CanDropItemHere()
		{
			if (!base.gameObject.activeSelf || DragManager.currentDragItemType != this.dragItemType)
			{
				return false;
			}
			if (this.organizer && this._councilorController.orgManagementCanvas.enabled)
			{
				TIOrgState org = DragManager.currentItem.GetComponent<OrganizerOrgListItem>().org;
				return (!this._councilorController.tempFactionCouncilorOrgs.ContainsKey(org) || this._councilorController.tempFactionCouncilorOrgs[org] != this.councilor) && (org.ref_councilor == null || !org.ref_councilor.OrgProvidingActiveMission(org)) && org.CouncilorCanAcquire(this.councilor);
			}
			if (!this._councilorController.councilGridCanvas.enabled || !this._councilorController.councilorSingleCanvas.enabled)
			{
				return false;
			}
			DragItem currentItem = DragManager.currentItem;
			if (currentItem == null)
			{
				return true;
			}
			OrgItemView component = currentItem.GetComponent<OrgItemView>();
			OrgItemView.OrgStatus? orgStatus = ((component != null) ? new OrgItemView.OrgStatus?(component.status) : null);
			OrgItemView.OrgStatus orgStatus2 = OrgItemView.OrgStatus.ASSIGNED;
			return !((orgStatus.GetValueOrDefault() == orgStatus2) & (orgStatus != null));
		}

		// Token: 0x04003FE8 RID: 16360
		private CouncilGridController _councilorController;

		// Token: 0x04003FE9 RID: 16361
		private TICouncilorState councilor;

		// Token: 0x04003FEA RID: 16362
		public bool organizer;
	}
}
