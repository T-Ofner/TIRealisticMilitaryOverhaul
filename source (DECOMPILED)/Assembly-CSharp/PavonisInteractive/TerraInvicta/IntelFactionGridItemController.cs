using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000872 RID: 2162
	public class IntelFactionGridItemController : MonoBehaviour
	{
		// Token: 0x060050A6 RID: 20646 RVA: 0x00232D50 File Offset: 0x00230F50
		public void Initialize(TIFactionState faction, IntelScreenController intelController)
		{
			this.faction = faction;
			this.intelController = intelController;
			this.factionColorBackgroundImage.sprite = GameControl.assetLoader.LoadAssetForSpriteAssignment(faction.template.gradientPath);
			this.factionLeaderNameGradientImage.sprite = this.factionColorBackgroundImage.sprite;
			this.factionVictoryGradientImage.sprite = this.factionColorBackgroundImage.sprite;
			this.factionLeaderImage.sprite = GameControl.assetLoader.LoadAsset<Sprite>(faction.pathLeaderHeadPortrait);
			this.factionView = GameControl.control.activePlayer.GetViewofFaction(faction);
			this.factionName.SetText(faction.displayNameCapitalized);
			this.factionIcon.sprite = faction.factionIcon256UI;
			this.factionLeaderBackgroundIcon.sprite = this.factionIcon.sprite;
			this.councilorsTabTitle.SetText(Loc.T("UI.Intel.Councilors"));
			this.resourcesTabTitle.SetText(Loc.T("UI.Intel.Resources"));
			this.objectivesTabTitle.SetText(Loc.T("UI.Intel.Objectives"));
			this.relationsTabTitle.SetText(Loc.T("UI.Intel.Relations"));
			this.techTabTitle.SetText(Loc.T("UI.Intel.Tech"));
			this.councilorTab.gameObject.SetActive(true);
			this.resourcesTab.gameObject.SetActive(true);
			this.objectivesTab.gameObject.SetActive(true);
			this.relationsTab.gameObject.SetActive(true);
			this.projectsTab.gameObject.SetActive(true);
			this.councilorsTabButton.onClick.AddListener(new UnityAction(this.OnClickCouncilors));
			this.objectivesTabButton.onClick.AddListener(new UnityAction(this.OnClickObjectives));
			this.relationsTabButton.onClick.AddListener(new UnityAction(this.OnClickRelations));
			this.resourcesTabButton.onClick.AddListener(new UnityAction(this.OnClickResources));
			this.projectsTabButton.onClick.AddListener(new UnityAction(this.OnClickProjects));
			this.noKnownObjectivesText.SetText(Loc.T("UI.Intel.NoKnownObjectives"));
			this.cpSprite.color = faction.template.color;
			this.ignoringThisFactionTT.SetText("BodyText", Loc.T("UI.Intel.IgnoringFaction"));
			this.allowingCommsFromThisFactionTT.SetText("BodyText", Loc.T("UI.Intel.AllowingContact"));
			this.ignoringFactionDiplomacyTT.SetText("BodyText", Loc.T("UI.Intel.IgnoringDiplomacy"));
			this.allowingFactionDiplomacyTT.SetText("BodyText", Loc.T("UI.Intel.AllowingDiplomacy"));
			GameControl.eventManager.AddListener<CouncilCompositionChanged>(new EventManager.EventDelegate<CouncilCompositionChanged>(this.OnCouncilCompositionChanged), null, null, true, false);
		}

		// Token: 0x060050A7 RID: 20647 RVA: 0x00233018 File Offset: 0x00231218
		public void Refresh()
		{
			if (this.faction.defeated)
			{
				base.gameObject.SetActive(false);
				return;
			}
			this.factionLeader.SetText(Loc.T("UI.Intel.Leader", new object[] { this.factionView.fullLeader }));
			this.factionGoal.SetText(Loc.T("UI.Intel.Goal", new object[] { this.factionView.goal }));
			this.factionVictory.SetText(Loc.T("UI.Intel.Victory", new object[] { this.factionView.victory }));
			this.factionLeaderImage.enabled = this.factionView.showLeader;
			this.penetratedLabel.SetText(GameControl.control.activePlayer.intelSharingFactions.Contains(this.faction) ? Loc.T("UI.Intel.IntelSharing") : (GameControl.control.activePlayer.factionsCompromised.Contains(this.faction) ? Loc.T("UI.Intel.Penetrated") : string.Empty));
			if (GameControl.control.activePlayer.ignoreContacts.Contains(this.faction))
			{
				this.setIgnoreFactionButtonObject.SetActive(false);
				this.setAllowCommsFactionButtonObject.SetActive(true);
			}
			else
			{
				this.setIgnoreFactionButtonObject.SetActive(true);
				this.setAllowCommsFactionButtonObject.SetActive(false);
			}
			if (GameControl.control.activePlayer.ignoreInterstateDiplomacy.Contains(this.faction))
			{
				this.setIgnoreFactionDiplomacyButtonObject.SetActive(false);
				this.setAllowFactionDiplomacyButtonObject.SetActive(true);
			}
			else
			{
				this.setIgnoreFactionDiplomacyButtonObject.SetActive(true);
				this.setAllowFactionDiplomacyButtonObject.SetActive(false);
			}
			if (this.factionTabbedPaneManager.activeTab == this.councilorTab)
			{
				this.RefreshCouncilors();
			}
			else if (this.factionTabbedPaneManager.activeTab == this.objectivesTab)
			{
				this.RefreshObjectives();
			}
			else if (this.factionTabbedPaneManager.activeTab == this.relationsTab)
			{
				this.RefreshRelations();
			}
			else if (this.factionTabbedPaneManager.activeTab == this.resourcesTab)
			{
				this.RefreshResources();
			}
			else if (this.factionTabbedPaneManager.activeTab == this.projectsTab)
			{
				this.RefreshProjects();
			}
			base.gameObject.SetActive(true);
		}

		// Token: 0x060050A8 RID: 20648 RVA: 0x00233278 File Offset: 0x00231478
		private void RefreshResources()
		{
			this.money.SetText(this.factionView.GetResourceString(FactionResource.Money));
			this.influence.SetText(this.factionView.GetResourceString(FactionResource.Influence));
			this.ops.SetText(this.factionView.GetResourceString(FactionResource.Operations));
			this.boost.SetText(this.factionView.GetResourceString(FactionResource.Boost));
			this.missionControl.SetText(this.factionView.GetResourceString(FactionResource.MissionControl));
			this.research.SetText(this.factionView.GetResourceString(FactionResource.Research));
			this.projects.SetText(this.factionView.GetResourceString(FactionResource.Projects));
			this.controlPoints.SetText(GeneralControlsController.ControlPointMaintenanceString(this.faction));
			this.water.SetText(this.factionView.GetResourceString(FactionResource.Water));
			this.volatiles.SetText(this.factionView.GetResourceString(FactionResource.Volatiles));
			this.metals.SetText(this.factionView.GetResourceString(FactionResource.Metals));
			this.nobles.SetText(this.factionView.GetResourceString(FactionResource.NobleMetals));
			this.fertiles.SetText(this.factionView.GetResourceString(FactionResource.Fissiles));
			if (TIEffectsState.CheckForAnyEffectInContext(Context.CanAmassAntimatter, this.faction))
			{
				this.antimatterPanel.SetActive(true);
				this.antimatter.SetText(this.factionView.GetResourceString(FactionResource.Antimatter));
			}
			else
			{
				this.antimatterPanel.SetActive(false);
			}
			if (TIEffectsState.CheckForAnyEffectInContext(Context.CanAmassExotics, this.faction))
			{
				this.exoticsPanel.SetActive(true);
				this.exotics.SetText(this.factionView.GetResourceString(FactionResource.Exotics));
				return;
			}
			this.exoticsPanel.SetActive(false);
		}

		// Token: 0x060050A9 RID: 20649 RVA: 0x0023343C File Offset: 0x0023163C
		public void RefreshCouncilors()
		{
			this.councilorList.SetListSize<IntelCouncilorListItem>(this.faction.councilors.Count, this.faction.councilors.Count == 0, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.councilorList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelFactionGridItemController.<>o__66.<>p__0 == null)
					{
						IntelFactionGridItemController.<>o__66.<>p__0 = CallSite<Func<CallSite, object, IntelCouncilorListItem>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelCouncilorListItem), typeof(IntelFactionGridItemController)));
					}
					IntelCouncilorListItem intelCouncilorListItem = IntelFactionGridItemController.<>o__66.<>p__0.Target(IntelFactionGridItemController.<>o__66.<>p__0, enumerator.Current);
					intelCouncilorListItem.Initialize(this.faction.councilors[num++], this.intelController);
					intelCouncilorListItem.UpdateListItem();
					intelCouncilorListItem.gameObject.SetActive(true);
				}
			}
		}

		// Token: 0x060050AA RID: 20650 RVA: 0x00233524 File Offset: 0x00231724
		private void RefreshObjectives()
		{
			List<TIObjectiveTemplate> list = this.factionView.GetObjectives(ObjectiveType.Campaign, ObjectiveStatus.Unlocked);
			bool flag = false;
			if (list.Count == 0)
			{
				list = this.faction.GetObjectivesByTypeAndStatus(ObjectiveType.Victory, ObjectiveStatus.Unlocked);
				if (list.Count > 0)
				{
					flag = true;
				}
			}
			this.objectivesList.SetListSize<IntelObjectiveListItemController>(list.Count, false, false);
			if (list.Count > 0)
			{
				this.noKnownObjectivesText.gameObject.SetActive(false);
				int num = 0;
				using (IEnumerator<object> enumerator = this.objectivesList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (IntelFactionGridItemController.<>o__67.<>p__0 == null)
						{
							IntelFactionGridItemController.<>o__67.<>p__0 = CallSite<Func<CallSite, object, IntelObjectiveListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelObjectiveListItemController), typeof(IntelFactionGridItemController)));
						}
						IntelFactionGridItemController.<>o__67.<>p__0.Target(IntelFactionGridItemController.<>o__67.<>p__0, enumerator.Current).SetListItem(list[num++], this.faction, flag);
					}
					return;
				}
			}
			this.noKnownObjectivesText.gameObject.SetActive(true);
		}

		// Token: 0x060050AB RID: 20651 RVA: 0x00233634 File Offset: 0x00231834
		private void RefreshRelations()
		{
			List<TIFactionState> list = GameStateManager.AllFactions().ToList<TIFactionState>();
			list.Remove(this.faction);
			this.relationsGrid.SetListSize<IntelFactionRelationsGridItemController>(list.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.relationsGrid.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelFactionGridItemController.<>o__68.<>p__0 == null)
					{
						IntelFactionGridItemController.<>o__68.<>p__0 = CallSite<Func<CallSite, object, IntelFactionRelationsGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelFactionRelationsGridItemController), typeof(IntelFactionGridItemController)));
					}
					IntelFactionGridItemController.<>o__68.<>p__0.Target(IntelFactionGridItemController.<>o__68.<>p__0, enumerator.Current).SetListItem(this.faction, list[num++]);
				}
			}
		}

		// Token: 0x060050AC RID: 20652 RVA: 0x002336FC File Offset: 0x002318FC
		private void RefreshProjects()
		{
			List<ProjectProgress> list = this.factionView.currentProjectProgress.Where<ProjectProgress>((ProjectProgress x) => x.accumulatedResearch > 0f).ToList<ProjectProgress>();
			List<TIProjectTemplate> list2 = this.factionView.completedProjectsDistinct.OrderByDescending<TIProjectTemplate, float>((TIProjectTemplate x) => x.GetResearchCost(this.faction)).ToList<TIProjectTemplate>();
			int num = list.Count + list2.Count;
			this.projectsList.SetListSize<IntelProjectsListItemController>(num, false, false);
			this.projectListItems = new IntelProjectsListItemController[num];
			int num2 = 0;
			List<TIProjectTemplate> list3 = this.faction.StealableProjects(GameControl.control.activePlayer);
			List<TIProjectTemplate> list4 = this.faction.ProjectsVulnerableToSabotage(GameControl.control.activePlayer);
			using (IEnumerator<object> enumerator = this.projectsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (IntelFactionGridItemController.<>o__69.<>p__0 == null)
					{
						IntelFactionGridItemController.<>o__69.<>p__0 = CallSite<Func<CallSite, object, IntelProjectsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(IntelProjectsListItemController), typeof(IntelFactionGridItemController)));
					}
					IntelProjectsListItemController intelProjectsListItemController = IntelFactionGridItemController.<>o__69.<>p__0.Target(IntelFactionGridItemController.<>o__69.<>p__0, enumerator.Current);
					this.projectListItems[num2] = intelProjectsListItemController;
					if (num2 < list.Count)
					{
						bool flag = !this.faction.ProjectPaused(list[num2].projectTemplate);
						intelProjectsListItemController.SetListItem(list[num2].projectTemplate, true, flag, flag ? this.faction.researchWeights[list[num2].slot] : 0, list[num2].accumulatedResearch, list[num2].projectTemplate.GetResearchCost(this.faction), null, list4);
					}
					else
					{
						intelProjectsListItemController.SetListItem(list2[num2 - list.Count], false, false, 0, 0f, 1f, list3, null);
					}
					num2++;
				}
			}
		}

		// Token: 0x060050AD RID: 20653 RVA: 0x00233900 File Offset: 0x00231B00
		private void OnCouncilCompositionChanged(CouncilCompositionChanged e)
		{
			if (this.intelController.Canvas.enabled && e.council == this.faction && this.factionTabbedPaneManager.activeTab == this.councilorTab)
			{
				this.RefreshCouncilors();
			}
		}

		// Token: 0x060050AE RID: 20654 RVA: 0x00233950 File Offset: 0x00231B50
		private void OnClickRelations()
		{
			if (TIInputManager.IsShiftKeyDown)
			{
				this.intelController.ShowAllRelationsTabs();
			}
			if (!TIInputManager.IsShiftKeyDown)
			{
				this.RefreshRelations();
			}
		}

		// Token: 0x060050AF RID: 20655 RVA: 0x00233971 File Offset: 0x00231B71
		private void OnClickObjectives()
		{
			if (TIInputManager.IsShiftKeyDown)
			{
				this.intelController.ShowAllObjectivesTabs();
			}
			if (!TIInputManager.IsShiftKeyDown)
			{
				this.RefreshObjectives();
			}
		}

		// Token: 0x060050B0 RID: 20656 RVA: 0x00233992 File Offset: 0x00231B92
		private void OnClickResources()
		{
			if (TIInputManager.IsShiftKeyDown)
			{
				this.intelController.ShowAllResourcesTabs();
			}
			if (!TIInputManager.IsShiftKeyDown)
			{
				this.RefreshResources();
			}
		}

		// Token: 0x060050B1 RID: 20657 RVA: 0x002339B3 File Offset: 0x00231BB3
		private void OnClickProjects()
		{
			if (TIInputManager.IsShiftKeyDown)
			{
				this.intelController.ShowAllProjectsTabs();
			}
			if (!TIInputManager.IsShiftKeyDown)
			{
				this.RefreshProjects();
			}
		}

		// Token: 0x060050B2 RID: 20658 RVA: 0x002339D4 File Offset: 0x00231BD4
		private void OnClickCouncilors()
		{
			if (TIInputManager.IsShiftKeyDown)
			{
				this.intelController.ShowAllCouncilorTabs();
			}
			if (!TIInputManager.IsShiftKeyDown)
			{
				this.RefreshCouncilors();
			}
		}

		// Token: 0x060050B3 RID: 20659 RVA: 0x002339F5 File Offset: 0x00231BF5
		public void OnLeaderImageClicked()
		{
			if (this.factionView.showLeader)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
				this.intelController.UpdateLeaderPopup(this.faction);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x060050B4 RID: 20660 RVA: 0x00233A30 File Offset: 0x00231C30
		public void OnIgnoreFaction()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			GameControl.control.activePlayer.playerControl.StartAction(new SetIgnoreFactionContactAction(GameControl.control.activePlayer, this.faction, true));
			this.setIgnoreFactionButtonObject.SetActive(false);
			this.setAllowCommsFactionButtonObject.SetActive(true);
		}

		// Token: 0x060050B5 RID: 20661 RVA: 0x00233A8C File Offset: 0x00231C8C
		public void OnAllowFactionContacts()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			GameControl.control.activePlayer.playerControl.StartAction(new SetIgnoreFactionContactAction(GameControl.control.activePlayer, this.faction, false));
			this.setIgnoreFactionButtonObject.SetActive(true);
			this.setAllowCommsFactionButtonObject.SetActive(false);
		}

		// Token: 0x060050B6 RID: 20662 RVA: 0x00233AE8 File Offset: 0x00231CE8
		public void OnIgnoreFactionNationDiplo()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			GameControl.control.activePlayer.playerControl.StartAction(new SetIgnoreFactionInterstateDiplomacyAction(GameControl.control.activePlayer, this.faction, true));
			this.setIgnoreFactionDiplomacyButtonObject.SetActive(false);
			this.setAllowFactionDiplomacyButtonObject.SetActive(true);
		}

		// Token: 0x060050B7 RID: 20663 RVA: 0x00233B44 File Offset: 0x00231D44
		public void OnAllowFactionNationDiplo()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			GameControl.control.activePlayer.playerControl.StartAction(new SetIgnoreFactionInterstateDiplomacyAction(GameControl.control.activePlayer, this.faction, false));
			this.setIgnoreFactionDiplomacyButtonObject.SetActive(true);
			this.setAllowFactionDiplomacyButtonObject.SetActive(false);
		}

		// Token: 0x0400346A RID: 13418
		public TMP_Text factionName;

		// Token: 0x0400346B RID: 13419
		public Image factionIcon;

		// Token: 0x0400346C RID: 13420
		public Image factionLeaderBackgroundIcon;

		// Token: 0x0400346D RID: 13421
		public TMP_Text factionLeader;

		// Token: 0x0400346E RID: 13422
		public TMP_Text factionGoal;

		// Token: 0x0400346F RID: 13423
		public TMP_Text factionVictory;

		// Token: 0x04003470 RID: 13424
		public Image factionColorBackgroundImage;

		// Token: 0x04003471 RID: 13425
		public Image factionLeaderNameGradientImage;

		// Token: 0x04003472 RID: 13426
		public Image factionVictoryGradientImage;

		// Token: 0x04003473 RID: 13427
		public Image factionLeaderImage;

		// Token: 0x04003474 RID: 13428
		public TMP_Text penetratedLabel;

		// Token: 0x04003475 RID: 13429
		public TMP_Text councilorsTabTitle;

		// Token: 0x04003476 RID: 13430
		public TMP_Text resourcesTabTitle;

		// Token: 0x04003477 RID: 13431
		public TMP_Text objectivesTabTitle;

		// Token: 0x04003478 RID: 13432
		public TMP_Text relationsTabTitle;

		// Token: 0x04003479 RID: 13433
		public TMP_Text techTabTitle;

		// Token: 0x0400347A RID: 13434
		public TabbedPaneController councilorTab;

		// Token: 0x0400347B RID: 13435
		public TabbedPaneController resourcesTab;

		// Token: 0x0400347C RID: 13436
		public TabbedPaneController objectivesTab;

		// Token: 0x0400347D RID: 13437
		public TabbedPaneController relationsTab;

		// Token: 0x0400347E RID: 13438
		public TabbedPaneController projectsTab;

		// Token: 0x0400347F RID: 13439
		public TabbedPaneManager factionTabbedPaneManager;

		// Token: 0x04003480 RID: 13440
		public Button councilorsTabButton;

		// Token: 0x04003481 RID: 13441
		public Button resourcesTabButton;

		// Token: 0x04003482 RID: 13442
		public Button objectivesTabButton;

		// Token: 0x04003483 RID: 13443
		public Button relationsTabButton;

		// Token: 0x04003484 RID: 13444
		public Button projectsTabButton;

		// Token: 0x04003485 RID: 13445
		public GameObject setIgnoreFactionButtonObject;

		// Token: 0x04003486 RID: 13446
		public GameObject setAllowCommsFactionButtonObject;

		// Token: 0x04003487 RID: 13447
		public TooltipTrigger ignoringThisFactionTT;

		// Token: 0x04003488 RID: 13448
		public TooltipTrigger allowingCommsFromThisFactionTT;

		// Token: 0x04003489 RID: 13449
		public GameObject setIgnoreFactionDiplomacyButtonObject;

		// Token: 0x0400348A RID: 13450
		public GameObject setAllowFactionDiplomacyButtonObject;

		// Token: 0x0400348B RID: 13451
		public TooltipTrigger ignoringFactionDiplomacyTT;

		// Token: 0x0400348C RID: 13452
		public TooltipTrigger allowingFactionDiplomacyTT;

		// Token: 0x0400348D RID: 13453
		[Header("Councilor Tab")]
		public ListManagerBase councilorList;

		// Token: 0x0400348E RID: 13454
		private IntelCouncilorListItem[] councilorListItems;

		// Token: 0x0400348F RID: 13455
		[Header("Resources Tab")]
		public TMP_Text money;

		// Token: 0x04003490 RID: 13456
		public TMP_Text influence;

		// Token: 0x04003491 RID: 13457
		public TMP_Text ops;

		// Token: 0x04003492 RID: 13458
		public TMP_Text boost;

		// Token: 0x04003493 RID: 13459
		public TMP_Text missionControl;

		// Token: 0x04003494 RID: 13460
		public TMP_Text research;

		// Token: 0x04003495 RID: 13461
		public TMP_Text projects;

		// Token: 0x04003496 RID: 13462
		public TMP_Text water;

		// Token: 0x04003497 RID: 13463
		public TMP_Text volatiles;

		// Token: 0x04003498 RID: 13464
		public TMP_Text metals;

		// Token: 0x04003499 RID: 13465
		public TMP_Text nobles;

		// Token: 0x0400349A RID: 13466
		public TMP_Text fertiles;

		// Token: 0x0400349B RID: 13467
		public TMP_Text antimatter;

		// Token: 0x0400349C RID: 13468
		public TMP_Text exotics;

		// Token: 0x0400349D RID: 13469
		public TMP_Text controlPoints;

		// Token: 0x0400349E RID: 13470
		public Image cpSprite;

		// Token: 0x0400349F RID: 13471
		public GameObject antimatterPanel;

		// Token: 0x040034A0 RID: 13472
		public GameObject exoticsPanel;

		// Token: 0x040034A1 RID: 13473
		[Header("Objectives Tab")]
		public ListManagerBase objectivesList;

		// Token: 0x040034A2 RID: 13474
		public TMP_Text noKnownObjectivesText;

		// Token: 0x040034A3 RID: 13475
		[Header("ProjectsTab")]
		public ListManagerBase projectsList;

		// Token: 0x040034A4 RID: 13476
		private IntelProjectsListItemController[] projectListItems;

		// Token: 0x040034A5 RID: 13477
		[Header("RelationsTab")]
		public ListManagerBase relationsGrid;

		// Token: 0x040034A6 RID: 13478
		private TIFactionState faction;

		// Token: 0x040034A7 RID: 13479
		private FactionView factionView;

		// Token: 0x040034A8 RID: 13480
		private IntelScreenController intelController;
	}
}
