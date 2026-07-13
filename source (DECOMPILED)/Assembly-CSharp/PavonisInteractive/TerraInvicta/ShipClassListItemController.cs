using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200084B RID: 2123
	public class ShipClassListItemController : MonoBehaviour
	{
		// Token: 0x06004DD4 RID: 19924 RVA: 0x00216AF7 File Offset: 0x00214CF7
		public void Init(FleetsScreenController controller, TISpaceShipTemplate shipDesign)
		{
			this.controller = controller;
			this.shipDesign = shipDesign;
			this.buildButtonText.SetText(Loc.T("UI.Fleets.Build"));
			this.upgradeButtonText.SetText(Loc.T("UI.Fleets.Upgrade"));
		}

		// Token: 0x06004DD5 RID: 19925 RVA: 0x00216B34 File Offset: 0x00214D34
		public void UpdateListItem()
		{
			this.className.SetText(this.shipDesign.className);
			this.hullName.SetText(this.shipDesign.hullTemplate.displayName);
			this.role.SetText(this.shipDesign.roleStr);
			this.mass.SetText(Loc.T("UI.Fleets.Tons", new object[] { this.shipDesign.wetMass_tons.ToString("N0") }));
			this.acceleration.SetText(FleetsScreenController.dualAccelerationStr(this.shipDesign));
			float num = this.shipDesign.baseCruiseDeltaV_kps(false);
			this.DV.SetText(Loc.T("UI.Fleets.SingleDV", new object[] { num.ToString(TIUtilities.DecimalPlaces((double)num, 7, 0)) }));
			int num2 = GameControl.control.activePlayer.nShipyardQueues.Values.SelectMany<List<ShipConstructionQueueItem>, ShipConstructionQueueItem>((List<ShipConstructionQueueItem> x) => x).Count<ShipConstructionQueueItem>((ShipConstructionQueueItem x) => x.shipDesign.dataName == this.shipDesign.dataName);
			if (num2 > 0)
			{
				this.numberInService.SetText(Loc.T("UI.Fleets.NIS", new object[]
				{
					GameControl.control.activePlayer.ships.Count<TISpaceShipState>((TISpaceShipState x) => x.templateName == this.shipDesign.dataName).ToString("N0"),
					TIUtilities.YellowLine(num2.ToString("N0"))
				}));
			}
			else
			{
				this.numberInService.SetText(GameControl.control.activePlayer.ships.Count<TISpaceShipState>((TISpaceShipState x) => x.templateName == this.shipDesign.dataName).ToString("N0"));
			}
			this.buildCost.SetText(this.shipDesign.spaceResourceConstructionCost(false, null, true, false, false).GetString("Relevant", false, false, false, 7, false, false, GameControl.control.activePlayer, false, FactionResource.None));
			this.combatValue.SetText(this.shipDesign.TemplateSpaceCombatValue(false, -1f, 1f, false).ToString("N0"));
			this.assaultValue.SetText(this.shipDesign.AssaultCombatValue(false).ToString("N0"));
			this.obsoleteToggle.SetIsOnWithoutNotify(this.shipDesign.designingFaction.obsoleteShipDesigns.Contains(this.shipDesign.dataName));
			if (this.obsoleteToggle.isOn)
			{
				this.obsoleteIcon.sprite = this.obsolete_on;
			}
			else
			{
				this.obsoleteIcon.sprite = this.obsolete_off;
			}
			this.DeleteClassButton.interactable = this.shipDesign.CanDeleteDesign;
			CombatantListItemController.SetNoseImage(this.shipDesign, this.nose);
			CombatantListItemController.SetMidImage(this.shipDesign, this.hull);
			CombatantListItemController.SetTailImage(this.shipDesign, this.tail);
			CombatantListItemController.SetRadiatorImage(this.shipDesign, this.radiator);
			CombatantListItemController.SetDriveImage(this.shipDesign, this.drive);
		}

		// Token: 0x06004DD6 RID: 19926 RVA: 0x00216E47 File Offset: 0x00215047
		public void OnDesignClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.controller.OnDesignShipButtonClicked();
			this.controller.ShowDesignerTutorial();
			this.controller.LoadExistingShipTemplate(this.shipDesign);
		}

		// Token: 0x06004DD7 RID: 19927 RVA: 0x00216E7C File Offset: 0x0021507C
		public void OnObsoleteDesignClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			SpaceObjectSelection.BlockSelectionFrame();
			GameControl.control.activePlayer.playerControl.StartAction(new ToggleObsoleteShipDesignAction(GameControl.control.activePlayer, this.shipDesign.dataName));
			if (this.obsoleteToggle.isOn)
			{
				this.obsoleteIcon.sprite = this.obsolete_on;
			}
			else
			{
				this.obsoleteIcon.sprite = this.obsolete_off;
			}
			if (this.controller.classListHideObsoleteToggle.isOn)
			{
				this.controller.UpdateShipClassListScreen();
			}
		}

		// Token: 0x06004DD8 RID: 19928 RVA: 0x00216F18 File Offset: 0x00215118
		public void OnDeleteClassClicked()
		{
			if (this.shipDesign.CanDeleteDesign)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
				SpaceObjectSelection.BlockSelectionFrame();
				GameControl.control.activePlayer.playerControl.StartAction(new DeleteShipDesignAction(GameControl.control.activePlayer, this.shipDesign));
				this.controller.UpdateShipClassListScreen();
			}
		}

		// Token: 0x06004DD9 RID: 19929 RVA: 0x00216F77 File Offset: 0x00215177
		public void OnBuildClassClicked()
		{
			this.controller.shipClassListCanvas.enabled = false;
			this.controller.OpenConstructionManager();
			this.controller.UpdateConstructionManager(this.shipDesign);
		}

		// Token: 0x04003145 RID: 12613
		private FleetsScreenController controller;

		// Token: 0x04003146 RID: 12614
		public TMP_Text className;

		// Token: 0x04003147 RID: 12615
		public TMP_Text hullName;

		// Token: 0x04003148 RID: 12616
		private TISpaceShipTemplate shipDesign;

		// Token: 0x04003149 RID: 12617
		public TMP_Text role;

		// Token: 0x0400314A RID: 12618
		public TMP_Text mass;

		// Token: 0x0400314B RID: 12619
		public TMP_Text acceleration;

		// Token: 0x0400314C RID: 12620
		public TMP_Text DV;

		// Token: 0x0400314D RID: 12621
		public TMP_Text buildCost;

		// Token: 0x0400314E RID: 12622
		public TMP_Text combatValue;

		// Token: 0x0400314F RID: 12623
		public TMP_Text assaultValue;

		// Token: 0x04003150 RID: 12624
		public TMP_Text numberInService;

		// Token: 0x04003151 RID: 12625
		public Button DeleteClassButton;

		// Token: 0x04003152 RID: 12626
		public TMP_Text buildButtonText;

		// Token: 0x04003153 RID: 12627
		public TMP_Text upgradeButtonText;

		// Token: 0x04003154 RID: 12628
		public Toggle obsoleteToggle;

		// Token: 0x04003155 RID: 12629
		public Image obsoleteIcon;

		// Token: 0x04003156 RID: 12630
		public Sprite obsolete_on;

		// Token: 0x04003157 RID: 12631
		public Sprite obsolete_off;

		// Token: 0x04003158 RID: 12632
		public Image nose;

		// Token: 0x04003159 RID: 12633
		public Image hull;

		// Token: 0x0400315A RID: 12634
		public Image tail;

		// Token: 0x0400315B RID: 12635
		public Image radiator;

		// Token: 0x0400315C RID: 12636
		public Image drive;

		// Token: 0x0400315D RID: 12637
		public GameObject altBackgroundObject;
	}
}
