using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008CB RID: 2251
	public class FleetsInOrbitListItemController : MonoBehaviour
	{
		// Token: 0x0600561F RID: 22047 RVA: 0x00274FFC File Offset: 0x002731FC
		public void UpdateListItem(TISpaceFleetState fleet, TINaturalSpaceObjectState viewedObject, bool victoryConditionTargetFleet)
		{
			this.fleet = fleet;
			StringBuilder stringBuilder = new StringBuilder(fleet.GetDisplayName(GameControl.control.activePlayer));
			if (fleet.dockedAtStation)
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.pathInlineHabStationIcon);
			}
			else if (fleet.landedAtBase)
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.pathInlineHabBaseIcon);
			}
			else if (fleet.landedInOutback)
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.ruggedRegionInlineSpritePath);
			}
			else if (fleet.inTransfer)
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.pathInlineEscapeVelocityIcon);
			}
			if (victoryConditionTargetFleet)
			{
				stringBuilder.Append(TIGlobalConfig.globalConfig.victoryItemInlineSpritePath);
			}
			this.fleetName.SetText(stringBuilder.ToString());
			this.smallShips.SetText(fleet.smallShips.Count.ToString());
			this.mediumShips.SetText(fleet.mediumShips.Count.ToString());
			this.largeShips.SetText(fleet.largeShips.Count.ToString());
			this.factionIcon.sprite = fleet.faction.factionIcon64;
			if (fleet.inTransfer)
			{
				this.orbitAltitude.SetText(Loc.T("UI.Space.InTransit"));
			}
			else if (fleet.ref_naturalSpaceObject == viewedObject)
			{
				this.orbitAltitude.SetText(Loc.T("UI.Space.Distkm", new object[] { fleet.altitude_km.ToString("N0") }));
			}
			else
			{
				this.orbitAltitude.SetText(fleet.ref_naturalSpaceObject.displayName);
			}
			this.DV_kps.SetText(fleet.currentDeltaV_kps.ToString("N0"));
			if (fleet.CurrentOperations().Count > 0)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(fleet.CurrentOperations()[0].operation.GetOperationIconImagePath_Off(), this.operation);
				this.operation.enabled = true;
			}
			else
			{
				this.operation.enabled = false;
			}
			this.tip.SetDelegate("BodyText", () => fleet.FleetQuickDescription(GameControl.control.activePlayer));
		}

		// Token: 0x06005620 RID: 22048 RVA: 0x00275285 File Offset: 0x00273485
		public void OnFleetButtonPressed()
		{
			SoundEffectController.PlaySelectSound(this.fleet);
			TIUtilities.GotoGameState(this.fleet, false, true, true, true, false, -1f);
		}

		// Token: 0x04003D1E RID: 15646
		private TISpaceFleetState fleet;

		// Token: 0x04003D1F RID: 15647
		public Image factionIcon;

		// Token: 0x04003D20 RID: 15648
		public TMP_Text fleetName;

		// Token: 0x04003D21 RID: 15649
		public TMP_Text smallShips;

		// Token: 0x04003D22 RID: 15650
		public TMP_Text mediumShips;

		// Token: 0x04003D23 RID: 15651
		public TMP_Text largeShips;

		// Token: 0x04003D24 RID: 15652
		public TMP_Text orbitAltitude;

		// Token: 0x04003D25 RID: 15653
		public TMP_Text DV_kps;

		// Token: 0x04003D26 RID: 15654
		public Image operation;

		// Token: 0x04003D27 RID: 15655
		public TooltipTrigger tip;
	}
}
