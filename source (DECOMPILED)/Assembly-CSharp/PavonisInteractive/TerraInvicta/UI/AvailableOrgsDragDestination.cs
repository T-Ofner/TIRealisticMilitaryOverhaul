using System;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta.UI
{
	// Token: 0x02000914 RID: 2324
	public class AvailableOrgsDragDestination : DragDestination
	{
		// Token: 0x060058B5 RID: 22709 RVA: 0x0028A21C File Offset: 0x0028841C
		public override void SetControllerBase(CanvasControllerBase canvasControllerBase)
		{
			this._councilorController = (CouncilGridController)canvasControllerBase;
		}

		// Token: 0x060058B6 RID: 22710 RVA: 0x0028A22C File Offset: 0x0028842C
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
				this._councilorController.StartSellOrg(currentItem.GetComponent<OrgItemView>().GetOrg(), false);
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
					this._councilorController.tempFactionOrgs.Remove(org);
				}
				this._councilorController.tempMarketPoolOrgs.Add(org);
				this._councilorController.UpdateOrgManagementUI();
				DragManager.DestroyCurrentItem();
			}
			currentItem.gameObject.SetActive(false);
		}

		// Token: 0x060058B7 RID: 22711 RVA: 0x0028A2F8 File Offset: 0x002884F8
		protected override bool CanDropItemHere()
		{
			if (!base.gameObject.activeSelf || DragManager.currentDragItemType != this.dragItemType)
			{
				return false;
			}
			if (this.organizer && this._councilorController.orgManagementCanvas.enabled)
			{
				TIOrgState org = DragManager.currentItem.GetComponent<OrganizerOrgListItem>().org;
				OrganizerOrgListItem component = DragManager.currentItem.GetComponent<OrganizerOrgListItem>();
				return (component == null || component.orgStatus != OrganizerOrgListItem.OrgStatus.AVAILABLE) && (org.ref_councilor == null || !org.ref_councilor.OrgProvidingActiveMission(org)) && org.AllowedOnFactionMarket(GameControl.control.activePlayer);
			}
			if (this._councilorController.councilGridCanvas.enabled && this._councilorController.councilorSingleCanvas.enabled)
			{
				OrgItemView component2 = DragManager.currentItem.GetComponent<OrgItemView>();
				return component2 == null || component2.status != OrgItemView.OrgStatus.AVAILABLE;
			}
			return false;
		}

		// Token: 0x04003FE4 RID: 16356
		private CouncilGridController _councilorController;

		// Token: 0x04003FE5 RID: 16357
		public bool organizer;
	}
}
