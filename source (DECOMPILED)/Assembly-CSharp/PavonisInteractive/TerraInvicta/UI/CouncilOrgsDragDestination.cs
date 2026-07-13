using System;
using UnityEngine.EventSystems;

namespace PavonisInteractive.TerraInvicta.UI
{
	// Token: 0x02000915 RID: 2325
	public class CouncilOrgsDragDestination : DragDestination
	{
		// Token: 0x060058B9 RID: 22713 RVA: 0x0028A3E1 File Offset: 0x002885E1
		public override void SetControllerBase(CanvasControllerBase canvasControllerBase)
		{
			this.councilorController = (CouncilGridController)canvasControllerBase;
		}

		// Token: 0x060058BA RID: 22714 RVA: 0x0028A3F0 File Offset: 0x002885F0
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
				this.councilorController.StartMoveToCouncilOrgs(currentItem.GetComponent<OrgItemView>().GetOrg());
			}
			else
			{
				TIOrgState org = DragManager.currentItem.GetComponent<OrganizerOrgListItem>().org;
				if (this.councilorController.tempFactionCouncilorOrgs.ContainsKey(org))
				{
					this.councilorController.tempFactionCouncilorOrgs.Remove(org);
				}
				else
				{
					this.councilorController.tempMarketPoolOrgs.Remove(org);
				}
				this.councilorController.tempFactionOrgs.Add(org);
				this.councilorController.UpdateOrgManagementUI();
				DragManager.DestroyCurrentItem();
			}
			currentItem.gameObject.SetActive(false);
		}

		// Token: 0x060058BB RID: 22715 RVA: 0x0028A4B8 File Offset: 0x002886B8
		protected override bool CanDropItemHere()
		{
			if (!base.gameObject.activeSelf || DragManager.currentDragItemType != this.dragItemType)
			{
				return false;
			}
			if (this.organizer && this.councilorController.orgManagementCanvas.enabled)
			{
				TIOrgState org = DragManager.currentItem.GetComponent<OrganizerOrgListItem>().org;
				return DragManager.currentItem.GetComponent<OrganizerOrgListItem>().orgStatus != OrganizerOrgListItem.OrgStatus.UNASSIGNED && (org.ref_councilor == null || !org.ref_councilor.OrgProvidingActiveMission(org));
			}
			return this.councilorController.councilGridCanvas.enabled && this.councilorController.councilorSingleCanvas.enabled && DragManager.currentItem.GetComponent<OrgItemView>().status != OrgItemView.OrgStatus.UNASSIGNED;
		}

		// Token: 0x04003FE6 RID: 16358
		private CouncilGridController councilorController;

		// Token: 0x04003FE7 RID: 16359
		public bool organizer;
	}
}
