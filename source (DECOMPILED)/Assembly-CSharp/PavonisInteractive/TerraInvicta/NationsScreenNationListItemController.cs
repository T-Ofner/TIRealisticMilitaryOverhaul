using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000893 RID: 2195
	public class NationsScreenNationListItemController : MonoBehaviour
	{
		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x060052B1 RID: 21169 RVA: 0x0024B263 File Offset: 0x00249463
		private TIFactionState activePlayer
		{
			get
			{
				return this.controller.activePlayer;
			}
		}

		// Token: 0x060052B2 RID: 21170 RVA: 0x0024B270 File Offset: 0x00249470
		public void SetGameState(TIGameState targetState)
		{
			if (targetState == null)
			{
				this.nation = null;
				this.controlPoint = null;
				return;
			}
			this.controlPoint = targetState as TIControlPoint;
			if (this.controlPoint != null)
			{
				this.nation = this.controlPoint.nation;
				return;
			}
			this.nation = targetState as TINationState;
		}

		// Token: 0x060052B3 RID: 21171 RVA: 0x0024B2CD File Offset: 0x002494CD
		public void UpdateListItem()
		{
		}

		// Token: 0x060052B4 RID: 21172 RVA: 0x0024B2D0 File Offset: 0x002494D0
		public void UpdateNationItem(NationsScreenNationListItem_Data data)
		{
			this.nation = data.nation;
			this.controller = data.controller;
			this.nationName.SetText(data.nationName);
			this.nationFlag.sprite = this.nation.flag;
			if (this.nation.inFederation)
			{
				this.federationName.SetText(data.federationName);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.nation.federation.flagResource, this.federationFlag);
				this.federationObject.SetActive(true);
			}
			else
			{
				this.federationObject.SetActive(false);
			}
			for (int i = 0; i <= 5; i++)
			{
				if (i <= this.nation.maxControlPointIndex)
				{
					TIControlPoint ticontrolPoint = this.nation.GetControlPoint(i);
					this.CPImage[i].sprite = ticontrolPoint.GetIcon(true, false);
					this.CPImage[i].color = (ticontrolPoint.owned ? Color.white : this.nation.template.UIColor);
					this.CPImage[i].gameObject.SetActive(true);
					this.CPImage[i].enabled = true;
					this.CPCrackdownImage[i].SetActive(ticontrolPoint.benefitsDisabled);
					this.CPDefendedImage[i].SetActive(ticontrolPoint.defended);
				}
				else
				{
					this.CPImage[i].sprite = null;
					this.CPImage[i].enabled = false;
					this.CPImage[i].gameObject.SetActive(false);
					this.CPCrackdownImage[i].SetActive(false);
					this.CPDefendedImage[i].SetActive(false);
				}
			}
			if (data.mostPopularFactionForIcon != null)
			{
				this.mostPopularFactionIcon.sprite = data.mostPopularFactionForIcon.factionIcon64UI;
				this.mostPopularFactionIcon.enabled = true;
			}
			else
			{
				this.mostPopularFactionIcon.enabled = false;
			}
			this.mostPopularFactionValue.SetText(data.mostPopularFactionValue);
			this.myFactionIcon.sprite = this.activePlayer.factionIcon64UI;
			this.myFactionValue.SetText(data.myFactionValue);
			this.population.SetText(data.population);
			GameControl.assetLoader.LoadAssetForImageAssignment(this.nation.SustainabilityIcon(), this.sustainabilityIcon);
			this.sustainability.SetText(data.sustainability);
			this.investmentPoints.SetText(data.investmentPoints);
			this.government.SetText(data.government);
			this.education.SetText(data.education);
			this.inequality.SetText(data.inequality);
			this.cohesion.SetText(data.cohesion);
			this.unrest.SetText(data.unrest);
			this.funding.SetText(data.funding);
			this.research.SetText(data.research);
			this.boost.SetText(data.boost);
			this.missionControl.SetText(data.missionControl);
			GameControl.assetLoader.LoadAssetForImageAssignment(this.nation.atWar ? TemplateManager.global.pathWarIcon : TemplateManager.global.pathPeaceIcon, this.warPeaceIcon);
			this.miltech.SetText(data.miltech);
			this.nukes.SetText(data.nukes);
			this.armies.SetText(this.nation.armies.Count.ToString("N0"));
			this.navies.SetText(data.navies);
			this.stoFighters.SetText(data.stoFighters);
			this.stoFighters.enabled = this.controller.canViewSTOFighters;
			if (this.nation.FactionHasControlPoint(GameControl.control.activePlayer))
			{
				this.controller.suppressDropDownAudio = true;
				NationInfoController.PopulateNationPriorityDropdown(this.nationPriorityPresetDropdown, this.nation, this.activePlayer, ref this.priorityPresetDictionary);
				this.controller.suppressDropDownAudio = false;
				this.nationPriorityPresetDropdown.gameObject.SetActive(true);
			}
			else
			{
				this.nationPriorityPresetDropdown.gameObject.SetActive(false);
			}
			this.federationTT.SetDelegate("BodyText", () => NationInfoController.BuildSpecialRelationshipTooltip(this.nation));
			string popularityTT = NationInfoController.BuildPublicOpinionTooltip(this.nation);
			this.mostPopularFactionValueTT.SetDelegate("BodyText", () => popularityTT);
			this.myFactionValueTT.SetDelegate("BodyText", () => popularityTT);
			this.populationTT.SetDelegate("BodyText", () => NationInfoController.BuildPopulationTooltip(this.nation));
			this.sustainabilityTT.SetDelegate("BodyText", () => NationInfoController.BuildSustainabilityTooltip(this.nation));
			this.investmentPointsTT.SetDelegate("BodyText", () => NationInfoController.BuildInvestmentTooltip(this.nation));
			this.perCapitaGDPTT.SetDelegate("BodyText", () => NationInfoController.BuildPerCapitaGDPTooltip(this.nation));
			this.governmentTT.SetDelegate("BodyText", () => NationInfoController.BuildDemocracyTooltip(this.nation));
			this.educationTT.SetDelegate("BodyText", () => NationInfoController.BuildEducationTooltip(this.nation));
			this.inequalityTT.SetDelegate("BodyText", () => NationInfoController.BuildInequalityTooltip(this.nation));
			this.cohesionTT.SetDelegate("BodyText", () => NationInfoController.BuildCohesionTooltip(this.nation));
			this.unrestTT.SetDelegate("BodyText", () => NationInfoController.BuildUnrestTooltip(this.nation));
			this.fundingTT.SetDelegate("BodyText", () => NationInfoController.BuildSpaceFundingTooltip(this.nation));
			this.researchTT.SetDelegate("BodyText", () => NationInfoController.BuildResearchTooltip(this.nation));
			this.boostTT.SetDelegate("BodyText", () => NationInfoController.BuildBoostTooltip(this.nation));
			this.missionControlTT.SetDelegate("BodyText", () => NationInfoController.BuildMissionControlTooltip(this.nation));
			this.warPeaceIconTT.SetDelegate("BodyText", () => this.BuildRelationsTooltip());
			this.policiesTT.SetDelegate("BodyText", () => NationInfoController.BuildPoliciesTooltip(this.nation, true));
			this.miltechTT.SetDelegate("BodyText", () => NationInfoController.BuildMiltechTooltip(this.nation));
			this.armiesTT.SetDelegate("BodyText", () => Loc.T("UI.Nations.Armies", new object[] { this.nation.armies.Count.ToString("N0") }));
			this.naviesTT.SetDelegate("BodyText", () => Loc.T("UI.Nation.NavalDetail"));
			this.stoFightersTT.SetDelegate("BodyText", () => Loc.T("UI.Nation.numSTOTip", new object[]
			{
				TIGlobalConfig.globalConfig.boostInlineSpritePath,
				7,
				14,
				4f
			}));
			this.nuclearWeaponsTT.SetDelegate("BodyText", () => NationInfoController.BuildNukesTooltip(this.nation));
			for (int j = 0; j <= this.nation.maxControlPointIndex; j++)
			{
				TIControlPoint controlPoint = this.nation.GetControlPoint(j);
				this.controlPointTT[j].SetDelegate("BodyText", () => this.SetControlPointTip(this.nation, controlPoint));
			}
		}

		// Token: 0x060052B5 RID: 21173 RVA: 0x0024BA20 File Offset: 0x00249C20
		public string BuildRelationsTooltip()
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			if (this.nation.wars.Count > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nations.Wars"));
				foreach (TINationState tinationState in this.nation.wars)
				{
					stringBuilder.Append(" ").AppendLine(tinationState.displayName);
				}
				stringBuilder.AppendLine().AppendLine();
				flag = true;
			}
			if (this.nation.allies.Count > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nations.Allies"));
				foreach (TINationState tinationState2 in this.nation.allies)
				{
					stringBuilder.Append(" ").AppendLine(tinationState2.displayName);
				}
				stringBuilder.AppendLine().AppendLine();
				flag = true;
			}
			if (this.nation.rivals.Count > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nations.Rivals"));
				foreach (TINationState tinationState3 in this.nation.rivals)
				{
					stringBuilder.Append(" ").AppendLine(tinationState3.displayName);
				}
				stringBuilder.AppendLine();
				flag = true;
			}
			if (!flag)
			{
				return Loc.T("UI.Nation.AtPeace");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060052B6 RID: 21174 RVA: 0x0024BBE8 File Offset: 0x00249DE8
		private string SetControlPointTip(TINationState nation, TIControlPoint controlPoint)
		{
			return NationInfoController.ControlPointTooltip(nation, controlPoint);
		}

		// Token: 0x060052B7 RID: 21175 RVA: 0x0024BBF4 File Offset: 0x00249DF4
		public void OnClickNationListItemController()
		{
			if (this.nationLine)
			{
				this.controller.nationOpenedStatus[this] = !this.controller.nationOpenedStatus[this];
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
				foreach (NationsScreenNationListItemController nationsScreenNationListItemController in this.controller.nationItemDictionary.Keys)
				{
					if (!nationsScreenNationListItemController.nationLine && nationsScreenNationListItemController.nation == this.nation && nationsScreenNationListItemController.controlPoint != null && (this.controller.filterFaction == null || nationsScreenNationListItemController.controlPoint.faction == this.controller.filterFaction))
					{
						nationsScreenNationListItemController.gameObject.SetActive(this.controller.nationOpenedStatus[this]);
						if (nationsScreenNationListItemController.gameObject.activeSelf)
						{
							nationsScreenNationListItemController.UpdateListItem();
						}
					}
				}
			}
		}

		// Token: 0x060052B8 RID: 21176 RVA: 0x0024BD18 File Offset: 0x00249F18
		public void OnNationPriorityTemplateChanged()
		{
			if (!this.controller.suppressDropDownAudio)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", true, false);
			}
			using (IEnumerator<TIPriorityPresetTemplate> enumerator = TemplateManager.IterateByClass<TIPriorityPresetTemplate>(true).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.displayName == this.nationPriorityPresetDropdown.options[this.nationPriorityPresetDropdown.value].text)
					{
						TIPriorityPresetTemplate key = this.priorityPresetDictionary.FirstOrDefault<KeyValuePair<TIPriorityPresetTemplate, int>>((KeyValuePair<TIPriorityPresetTemplate, int> x) => x.Value == this.nationPriorityPresetDropdown.value).Key;
						using (List<TIControlPoint>.Enumerator enumerator2 = this.nation.controlPoints.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								TIControlPoint ticontrolPoint = enumerator2.Current;
								if (ticontrolPoint.faction == this.activePlayer)
								{
									PlayerAction playerAction = new ApplyPriorityPresetToControlPoint(ticontrolPoint, ticontrolPoint.faction, key.dataName);
									this.activePlayer.playerControl.StartAction(playerAction);
								}
							}
							break;
						}
					}
				}
			}
			NationInfoController.UpdatePriorityPresetFromChanges(this.nationPriorityPresetDropdown, this.nation, this.priorityPresetDictionary);
		}

		// Token: 0x060052B9 RID: 21177 RVA: 0x0024BE60 File Offset: 0x0024A060
		public void OnSyncPrioritiesButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.controlPoint.nation.SyncAllPriorites(this.controlPoint.positionInNation);
			foreach (NationsScreenNationListItemController nationsScreenNationListItemController in this.controller.GetControlPointLinesForNation(this.nation))
			{
				if (nationsScreenNationListItemController.controlPoint.faction == this.activePlayer)
				{
					nationsScreenNationListItemController.UpdateListItem();
				}
			}
		}

		// Token: 0x060052BA RID: 21178 RVA: 0x0024BEFC File Offset: 0x0024A0FC
		public void OnGotoNationClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			TIUtilities.GotoGameState(this.nation, true, true, true, true, false, -1f);
		}

		// Token: 0x060052BB RID: 21179 RVA: 0x0024BF1F File Offset: 0x0024A11F
		public void OnCustomPriorityPresetsChanged(CustomPriorityPresetsChanged e)
		{
			if (this.nationPriorityPresetDropdown.gameObject.activeSelf)
			{
				NationInfoController.PopulateNationPriorityDropdown(this.nationPriorityPresetDropdown, this.nation, this.activePlayer, ref this.priorityPresetDictionary);
			}
		}

		// Token: 0x040037C7 RID: 14279
		[HideInInspector]
		public NationsScreenController controller;

		// Token: 0x040037C8 RID: 14280
		[HideInInspector]
		public TIControlPoint controlPoint;

		// Token: 0x040037C9 RID: 14281
		[HideInInspector]
		public TINationState nation;

		// Token: 0x040037CA RID: 14282
		[HideInInspector]
		public bool nationLine;

		// Token: 0x040037CB RID: 14283
		private int selectedPresetValue = -1;

		// Token: 0x040037CC RID: 14284
		private bool customPresetInList;

		// Token: 0x040037CD RID: 14285
		private Dictionary<TIPriorityPresetTemplate, int> priorityPresetDictionary;

		// Token: 0x040037CE RID: 14286
		public CanvasGroup canvasGroup;

		// Token: 0x040037CF RID: 14287
		public LayoutElement layoutElement;

		// Token: 0x040037D0 RID: 14288
		[Header("Nation Data")]
		public GameObject nationLineObject;

		// Token: 0x040037D1 RID: 14289
		public TMP_Text nationName;

		// Token: 0x040037D2 RID: 14290
		public GameObject federationObject;

		// Token: 0x040037D3 RID: 14291
		public Image federationFlag;

		// Token: 0x040037D4 RID: 14292
		public TMP_Text federationName;

		// Token: 0x040037D5 RID: 14293
		public Image nationFlag;

		// Token: 0x040037D6 RID: 14294
		public Image[] CPImage;

		// Token: 0x040037D7 RID: 14295
		public GameObject[] CPCrackdownImage;

		// Token: 0x040037D8 RID: 14296
		public GameObject[] CPDefendedImage;

		// Token: 0x040037D9 RID: 14297
		public Image mostPopularFactionIcon;

		// Token: 0x040037DA RID: 14298
		public TMP_Text mostPopularFactionValue;

		// Token: 0x040037DB RID: 14299
		public Image myFactionIcon;

		// Token: 0x040037DC RID: 14300
		public Image sustainabilityIcon;

		// Token: 0x040037DD RID: 14301
		public TMP_Text myFactionValue;

		// Token: 0x040037DE RID: 14302
		public TMP_Text population;

		// Token: 0x040037DF RID: 14303
		public TMP_Text investmentPoints;

		// Token: 0x040037E0 RID: 14304
		public TMP_Text perCapitaGDP;

		// Token: 0x040037E1 RID: 14305
		public TMP_Text sustainability;

		// Token: 0x040037E2 RID: 14306
		public TMP_Text government;

		// Token: 0x040037E3 RID: 14307
		public TMP_Text education;

		// Token: 0x040037E4 RID: 14308
		public TMP_Text inequality;

		// Token: 0x040037E5 RID: 14309
		public TMP_Text cohesion;

		// Token: 0x040037E6 RID: 14310
		public TMP_Text unrest;

		// Token: 0x040037E7 RID: 14311
		public TMP_Text funding;

		// Token: 0x040037E8 RID: 14312
		public TMP_Text research;

		// Token: 0x040037E9 RID: 14313
		public TMP_Text boost;

		// Token: 0x040037EA RID: 14314
		public TMP_Text missionControl;

		// Token: 0x040037EB RID: 14315
		public Image warPeaceIcon;

		// Token: 0x040037EC RID: 14316
		public TMP_Text miltech;

		// Token: 0x040037ED RID: 14317
		public TMP_Text armies;

		// Token: 0x040037EE RID: 14318
		public TMP_Text navies;

		// Token: 0x040037EF RID: 14319
		public TMP_Text stoFighters;

		// Token: 0x040037F0 RID: 14320
		public TMP_Text nukes;

		// Token: 0x040037F1 RID: 14321
		public TMP_Dropdown nationPriorityPresetDropdown;

		// Token: 0x040037F2 RID: 14322
		public TooltipTrigger federationTT;

		// Token: 0x040037F3 RID: 14323
		public TooltipTrigger mostPopularFactionValueTT;

		// Token: 0x040037F4 RID: 14324
		public TooltipTrigger myFactionValueTT;

		// Token: 0x040037F5 RID: 14325
		public TooltipTrigger populationTT;

		// Token: 0x040037F6 RID: 14326
		public TooltipTrigger investmentPointsTT;

		// Token: 0x040037F7 RID: 14327
		public TooltipTrigger perCapitaGDPTT;

		// Token: 0x040037F8 RID: 14328
		public TooltipTrigger sustainabilityTT;

		// Token: 0x040037F9 RID: 14329
		public TooltipTrigger governmentTT;

		// Token: 0x040037FA RID: 14330
		public TooltipTrigger educationTT;

		// Token: 0x040037FB RID: 14331
		public TooltipTrigger inequalityTT;

		// Token: 0x040037FC RID: 14332
		public TooltipTrigger cohesionTT;

		// Token: 0x040037FD RID: 14333
		public TooltipTrigger unrestTT;

		// Token: 0x040037FE RID: 14334
		public TooltipTrigger fundingTT;

		// Token: 0x040037FF RID: 14335
		public TooltipTrigger researchTT;

		// Token: 0x04003800 RID: 14336
		public TooltipTrigger boostTT;

		// Token: 0x04003801 RID: 14337
		public TooltipTrigger missionControlTT;

		// Token: 0x04003802 RID: 14338
		public TooltipTrigger warPeaceIconTT;

		// Token: 0x04003803 RID: 14339
		public TooltipTrigger miltechTT;

		// Token: 0x04003804 RID: 14340
		public TooltipTrigger armiesTT;

		// Token: 0x04003805 RID: 14341
		public TooltipTrigger naviesTT;

		// Token: 0x04003806 RID: 14342
		public TooltipTrigger stoFightersTT;

		// Token: 0x04003807 RID: 14343
		public TooltipTrigger nuclearWeaponsTT;

		// Token: 0x04003808 RID: 14344
		public TooltipTrigger[] controlPointTT;

		// Token: 0x04003809 RID: 14345
		public TooltipTrigger policiesTT;
	}
}
