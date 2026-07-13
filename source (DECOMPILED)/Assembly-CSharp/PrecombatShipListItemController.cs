using System;
using ModelShark;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200042E RID: 1070
public class PrecombatShipListItemController : MonoBehaviour
{
	// Token: 0x17000329 RID: 809
	// (get) Token: 0x06001631 RID: 5681 RVA: 0x000713F2 File Offset: 0x0006F5F2
	// (set) Token: 0x06001632 RID: 5682 RVA: 0x000713FA File Offset: 0x0006F5FA
	public TIDataClass gameState { get; private set; }

	// Token: 0x06001633 RID: 5683 RVA: 0x00071404 File Offset: 0x0006F604
	public void SetListItem(TIDataClass item)
	{
		this.gameState = item;
		TISpaceShipState ship = item as TISpaceShipState;
		if (ship != null)
		{
			this.shipName.SetText(ship.NameWithDamageIcons());
			CombatantListItemController.SetNoseImage(ship, this.nose);
			CombatantListItemController.SetMidImage(ship, this.hull);
			CombatantListItemController.SetTailImage(ship, this.tail);
			this.nose.enabled = true;
			this.tail.enabled = true;
			this.hull.enabled = true;
			this.shipName.enabled = true;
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
			this.tooltip.enabled = true;
			this.tooltip.SetDelegate("BodyText", () => ship.template.quickSummary(ship.isAlien && !GameControl.control.activePlayer.finishedProjectNames.Contains("Project_TheirWarships"), ship, false, false, false));
			return;
		}
		TIHabState hab = item as TIHabState;
		if (hab != null)
		{
			this.tooltip.enabled = true;
			this.tooltip.SetDelegate("BodyText", () => hab.GetLocalizedHabModuleList());
			if (hab != null)
			{
				this.shipName.SetText(hab.GetDisplayName(GameControl.control.activePlayer));
				this.shipName.enabled = true;
				this.radiators.enabled = true;
				this.drive.enabled = false;
				this.nose.enabled = false;
				this.tail.enabled = false;
				this.hull.enabled = false;
				CombatantListItemController.SetHabImage(hab, this.radiators);
				return;
			}
		}
		else
		{
			TISpaceShipTemplate fighter = item as TISpaceShipTemplate;
			if (fighter != null)
			{
				CombatantListItemController.SetNoseImage(fighter, this.nose);
				CombatantListItemController.SetMidImage(fighter, this.hull);
				CombatantListItemController.SetTailImage(fighter, this.tail);
				this.shipName.SetText(Loc.T("UI.Precombat.SquadronName2", new object[] { fighter.displayName }));
				this.nose.enabled = true;
				this.tail.enabled = true;
				this.hull.enabled = true;
				this.radiators.enabled = false;
				this.drive.enabled = false;
				this.shipName.enabled = true;
				this.tooltip.enabled = true;
				this.tooltip.SetDelegate("BodyText", () => fighter.quickSummary(true, null, false, true, false));
			}
		}
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x000716F4 File Offset: 0x0006F8F4
	public void SetListItemShading(bool shade)
	{
		if (this.nose.enabled)
		{
			this.nose.color = (shade ? new Color(1f, 1f, 1f, 0.25f) : Color.white);
		}
		if (this.hull.enabled)
		{
			this.hull.color = (shade ? new Color(1f, 1f, 1f, 0.25f) : Color.white);
		}
		if (this.tail.enabled)
		{
			this.tail.color = (shade ? new Color(1f, 1f, 1f, 0.25f) : Color.white);
		}
		if (this.drive.enabled)
		{
			this.drive.color = (shade ? new Color(1f, 1f, 1f, 0.25f) : Color.white);
		}
		if (this.radiators.enabled)
		{
			this.radiators.color = (shade ? new Color(1f, 1f, 1f, 0.25f) : Color.white);
		}
		if (this.shipName.enabled)
		{
			this.shipName.color = (shade ? TIUtilities.UITextColorTransluscent : TIUtilities.UITextColor);
		}
	}

	// Token: 0x04001456 RID: 5206
	public Image nose;

	// Token: 0x04001457 RID: 5207
	public Image hull;

	// Token: 0x04001458 RID: 5208
	public Image tail;

	// Token: 0x04001459 RID: 5209
	public Image radiators;

	// Token: 0x0400145A RID: 5210
	public Image drive;

	// Token: 0x0400145B RID: 5211
	public TMP_Text shipName;

	// Token: 0x0400145C RID: 5212
	public TooltipTrigger tooltip;
}
