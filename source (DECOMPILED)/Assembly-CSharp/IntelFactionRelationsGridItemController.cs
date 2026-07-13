using System;
using System.Collections.Generic;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000425 RID: 1061
public class IntelFactionRelationsGridItemController : MonoBehaviour
{
	// Token: 0x06001604 RID: 5636 RVA: 0x000703EC File Offset: 0x0006E5EC
	public void SetListItem(TIFactionState primaryFactioninUI, TIFactionState judgedFaction)
	{
		this.factionIcon.sprite = judgedFaction.factionIcon64UI;
		this.primaryFactioninUI = primaryFactioninUI;
		this.judgedFaction = judgedFaction;
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		if (primaryFactioninUI.HasTruce(judgedFaction, false))
		{
			text = stringBuilder.Append(", ").Append(Loc.T("UI.Notifications.Diplomacy.Truce")).ToString();
			this.cancelTreatyButtonObject.SetActive(false);
		}
		else if (primaryFactioninUI.HasNAP(judgedFaction, false))
		{
			text = stringBuilder.Append(", ").Append(Loc.T("UI.Notifications.Diplomacy.NAP")).ToString();
			if (primaryFactioninUI.intelSharingFactions.Contains(judgedFaction))
			{
				text = stringBuilder.Append(", ").Append(Loc.T("UI.Notifications.Diplomacy.IntelSharing")).ToString();
				this.cancelTreatyButtonTip.SetDelegate("BodyText", () => Loc.T("UI.Intel.Faction.Relations.CancelTreaty_Intel"));
				this.cancelTreatyButtonObject.SetActive(GameControl.control.activePlayer == judgedFaction);
			}
			else
			{
				this.cancelTreatyButtonTip.SetDelegate("BodyText", () => Loc.T("UI.Intel.Faction.Relations.CancelTreaty_NAP"));
				this.cancelTreatyButtonObject.SetActive(GameControl.control.activePlayer == judgedFaction && !primaryFactioninUI.permanentAlly(judgedFaction));
			}
		}
		else
		{
			this.cancelTreatyButtonObject.SetActive(false);
		}
		stringBuilder.Clear();
		if (primaryFactioninUI.permanentAlly(judgedFaction))
		{
			this.attitudeDescription.SetText(stringBuilder.Append(Loc.T("UI.Intel.FactionLove")).Append(text));
		}
		else if (primaryFactioninUI.FindGoals(GoalType.WarOnFaction, primaryFactioninUI, judgedFaction, TIFactionState.GoalFilter.none, true).Count > 0)
		{
			this.attitudeDescription.SetText(stringBuilder.Append(Loc.T("UI.Intel.FactionWar")).Append(text));
		}
		else if (primaryFactioninUI.GetFactionHate(judgedFaction) <= 0f)
		{
			this.attitudeDescription.SetText(stringBuilder.Append(Loc.T("UI.Intel.FactionHate0")).Append(text));
		}
		else
		{
			this.attitudeDescription.SetText(stringBuilder.Append(Loc.T("UI.Intel.FactionHate10")).Append(text));
		}
		if (TIGlobalConfig.globalConfig.debug_showHateValues)
		{
			TMP_Text tmp_Text = this.attitudeDescription;
			tmp_Text.text = tmp_Text.text + " (" + primaryFactioninUI.GetFactionHate(judgedFaction).ToString() + " hate)";
		}
	}

	// Token: 0x06001605 RID: 5637 RVA: 0x00070668 File Offset: 0x0006E868
	public void OnClickCancelTreaty()
	{
		if (GameControl.control.activePlayer.intelSharingFactions.Contains(this.primaryFactioninUI))
		{
			GameControl.control.activePlayer.playerControl.StartAction(new BreakPactAction(GameControl.control.activePlayer, this.primaryFactioninUI, new List<TradeOffer.TreatyType> { TradeOffer.TreatyType.Intel }));
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
		}
		else
		{
			GameControl.control.activePlayer.playerControl.StartAction(new BreakPactAction(GameControl.control.activePlayer, this.primaryFactioninUI, new List<TradeOffer.TreatyType> { TradeOffer.TreatyType.NAP }));
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
		}
		this.SetListItem(this.primaryFactioninUI, this.judgedFaction);
	}

	// Token: 0x04001408 RID: 5128
	private TIFactionState primaryFactioninUI;

	// Token: 0x04001409 RID: 5129
	private TIFactionState judgedFaction;

	// Token: 0x0400140A RID: 5130
	public Image factionIcon;

	// Token: 0x0400140B RID: 5131
	public TMP_Text attitudeDescription;

	// Token: 0x0400140C RID: 5132
	public GameObject cancelTreatyButtonObject;

	// Token: 0x0400140D RID: 5133
	public TooltipTrigger cancelTreatyButtonTip;
}
