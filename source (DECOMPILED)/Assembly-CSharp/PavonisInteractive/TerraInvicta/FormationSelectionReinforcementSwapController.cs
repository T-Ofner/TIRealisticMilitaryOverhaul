using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008C3 RID: 2243
	internal class FormationSelectionReinforcementSwapController : MonoBehaviour
	{
		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x060055E2 RID: 21986 RVA: 0x0027337C File Offset: 0x0027157C
		// (set) Token: 0x060055E3 RID: 21987 RVA: 0x00273384 File Offset: 0x00271584
		public TISpaceShipState ship { get; private set; }

		// Token: 0x060055E4 RID: 21988 RVA: 0x00273390 File Offset: 0x00271590
		public void SetListItem(TISpaceShipState ship, SpaceCombatCanvasController controller)
		{
			this.ship = ship;
			this.buttonDefaultSprite = this.button.image.sprite;
			this.shipName.SetText(ship.NameWithDamageIcons());
			this.shipClass.SetText(ship.template.fullClassName);
			this.shipTip.SetDelegate("BodyText", () => ship.template.quickSummary(false, ship, false, true, true));
			this.fleetIcon.SetGridItem_Alt(ship, () => ship.template.quickSummary(false, ship, false, true, true), false);
			this.fleetIcon.gameObject.SetActive(true);
			this.controller = controller;
		}

		// Token: 0x060055E5 RID: 21989 RVA: 0x0027344F File Offset: 0x0027164F
		public void SetButtonInteractable(bool setting)
		{
			this.button.interactable = setting;
		}

		// Token: 0x060055E6 RID: 21990 RVA: 0x0027345D File Offset: 0x0027165D
		public void OnButtonPressed()
		{
			this.controller.OnFormationSettingReinforcementShipSelected(this.ship);
		}

		// Token: 0x060055E7 RID: 21991 RVA: 0x00273470 File Offset: 0x00271670
		public void HighlightButtonAfterSelection(bool highlighted)
		{
			if (highlighted)
			{
				this.button.image.sprite = this.button.spriteState.highlightedSprite;
				return;
			}
			this.button.image.sprite = this.buttonDefaultSprite;
		}

		// Token: 0x04003CD5 RID: 15573
		public TMP_Text shipName;

		// Token: 0x04003CD6 RID: 15574
		public TMP_Text shipClass;

		// Token: 0x04003CD7 RID: 15575
		public Button button;

		// Token: 0x04003CD8 RID: 15576
		public TooltipTrigger shipTip;

		// Token: 0x04003CDA RID: 15578
		public FleetShipGridItemController fleetIcon;

		// Token: 0x04003CDB RID: 15579
		private Sprite buttonDefaultSprite;

		// Token: 0x04003CDC RID: 15580
		private SpaceCombatCanvasController controller;
	}
}
