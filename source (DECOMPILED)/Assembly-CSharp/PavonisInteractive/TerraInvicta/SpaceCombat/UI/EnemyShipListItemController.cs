using System;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.SpaceCombat.UI
{
	// Token: 0x020009FC RID: 2556
	public class EnemyShipListItemController : CombatantListItemController
	{
		// Token: 0x06006273 RID: 25203 RVA: 0x002DDEC1 File Offset: 0x002DC0C1
		public override void Init(SpaceCombatCanvasController masterController, CombatantController combatantController, int position)
		{
			GameControl.eventManager.RemoveListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.UpdateTargetDistance), null);
			base.Init(masterController, combatantController, position);
			this.primaryTargetImage.enabled = false;
			this.distanceToTargetTxt.enabled = false;
			base.UpdateListItem();
		}

		// Token: 0x06006274 RID: 25204 RVA: 0x002DDF04 File Offset: 0x002DC104
		public void OnListItemClicked()
		{
			AudioManager.PlayOneShot(base.combatantController.GetCombatantState().IsAlien() ? "event:/SFX/UI_SFX/trig_SFX_AlienFleetSelect" : "event:/SFX/UI_SFX/trig_SFX_OtherHumanFleetSelect", false, false);
			GameControl.eventManager.TriggerEvent(new CombatTargetedableStateSelected(base.combatantController.GetCombatantState(), false, false), null, Array.Empty<object>());
		}

		// Token: 0x06006275 RID: 25205 RVA: 0x002DDF58 File Offset: 0x002DC158
		public override void OnDoubleClick()
		{
			if (!GeneralControlsController.UIPlayerInTargetingMode)
			{
				this.spaceCombat.combatCamera.LookAtCombatant(base.combatantController);
			}
		}

		// Token: 0x06006276 RID: 25206 RVA: 0x002DDF78 File Offset: 0x002DC178
		public void OnPrimaryTargetSelected()
		{
			if (this.masterController.selectedFriendlyShip != null && this.masterController.selectedFriendlyShip.primaryTarget != null)
			{
				this.primaryTargetImage.enabled = this.masterController.selectedFriendlyShip.primaryTarget == base.combatantController;
				if (this.masterController.selectedFriendlyShip.primaryTarget == base.combatantController)
				{
					this.targetingCombatant = this.masterController.selectedFriendlyShip;
				}
			}
		}

		// Token: 0x06006277 RID: 25207 RVA: 0x002DE004 File Offset: 0x002DC204
		public void OnPlayerShipSelected()
		{
			if (!this._addedCombatSecondListener)
			{
				GameControl.eventManager.AddListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.UpdateTargetDistance), null, null, true, false);
				this._addedCombatSecondListener = true;
			}
			this.ShowTargetDistance();
		}

		// Token: 0x06006278 RID: 25208 RVA: 0x002DE035 File Offset: 0x002DC235
		public void OnShipSelectionCleared()
		{
			this.distanceToTargetTxt.enabled = false;
			GameControl.eventManager.RemoveListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.UpdateTargetDistance), null);
			this._addedCombatSecondListener = false;
		}

		// Token: 0x06006279 RID: 25209 RVA: 0x002DE064 File Offset: 0x002DC264
		private void UpdateTargetDistance(CombatSecond e)
		{
			if (this.masterController.selectedFriendlyShip == null || base.combatantController == null)
			{
				return;
			}
			this.distanceToTargetTxt.SetText(Loc.T("UI.Space.Distkm", new object[] { SpaceCombatManager.scale_to_km(Vector3.Distance(base.combatantController.position, this.masterController.selectedFriendlyShip.position)).ToString("F0") }));
		}

		// Token: 0x0600627A RID: 25210 RVA: 0x002DE0E4 File Offset: 0x002DC2E4
		private void ShowTargetDistance()
		{
			this.distanceToTargetTxt.enabled = true;
			this.distanceToTargetTxt.SetText(Loc.T("UI.Space.Distkm", new object[] { SpaceCombatManager.scale_to_km(Vector3.Distance(base.combatantController.position, this.masterController.selectedFriendlyShip.position)).ToString("F0") }));
		}

		// Token: 0x0600627B RID: 25211 RVA: 0x002DE14D File Offset: 0x002DC34D
		public void ClearPrimaryTarget()
		{
			if (this.primaryTargetImage != null)
			{
				this.primaryTargetImage.enabled = false;
			}
			this.targetingCombatant = null;
		}

		// Token: 0x0600627C RID: 25212 RVA: 0x002DE170 File Offset: 0x002DC370
		public override void OnDisable()
		{
			base.OnDisable();
			if (this._addedCombatSecondListener)
			{
				GameControl.eventManager.RemoveListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.UpdateTargetDistance), null);
				this._addedCombatSecondListener = false;
			}
		}

		// Token: 0x0600627D RID: 25213 RVA: 0x002DE19E File Offset: 0x002DC39E
		public override void OnDestroy()
		{
			base.OnDestroy();
			if (this._addedCombatSecondListener)
			{
				GameControl.eventManager.RemoveListener<CombatSecond>(new EventManager.EventDelegate<CombatSecond>(this.UpdateTargetDistance), null);
				this._addedCombatSecondListener = false;
			}
		}

		// Token: 0x04004531 RID: 17713
		public Image primaryTargetImage;

		// Token: 0x04004532 RID: 17714
		public TMP_Text distanceToTargetTxt;

		// Token: 0x04004533 RID: 17715
		private CombatantController targetingCombatant;

		// Token: 0x04004534 RID: 17716
		public const float ySize = 108f;

		// Token: 0x04004535 RID: 17717
		private bool _addedCombatSecondListener;
	}
}
