using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008C5 RID: 2245
	public class ReinforcementReorderListItemController : MonoBehaviour
	{
		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x060055EC RID: 21996 RVA: 0x002734DA File Offset: 0x002716DA
		// (set) Token: 0x060055ED RID: 21997 RVA: 0x002734E2 File Offset: 0x002716E2
		public TISpaceShipState ship { get; private set; }

		// Token: 0x060055EE RID: 21998 RVA: 0x002734EC File Offset: 0x002716EC
		public void SetListItem(TISpaceShipState ship, SpaceCombatCanvasController controller)
		{
			this.ship = ship;
			this.shipName.SetText(ship.NameWithDamageIcons());
			this.shipClass.SetText(ship.template.fullClassName);
			this.shipTip.SetDelegate("BodyText", () => ship.template.quickSummary(false, ship, false, true, true));
			this.fleetIcon.SetGridItem_Alt(ship, () => ship.template.quickSummary(false, ship, false, true, true), false);
			this.fleetIcon.gameObject.SetActive(true);
			this.controller = controller;
			this.SetReorderButtonsInteractable();
		}

		// Token: 0x060055EF RID: 21999 RVA: 0x0027359C File Offset: 0x0027179C
		public void SetReorderButtonsInteractable()
		{
			int num = this.controller.leftHandFleetController.reinforcements.IndexOf(this.ship);
			this.Up1StepButton.interactable = num > 0;
			this.UpAllStepsButton.interactable = num > 0;
			this.Down1StepButton.interactable = num + 1 < this.controller.leftHandFleetController.reinforcements.Count;
			this.DownAllStepsButton.interactable = num + 1 < this.controller.leftHandFleetController.reinforcements.Count;
		}

		// Token: 0x060055F0 RID: 22000 RVA: 0x0027362D File Offset: 0x0027182D
		public void OnPress_Up1StepButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.RepositionShipInReinforcements(this.ship, -1);
		}

		// Token: 0x060055F1 RID: 22001 RVA: 0x0027364D File Offset: 0x0027184D
		public void OnPress_UpAllStepsButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.RepositionShipInReinforcements(this.ship, -9999);
		}

		// Token: 0x060055F2 RID: 22002 RVA: 0x00273671 File Offset: 0x00271871
		public void OnPress_Down1StepButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.controller.RepositionShipInReinforcements(this.ship, 1);
		}

		// Token: 0x060055F3 RID: 22003 RVA: 0x00273691 File Offset: 0x00271891
		public void OnPress_DownAllStepsButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.controller.RepositionShipInReinforcements(this.ship, 9999);
		}

		// Token: 0x04003CDD RID: 15581
		public TMP_Text shipName;

		// Token: 0x04003CDE RID: 15582
		public TMP_Text shipClass;

		// Token: 0x04003CDF RID: 15583
		public TooltipTrigger shipTip;

		// Token: 0x04003CE1 RID: 15585
		public FleetShipGridItemController fleetIcon;

		// Token: 0x04003CE2 RID: 15586
		private SpaceCombatCanvasController controller;

		// Token: 0x04003CE3 RID: 15587
		public Button Up1StepButton;

		// Token: 0x04003CE4 RID: 15588
		public Button UpAllStepsButton;

		// Token: 0x04003CE5 RID: 15589
		public Button Down1StepButton;

		// Token: 0x04003CE6 RID: 15590
		public Button DownAllStepsButton;
	}
}
