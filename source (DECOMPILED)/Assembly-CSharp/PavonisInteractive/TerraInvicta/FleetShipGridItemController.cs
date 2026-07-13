using System;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008CA RID: 2250
	public class FleetShipGridItemController : MonoBehaviour
	{
		// Token: 0x0600561A RID: 22042 RVA: 0x00274D58 File Offset: 0x00272F58
		public string BuildShipTooltip(TISpaceShipState ship)
		{
			return ship.GetDisplayName(GameControl.control.activePlayer);
		}

		// Token: 0x0600561B RID: 22043 RVA: 0x00274D6C File Offset: 0x00272F6C
		public void SetGridItem(TISpaceShipState ship, TISpaceFleetState fleet, bool enableTip = true)
		{
			this.shipState = ship;
			if (ship == null)
			{
				this.theresMoreText.SetText(Loc.T("UI.Space.Fleet.MoreShips", new object[] { fleet.ships.Count - 14 }));
				this.theresMoreText.enabled = true;
				this.tooltip.enabled = false;
				return;
			}
			CombatantListItemController.SetNoseImage(ship, this.nose);
			CombatantListItemController.SetMidImage(ship, this.hull);
			CombatantListItemController.SetTailImage(ship, this.tail);
			if (ship.isAlien)
			{
				this.radiators.enabled = false;
				this.drive.enabled = false;
			}
			else
			{
				CombatantListItemController.SetRadiatorImage(ship, this.radiators);
				CombatantListItemController.SetDriveImage(ship, this.drive);
				this.radiators.enabled = true;
				this.drive.enabled = true;
			}
			bool hideDistance = ship.isAlien && TISpaceObjectState.ExactDistanceBetweenTwoSpaceObjects_m(GameStateManager.Sol(), ship.fleet) > 149597870700.0 * (double)(1.02f + TIEffectsState.SumEffectsModifiers(Context.OuterExplorationRange_AU, GameControl.control.activePlayer, 1.02f, null));
			this.tooltip.SetDelegate("BodyText", () => ship.template.quickSummary(ship.isAlien && !GameControl.control.activePlayer.finishedProjectNames.Contains("Project_TheirWarships"), ship, hideDistance, false, ship.faction == GameControl.control.activePlayer));
			this.tooltip.enabled = enableTip;
			this.theresMoreText.enabled = false;
		}

		// Token: 0x0600561C RID: 22044 RVA: 0x00274F0C File Offset: 0x0027310C
		public void SetGridItem_Alt(TISpaceShipState ship, ParameterizedTextField.BuildStringOnTooltipHover del, bool enableTip = true)
		{
			CombatantListItemController.SetNoseImage(ship, this.nose);
			CombatantListItemController.SetMidImage(ship, this.hull);
			CombatantListItemController.SetTailImage(ship, this.tail);
			if (ship.isAlien || ship.hull.simpleHull)
			{
				this.radiators.enabled = false;
				this.drive.enabled = false;
			}
			else
			{
				CombatantListItemController.SetRadiatorImage(ship, this.radiators);
				CombatantListItemController.SetDriveImage(ship, this.drive);
				this.radiators.enabled = true;
				this.drive.enabled = true;
			}
			this.tooltip.SetDelegate("BodyText", del);
			this.tooltip.enabled = enableTip;
		}

		// Token: 0x0600561D RID: 22045 RVA: 0x00274FB9 File Offset: 0x002731B9
		public void OnClickItem()
		{
			if (TIGameState.Valid(this.shipState))
			{
				SoundEffectController.PlaySelectSound(this.shipState.fleet);
				GameControl.eventManager.TriggerEvent(new ShipDetailRequested(this.shipState), null, Array.Empty<object>());
			}
		}

		// Token: 0x04003D16 RID: 15638
		public Image nose;

		// Token: 0x04003D17 RID: 15639
		public Image hull;

		// Token: 0x04003D18 RID: 15640
		public Image tail;

		// Token: 0x04003D19 RID: 15641
		public Image radiators;

		// Token: 0x04003D1A RID: 15642
		public Image drive;

		// Token: 0x04003D1B RID: 15643
		public TMP_Text theresMoreText;

		// Token: 0x04003D1C RID: 15644
		public TooltipTrigger tooltip;

		// Token: 0x04003D1D RID: 15645
		private TISpaceShipState shipState;
	}
}
