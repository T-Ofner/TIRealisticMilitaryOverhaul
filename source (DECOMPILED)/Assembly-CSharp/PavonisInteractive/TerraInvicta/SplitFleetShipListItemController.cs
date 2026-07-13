using System;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using TMPro;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008AC RID: 2220
	public class SplitFleetShipListItemController : MonoBehaviour
	{
		// Token: 0x0600547E RID: 21630 RVA: 0x002655E0 File Offset: 0x002637E0
		public void SetListItem(OperationCanvasController controller, TISpaceShipState ship, bool originFleet, bool includeScuttleCost = false)
		{
			this.shipName.SetText(Loc.T("UI.Operations.ShipItem", new object[]
			{
				ship.NameWithDamageIcons(),
				ship.template.fullClassName
			}));
			this.controller = controller;
			this.originFleetItem = originFleet;
			this.ship = ship;
			this.tooltip.SetDelegate("BodyText", () => this.GetTooltip(ship));
			if (includeScuttleCost)
			{
				this.shipDataLineItem.SetActive(false);
				TIResourcesCost tiresourcesCost = ship.ScuttleCost();
				if (tiresourcesCost.anyDebit || tiresourcesCost.anyCredit)
				{
					if (!ship.fleet.dockedOrLanded)
					{
						this.scuttleCost.SetText(new StringBuilder("-").Append(tiresourcesCost.ToString("Relevant", false, false, null, false, FactionResource.None)));
					}
					else
					{
						this.scuttleCost.SetText(tiresourcesCost.ToString("Relevant", false, false, null, false, FactionResource.None));
					}
				}
				else
				{
					this.scuttleCost.SetText(string.Empty);
				}
				this.singleTextLineItem.SetActive(true);
				return;
			}
			this.singleTextLineItem.SetActive(false);
			this.combatScore.SetText(ship.SpaceCombatValue(false, 0f).ToString("N0"));
			this.assaultScore.SetText(ship.AssaultCombatValue(false).ToString("N0"));
			this.acceleration.SetText(FleetsScreenController.dualAccelerationStr(ship));
			this.DV.SetText(Loc.T("UI.Fleets.DVValue", new object[]
			{
				TIUtilities.FormatBigOrSmallNumber(ship.currentDeltaV_kps, 1, 7, 0, false, false),
				TIUtilities.FormatBigOrSmallNumber(ship.currentMaxDeltaV_kps, 1, 7, 0, false, false)
			}));
			this.shipDataLineItem.SetActive(true);
		}

		// Token: 0x0600547F RID: 21631 RVA: 0x002657E0 File Offset: 0x002639E0
		public void OnClicked()
		{
			SpaceObjectSelection.BlockSelectionFrame();
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverActionIcon", false, false);
			this.tooltip.ForceHideTooltip();
			this.controller.SwapItem(this.ship, this.originFleetItem);
		}

		// Token: 0x06005480 RID: 21632 RVA: 0x00265815 File Offset: 0x00263A15
		public string GetTooltip(TISpaceShipState ship)
		{
			return ship.template.quickSummary(true, ship, false, false, true);
		}

		// Token: 0x04003A9B RID: 15003
		private OperationCanvasController controller;

		// Token: 0x04003A9C RID: 15004
		public TMP_Text shipName;

		// Token: 0x04003A9D RID: 15005
		public TMP_Text scuttleCost;

		// Token: 0x04003A9E RID: 15006
		private TISpaceShipState ship;

		// Token: 0x04003A9F RID: 15007
		private bool originFleetItem;

		// Token: 0x04003AA0 RID: 15008
		public GameObject singleTextLineItem;

		// Token: 0x04003AA1 RID: 15009
		public GameObject shipDataLineItem;

		// Token: 0x04003AA2 RID: 15010
		public TMP_Text combatScore;

		// Token: 0x04003AA3 RID: 15011
		public TMP_Text assaultScore;

		// Token: 0x04003AA4 RID: 15012
		public TMP_Text acceleration;

		// Token: 0x04003AA5 RID: 15013
		public TMP_Text DV;

		// Token: 0x04003AA6 RID: 15014
		public TooltipTrigger tooltip;
	}
}
