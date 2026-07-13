using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008BC RID: 2236
	public class ResearchPanelController : MonoBehaviour
	{
		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06005536 RID: 21814 RVA: 0x0026AA78 File Offset: 0x00268C78
		// (set) Token: 0x06005537 RID: 21815 RVA: 0x0026AA80 File Offset: 0x00268C80
		public int slot { get; private set; }

		// Token: 0x06005538 RID: 21816 RVA: 0x0026AA8C File Offset: 0x00268C8C
		public void Init(ResearchScreenController controller, int idx)
		{
			this.controller = controller;
			this.globalResearchState = GameStateManager.GlobalResearch();
			this.slot = idx;
			if (this.slot <= 2)
			{
				this.forceSelectTechButtonText.SetText(Loc.T("UI.Science.Panel.SelectNewTech"));
				this.leftButtonText.SetText(Loc.T("UI.Science.Panel.TechDetailsButton"));
				this.rightButtonText.SetText(Loc.T("UI.Science.Panel.TechTreeButton"));
				this.researchTooltip.SetText("BodyText", Loc.T("UI.Science.LeaderTip"));
			}
			else
			{
				this.forceSelectTechButtonText.SetText(Loc.T("UI.Science.Panel.SelectNewProject"));
				this.leftButtonText.SetText(Loc.T("UI.Science.Panel.ProjectDetailsButton"));
				this.rightButtonText.SetText(Loc.T("UI.Science.Panel.ChangeProjectButton"));
			}
			this.mainInfoPanel.SetActive(true);
		}

		// Token: 0x06005539 RID: 21817 RVA: 0x0026AB64 File Offset: 0x00268D64
		public static string TechCategoryTooltip(TIFactionState faction, TIGenericTechTemplate currentGenericTemplate)
		{
			float num = faction.SumCategoryModifiers(currentGenericTemplate.techCategory);
			float num2 = faction.DistributedCategoryModifierValue(currentGenericTemplate.techCategory);
			if (num2 == 0f)
			{
				return Loc.T((faction == GameControl.control.activePlayer) ? "UI.Science.Panel.TechCategoryTooltip_NoBonus" : "UI.Science.Panel.TechCategoryTooltip_NoBonus_Other", new object[] { currentGenericTemplate.categoryString });
			}
			string text = Loc.T("UI.Science.Panel.PositiveBonus", new object[] { num2.ToPercent("P0") });
			StringBuilder stringBuilder = new StringBuilder(Loc.T((faction == GameControl.control.activePlayer) ? "UI.Science.Panel.TechCategoryTooltip_Bonus" : "UI.Science.Panel.TechCategoryTooltip_Bonus_Other", new object[] { text, currentGenericTemplate.categoryString })).AppendLine();
			float num3 = faction.HabsMultiplier(currentGenericTemplate.techCategory);
			float num4 = faction.OrgsMultiplier(currentGenericTemplate.techCategory);
			float num5 = faction.TraitsMultiplier(currentGenericTemplate.techCategory);
			float num6 = faction.FleetsModifier(currentGenericTemplate.techCategory);
			float num7 = faction.InvestigationsModifier(currentGenericTemplate.techCategory);
			if (num5 > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.Panel.Councilors", new object[] { num5.ToPercent("P0") }));
			}
			if (num4 > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.Panel.Orgs", new object[] { num4.ToPercent("P0") }));
			}
			if (num3 > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.Panel.Habs", new object[] { num3.ToPercent("P0") }));
			}
			if (num6 > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.Panel.Fleets", new object[] { num6.ToPercent("P0") }));
			}
			if (num7 > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Science.Panel.Investigations", new object[] { num7.ToPercent("P0") }));
			}
			stringBuilder.AppendLine(Loc.T("UI.Science.Panel.DiminishingReturns"));
			if (num2 != num)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Science.Panel.BonusDistribution", new object[]
				{
					num.ToPercent("P0"),
					num2.ToPercent("P0")
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600553A RID: 21818 RVA: 0x0026ADAC File Offset: 0x00268FAC
		public void UpdatePanel(TIFactionState faction)
		{
			this.priority = faction.researchWeights[this.slot];
			TIGenericTechTemplate currentGenericTemplate = null;
			if ((this.slot <= 2 && TIPromptQueueState.HasPromptStatic(this.controller.activePlayer, this.globalResearchState, null, "PromptSelectTech", this.slot)) || TIPromptQueueState.HasPromptStatic(this.controller.activePlayer, this.controller.activePlayer, null, "PromptSelectProject", this.slot))
			{
				this.forceSelectTechOverlay.enabled = true;
				return;
			}
			this.forceSelectTechOverlay.enabled = false;
			if (this.slot <= 2)
			{
				TechProgress techProgress = this.globalResearchState.GetTechProgress(this.slot);
				currentGenericTemplate = techProgress.techTemplate;
				this.projectName.SetText(techProgress.techTemplate.displayName);
				this.summary.text = techProgress.techTemplate.summary;
				this.wedge.color = TemplateManager.global.techColor[(int)techProgress.techTemplate.techCategory];
				this.wedge.fillAmount = techProgress.accumulatedResearch / techProgress.techTemplate.GetResearchCost(faction);
				this.progressFraction.SetText(Loc.T("UI.Science.Panel.OverallProgress", new object[]
				{
					techProgress.accumulatedResearch.ToString("N0"),
					techProgress.techTemplate.GetResearchCost(faction).ToString("N0"),
					TemplateManager.global.researchInlineSpritePath,
					"TO DO"
				}));
				string text = this.globalResearchState.TechCompletionDate(this.slot);
				if (text != string.Empty)
				{
					this.completionDate.enabled = true;
					this.completionDate.SetText(Loc.T("UI.Science.Panel.EstimatedCompletion", new object[] { text }));
				}
				else
				{
					this.completionDate.enabled = false;
				}
				if (techProgress.factionContributions.ContainsKey(faction))
				{
					this.playerContribution.SetText(Loc.T("UI.Science.Panel.MyFactionContribution", new object[]
					{
						faction.displayNameCapitalized,
						techProgress.factionContributions[faction].ToString("N0"),
						TemplateManager.global.researchInlineSpritePath
					}));
				}
				else
				{
					this.playerContribution.text = string.Empty;
				}
				this.factionContribution.SetListSize<FactionContributionListItemController>(techProgress.factionContributions.Count, false, false);
				this.factionContributionBar.SetListSize<FactionContributionBarListItemController>(techProgress.factionContributions.Count, false, false);
				List<TIFactionState> list = new List<TIFactionState>();
				foreach (TIFactionState tifactionState in techProgress.factionContributions.Keys)
				{
					list.Add(tifactionState);
				}
				list = list.OrderBy<TIFactionState, string>((TIFactionState o) => o.displayName).ToList<TIFactionState>();
				list.OrderBy<TIFactionState, bool>((TIFactionState o) => o == GameControl.control.activePlayer).ToList<TIFactionState>();
				int num = 0;
				using (IEnumerator<object> enumerator2 = this.factionContribution.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (ResearchPanelController.<>o__41.<>p__0 == null)
						{
							ResearchPanelController.<>o__41.<>p__0 = CallSite<Func<CallSite, object, FactionContributionListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FactionContributionListItemController), typeof(ResearchPanelController)));
						}
						ResearchPanelController.<>o__41.<>p__0.Target(ResearchPanelController.<>o__41.<>p__0, enumerator2.Current).UpdateListItem(list[num++], techProgress);
					}
				}
				int num2 = 0;
				using (IEnumerator<object> enumerator2 = this.factionContributionBar.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (ResearchPanelController.<>o__41.<>p__1 == null)
						{
							ResearchPanelController.<>o__41.<>p__1 = CallSite<Func<CallSite, object, FactionContributionBarListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FactionContributionBarListItemController), typeof(ResearchPanelController)));
						}
						ResearchPanelController.<>o__41.<>p__1.Target(ResearchPanelController.<>o__41.<>p__1, enumerator2.Current).UpdateListItem(list[num2++], techProgress, techProgress.factionContributions.Count);
					}
				}
				this.leftPanelHeadline.text = techProgress.techTemplate.displayName;
				this.leftPanelMainText.text = techProgress.techTemplate.GetFullDescription(this.controller.activePlayer, TechBenefitsContext.Prospective, null, false);
				GameControl.assetLoader.LoadAssetForImageAssignment(techProgress.techTemplate.IconResource, this.techCategoryIcon);
				GameControl.assetLoader.LoadAssetForImageAssignment(techProgress.techTemplate.IconResource, this.techCategoryIconFaded);
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.gradientTechCategoryPath[techProgress.TechCategory], this.techCategoryGradient);
				TIFactionState tifactionState2 = this.globalResearchState.Leader(this.slot);
				if (tifactionState2 != null && techProgress.factionContributions[tifactionState2] > 0f && techProgress.accumulatedResearch > 0f)
				{
					this.researchTypeIcon.sprite = tifactionState2.factionIcon128UI;
					this.researchTypeBonus.SetText((techProgress.factionContributions[tifactionState2] / techProgress.accumulatedResearch).ToPercent("P0"));
					this.researchTypePanel.SetActive(true);
				}
				else
				{
					this.researchTypePanel.SetActive(false);
				}
			}
			else
			{
				ProjectProgress projectProgressInSlot = faction.GetProjectProgressInSlot(this.slot);
				currentGenericTemplate = projectProgressInSlot.projectTemplate;
				this.projectName.text = projectProgressInSlot.projectTemplate.displayName;
				this.summary.text = projectProgressInSlot.projectTemplate.summary;
				this.wedge.fillAmount = projectProgressInSlot.accumulatedResearch / projectProgressInSlot.projectTemplate.GetResearchCost(faction);
				this.wedge.color = TemplateManager.global.techColor[(int)projectProgressInSlot.projectTemplate.techCategory];
				this.progressFraction.SetText(Loc.T("UI.Science.Panel.OverallProgress", new object[]
				{
					projectProgressInSlot.accumulatedResearch.ToString("N0"),
					projectProgressInSlot.projectTemplate.GetResearchCost(faction).ToString("N0"),
					TemplateManager.global.researchInlineSpritePath
				}));
				string text2 = faction.ProjectCompletionDate(this.slot);
				if (text2 != string.Empty)
				{
					this.completionDate.enabled = true;
					this.completionDate.SetText(Loc.T("UI.Science.Panel.EstimatedCompletion", new object[] { text2 }));
				}
				else
				{
					this.completionDate.enabled = false;
				}
				this.playerContribution.enabled = false;
				this.playerContributionObject.SetActive(false);
				this.factionContribution.SetListSize<FactionContributionListItemController>(0, false, false);
				this.factionContribution.enabled = false;
				this.factionContributionBar.SetListSize<FactionContributionBarListItemController>(1, false, false);
				using (IEnumerator<object> enumerator2 = this.factionContributionBar.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (ResearchPanelController.<>o__41.<>p__2 == null)
						{
							ResearchPanelController.<>o__41.<>p__2 = CallSite<Func<CallSite, object, FactionContributionBarListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FactionContributionBarListItemController), typeof(ResearchPanelController)));
						}
						ResearchPanelController.<>o__41.<>p__2.Target(ResearchPanelController.<>o__41.<>p__2, enumerator2.Current).UpdateListItem(faction, projectProgressInSlot, 0);
					}
				}
				this.leftPanelHeadline.text = projectProgressInSlot.projectTemplate.displayName;
				this.leftPanelMainText.text = projectProgressInSlot.projectTemplate.GetFullDescription(this.controller.activePlayer, TechBenefitsContext.Prospective, null, false);
				GameControl.assetLoader.LoadAssetForImageAssignment(projectProgressInSlot.projectTemplate.IconResource, this.techCategoryIcon);
				GameControl.assetLoader.LoadAssetForImageAssignment(projectProgressInSlot.projectTemplate.IconResource, this.techCategoryIconFaded);
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.gradientTechCategoryPath[projectProgressInSlot.projectCategory], this.techCategoryGradient);
				this.researchTypePanel.SetActive(true);
				int num3 = faction.TraitProjectCount();
				int orgProjectCount = faction.OrgProjectCount();
				int habProjectCount = faction.HabProjectCount();
				float num4 = faction.MultipleFacilitiesMultiplier(num3, orgProjectCount, habProjectCount);
				if (num4 > 0f)
				{
					string bonusStr = Loc.T("UI.Science.Panel.PositiveBonus", new object[] { num4.ToPercent("P0") });
					this.researchTypeBonus.SetText(bonusStr);
					switch (this.slot)
					{
					case 3:
						this.researchTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.ResearchTypeTooltip_HQ", new object[] { faction.adjective, bonusStr }));
						break;
					case 4:
						if (orgProjectCount > 1)
						{
							this.researchTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.ResearchTypeTooltip_OrgsBonus", new object[]
							{
								orgProjectCount.ToString("N0"),
								bonusStr
							}));
						}
						else
						{
							this.researchTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.ResearchTypeTooltip_NoOrgBonus2", new object[] { bonusStr }));
						}
						break;
					case 5:
						if (habProjectCount > 1)
						{
							this.researchTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.ResearchTypeTooltip_HabsBonus", new object[]
							{
								habProjectCount.ToString("N0"),
								bonusStr
							}));
						}
						else
						{
							this.researchTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.ResearchTypeTooltip_NoHabBonus2", new object[] { bonusStr }));
						}
						break;
					}
				}
				else
				{
					this.researchTypeBonus.SetText(string.Empty);
					switch (this.slot)
					{
					case 3:
						this.researchTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.ResearchTypeTooltip_HQNoBonus", new object[] { faction.adjective }));
						break;
					case 4:
						this.researchTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.ResearchTypeTooltip_NoOrgBonus"));
						break;
					case 5:
						this.researchTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.ResearchTypeTooltip_NoHabBonus"));
						break;
					}
				}
			}
			float num5 = faction.SumCategoryModifiers(currentGenericTemplate.techCategory);
			if (num5 > 0f)
			{
				float num6 = faction.DistributedCategoryModifierValue(currentGenericTemplate.techCategory);
				string text3 = Loc.T("UI.Science.Panel.PositiveBonus", new object[] { num6.ToPercent("P0") });
				this.techCategoryBonus.SetText(text3);
				this.techTooltip.SetDelegate("BodyText", () => ResearchPanelController.TechCategoryTooltip(faction, currentGenericTemplate));
			}
			else if (num5 < 0f)
			{
				this.techCategoryBonus.SetText(num5.ToPercent("P0"));
				this.techTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.TechCategoryTooltip_Malus", new object[] { currentGenericTemplate.categoryString }));
			}
			else
			{
				this.techCategoryBonus.SetText(string.Empty);
				this.techTooltip.SetDelegate("BodyText", () => Loc.T("UI.Science.Panel.TechCategoryTooltip_NoBonus", new object[] { currentGenericTemplate.categoryString }));
			}
			switch (this.priority)
			{
			case 0:
				this.lowPriorityImage.color = ResearchPanelController.grayColor;
				this.mediumPriorityImage.color = ResearchPanelController.grayColor;
				this.highPriorityImage.color = ResearchPanelController.grayColor;
				break;
			case 1:
				this.lowPriorityImage.color = TIUtilities.UIColorIndicatorNegative;
				this.mediumPriorityImage.color = ResearchPanelController.grayColor;
				this.highPriorityImage.color = ResearchPanelController.grayColor;
				break;
			case 2:
				this.lowPriorityImage.color = TIUtilities.UIColorIndicatorNeutral;
				this.mediumPriorityImage.color = TIUtilities.UIColorIndicatorNeutral;
				this.highPriorityImage.color = ResearchPanelController.grayColor;
				break;
			case 3:
				this.lowPriorityImage.color = TIUtilities.UIColorIndicatorPositive;
				this.mediumPriorityImage.color = TIUtilities.UIColorIndicatorPositive;
				this.highPriorityImage.color = TIUtilities.UIColorIndicatorPositive;
				break;
			}
			this.ContributionWeightPercentageText.SetText(Loc.T("UI.Science.Panel.DailyContributionFraction", new object[]
			{
				faction.FractionWeightInSlot(this.slot, faction.OrgProjectAllowed(), faction.HabProjectAllowed()).ToPercent("P0"),
				faction.PointsToSlot(this.slot, faction.GetDailyIncome(FactionResource.Research, false, false), (float)faction.TotalResearchWeights(faction.OrgProjectAllowed(), faction.HabProjectAllowed())).ToString("N3"),
				TemplateManager.global.researchInlineSpritePath
			}));
		}

		// Token: 0x0600553B RID: 21819 RVA: 0x0026BB48 File Offset: 0x00269D48
		public void OnEnable()
		{
			this.leftButtonOverlayPanel.SetActive(false);
			this.mainInfoPanel.SetActive(true);
		}

		// Token: 0x0600553C RID: 21820 RVA: 0x0026BB62 File Offset: 0x00269D62
		public void ActivateLeftButtonPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.mainInfoPanel.SetActive(false);
			this.leftButtonOverlayPanel.SetActive(true);
		}

		// Token: 0x0600553D RID: 21821 RVA: 0x0026BB88 File Offset: 0x00269D88
		public void ExitLeftPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.leftButtonOverlayPanel.SetActive(false);
			this.mainInfoPanel.SetActive(true);
		}

		// Token: 0x0600553E RID: 21822 RVA: 0x0026BBB0 File Offset: 0x00269DB0
		public void ActivateRightButtonPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.controller.HideTutorials();
			if (this.slot <= 2)
			{
				TIGenericTechTemplate techTemplate = this.globalResearchState.GetTechProgress(this.slot).techTemplate;
				this.controller.SetSelectedTechEntry(techTemplate.dataName);
				this.controller.DisplayTechTree(techTemplate);
				if (!ResearchScreenController.fullTechTreeOn)
				{
					this.controller.rightButtonOverlayPanel.enabled = true;
					return;
				}
			}
			else
			{
				this.controller.UpdateSelectProjectPanel(this.controller.activePlayer, this.slot);
				this.controller.FillOutProjectData();
				this.controller.selectProjectOverlay.enabled = true;
				this.controller.SetChangingProjectSlot(this.slot);
			}
		}

		// Token: 0x0600553F RID: 21823 RVA: 0x0026BC74 File Offset: 0x00269E74
		public void OnSelectTechButtonSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.forceSelectTechOverlay.enabled = false;
			if (this.slot <= 2)
			{
				this.controller.UpdateSelectTechPanel(this.controller.activePlayer);
				this.controller.FillOutTechData();
				this.controller.selectTechOverlay.enabled = true;
				this.controller.SetChangingTechSlot(this.slot);
				return;
			}
			this.controller.UpdateSelectProjectPanel(this.controller.activePlayer, this.slot);
			this.controller.FillOutProjectData();
			this.controller.selectProjectOverlay.enabled = true;
			this.controller.SetChangingProjectSlot(this.slot);
		}

		// Token: 0x06005540 RID: 21824 RVA: 0x0026BD30 File Offset: 0x00269F30
		public void OnPriorityButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.activePlayer.playerControl.StartAction(new CycleResearchPriorityAction(this.controller.activePlayer, this.slot, false));
			this.controller.UpdateResearchLists(this.controller.activePlayer);
		}

		// Token: 0x06005541 RID: 21825 RVA: 0x0026BD8C File Offset: 0x00269F8C
		public void OnRightPriorityButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.controller.activePlayer.playerControl.StartAction(new CycleResearchPriorityAction(this.controller.activePlayer, this.slot, true));
			this.controller.UpdateResearchLists(this.controller.activePlayer);
		}

		// Token: 0x04003BA0 RID: 15264
		private ResearchScreenController controller;

		// Token: 0x04003BA1 RID: 15265
		public GameObject mainInfoPanel;

		// Token: 0x04003BA2 RID: 15266
		public TMP_Text projectName;

		// Token: 0x04003BA3 RID: 15267
		public TMP_Text summary;

		// Token: 0x04003BA4 RID: 15268
		public Image piechartCircle;

		// Token: 0x04003BA5 RID: 15269
		public Image wedge;

		// Token: 0x04003BA6 RID: 15270
		public Image techCategoryIcon;

		// Token: 0x04003BA7 RID: 15271
		public Image techCategoryIconFaded;

		// Token: 0x04003BA8 RID: 15272
		public Image techCategoryGradient;

		// Token: 0x04003BA9 RID: 15273
		public TMP_Text techCategoryBonus;

		// Token: 0x04003BAA RID: 15274
		public TooltipTrigger techTooltip;

		// Token: 0x04003BAB RID: 15275
		public GameObject researchTypePanel;

		// Token: 0x04003BAC RID: 15276
		public Image researchTypeIcon;

		// Token: 0x04003BAD RID: 15277
		public TMP_Text researchTypeBonus;

		// Token: 0x04003BAE RID: 15278
		public TooltipTrigger researchTooltip;

		// Token: 0x04003BAF RID: 15279
		public TMP_Text progressFraction;

		// Token: 0x04003BB0 RID: 15280
		public TMP_Text completionDate;

		// Token: 0x04003BB1 RID: 15281
		public GameObject playerContributionObject;

		// Token: 0x04003BB2 RID: 15282
		public TMP_Text playerContribution;

		// Token: 0x04003BB3 RID: 15283
		public ListManagerBase factionContribution;

		// Token: 0x04003BB4 RID: 15284
		public ListManagerBase factionContributionBar;

		// Token: 0x04003BB5 RID: 15285
		public GameObject leftButtonOverlayPanel;

		// Token: 0x04003BB6 RID: 15286
		public TMP_Text leftButtonText;

		// Token: 0x04003BB7 RID: 15287
		public TMP_Text rightButtonText;

		// Token: 0x04003BB8 RID: 15288
		public TMP_Text leftPanelHeadline;

		// Token: 0x04003BB9 RID: 15289
		public TMP_Text leftPanelMainText;

		// Token: 0x04003BBA RID: 15290
		public TMP_Text ContributionWeightPercentageText;

		// Token: 0x04003BBB RID: 15291
		public Canvas forceSelectTechOverlay;

		// Token: 0x04003BBC RID: 15292
		public TMP_Text forceSelectTechButtonText;

		// Token: 0x04003BBD RID: 15293
		public Image lowPriorityImage;

		// Token: 0x04003BBE RID: 15294
		public Image mediumPriorityImage;

		// Token: 0x04003BBF RID: 15295
		public Image highPriorityImage;

		// Token: 0x04003BC0 RID: 15296
		private int priority;

		// Token: 0x04003BC2 RID: 15298
		private TIGlobalResearchState globalResearchState;

		// Token: 0x04003BC3 RID: 15299
		private static readonly Color32 grayColor = new Color32(45, 45, 45, byte.MaxValue);
	}
}
