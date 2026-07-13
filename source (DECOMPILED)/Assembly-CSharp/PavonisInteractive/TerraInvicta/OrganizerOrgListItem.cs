using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000837 RID: 2103
	public class OrganizerOrgListItem : DragItem
	{
		// Token: 0x06004BF4 RID: 19444 RVA: 0x00200100 File Offset: 0x001FE300
		public void SetListItem(TIOrgState orgState, OrganizerOrgListItem.OrgStatus status, CouncilGridController controller, OrganizerCouncilorListItem parentContainer)
		{
			base.gameObject.SetActive(true);
			this.gridController = controller;
			this.parentDragContainer = parentContainer;
			this.org = orgState;
			this.orgStatus = status;
			this.orgIcon.sprite = orgState.icon;
			this.orgName.SetText(orgState.displayName);
			this.orgDescription.SetText(orgState.descriptionTruncated());
			this.orgTooltip.SetDelegate("BodyText", () => orgState.description(false, GameControl.control.activePlayer, false, true));
			this.orgTier.SetText(orgState.tierStarsInline);
		}

		// Token: 0x06004BF5 RID: 19445 RVA: 0x002001BC File Offset: 0x001FE3BC
		public override void OnBeginDrag(PointerEventData eventData)
		{
			this.gridController.UpdateDraggableOrgAreas(this.org);
			base.OnBeginDrag(eventData);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		}

		// Token: 0x06004BF6 RID: 19446 RVA: 0x002001E2 File Offset: 0x001FE3E2
		public override void OnEndDrag(PointerEventData eventData)
		{
			this.gridController.ResetDraggableOrgAreas();
			base.OnEndDrag(eventData);
		}

		// Token: 0x04002DCD RID: 11725
		public Image orgIcon;

		// Token: 0x04002DCE RID: 11726
		public TMP_Text orgName;

		// Token: 0x04002DCF RID: 11727
		public TMP_Text orgDescription;

		// Token: 0x04002DD0 RID: 11728
		public TMP_Text orgTier;

		// Token: 0x04002DD1 RID: 11729
		public TooltipTrigger orgTooltip;

		// Token: 0x04002DD2 RID: 11730
		public OrganizerOrgListItem.OrgStatus orgStatus;

		// Token: 0x04002DD3 RID: 11731
		public TIOrgState org;

		// Token: 0x04002DD4 RID: 11732
		public OrganizerCouncilorListItem parentDragContainer;

		// Token: 0x04002DD5 RID: 11733
		public CouncilGridController gridController;

		// Token: 0x02001033 RID: 4147
		public enum OrgStatus
		{
			// Token: 0x04006137 RID: 24887
			ASSIGNED,
			// Token: 0x04006138 RID: 24888
			UNASSIGNED,
			// Token: 0x04006139 RID: 24889
			AVAILABLE
		}
	}
}
