using System;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200042A RID: 1066
internal class TransferOfficerListItemController : MonoBehaviour
{
	// Token: 0x17000327 RID: 807
	// (get) Token: 0x0600160E RID: 5646 RVA: 0x00070A7E File Offset: 0x0006EC7E
	// (set) Token: 0x0600160F RID: 5647 RVA: 0x00070A86 File Offset: 0x0006EC86
	public TIOfficerState officer { get; private set; }

	// Token: 0x06001610 RID: 5648 RVA: 0x00070A90 File Offset: 0x0006EC90
	private string OfficerTip(TIOfficerState officer, int rankToShow, OfficerCarrierState otherAsset)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (otherAsset != null && otherAsset.GetState().isSpaceShipState && !officer.CanTransferOfficer(officer.OfficerCarrier, otherAsset, false, false, 0))
		{
			StringBuilder stringBuilder2 = stringBuilder;
			TIOfficerTemplate template = officer.template;
			TISpaceShipState ship = officer.ship;
			stringBuilder2.AppendLine(template.FullDescriptionAtRank(rankToShow, (ship != null) ? ship.hull : null, true, (from x in officer.OfficerAllowedForShipFail(otherAsset.GetState().ref_ship, false, 0)
				select x.requirement).ToList<OfficerRequirementType>()));
		}
		else
		{
			StringBuilder stringBuilder3 = stringBuilder;
			TIOfficerTemplate template2 = officer.template;
			TISpaceShipState ship2 = officer.ship;
			stringBuilder3.AppendLine(template2.FullDescriptionAtRank(rankToShow, (ship2 != null) ? ship2.hull : null, true, null));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001611 RID: 5649 RVA: 0x00070B5C File Offset: 0x0006ED5C
	public void SetListItem(TIOfficerState officer, OperationCanvasController controller, bool giver, bool initialHide, OfficerCarrierState asset)
	{
		this.officer = officer;
		this.controller = controller;
		this.giver = giver;
		GameControl.assetLoader.LoadAssetForImageAssignment(officer.GetIconPath(), this.officerIcon);
		this.officerName.SetText(officer.displayName);
		int rankToShow = officer.rank;
		if (initialHide)
		{
			base.gameObject.SetActive(false);
			this.officerDescription.SetText(new StringBuilder(TIOfficerState.RankStarsInline(rankToShow)).Append(officer.template.displayName));
		}
		else
		{
			base.gameObject.SetActive(true);
		}
		this.officerEffects.SetDelegate("BodyText", () => this.OfficerTip(officer, rankToShow, giver ? controller.selectedOfficerReceiver : controller.selectedOfficerGiver));
		this.officerDescription.SetText(new StringBuilder(TIOfficerState.RankStarsInline(rankToShow)).Append(officer.template.displayName));
		this.Colorize(Color.white);
	}

	// Token: 0x06001612 RID: 5650 RVA: 0x00070C96 File Offset: 0x0006EE96
	public void OnOfficerButtonPressed()
	{
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
		this.controller.ProposeOfficerTransfer(this.officer, this.giver);
	}

	// Token: 0x06001613 RID: 5651 RVA: 0x00070CBB File Offset: 0x0006EEBB
	public void Colorize(Color color)
	{
		this.buttonBackground.color = color;
	}

	// Token: 0x04001436 RID: 5174
	public Image officerIcon;

	// Token: 0x04001437 RID: 5175
	public TMP_Text officerName;

	// Token: 0x04001438 RID: 5176
	public TMP_Text officerDescription;

	// Token: 0x04001439 RID: 5177
	public TooltipTrigger officerEffects;

	// Token: 0x0400143A RID: 5178
	public Button transferOfficerButton;

	// Token: 0x0400143B RID: 5179
	public Image buttonBackground;

	// Token: 0x0400143D RID: 5181
	private bool giver;

	// Token: 0x0400143E RID: 5182
	private OperationCanvasController controller;
}
