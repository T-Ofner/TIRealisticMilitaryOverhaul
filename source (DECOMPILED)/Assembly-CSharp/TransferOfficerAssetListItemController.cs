using System;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000429 RID: 1065
internal class TransferOfficerAssetListItemController : MonoBehaviour
{
	// Token: 0x17000326 RID: 806
	// (get) Token: 0x06001607 RID: 5639 RVA: 0x0007072F File Offset: 0x0006E92F
	// (set) Token: 0x06001608 RID: 5640 RVA: 0x00070737 File Offset: 0x0006E937
	public OfficerCarrierState state { get; private set; }

	// Token: 0x06001609 RID: 5641 RVA: 0x00070740 File Offset: 0x0006E940
	private string OfficerTip(OfficerCarrierState state)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (TIOfficerState tiofficerState in from x in state.GetOfficers()
			orderby x.template.sortOrder
			select x)
		{
			stringBuilder.AppendLine(tiofficerState.DisplayNameAndJob);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x000707C4 File Offset: 0x0006E9C4
	public void SetListItem(OfficerCarrierState state, bool giver, OperationCanvasController controller)
	{
		if (this.selectedAssetButtonDefaultSprite == null)
		{
			this.selectedAssetButtonDefaultSprite = this.selectAssetButton.image.sprite;
		}
		this.giver = giver;
		this.state = state;
		this.controller = controller;
		if (state.GetState().isHabState)
		{
			TIHabState ref_hab = state.GetState().ref_hab;
			this.assetName.SetText(ref_hab.displayName);
			this.assetDescription.SetText(ref_hab.description);
			this.fleetIcon.gameObject.SetActive(false);
		}
		else
		{
			TISpaceShipState ship = state.GetState().ref_ship;
			this.assetName.SetText(ship.NameWithDamageIcons());
			this.assetDescription.SetText(ship.template.fullClassName);
			this.fleetIcon.SetGridItem_Alt(ship, () => ship.template.quickSummary(false, ship, false, true, true), true);
			this.fleetIcon.gameObject.SetActive(true);
		}
		int count = state.GetOfficers().Count;
		for (int i = 0; i < 12; i++)
		{
			if (count > i)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(state.GetOfficers()[i].GetIconPath(), this.officerIcons[i]);
				this.officerIcons[i].gameObject.SetActive(true);
			}
			else
			{
				this.officerIcons[i].gameObject.SetActive(false);
			}
		}
		this.officerListTip.SetDelegate("BodyText", () => this.OfficerTip(state));
		this.HighlightButtonAfterSelection();
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x00070994 File Offset: 0x0006EB94
	public void OnShipClicked()
	{
		if (this.giver)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.SetSelectedGiver(this.state);
			return;
		}
		AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
		this.controller.SetSelectedReciever(this.state);
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x000709E4 File Offset: 0x0006EBE4
	public void HighlightButtonAfterSelection()
	{
		if (this.giver)
		{
			this.selectAssetButton.image.sprite = ((this.state == this.controller.selectedOfficerGiver) ? this.selectAssetButton.spriteState.highlightedSprite : this.selectedAssetButtonDefaultSprite);
			return;
		}
		this.selectAssetButton.image.sprite = ((this.state == this.controller.selectedOfficerReceiver) ? this.selectAssetButton.spriteState.highlightedSprite : this.selectedAssetButtonDefaultSprite);
	}

	// Token: 0x0400142C RID: 5164
	public TMP_Text assetName;

	// Token: 0x0400142D RID: 5165
	public TMP_Text assetDescription;

	// Token: 0x0400142E RID: 5166
	public TooltipTrigger officerListTip;

	// Token: 0x0400142F RID: 5167
	public Image[] officerIcons;

	// Token: 0x04001430 RID: 5168
	public Button selectAssetButton;

	// Token: 0x04001431 RID: 5169
	private Sprite selectedAssetButtonDefaultSprite;

	// Token: 0x04001433 RID: 5171
	private OperationCanvasController controller;

	// Token: 0x04001434 RID: 5172
	private bool giver;

	// Token: 0x04001435 RID: 5173
	public FleetShipGridItemController fleetIcon;
}
