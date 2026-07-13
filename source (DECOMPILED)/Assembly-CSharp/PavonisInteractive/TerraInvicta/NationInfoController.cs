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
	// Token: 0x02000888 RID: 2184
	public class NationInfoController : CanvasControllerBase
	{
		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06005180 RID: 20864 RVA: 0x0023BFF2 File Offset: 0x0023A1F2
		// (set) Token: 0x06005181 RID: 20865 RVA: 0x0023BFFA File Offset: 0x0023A1FA
		public int proportionColumnSetting { get; protected set; }

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06005182 RID: 20866 RVA: 0x0023C003 File Offset: 0x0023A203
		// (set) Token: 0x06005183 RID: 20867 RVA: 0x0023C00B File Offset: 0x0023A20B
		public TINationState nation { get; private set; }

		// Token: 0x06005184 RID: 20868 RVA: 0x0023C014 File Offset: 0x0023A214
		public override void Initialize()
		{
			base.Initialize();
			this.nationPanelCanvas.enabled = false;
			this.nationPanelCanvas.gameObject.SetActive(true);
			this.mapObjectDetailCanvas.enabled = false;
			this.mapObjectDetailCanvas.gameObject.SetActive(true);
			this.mapObjectButtonPanelObject.SetActive(false);
			this.confirmDisableControlPointPanel.SetActive(false);
			this.armyTabTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.ArmiesTooltip", new object[] { TemplateManager.global.navyInlineSpritePath }));
			this.policiesTabText.SetText(Loc.T("UI.Nation.PoliciesTab"));
			this.policiesTabTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.PoliciesDescription", new object[] { string.Empty }));
			this.prioritiesTabTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.PrioritiesTooltip"));
			this.manageRelationsButtonTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.ClickToManageRelations"));
			this.regionTabTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.RegionsTooltip"));
			this.councilorsTabText.SetText(Loc.T("UI.Nation.CouncilorsTab"));
			this.councilorTabTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.CouncilorsTooltip"));
			this.relationsTabText.SetText(Loc.T("UI.Nation.RelationsTab"));
			this.relationsTabTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.RelationsTooltip"));
			this.occupationHeaderTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.OccupationTooltip"));
			this.boostHeaderTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.BoostTooltip"));
			this.MCHeaderTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.MissionControlTooltip"));
			this.claimsHeaderTooltipTrigger.SetText("BodyText", Loc.T("UI.Nation.ClaimsTooltip"));
			this.populationHeaderText.SetText(Loc.T("UI.Nation.PopulationHeader"));
			this.claimsHeaderText.SetText(Loc.T("UI.Nation.ClaimsHeader"));
			this.overviewHeaderText.SetText(Loc.T("UI.Nation.Overview"));
			this.militaryHeaderText.SetText(Loc.T("UI.Nation.Military"));
			this.developmentHeaderText.SetText(Loc.T("UI.Nation.Development"));
			this.peopleHeaderText.SetText(Loc.T("UI.Nation.People"));
			this.publicOpinionText.SetText(Loc.T("UI.Nation.PublicOpinion"));
			this.priorityHeader1.SetText(Loc.T("UI.Nation.Priority"));
			this.priorityHeader2.SetText(Loc.T("UI.Nation.Progress"));
			this.directInvestButtonText.SetText(Loc.T("UI.Nation.DirectInvestButtonText"));
			this.alliesHeader.SetText(Loc.T("UI.Nation.Allies"));
			this.rivalsHeaders.SetText(Loc.T("UI.Nation.Rivals"));
			this.warsHeader.SetText(Loc.T("UI.Nation.Wars"));
			this.manageRelationsButtonText.SetText(Loc.T("UI.Nation.Manage"));
			this.prioritiesTabText.SetText(Loc.T("UI.Nation.PrioritiesTab"));
			this.disableControlPointsButtonText.SetText(Loc.T("UI.Nation.DisableControlPointsButton"));
			this.disbaleControlPointsTip.SetText("BodyText", Loc.T("UI.Nation.DisableControlPointTip"));
			this.confirmDisableControlPointHeaderText.SetText(Loc.T("UI.Nation.DisableControlPointsWindowHeader"));
			this.confirmDisableControlConfirmButtonText.SetText(Loc.T("UI.Nation.DisableControlPointConfirm"));
			this.confirmDisableControlCancelButtonText.SetText(Loc.T("UI.Nation.DisableControlPointCancel"));
			this.autoAbandonToggleText.SetText(Loc.T("UI.Nation.AutoAbandonToggleText"));
			this.directInvestPanel.SetActive(false);
			GameControl.eventManager.AddListener<RegionStateSelected>(new EventManager.EventDelegate<RegionStateSelected>(this.ShowNationPanel), null, null, false, false);
			GameControl.eventManager.AddListener<ControlPointTargetSelected>(new EventManager.EventDelegate<ControlPointTargetSelected>(this.ShowNationPanel), null, null, false, false);
			GameControl.eventManager.AddListener<SpaceFacilityMapObjectSelected>(new EventManager.EventDelegate<SpaceFacilityMapObjectSelected>(this.ShowRegionMapObjectPanel), null, null, false, false);
			GameControl.eventManager.AddListener<AlienRegionMapEntitySelected>(new EventManager.EventDelegate<AlienRegionMapEntitySelected>(this.ShowRegionMapObjectPanel), null, null, false, false);
			GameControl.eventManager.AddListener<DeTargetOpenControlPoint>(new EventManager.EventDelegate<DeTargetOpenControlPoint>(this.OnDeTargetOpenControlPoints), null, null, false, false);
			GameControl.eventManager.AddListener<TargetControlPoints>(new EventManager.EventDelegate<TargetControlPoints>(this.OnTargetControlPoints), null, null, false, false);
			GameControl.eventManager.AddListener<TargetOpenControlPoint>(new EventManager.EventDelegate<TargetOpenControlPoint>(this.OnTargetOpenControlPoint), null, null, false, false);
			GameControl.eventManager.AddListener<DeTargetControlPoints>(new EventManager.EventDelegate<DeTargetControlPoints>(this.OnDeTargetControlPoints), null, null, false, false);
			GameControl.eventManager.AddListener<NationIPManagerRequested>(new EventManager.EventDelegate<NationIPManagerRequested>(this.OnNationIPManagerRequested), null, null, true, false);
			this.InitializeDirectInvestPanel();
			NationInfoController.weightStr[0] = TIUtilities.BlackLine(Loc.T("UI.Nation.Weight0"));
			NationInfoController.weightStr[1] = TIUtilities.RedLine(Loc.T("UI.Nation.Weight1"));
			NationInfoController.weightStr[2] = TIUtilities.BlueLine(Loc.T("UI.Nation.Weight2"));
			NationInfoController.weightStr[3] = TIUtilities.GreenLine(Loc.T("UI.Nation.Weight3"));
			NationInfoController.weightSprite[0] = GameControl.assetLoader.LoadAssetForSpriteAssignment("icons_2d/ICO_Weight0_priority");
			NationInfoController.weightSprite[1] = GameControl.assetLoader.LoadAssetForSpriteAssignment("icons_2d/ICO_Weight1_priority");
			NationInfoController.weightSprite[2] = GameControl.assetLoader.LoadAssetForSpriteAssignment("icons_2d/ICO_Weight2_priority");
			NationInfoController.weightSprite[3] = GameControl.assetLoader.LoadAssetForSpriteAssignment("icons_2d/ICO_Weight3_priority");
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.NationDetail, new Action(this.CloseNationPanel));
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.EarthMapObjectDetail, new Action(this.CloseMapObjectPanel));
			this.SetTooltips();
			this.nationIdeologyPortions[0].fillAmount = 1f;
			this.nationIdeologyPortions[0].color = Color.gray;
			this.nationIdeologyPortions[0].enabled = true;
			for (int i = 1; i < this.nationIdeologyPortions.Count; i++)
			{
				this.nationIdeologyPortions[i].enabled = false;
			}
			this.priorityList.SetListSize<PriorityListItemController>(Enums.PriorityTypes.Length, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.priorityList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationInfoController.<>o__194.<>p__0 == null)
					{
						NationInfoController.<>o__194.<>p__0 = CallSite<Func<CallSite, object, PriorityListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PriorityListItemController), typeof(NationInfoController)));
					}
					NationInfoController.<>o__194.<>p__0.Target(NationInfoController.<>o__194.<>p__0, enumerator.Current).Init(this, Enums.PriorityTypes[num++]);
				}
			}
			this.InitializeRelationsPanel();
			this.InitNuclearOption();
			this.InitializeDesignPresetPanel();
		}

		// Token: 0x06005185 RID: 20869 RVA: 0x0023C6B0 File Offset: 0x0023A8B0
		public override void Show()
		{
			base.Show();
			this.mapObjectDetailCanvas.gameObject.SetActive(true);
			this.Refresh();
		}

		// Token: 0x06005186 RID: 20870 RVA: 0x0023C6CF File Offset: 0x0023A8CF
		public override void Hide()
		{
			this.nationPanelCanvas.enabled = false;
			this.mapObjectDetailCanvas.gameObject.SetActive(false);
			this.HideTooltips();
			this.HideTutorials();
			base.Hide();
		}

		// Token: 0x06005187 RID: 20871 RVA: 0x0023C700 File Offset: 0x0023A900
		public override void Refresh()
		{
			if (this.nationPanelCanvas.enabled)
			{
				TINationState nation = this.nation;
				if (nation == null || !nation.extant)
				{
					this.CloseAnySecondaryPanels(null, false);
					this.Hide();
					this.nationDataDirty = false;
					this.councilorListDataDirty = false;
					return;
				}
				if (this.nationDataDirty)
				{
					this.UpdateNationPanel();
				}
				else if (this.councilorListDataDirty)
				{
					this.UpdateCouncilorList();
				}
				if (!base.Paused)
				{
					if (this.timeToNextUpdate_s <= 0f)
					{
						this.UpdateNationPanel();
						this.timeToNextUpdate_s = 15f;
					}
					else
					{
						this.timeToNextUpdate_s -= Time.unscaledDeltaTime;
					}
				}
			}
			this.nationDataDirty = false;
			this.councilorListDataDirty = false;
		}

		// Token: 0x06005188 RID: 20872 RVA: 0x0023C7B8 File Offset: 0x0023A9B8
		public bool CloseAnySecondaryPanels(GameObject exceptPanel, bool allowGeneric)
		{
			bool flag = false;
			if (this.nationRelationsManagerPanel != null && this.nationRelationsManagerPanel.activeSelf && exceptPanel != this.nationRelationsManagerPanel)
			{
				this.CloseRelationsPanel();
				flag = true;
			}
			if (this.directInvestPanel != null && this.directInvestPanel.activeSelf && exceptPanel != this.directInvestPanel)
			{
				this.CloseDirectInvestPanel();
				flag = true;
			}
			if (this.designPresetPanel != null && this.designPresetPanel.activeSelf && !allowGeneric && exceptPanel != this.designPresetPanel)
			{
				this.CloseDesignPresetPanel();
				flag = true;
			}
			if (this.confirmDisableControlPointPanel != null && this.confirmDisableControlPointPanel.activeSelf && exceptPanel != this.confirmDisableControlPointPanel)
			{
				this.CloseSelfDisablePanel();
				flag = true;
			}
			if (this.nuclearWeaponsPanel != null && this.nuclearWeaponsPanel.activeSelf && exceptPanel != this.nuclearWeaponsPanel && (!this.currentlyNuclearTargeting || this.nuclearTargeting.GetPossibleTargets.Count == 0))
			{
				this.CloseNuclearWeaponsPanel();
				flag = true;
			}
			return flag;
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x0023C8DA File Offset: 0x0023AADA
		public void ForceShowNationPanel(TIRegionState region)
		{
			this.ShowNationPanel(region);
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x0023C8E3 File Offset: 0x0023AAE3
		private void ShowNationPanel(ControlPointTargetSelected e)
		{
			this.ShowNationPanel(e.controlPoint.ref_region);
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x0023C8F6 File Offset: 0x0023AAF6
		private void ShowNationPanel(RegionStateSelected e)
		{
			this.ShowNationPanel(e.region);
		}

		// Token: 0x0600518C RID: 20876 RVA: 0x0023C904 File Offset: 0x0023AB04
		private void ShowRegionMapObjectPanel(SpaceFacilityMapObjectSelected e)
		{
			this.ShowMapObjectPanel(e.regionSpaceFacility);
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x0023C912 File Offset: 0x0023AB12
		private void ShowRegionMapObjectPanel(AlienRegionMapEntitySelected e)
		{
			this.ShowMapObjectPanel(e.alienEntity);
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x0023C920 File Offset: 0x0023AB20
		private void UpdateNationPanel(NationDataUpdated e)
		{
			this.nationDataDirty = true;
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x0023C92C File Offset: 0x0023AB2C
		private void UpdateNationPanel(ControlPointDataUpdated e)
		{
			this.nationDataDirty = true;
			if (!TIGameState.Valid(e.controlPoint) || e.controlPoint.nation == null || e.controlPoint.executive)
			{
				if (this.nationRelationsManagerPanel.activeInHierarchy)
				{
					this.CloseRelationsPanel();
				}
				if (this.nuclearWeaponsPanel.activeInHierarchy)
				{
					this.CloseNuclearWeaponsPanel();
				}
			}
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x0023C996 File Offset: 0x0023AB96
		private void UpdateNationPanel(CustomPriorityPresetsChanged e)
		{
			this.nationDataDirty = true;
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x0023C99F File Offset: 0x0023AB9F
		private void UpdateCouncilorList(CouncilCompositionChanged e)
		{
			if (this.nation != null)
			{
				TIGameState location = e.location;
				if (((location != null) ? location.ref_nation : null) == this.nation)
				{
					this.councilorListDataDirty = true;
				}
			}
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x0023C9D5 File Offset: 0x0023ABD5
		private void UpdateCouncilorList(CouncilorMissionUpdated e)
		{
			if (e.councilor.OnEarth && e.councilor.ref_nation == this.nation && this.nation != null)
			{
				this.councilorListDataDirty = true;
			}
		}

		// Token: 0x06005193 RID: 20883 RVA: 0x0023CA11 File Offset: 0x0023AC11
		private void UpdateCouncilorList(CouncilorPositionUpdated e)
		{
			if (e.location.ref_nation == this.nation && this.nation != null)
			{
				this.councilorListDataDirty = true;
			}
		}

		// Token: 0x06005194 RID: 20884 RVA: 0x0023CA40 File Offset: 0x0023AC40
		private void UpdateCouncilorList(CouncilorDepartsRegion e)
		{
			if (e.region.ref_nation == this.nation && this.nation != null)
			{
				this.councilorListDataDirty = true;
			}
		}

		// Token: 0x06005195 RID: 20885 RVA: 0x0023CA6F File Offset: 0x0023AC6F
		private void UpdateMapObjectPanel(RegionDataUpdated e)
		{
			if (this.mapObjectDetailCanvas.enabled && e.region == this.displayedRegionLocationState.ref_region)
			{
				this.UpdateMapObjectPanel(this.displayedRegionLocationState);
			}
		}

		// Token: 0x06005196 RID: 20886 RVA: 0x0023CAA2 File Offset: 0x0023ACA2
		private void AutocloseNationPanel(InfoScreenOpened e)
		{
			if (this.Visible() && this.nationPanelCanvas.enabled)
			{
				this.CloseAnySecondaryPanels(null, false);
				this.Hide();
				GameControl.eventManager.AddListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreNationPanel), null, null, true, false);
			}
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x0023CAE2 File Offset: 0x0023ACE2
		private void AutocloseMapObjectPanel(InfoScreenOpened e)
		{
			if (this.Visible() && this.mapObjectDetailCanvas.enabled)
			{
				this.Hide();
				GameControl.eventManager.AddListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreMapObjectPanel), null, null, true, false);
			}
		}

		// Token: 0x06005198 RID: 20888 RVA: 0x0023CB1C File Offset: 0x0023AD1C
		private void RestoreNationPanel(InfoScreenClosed e)
		{
			this.Show();
			if (this.region != null && GameControl.control.viewMgr.currentView == ViewType.PoliticalMap)
			{
				this.ShowNationPanel(this.region);
			}
			this.StartNationPanelTutorial();
			if (this.nationTabManager.activeTab == this.prioritiesTabController)
			{
				this.StartPrioritiesTutorial();
			}
			GameControl.eventManager.RemoveListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreNationPanel), null);
		}

		// Token: 0x06005199 RID: 20889 RVA: 0x0023CB96 File Offset: 0x0023AD96
		private void RestoreMapObjectPanel(InfoScreenClosed e)
		{
			this.Show();
			GameControl.eventManager.RemoveListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreMapObjectPanel), null);
		}

		// Token: 0x0600519A RID: 20890 RVA: 0x0023CBB5 File Offset: 0x0023ADB5
		private void OnTargetControlPoints(TargetControlPoints e)
		{
			this.targetingOwnedCPs = true;
			this.currentMission = e.missionTemplate;
			this.currentMissionCouncilor = e.councilor;
			if (this.Visible() && this.nationPanelCanvas.enabled)
			{
				this.AssignControlPoints();
			}
		}

		// Token: 0x0600519B RID: 20891 RVA: 0x0023CBF1 File Offset: 0x0023ADF1
		private void OnDeTargetControlPoints(DeTargetControlPoints e)
		{
			this.targetingOwnedCPs = false;
			this.currentMission = null;
			this.currentMissionCouncilor = null;
			if (this.Visible() && this.nationPanelCanvas.enabled)
			{
				this.AssignControlPoints();
			}
		}

		// Token: 0x0600519C RID: 20892 RVA: 0x0023CC23 File Offset: 0x0023AE23
		private void OnTargetOpenControlPoint(TargetOpenControlPoint e)
		{
			this.targetingNeutralCP = true;
			this.currentMission = e.missionTemplate;
			this.currentMissionCouncilor = e.councilor;
			if (this.Visible() && this.nationPanelCanvas.enabled)
			{
				this.AssignControlPoints();
			}
		}

		// Token: 0x0600519D RID: 20893 RVA: 0x0023CC5F File Offset: 0x0023AE5F
		private void OnDeTargetOpenControlPoints(DeTargetOpenControlPoint e)
		{
			this.targetingNeutralCP = false;
			this.currentMission = null;
			this.currentMissionCouncilor = null;
			if (this.Visible() && this.nationPanelCanvas.enabled)
			{
				this.AssignControlPoints();
			}
		}

		// Token: 0x0600519E RID: 20894 RVA: 0x0023CC91 File Offset: 0x0023AE91
		private void OnNationIPManagerRequested(NationIPManagerRequested e)
		{
			this.ForceShowNationPanel(e.region);
			if (this.nationTabManager.activeTab != this.prioritiesTab)
			{
				this.nationTabManager.Toggle(this.prioritiesTab);
			}
		}

		// Token: 0x0600519F RID: 20895 RVA: 0x0023CCC8 File Offset: 0x0023AEC8
		public void FlagClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_RegionSelect", false, false);
			TIUtilities.GotoGameState(this.region, true, true, true, true, false, -1f);
		}

		// Token: 0x060051A0 RID: 20896 RVA: 0x0023CCEB File Offset: 0x0023AEEB
		public void EarthClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_NaturalSpaceObjectSelect", false, false);
			TIUtilities.GotoGameState(this.region.spaceBody, true, true, true, true, false, -1f);
		}

		// Token: 0x060051A1 RID: 20897 RVA: 0x0023CD13 File Offset: 0x0023AF13
		public void ExitButtonClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x060051A2 RID: 20898 RVA: 0x0023CD34 File Offset: 0x0023AF34
		private void CheckforMainCanvasClose()
		{
			if (this.nationPanelCanvas != null && !this.nationPanelCanvas.enabled && this.mapObjectDetailCanvas != null && !this.mapObjectDetailCanvas.enabled)
			{
				this.Hide();
				GameControl.eventManager.RemoveListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.AutocloseNationPanel), null);
			}
		}

		// Token: 0x060051A3 RID: 20899 RVA: 0x0023CD94 File Offset: 0x0023AF94
		private void AddNationPanelListeners()
		{
			GameControl.eventManager.AddListener<NationDataUpdated>(new EventManager.EventDelegate<NationDataUpdated>(this.UpdateNationPanel), null, this.nation, true, false);
			GameControl.eventManager.AddListener<ControlPointDataUpdated>(new EventManager.EventDelegate<ControlPointDataUpdated>(this.UpdateNationPanel), null, this.nation, true, false);
			GameControl.eventManager.AddListener<CustomPriorityPresetsChanged>(new EventManager.EventDelegate<CustomPriorityPresetsChanged>(this.UpdateNationPanel), null, null, true, false);
			GameControl.eventManager.AddListener<CouncilCompositionChanged>(new EventManager.EventDelegate<CouncilCompositionChanged>(this.UpdateCouncilorList), null, null, true, false);
			GameControl.eventManager.AddListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateCouncilorList), null, this.nation, true, false);
			GameControl.eventManager.AddListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.UpdateCouncilorList), null, this.nation, true, false);
			GameControl.eventManager.AddListener<CouncilorDepartsRegion>(new EventManager.EventDelegate<CouncilorDepartsRegion>(this.UpdateCouncilorList), null, this.nation, true, false);
			GameControl.eventManager.AddListener<ArmyMajorStatusUpdate>(new EventManager.EventDelegate<ArmyMajorStatusUpdate>(this.OnArmyMajorStatusUpdate), null, this.nation, false, false);
		}

		// Token: 0x060051A4 RID: 20900 RVA: 0x0023CE90 File Offset: 0x0023B090
		private void RemoveNationPanelListeners()
		{
			GameControl.eventManager.RemoveListener<NationDataUpdated>(new EventManager.EventDelegate<NationDataUpdated>(this.UpdateNationPanel), null);
			GameControl.eventManager.RemoveListener<ControlPointDataUpdated>(new EventManager.EventDelegate<ControlPointDataUpdated>(this.UpdateNationPanel), null);
			GameControl.eventManager.RemoveListener<CustomPriorityPresetsChanged>(new EventManager.EventDelegate<CustomPriorityPresetsChanged>(this.UpdateNationPanel), null);
			GameControl.eventManager.RemoveListener<CouncilCompositionChanged>(new EventManager.EventDelegate<CouncilCompositionChanged>(this.UpdateCouncilorList), null);
			GameControl.eventManager.RemoveListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateCouncilorList), null);
			GameControl.eventManager.RemoveListener<CouncilorPositionUpdated>(new EventManager.EventDelegate<CouncilorPositionUpdated>(this.UpdateCouncilorList), null);
			GameControl.eventManager.RemoveListener<CouncilorDepartsRegion>(new EventManager.EventDelegate<CouncilorDepartsRegion>(this.UpdateCouncilorList), null);
			GameControl.eventManager.RemoveListener<ArmyMajorStatusUpdate>(new EventManager.EventDelegate<ArmyMajorStatusUpdate>(this.OnArmyMajorStatusUpdate), null);
		}

		// Token: 0x060051A5 RID: 20901 RVA: 0x0023CF58 File Offset: 0x0023B158
		private void ShowNationPanel(TIRegionState region)
		{
			TIRegionState tiregionState = this.region;
			TINationState nation = this.nation;
			this.RemoveNationPanelListeners();
			this.region = region;
			this.nation = region.nation;
			this.AddNationPanelListeners();
			if (!this.Visible() || !this.nationPanelCanvas.enabled)
			{
				this.UpdateNationPanel();
				if (!this.Visible())
				{
					this.Show();
				}
				this.nationPanelCanvas.enabled = true;
				base.canvasManager.SetActiveInfoPanel(InfoPanel.NationDetail, 0f);
				GameControl.eventManager.AddListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.AutocloseNationPanel), null, null, true, false);
			}
			else if (tiregionState != region || nation != this.nation)
			{
				this.UpdateNationPanel();
			}
			this.StartNationPanelTutorial();
			if (this.nationTabManager.activeTab == this.prioritiesTabController)
			{
				this.StartPrioritiesTutorial();
			}
			if (nation != this.nation)
			{
				this.CloseAnySecondaryPanels(this.nuclearWeaponsPanel, true);
			}
		}

		// Token: 0x060051A6 RID: 20902 RVA: 0x0023D054 File Offset: 0x0023B254
		private void CloseNationPanel()
		{
			this.RemoveNationPanelListeners();
			GeneralControlsController.ConditionalCancelSelectedOtherState(this.nation);
			GeneralControlsController.ConditionalCancelSelectedOtherState(this.region);
			this.nation = null;
			this.region = null;
			if (this.nationPanelCanvas != null)
			{
				this.nationPanelCanvas.enabled = false;
			}
			this.HideTooltips();
			this.CloseAnySecondaryPanels(null, false);
			this.CheckforMainCanvasClose();
			this.HideTutorials();
		}

		// Token: 0x060051A7 RID: 20903 RVA: 0x0023D0C0 File Offset: 0x0023B2C0
		private void UpdateNationPanel()
		{
			if (this.nation == null || this.region == null || !this.nation.extant)
			{
				base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
				return;
			}
			this.UpdatePrimaryDisplayElements();
			this.UpdateArmyList();
			this.UpdatePoliciesPanel();
			this.UpdateRegionList();
			this.ResetDirectInvestPanel(this.nation);
			this.UpdatePriorityList();
			NationInfoController.PopulateNationPriorityDropdown(this.priorityPresetDropdown, this.nation, base.activePlayer, ref this.priorityPresetDictionary);
			this.UpdateCouncilorList();
			this.UpdateAllyGrid();
			this.UpdateWarGrid();
			this.UpdateRivalryGrid();
			if (this.nationRelationsManagerPanel.activeInHierarchy)
			{
				this.UpdateRelationsList();
			}
			if (this.nationTabManager.activeTab != null)
			{
				this.nationTabManager.activeTab.UpdateSize();
			}
		}

		// Token: 0x060051A8 RID: 20904 RVA: 0x0023D1A0 File Offset: 0x0023B3A0
		private string warTip()
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Nation.AtWar")).AppendLine();
			foreach (TIWarState tiwarState in this.nation.currentWarStates)
			{
				stringBuilder.AppendLine(tiwarState.displayName);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051A9 RID: 20905 RVA: 0x0023D21C File Offset: 0x0023B41C
		private void UpdatePrimaryDisplayElements()
		{
			this.nationNameText.SetText(this.nation.displayName);
			if (this.nation.executiveFaction != null)
			{
				FactionView viewofFaction = base.activePlayer.GetViewofFaction(this.nation.executiveFaction);
				if (this.nation.executiveFaction != base.activePlayer && viewofFaction.showLeader)
				{
					this.executiveLeaderBackground.color = this.nation.executiveFaction.template.color;
					this.executiveLeaderBackground.enabled = true;
					this.executiveLeaderImage.sprite = this.nation.executiveFaction.leaderIcon;
					this.executiveLeaderTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.ExecutiveLeaderTooltip(this.nation.executiveFaction, this.nation));
					this.executiveLeaderImageObject.SetActive(true);
				}
				else
				{
					this.executiveLeaderBackground.enabled = false;
					this.executiveLeaderImage.sprite = this.nation.executiveFaction.factionIcon256;
					this.executiveLeaderTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.LesserExecutiveLeaderTooltip(this.nation.executiveFaction, this.nation));
					this.executiveLeaderImageObject.SetActive(true);
				}
				if (this.nation.ExecutivePowerConsolidated)
				{
					this.executiveLeaderConsolidatedVisualization.enabled = true;
					this.executiveLeaderCountdown.enabled = false;
				}
				else
				{
					this.executiveLeaderConsolidatedVisualization.enabled = false;
					this.executiveLeaderCountdown.SetText(Loc.T("UI.Nation.ExecutiveConsolidationTimer", new object[] { this.nation.daysUntilExecutivePowerConsolidated.ToString("N0") }));
					this.executiveLeaderCountdown.enabled = true;
				}
			}
			else
			{
				this.executiveLeaderImageObject.SetActive(false);
				this.executiveLeaderConsolidatedVisualization.enabled = false;
				this.executiveLeaderCountdown.enabled = false;
			}
			this.executiveLeaderRelationsButton.interactable = this.nation.executiveFaction == base.activePlayer;
			this.nukeButtonPanel.SetActive(this.nation.numNuclearWeapons > 0);
			this.nukeButton.interactable = this.nation.numNuclearWeapons > 0 && this.nation.executiveFaction == base.activePlayer;
			this.nukeChevrons.SetActive(this.nukeButton.interactable && this.nation.wars.Count > 0);
			this.regionNameText.SetText(this.region.displayName);
			this.regionIconsText.SetText(this.region.IconString(base.activePlayer));
			if (this.nation.inFederation)
			{
				string text = this.nation.federation.displayName;
				if (this.nation.federation.leadNation == this.nation)
				{
					text = new StringBuilder(text).Append(" ").Append(TemplateManager.global.starInlineSpritePath).ToString();
				}
				this.specialRelationshipName.SetText(text);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.nation.federation.flagResource, this.specialRelationshipImage);
				GameControl.assetLoader.LoadAssetForImageAssignment(this.nation.federation.flagResource, this.statsFederationImage);
				this.spaceFundingFederationValue.SetText(TIUtilities.FormatBigNumber((double)this.nation.spaceFundingIncome_month, 1, false));
				this.boostFederationValue.SetText(TIUtilities.FormatBigOrSmallNumber(this.nation.boostIncome_month_dekatons, 1, 2, 0, false, false));
				this.specialRelationshipPanelObject.SetActive(true);
				this.statsFederationImageObject.SetActive(true);
				this.federationValuesObject.SetActive(true);
			}
			else if (this.nation.breakaway)
			{
				this.specialRelationshipName.SetText(new StringBuilder(this.nation.breakawayParent.displayName).Append(" ").Append(TemplateManager.global.unrestInlineSpritePath));
				this.specialRelationshipImage.sprite = this.nation.breakawayParent.flag;
				this.specialRelationshipPanelObject.SetActive(true);
				this.statsFederationImageObject.SetActive(false);
				this.federationValuesObject.SetActive(false);
			}
			else
			{
				this.specialRelationshipPanelObject.SetActive(false);
				this.statsFederationImageObject.SetActive(false);
				this.federationValuesObject.SetActive(false);
			}
			if (this.nation.alienNation)
			{
				this.headerBackground.color = GameStateManager.AlienFaction().template.color;
			}
			else
			{
				this.headerBackground.color = (this.nation.breakaway ? this.breakawayColor : Color.white);
			}
			this.flagImage.sprite = this.nation.flag;
			this.statsFlagImage.sprite = this.nation.flag;
			this.statsCouncilImage.sprite = base.activePlayer.factionIcon64UI;
			if (this.nation.atWar)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathWarIcon, this.conflictStatusImage);
				this.conflictStatusTooltipTrigger.SetDelegate("BodyText", () => this.warTip());
			}
			else
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathPeaceIcon, this.conflictStatusImage);
				this.conflictStatusTooltipTrigger.SetDelegate("BodyText", () => Loc.T("UI.Nation.AtPeace"));
			}
			this.milTechText.SetText(new StringBuilder(this.nation.GetMilitaryDescriptiveStringAndValue(1)).Append(NationInfoController.numberToArrow((double)(this.nation.militaryTechLevel - this.nation.historyMiltech[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.numNukesValue.SetText(new StringBuilder(TemplateManager.global.nukesInlineSpritePath).Append((this.nation.nuclearProgram || this.nation.numNuclearWeapons > 0) ? this.nation.numNuclearWeapons.ToString() : TemplateManager.global.noneIconInlineSpritePath).Append(NationInfoController.numberToArrow((double)(this.nation.numNuclearWeapons - this.nation.historyNukes[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			GameControl.assetLoader.LoadAssetForImageAssignment(this.nation.navalFreedom ? TIGlobalConfig.globalConfig.pathNavalArmyIcon : TIGlobalConfig.globalConfig.pathNoNavyMovementIcon, this.navalStatusIcon);
			this.navalScoreText.SetText(this.nation.NavalFreedomStringValue(true));
			this.numArmiesText.SetText(Loc.T("UI.NationPriorityAccumulation", new object[]
			{
				this.nation.numStandardArmies.ToString(),
				this.nation.allowedArmies.ToString()
			}));
			if (this.nation.canBuildSTOSquadrons)
			{
				this.numSTOsIconObject.SetActive(true);
				TMP_Text tmp_Text = this.numSTOsText;
				string text2 = "UI.Nation.STOFighters";
				object[] array = new object[3];
				array[0] = this.nation.availableSTOFighters.ToString();
				array[1] = this.nation.numSTOFighters.ToString();
				array[2] = this.nation.regions.Sum<TIRegionState>((TIRegionState x) => x.maxSTOFighters);
				tmp_Text.SetText(Loc.T(text2, array));
				this.numSTOsObject.SetActive(true);
				this.StartBuildExofighterTutorial();
			}
			else
			{
				this.numSTOsIconObject.SetActive(false);
				this.numSTOsObject.SetActive(false);
			}
			this.democracyText.SetText(new StringBuilder(this.nation.GetDemocracyDescriptiveStringAndValue(1)).Append(NationInfoController.numberToArrow((double)(this.nation.democracy - this.nation.historyDemocracy[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.stabilityText.SetText(new StringBuilder(this.nation.GetUnrestDescriptiveStringAndValue(1)).Append(NationInfoController.numberToArrow((double)(this.nation.unrest - this.nation.historyUnrest[31]), NationInfoController.WhatIsGood.downIsGood, 0f, 5f)).Append(this.nation.UnrestRestStateInlineSpritePath()));
			this.GDPValue.SetText(new StringBuilder(this.nation.GDPstring).Append(NationInfoController.numberToArrow(this.nation.GDP - this.nation.historyGDP[31], NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.GDPPerCapitaValue.SetText(new StringBuilder(this.nation.perCapitaGDPstr).Append(NationInfoController.numberToArrow((double)((int)this.nation.perCapitaGDP - (int)(this.nation.historyGDP[31] / ((double)this.nation.historyPopulation[31] * 1000000.0))), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.inequalityText.SetText(new StringBuilder(this.nation.GetInequalityDescriptiveStringAndValue(1)).Append(NationInfoController.numberToArrow((double)(this.nation.inequality - this.nation.historyInequality[31]), NationInfoController.WhatIsGood.downIsGood, 0f, 5f)));
			this.populationValueText.SetText(new StringBuilder(TemplateManager.global.populationInlineSpritePath).Append(Loc.T("UI.Nation.PopulationValue", new object[] { this.nation.population_Millions.ToString("N1") })).Append(NationInfoController.numberToArrow((double)(this.nation.population_Millions - this.nation.historyPopulation[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.cohesionText.SetText(new StringBuilder(this.nation.GetCohesionDescriptiveStringAndValue(1)).Append(this.nation.CohesionRestStateInlineSpritePath()));
			this.educationText.SetText(new StringBuilder(this.nation.GetEducationDescriptiveStringAndValue(1)).Append(NationInfoController.numberToArrow((double)(this.nation.education - this.nation.historyEducation[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			GameControl.assetLoader.LoadAssetForImageAssignment(this.nation.SustainabilityIcon(), this.sustainabilityIcon);
			this.sustainabilityText.SetText(new StringBuilder(TINationState.SustainabilityValueForDisplay(this.nation.sustainability)).Append(NationInfoController.numberToArrow((double)(-1f * (this.nation.sustainability - this.nation.historySustainability[31])), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			float num = this.nation.GetPublicOpinionProportion(FactionIdeology.Undecided);
			int num2 = 1;
			foreach (FactionIdeology factionIdeology in from x in this.nation.publicOpinion.Keys
				where x != FactionIdeology.Undecided
				select x into y
				orderby TIFactionIdeologyTemplate.GetIdeologyTemplate(y).sortOrder descending
				select y)
			{
				this.nationIdeologyPortions[num2].color = TIFactionIdeologyTemplate.GetFactionByIdeology(factionIdeology).template.color;
				this.nationIdeologyPortions[num2].fillAmount = 1f - num;
				this.nationIdeologyPortions[num2++].enabled = true;
				num += this.nation.publicOpinion[factionIdeology];
			}
			this.investmentNationValue.SetText(new StringBuilder(TIUtilities.FormatSmallNumber(this.nation.BaseInvestmentPoints_month(), 2, 0, true, false)).Append(NationInfoController.numberToArrow((double)(this.nation.BaseInvestmentPoints_month() - this.nation.historyInvestmentPoints[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.investmentCouncilValue.SetText(TIUtilities.FormatSmallNumber(this.nation.GetCouncilInvestmentPointShare(base.activePlayer), 2, 0, true, false));
			this.spaceFundingNationValue.SetText(new StringBuilder(TIUtilities.FormatBigNumber((double)this.nation.spaceFunding_month, 1, false)).Append(NationInfoController.numberToArrow((double)(this.nation.spaceFunding_month - this.nation.historySpaceFunding[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.spaceFundingCouncilValue.SetText(TIUtilities.FormatBigNumber((double)this.nation.GetMonthlyCouncilResourceShare(base.activePlayer, FactionResource.Money, false), 1, false));
			this.scienceNationValue.SetText(new StringBuilder(TIUtilities.FormatBigOrSmallNumber(this.nation.research_month, 1, 2, 0, false, false)).Append(NationInfoController.numberToArrow((double)(this.nation.research_month - this.nation.historyResearch[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.scienceCouncilValue.SetText(TIUtilities.FormatBigOrSmallNumber(this.nation.GetMonthlyCouncilResourceShare(base.activePlayer, FactionResource.Research, false), 1, 7, 0, false, false));
			this.boostNationValue.SetText(new StringBuilder(TIUtilities.FormatBigOrSmallNumber(this.nation.currentBoost_month, 1, 2, 0, false, false)).Append(NationInfoController.numberToArrow((double)(this.nation.currentBoost_month - this.nation.historyBoost[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.boostCouncilValue.SetText(TIUtilities.FormatBigOrSmallNumber(this.nation.GetMonthlyCouncilResourceShare(base.activePlayer, FactionResource.Boost, false), 1, 2, 0, false, false));
			this.missionControlNationValue.SetText(new StringBuilder(Loc.T("UI.Nation.MissionControlValue", new object[]
			{
				this.nation.currentMissionControl.ToString("N0"),
				this.nation.maxMissionControl.ToString("N0")
			})).Append(NationInfoController.numberToArrow((double)(this.nation.currentMissionControl - this.nation.historyMissionControl[31]), NationInfoController.WhatIsGood.upIsGood, 0f, 5f)));
			this.missionControlCouncilValue.SetText(this.nation.GetMonthlyCouncilResourceShare(base.activePlayer, FactionResource.MissionControl, false).ToString("N0"));
			int num3 = this.nation.armies.Count<TIArmyState>((TIArmyState x) => x.armyType != ArmyType.AlienMegafauna && !x.destroyed);
			this.armiesTabText.SetText((num3 == 1) ? Loc.T("UI.Nation.ArmiesTabOne") : Loc.T("UI.Nation.ArmiesTab", new object[] { num3.ToString() }));
			this.regionsTabText.SetText((this.nation.regions.Count == 1) ? Loc.T("UI.Nation.RegionsTabOne") : Loc.T("UI.Nation.RegionsTab", new object[] { this.nation.regions.Count.ToString() }));
			this.developmentSummaryTooltipTrigger.SetDelegate("BodyText", () => Loc.T("UI.Nation.DevelopmentSummary", new object[] { base.activePlayer.displayName }));
			this.AssignControlPoints();
			this.relationsButton1.interactable = this.nation.executiveFaction == base.activePlayer;
		}

		// Token: 0x060051AA RID: 20906 RVA: 0x0023E1B8 File Offset: 0x0023C3B8
		public string TinyControlPointTooltip(TIControlPoint controlPoint)
		{
			TIPriorityPresetTemplate tipriorityPresetTemplate = this.nation.PlayerSettingsMatchTemplate(controlPoint.positionInNation, true);
			StringBuilder stringBuilder = new StringBuilder();
			if (tipriorityPresetTemplate != null)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.PresetTooltip", new object[] { tipriorityPresetTemplate.displayName }));
			}
			else
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.PresetTooltip", new object[] { Loc.T("UI.Nation.Custom") }));
			}
			if (controlPoint.faction == base.activePlayer)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.MyTinyControlPointButtonHelp"));
				float num = controlPoint.diversityBonus.Where<KeyValuePair<PriorityType, float>>((KeyValuePair<PriorityType, float> x) => this.nation.ValidPriority(x.Key)).Average<KeyValuePair<PriorityType, float>>((KeyValuePair<PriorityType, float> x) => x.Value);
				if (num > 0f)
				{
					StringBuilder stringBuilder2 = stringBuilder.AppendLine();
					string text = "UI.Nation.DiversityBonus2";
					object[] array = new object[2];
					array[0] = num.ToPercent("P0");
					array[1] = TIUtilities.ConstructTextList(TIControlPoint.priorityDiversityBonus.Select<KeyValuePair<PriorityType, float>, string>((KeyValuePair<PriorityType, float> x) => TIUtilities.GetPriorityString(x.Key, false)).ToList<string>(), false, false);
					stringBuilder2.AppendLine(Loc.T(text, array));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051AB RID: 20907 RVA: 0x0023E300 File Offset: 0x0023C500
		public void UpdateTinyControlPoints()
		{
			for (int i = 0; i <= 5; i++)
			{
				if (i > this.nation.maxControlPointIndex)
				{
					this.tinyControlPointImage[i].enabled = false;
				}
				else
				{
					TIControlPoint controlPoint = this.nation.GetControlPoint(i);
					if (controlPoint == null)
					{
						this.tinyControlPointImage[i].enabled = false;
					}
					else
					{
						this.tinyControlPointImage[i].enabled = true;
						if (controlPoint.benefitsDisabled)
						{
							GameControl.assetLoader.LoadAssetForImageAssignment("councilor_missions/ICO_crackdown_on", this.tinyControlPointImage[i]);
						}
						else
						{
							this.tinyControlPointImage[i].sprite = controlPoint.GetIcon(true, false);
						}
						if (!controlPoint.owned)
						{
							this.tinyControlPointImage[i].color = this.nation.template.UIColor;
						}
						else
						{
							this.tinyControlPointImage[i].color = new Color(1f, 1f, 1f, 1f);
						}
						this.tinyControlPointTooltip[i].SetDelegate("BodyText", () => this.TinyControlPointTooltip(controlPoint));
						this.tinyControlPointButton[i].interactable = controlPoint.faction == base.activePlayer;
					}
				}
			}
		}

		// Token: 0x060051AC RID: 20908 RVA: 0x0023E464 File Offset: 0x0023C664
		private void AssignControlPoints()
		{
			this.targetingOwnedCPs = GeneralControlsController.CurrentlyTargetingStateType(typeof(TIControlPoint));
			this.targetingNeutralCP = GeneralControlsController.UITargetingMode is TIMissionTargeting_OpenControlPoint;
			this.controlPointGrid.SetListSize<ControlPointGridItemController>(this.nation.controlPoints.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.controlPointGrid.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationInfoController.<>o__234.<>p__0 == null)
					{
						NationInfoController.<>o__234.<>p__0 = CallSite<Func<CallSite, object, ControlPointGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ControlPointGridItemController), typeof(NationInfoController)));
					}
					NationInfoController.<>o__234.<>p__0.Target(NationInfoController.<>o__234.<>p__0, enumerator.Current).SetGridItem(this, this.nation, this.nation.controlPoints[num++], this.flagImage);
				}
			}
			this.UpdateTinyControlPoints();
			this.disableControlPointsButton.interactable = this.nation.CanDisableControlPoints(base.activePlayer);
			this.autoAbandonToggle.SetIsOnWithoutNotify(base.activePlayer.permaAbandonedNations.Contains(this.nation));
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x0023E59C File Offset: 0x0023C79C
		public void OnTinyControlPointClicked(int CPValue)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			base.activePlayer.playerControl.StartAction(new SyncPrioritiesAction(this.nation.controlPoints[CPValue]));
			this.UpdatePriorityList();
		}

		// Token: 0x060051AE RID: 20910 RVA: 0x0023E5D8 File Offset: 0x0023C7D8
		public static string numberToArrow(double delta, NationInfoController.WhatIsGood whatIsGood, float baseValue = 0f, float midValue = 5f)
		{
			switch (whatIsGood)
			{
			case NationInfoController.WhatIsGood.upIsGood:
				if (delta > 0.0)
				{
					return TemplateManager.global.upGreenArrowInlineSpritePath;
				}
				if (delta < 0.0)
				{
					return TemplateManager.global.downRedArrowInlineSpritePath;
				}
				break;
			case NationInfoController.WhatIsGood.downIsGood:
				if (delta > 0.0)
				{
					return TemplateManager.global.upRedArrowInlineSpritePath;
				}
				if (delta < 0.0)
				{
					return TemplateManager.global.downGreenArrowInlineSpritePath;
				}
				break;
			case NationInfoController.WhatIsGood.middleIsGood:
				if (delta > 0.0)
				{
					if (baseValue > midValue)
					{
						return TemplateManager.global.upRedArrowInlineSpritePath;
					}
					if (baseValue <= midValue)
					{
						return TemplateManager.global.upGreenArrowInlineSpritePath;
					}
				}
				else if (delta < 0.0)
				{
					if (baseValue < midValue)
					{
						return TemplateManager.global.downRedArrowInlineSpritePath;
					}
					if (baseValue >= midValue)
					{
						return TemplateManager.global.downGreenArrowInlineSpritePath;
					}
				}
				break;
			case NationInfoController.WhatIsGood.upOrMiddleIsGood:
				if (delta > 0.0)
				{
					return TemplateManager.global.upGreenArrowInlineSpritePath;
				}
				if (baseValue < midValue && delta < 0.0)
				{
					return TemplateManager.global.downRedArrowInlineSpritePath;
				}
				if (delta < 0.0 && baseValue >= midValue)
				{
					return TemplateManager.global.downGreenArrowInlineSpritePath;
				}
				break;
			}
			return string.Empty;
		}

		// Token: 0x060051AF RID: 20911 RVA: 0x0023E70C File Offset: 0x0023C90C
		private static string numberToColor(double delta, NationInfoController.WhatIsGood whatIsGood, float baseValue = 0f, float midValue = 5f)
		{
			switch (whatIsGood)
			{
			case NationInfoController.WhatIsGood.upIsGood:
				if (delta > 0.0)
				{
					return "<color=#85B260>";
				}
				if (delta < 0.0)
				{
					return "<color=#B26A60>";
				}
				break;
			case NationInfoController.WhatIsGood.downIsGood:
				if (delta > 0.0)
				{
					return "<color=#B26A60>";
				}
				return "<color=#85B260>";
			case NationInfoController.WhatIsGood.middleIsGood:
				if (delta > 0.0)
				{
					if (baseValue > midValue)
					{
						return "<color=#B26A60>";
					}
					if (baseValue < midValue)
					{
						return "<color=#85B260>";
					}
				}
				else if (delta < 0.0)
				{
					if (baseValue > midValue)
					{
						return "<color=#85B260>";
					}
					if (baseValue < midValue)
					{
						return "<color=#B26A60>";
					}
				}
				break;
			case NationInfoController.WhatIsGood.upOrMiddleIsGood:
				if (delta > 0.0 || (baseValue >= midValue && delta < 0.0))
				{
					return "<color=#85B260>";
				}
				if (baseValue < midValue && delta < 0.0)
				{
					return "<color=#B26A60>";
				}
				break;
			}
			return "<color=#9BB9C7>";
		}

		// Token: 0x060051B0 RID: 20912 RVA: 0x0023E7F0 File Offset: 0x0023C9F0
		public static string ExecutiveLeaderTooltip(TIFactionState faction, TINationState nation)
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Nation.ExecutiveTooltip", new object[]
			{
				faction.leaderName,
				faction.GetDisplayName(GameControl.control.activePlayer)
			})).AppendLine();
			if (nation.ExecutivePowerConsolidated)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.ExecutiveConsolidation", new object[] { faction.displayNameCapitalizedWithColor }));
			}
			else
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.ExecutiveControlNotConsolidated", new object[]
				{
					faction.displayNameCapitalizedWithColor,
					nation.daysUntilExecutivePowerConsolidated.ToString("N0")
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051B1 RID: 20913 RVA: 0x0023E8A4 File Offset: 0x0023CAA4
		public static string LesserExecutiveLeaderTooltip(TIFactionState faction, TINationState nation)
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Nation.ExecutiveTooltipLessDetail", new object[] { faction.GetDisplayName(GameControl.control.activePlayer) })).AppendLine();
			if (nation.ExecutivePowerConsolidated)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.ExecutiveConsolidation", new object[] { faction.displayNameCapitalizedWithColor }));
			}
			else
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.ExecutiveControlNotConsolidated", new object[]
				{
					faction.displayNameCapitalizedWithColor,
					nation.daysUntilExecutivePowerConsolidated.ToString("N0")
				}));
			}
			if (faction == GameControl.control.activePlayer)
			{
				stringBuilder.AppendLine().Append(Loc.T("UI.Nation.ClickToManageRelations"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051B2 RID: 20914 RVA: 0x0023E978 File Offset: 0x0023CB78
		public static string ControlPointTooltip(TINationState nationState, TIControlPoint controlPoint)
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Nation.ControlPointHelpLine1", new object[]
			{
				nationState.displayName,
				(nationState.numControlPoints - controlPoint.positionInNation).ToString()
			}));
			stringBuilder.AppendLine().AppendLine(controlPoint.controlPointTypeDisplayName);
			if (controlPoint.owned)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpLine2", new object[]
				{
					controlPoint.faction.template.inlineColorString,
					controlPoint.faction.displayName
				}));
			}
			else
			{
				stringBuilder.AppendLine();
			}
			if (controlPoint.ExecutiveImmunity)
			{
				stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.Nation.ControlPointHelpExecutive")));
				if (!controlPoint.owned)
				{
					stringBuilder.AppendLine();
				}
			}
			if (controlPoint.owned)
			{
				if (controlPoint.benefitsDisabled)
				{
					stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpCrackdown", new object[]
					{
						controlPoint.crackdownExpiration.ToCustomDateString(),
						TemplateManager.global.armyCrackdownMalus.ToString("N2")
					}));
				}
				if (controlPoint.defended)
				{
					stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpDefend", new object[] { controlPoint.defendExpiration.ToCustomDateString() }));
				}
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpLine3"));
			stringBuilder.AppendLine(Loc.T(new StringBuilder("UI.Nation.").Append(controlPoint.controlPointType.ToString()).ToString()));
			foreach (TIArmyState tiarmyState in nationState.GetArmiesByControlPoint(controlPoint.positionInNation))
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpArmy", new object[] { tiarmyState.displayName }));
			}
			float investmentFromControlPoint = nationState.GetInvestmentFromControlPoint();
			if (investmentFromControlPoint > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpInvestmentPoints", new object[] { TIUtilities.FormatSmallNumber(investmentFromControlPoint, 7, 0, true, false) }));
			}
			float monthlyMoneyIncomeFromControlPoint = nationState.GetMonthlyMoneyIncomeFromControlPoint(controlPoint.faction);
			if (monthlyMoneyIncomeFromControlPoint > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpSpaceFunding", new object[]
				{
					TemplateManager.global.moneyInlineSpritePath,
					TIUtilities.FormatBigOrSmallNumber(monthlyMoneyIncomeFromControlPoint, 1, 7, 0, false, false)
				}));
			}
			float monthlyResearchFromControlPoint = nationState.GetMonthlyResearchFromControlPoint(controlPoint.faction);
			if (monthlyResearchFromControlPoint > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpResearch", new object[]
				{
					TIUtilities.FormatBigOrSmallNumber(monthlyResearchFromControlPoint, 1, 7, 0, false, false),
					TemplateManager.global.researchInlineSpritePath
				}));
			}
			float monthlyBoostIncomeFromControlPoint = nationState.GetMonthlyBoostIncomeFromControlPoint();
			if (monthlyBoostIncomeFromControlPoint > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpBoost", new object[]
				{
					TIUtilities.FormatBigOrSmallNumber(monthlyBoostIncomeFromControlPoint, 1, 7, 1, false, false),
					TemplateManager.global.boostInlineSpritePath
				}));
			}
			int missionControlFromControlPoint = nationState.GetMissionControlFromControlPoint(controlPoint.positionInNation);
			if (missionControlFromControlPoint > 0)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointHelpMissionControl", new object[]
				{
					missionControlFromControlPoint.ToString("N0"),
					TemplateManager.global.missionControlInlineSpritePath
				}));
			}
			if (nationState.ControlPointMaintenanceCost > 0f)
			{
				string text = Loc.T("UI.Nations.CPMaint7", new object[]
				{
					TIUtilities.HighlightLine(nationState.ControlPointMaintenanceCost.ToString("N2")),
					TemplateManager.global.controlPointInlineSpritePath_empty
				}).Trim();
				stringBuilder.AppendLine(text);
			}
			if (controlPoint.owned && controlPoint.executive)
			{
				if (nationState.ExecutivePowerConsolidated)
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.ExecutiveConsolidation", new object[] { nationState.executiveFaction.displayNameCapitalizedWithColor }));
				}
				else
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.ExecutiveControlNotConsolidated", new object[]
					{
						nationState.executiveFaction.displayNameCapitalizedWithColor,
						nationState.daysUntilExecutivePowerConsolidated.ToString("N0")
					}));
				}
			}
			stringBuilder.AppendLine();
			if (nationState.ControlPointMaintenanceCost > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointCost")).AppendLine();
				if (controlPoint.faction != GameControl.control.activePlayer)
				{
					float annualInfluenceCostOfNextControlPoint = GameControl.control.activePlayer.GetAnnualInfluenceCostOfNextControlPoint(nationState);
					if (annualInfluenceCostOfNextControlPoint > 0f)
					{
						if (annualInfluenceCostOfNextControlPoint < 365.2422f)
						{
							stringBuilder.AppendLine(TIUtilities.HighlightLine(Loc.T("UI.Nation.NextControlPointCost_m", new object[] { TIUtilities.FormatBigOrSmallNumber(annualInfluenceCostOfNextControlPoint / 12f, 1, 7, 0, false, false) }))).AppendLine();
						}
						else
						{
							stringBuilder.AppendLine(TIUtilities.RedLine(Loc.T("UI.Nation.NextControlPointCost", new object[] { TIUtilities.FormatBigOrSmallNumber(annualInfluenceCostOfNextControlPoint / 365.2422f, 1, 7, 0, false, false) }))).AppendLine();
						}
					}
				}
			}
			stringBuilder.AppendLine(Loc.T("UI.Nation.ControlPointDescription"));
			return stringBuilder.ToString();
		}

		// Token: 0x060051B3 RID: 20915 RVA: 0x0023EE8C File Offset: 0x0023D08C
		private static string requiredIPSummaryText(TINationState nation, PriorityType priority)
		{
			return Loc.T("UI.Nation.RequiredInvestmentPoints", new object[] { TIUtilities.FormatSmallNumber(nation.GetRequiredInvestmentPointsForPriority(priority), 1, 0, true, false) });
		}

		// Token: 0x060051B4 RID: 20916 RVA: 0x0023EEBC File Offset: 0x0023D0BC
		public static string BuildPublicOpinionLine(TINationState nation, FactionIdeology ideology, bool region = false)
		{
			float publicOpinionOfFaction = nation.GetPublicOpinionOfFaction(ideology);
			float num;
			nation.historyPublicOpinion[31].TryGetValue(ideology, out num);
			if (ideology == FactionIdeology.Undecided)
			{
				return Loc.T(region ? "UI.Region.PublicOpinionLineNoFaction" : "UI.Nation.PublicOpinionLineNoFaction", new object[]
				{
					GameStateManager.UndecidedIdeology().ideologyStrPublicOpinion,
					nation.GetPublicOpinionOfFaction(FactionIdeology.Undecided).ToPercent("P0"),
					NationInfoController.numberToArrow((double)(publicOpinionOfFaction - num), NationInfoController.WhatIsGood.downIsGood, 0f, 5f)
				});
			}
			TIFactionState factionByIdeology = TIFactionIdeologyTemplate.GetFactionByIdeology(ideology);
			return Loc.T(region ? "UI.Region.PublicOpinionLineFaction" : "UI.Nation.PublicOpinionLineFaction", new object[]
			{
				factionByIdeology.ideology.ideologyStrPublicOpinion,
				factionByIdeology.template.inlineColorString,
				factionByIdeology.displayName,
				publicOpinionOfFaction.ToPercent("P0"),
				NationInfoController.numberToArrow((double)(publicOpinionOfFaction - num), (factionByIdeology == GameControl.control.activePlayer) ? NationInfoController.WhatIsGood.upIsGood : NationInfoController.WhatIsGood.downIsGood, 0f, 5f)
			});
		}

		// Token: 0x060051B5 RID: 20917 RVA: 0x0023EFC0 File Offset: 0x0023D1C0
		public static string BuildPublicOpinionTooltip(TINationState nationState)
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Nation.PublicOpinionHeader")).AppendLine().AppendLine();
			foreach (FactionIdeology factionIdeology in from x in GameStateManager.ActiveHumanIdeologies()
				select x.ideology)
			{
				stringBuilder.AppendLine(NationInfoController.BuildPublicOpinionLine(nationState, factionIdeology, false));
			}
			stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.PublicOpinionHelp1")).AppendLine()
				.AppendLine(Loc.T("UI.Nation.PublicOpinionHelp2"));
			return stringBuilder.ToString();
		}

		// Token: 0x060051B6 RID: 20918 RVA: 0x0023F084 File Offset: 0x0023D284
		private static string ChangeString_Sustainability(TINationState nation, float changeValue, bool useColor)
		{
			if (useColor)
			{
				if (changeValue < 0f)
				{
					return Loc.T("UI.Nation.RecentChange", new object[]
					{
						Loc.T("UI.Nation.Sustainability"),
						TIUtilities.GreenLine(nation.SustainabilityChangeForDisplay(changeValue))
					});
				}
				if (changeValue > 0f)
				{
					return Loc.T("UI.Nation.RecentChange", new object[]
					{
						Loc.T("UI.Nation.Sustainability"),
						TIUtilities.RedLine(nation.SustainabilityChangeForDisplay(changeValue))
					});
				}
			}
			return Loc.T("UI.Nation.RecentChange", new object[]
			{
				Loc.T("UI.Nation.Sustainability"),
				useColor ? TIUtilities.HighlightLine(nation.SustainabilityChangeForDisplay(changeValue)) : nation.SustainabilityChangeForDisplay(changeValue)
			});
		}

		// Token: 0x060051B7 RID: 20919 RVA: 0x0023F138 File Offset: 0x0023D338
		private static string ChangeString(string stat, float changeValue, bool useColor, NationInfoController.WhatIsGood whatIsGood, bool dollars = false, bool pop = false, float baseValue = 0f)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!useColor)
			{
				if (!dollars)
				{
					stringBuilder = stringBuilder.Append(Loc.T("UI.Nation.RecentChange", new object[]
					{
						stat,
						TIUtilities.FormatBigOrSmallNumber(changeValue, 1, 7, 0, false, false)
					}));
				}
				else if (pop)
				{
					stringBuilder = stringBuilder.Append(Loc.T("UI.Nation.RecentChangePop", new object[]
					{
						stat,
						TIUtilities.FormatBigOrSmallNumber(changeValue, 1, 7, 0, false, false)
					}));
				}
				else
				{
					stringBuilder = stringBuilder.Append(Loc.T("UI.Nation.RecentChangeMoney", new object[]
					{
						stat,
						TIUtilities.FormatBigOrSmallNumber(changeValue, 1, 7, 1, false, false)
					}));
				}
			}
			else if (pop)
			{
				string text = TIUtilities.FormatBigOrSmallNumber(changeValue * 1000000f, 0, 0, 0, false, false);
				string text2 = (Mathf.Approximately(changeValue, 0f) ? TIUtilities.HighlightLine(text) : new StringBuilder(NationInfoController.numberToColor((double)changeValue, whatIsGood, baseValue, 5f)).Append(text).Append("</color>").ToString());
				stringBuilder = stringBuilder.AppendLine(Loc.T("UI.Nation.RecentChangePop", new object[] { stat, text2 }));
			}
			else
			{
				string text3 = TIUtilities.ForceValueSign(changeValue, dollars, false, "");
				StringBuilder stringBuilder2 = (Mathf.Approximately(changeValue, 0f) ? new StringBuilder(TIUtilities.HighlightLine(text3)) : new StringBuilder(NationInfoController.numberToColor((double)changeValue, whatIsGood, baseValue, 5f)).Append(text3).Append("</color>"));
				if (dollars)
				{
					stringBuilder = stringBuilder.Append(Loc.T("UI.Nation.RecentChangeMoney", new object[] { stat, stringBuilder2 }));
				}
				else
				{
					stringBuilder = stringBuilder.Append(Loc.T("UI.Nation.RecentChange", new object[] { stat, stringBuilder2 }));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051B8 RID: 20920 RVA: 0x0023F2F8 File Offset: 0x0023D4F8
		private static string RestStateString(string stat, float currentValue, float restStateValue, float movementCap, NationInfoController.WhatIsGood whatIsGood = NationInfoController.WhatIsGood.upOrMiddleIsGood)
		{
			if (currentValue == restStateValue)
			{
				return Loc.T("UI.Nation.AtRestState", new object[] { stat });
			}
			float num = Mathf.Min(movementCap, Mathf.Abs(currentValue - restStateValue)) * ((restStateValue > currentValue) ? 1f : (-1f));
			string text;
			string text2;
			if (Mathf.Approximately(num, 0f))
			{
				text = TIUtilities.HighlightLine(TIUtilities.ForceValueSign(num, false, false, ""));
				text2 = TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(restStateValue, 7, 0, true, false));
			}
			else if (whatIsGood == NationInfoController.WhatIsGood.middleIsGood)
			{
				string text3 = TIUtilities.FormatSmallNumber(restStateValue, 7, 0, true, false);
				text = ((num > 0f) ? TIUtilities.GreenLine(TIUtilities.ForceValueSign(num, false, false, "")) : ((num < 0f) ? TIUtilities.RedLine(TIUtilities.ForceValueSign(num, false, false, "")) : TIUtilities.HighlightLine(TIUtilities.ForceValueSign(num, false, false, ""))));
				text2 = ((text3 == "5") ? TIUtilities.HighlightLine(text3) : ((restStateValue > 5f) ? TIUtilities.GreenLine(text3) : TIUtilities.RedLine(text3)));
			}
			else if (whatIsGood == NationInfoController.WhatIsGood.downIsGood || whatIsGood == NationInfoController.WhatIsGood.upIsGood)
			{
				string text4 = NationInfoController.numberToColor((double)num, whatIsGood, currentValue, 5f);
				text = new StringBuilder(text4).Append(TIUtilities.ForceValueSign(num, false, false, "")).Append("</color>").ToString();
				text2 = new StringBuilder(text4).Append(TIUtilities.FormatSmallNumber(restStateValue, 7, 0, true, false)).Append("</color>").ToString();
			}
			else
			{
				text = (((restStateValue >= 5f && num > 0f) || (restStateValue < 5f && num < 0f)) ? TIUtilities.GreenLine(TIUtilities.ForceValueSign(num, false, false, "")) : TIUtilities.RedLine(TIUtilities.ForceValueSign(num, false, false, "")));
				text2 = ((restStateValue >= 5f) ? TIUtilities.GreenLine(TIUtilities.FormatSmallNumber(restStateValue, 7, 0, true, false)) : TIUtilities.RedLine(TIUtilities.FormatSmallNumber(restStateValue, 7, 0, true, false)));
			}
			return Loc.T("UI.Nation.MovingToRestState", new object[] { stat, text, text2 });
		}

		// Token: 0x060051B9 RID: 20921 RVA: 0x0023F4F4 File Offset: 0x0023D6F4
		public static string BuildSpecialRelationshipTooltip(TINationState nation)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (nation.inFederation)
			{
				stringBuilder.Append(Loc.T((nation.federation.leadNation == nation) ? "UI.Nation.FederationTooltipLeader" : "UI.Nation.FederationTooltipMember", new object[]
				{
					nation.displayNameWithArticleCapitalized,
					nation.federation.displayNameWithArticle,
					nation.federation.leadNation.displayNameWithArticle
				}));
				string text = TIUtilities.ConstructTextList(nation.federation.members.Select<TINationState, TIGameState>((TINationState x) => x.ref_gameState).ToList<TIGameState>(), false, false);
				stringBuilder.Append(Loc.T("UI.Nation.FederationTooltipDetail"));
				if (nation.federation.hegemonicFederation)
				{
					stringBuilder.AppendLine().AppendLine().Append(Loc.T("UI.Nation.DarkFederationTooltip", new object[]
					{
						TemplateManager.global.democracyInlineSpritePath,
						TemplateManager.global.fedLeaderDemocracyScoreToLeaveFederationFreely
					}));
				}
				stringBuilder.AppendLine().AppendLine().AppendLine(Loc.T("UI.Nation.FederationMemberList", new object[] { text }));
			}
			else if (nation.breakaway)
			{
				stringBuilder.Append(Loc.T("UI.Nation.BreakawayTooltip", new object[]
				{
					nation.displayNameWithArticleCapitalized,
					nation.breakawayParent.displayNameWithArticle
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051BA RID: 20922 RVA: 0x0023F66C File Offset: 0x0023D86C
		public static string BuildRegionDataTooltip(TIRegionState region, TIFactionState faction, TINationState viewingNation)
		{
			StringBuilder stringBuilder = new StringBuilder(region.displayName).AppendLine();
			if (region.isBeingAnnexed)
			{
				stringBuilder.AppendLine(TIUtilities.HighlightLine(Loc.T("UI.Nation.IsBeingAnnexed", new object[]
				{
					region.annexingArmy.homeNation.displayNameWithArticleCapitalized,
					region.annexationEndDate.ToCustomDateString()
				}))).AppendLine();
			}
			else if (region.IsFullyOccupied())
			{
				stringBuilder.AppendLine(TIUtilities.HighlightLine(Loc.T("UI.Nation.IsOccupied"))).AppendLine();
			}
			else if (region.OccupationUnderwayButNotComplete())
			{
				stringBuilder.AppendLine(TIUtilities.HighlightLine(Loc.T("UI.Nation.IsBeingOccupied"))).AppendLine();
			}
			if (region.isCapital)
			{
				stringBuilder.Append(TemplateManager.global.capitalRegionInlineSpritePath).Append(Loc.T("UI.Nation.RegionCapital", new object[] { region.nation.displayNameWithArticle })).AppendLine()
					.AppendLine();
			}
			if (region.coreEconomicRegion)
			{
				stringBuilder.Append(TemplateManager.global.coreEconomicRegionInlineSpritePath).Append(Loc.T("UI.Nation.RegionCoreEco")).AppendLine()
					.AppendLine();
			}
			if (region.resourceRegion)
			{
				stringBuilder.Append(TemplateManager.global.miningRegionInlineSpritePath).Append(Loc.T("UI.Nation.RegionResource")).AppendLine()
					.AppendLine();
			}
			if (region.oilRegion)
			{
				stringBuilder.Append(TemplateManager.global.coreOilRegionInlineSpritePath).Append(Loc.T("UI.Nation.RegionOil")).AppendLine()
					.AppendLine();
			}
			if (region.colonyRegion)
			{
				stringBuilder.Append(TemplateManager.global.colonyRegionInlineSpritePath).Append(Loc.T("UI.Nation.RegionColony")).AppendLine()
					.AppendLine();
			}
			if (region.template.environment == EnvironmentType.Vulnerable)
			{
				stringBuilder.Append(TemplateManager.global.ecologicallyVulnerableRegionInlineSpritePath).Append(Loc.T("UI.Nation.RegionEcoVulnerable")).AppendLine()
					.AppendLine();
			}
			else if (region.template.environment == EnvironmentType.Beneficiary)
			{
				stringBuilder.Append(TemplateManager.global.ecologicallySafeRegionInlineSpritePath).Append(Loc.T("UI.Nation.RegionEcoBeneficiary")).AppendLine()
					.AppendLine();
			}
			if (region.terrain == TerrainType.Rugged)
			{
				stringBuilder.Append(TemplateManager.global.ruggedRegionInlineSpritePath).Append(Loc.T("UI.Nation.RegionRugged")).AppendLine()
					.AppendLine();
			}
			if (region.nuclearDetonations > 0)
			{
				stringBuilder.Append(TemplateManager.global.nukedRegionInlineSpritePath).Append(Loc.T("UI.Nation.NukedRegion", new object[] { region.nuclearDetonations.ToString() })).AppendLine()
					.AppendLine();
			}
			if (region.antiSpaceDefenses)
			{
				stringBuilder.Append(TemplateManager.global.antiSpaceDefensesInlineSpritePath).Append(Loc.T("UI.Nation.SpaceDefenses")).AppendLine()
					.AppendLine();
			}
			if (region.nation.hostileClaims.Contains(region))
			{
				stringBuilder.Append(TemplateManager.global.unrestInlineSpritePath).Append(Loc.T("UI.Nation.HostileClaim", new object[] { TemplateManager.global.democracyDecreaseToMakeHostileClaim.ToString("N1") })).AppendLine()
					.AppendLine();
			}
			if (viewingNation != region.nation && !region.nation.hostileClaims.Contains(region) && viewingNation.ClaimWillBeHostile(region))
			{
				stringBuilder.Append(viewingNation.WillBeHostileExplanation(region)).AppendLine();
			}
			if (faction.KnownAlienEntities.Any<TIRegionAlienEntityState>((TIRegionAlienEntityState x) => x.region == region))
			{
				stringBuilder.Append(TemplateManager.global.alienEntityInlineSpritePath).Append(Loc.T("UI.Nation.AlienEntityPresent")).AppendLine()
					.AppendLine();
			}
			List<TIRegionState> list = region.AdjacentRegions(true);
			List<TIRegionState> list2 = region.AdjacentRegions(false).Except<TIRegionState>(list).ToList<TIRegionState>();
			List<TIBilateralTemplate> list3 = (from x in TemplateManager.IterateByClass<TIBilateralTemplate>(true)
				where x.relationType == BilateralRelationType.PhysicalAdjacency && x.BilateralIsInScenario() && x.projectUnlock != null && (x.regionState1 == region || x.regionState2 == region) && !GameControl.control.activePlayer.completedProjects.Contains(x.projectUnlock)
				select x).ToList<TIBilateralTemplate>();
			if (list.Count > 0)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				string text = "UI.Nation.RegionAdjacencies";
				object[] array = new object[2];
				array[0] = region.displayName;
				array[1] = TIUtilities.ConstructTextList(list.ConvertAll<TIGameState>((TIRegionState x) => x.ref_gameState), false, false);
				stringBuilder2.AppendLine(Loc.T(text, array)).AppendLine();
			}
			if (list2.Count > 0)
			{
				StringBuilder stringBuilder3 = stringBuilder;
				string text2 = "UI.Nation.RegionAdjacenciesFriendlyOnly";
				object[] array2 = new object[2];
				array2[0] = region.displayName;
				array2[1] = TIUtilities.ConstructTextList(list2.ConvertAll<TIGameState>((TIRegionState x) => x.ref_gameState), false, false);
				stringBuilder3.AppendLine(Loc.T(text2, array2)).AppendLine();
			}
			if (list3.Count > 0)
			{
				List<TIRegionState> list4 = list3.Select<TIBilateralTemplate, TIRegionState>(delegate(TIBilateralTemplate x)
				{
					if (!(x.regionState1 == region))
					{
						return x.regionState1;
					}
					return x.regionState2;
				}).ToList<TIRegionState>();
				StringBuilder stringBuilder4 = stringBuilder;
				string text3 = "UI.Nation.RegionAdjanciesAddable";
				object[] array3 = new object[1];
				array3[0] = TIUtilities.ConstructTextList(list4.ConvertAll<TIGameState>((TIRegionState x) => x.ref_gameState), false, false);
				stringBuilder4.AppendLine(Loc.T(text3, array3)).AppendLine();
			}
			List<TIRegionState> list5 = region.nation.ExternalClaims();
			List<TINationState> list6 = (from x in region.NationsWithClaim(false, true, list5.Contains(region), false)
				orderby x.regions.Contains(region)
				select x).ToList<TINationState>();
			if (list6.Count > 0)
			{
				StringBuilder stringBuilder5 = stringBuilder;
				string text4 = "UI.Nation.ClaimsList";
				object[] array4 = new object[1];
				array4[0] = TIUtilities.ConstructTextList(list6.ConvertAll<TIGameState>((TINationState x) => x.ref_gameState), false, false);
				stringBuilder5.AppendLine(Loc.T(text4, array4)).AppendLine();
			}
			return stringBuilder.ToString().TrimEnd(Array.Empty<char>());
		}

		// Token: 0x060051BB RID: 20923 RVA: 0x0023FCD0 File Offset: 0x0023DED0
		public static string BuildNukesTooltip(TINationState nation)
		{
			if (!nation.nuclearProgram)
			{
				return Loc.T("UI.Nation.NuclearTooltip.None");
			}
			return Loc.T("UI.Nation.NuclearTooltip", new object[] { nation.numNuclearWeapons.ToString() });
		}

		// Token: 0x060051BC RID: 20924 RVA: 0x0023FD14 File Offset: 0x0023DF14
		public static string BuildnumArmiesTooltip(TINationState nation)
		{
			return Loc.T("UI.Nation.numArmiesTip", new object[]
			{
				nation.numStandardArmies,
				nation.displayNameWithArticleAndPlacePrep,
				nation.allowedArmies,
				TemplateManager.global.minPopulationForFirstArmy_millions,
				TemplateManager.global.minPopulationForAdditionalArmiesPer_millions
			});
		}

		// Token: 0x060051BD RID: 20925 RVA: 0x0023FD7C File Offset: 0x0023DF7C
		public static string BuildSTOFightersTooltip(TINationState nation)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(Loc.T("UI.Nation.numSTOTip", new object[]
			{
				TIGlobalConfig.globalConfig.boostInlineSpritePath,
				7,
				14,
				4f
			}));
			if (nation.regions.Any<TIRegionState>((TIRegionState x) => x.STOFighterCooldownExpiry.Count > 0))
			{
				StringBuilder stringBuilder2 = stringBuilder.AppendLine();
				string text = "UI.Nation.FighterAvailDate";
				object[] array = new object[2];
				array[0] = nation.regions.SelectMany<TIRegionState, TIDateTime>((TIRegionState x) => x.STOFighterCooldownExpiry).Min<TIDateTime>().ToCustomDateString();
				array[1] = nation.regions.SelectMany<TIRegionState, TIDateTime>((TIRegionState x) => x.STOFighterCooldownExpiry).Max<TIDateTime>().ToCustomDateString();
				stringBuilder2.AppendLine(Loc.T(text, array));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051BE RID: 20926 RVA: 0x0023FE94 File Offset: 0x0023E094
		public static string BuildEducationTooltip(TINationState nation)
		{
			return new StringBuilder(TIGlobalConfig.globalConfig.educationInlineSpritePath).Append(Loc.T("UI.Nation.NationalStatTooltipHeader", new object[]
			{
				Loc.T("UI.Nation.Education"),
				nation.GetEducationDescriptiveStringAndValue(3)
			})).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.Education"), nation.education - nation.historyEducation[31], true, NationInfoController.WhatIsGood.upIsGood, false, false, 0f))
				.AppendLine()
				.AppendLine(TIGlobalConfig.globalConfig.verboseStatDescriptions ? Loc.T("UI.Nation.EducationHelp1") : string.Empty)
				.AppendLine()
				.AppendLine(Loc.T("UI.Nation.EducationHelp2", new object[]
				{
					(nation.knowledgePriorityEducationChange > 0f) ? TIUtilities.GreenLine(TIUtilities.FormatSmallNumber(nation.knowledgePriorityEducationChange, 7, 1, true, false)) : ((nation.knowledgePriorityEducationChange < 0f) ? TIUtilities.RedLine(TIUtilities.FormatSmallNumber(nation.knowledgePriorityEducationChange, 7, 1, true, false)) : TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(nation.knowledgePriorityEducationChange, 7, 1, true, false))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Knowledge)
				}))
				.ToString();
		}

		// Token: 0x060051BF RID: 20927 RVA: 0x0023FFC0 File Offset: 0x0023E1C0
		public static string BuildCohesionTooltip(TINationState nation)
		{
			return new StringBuilder(TIGlobalConfig.globalConfig.cohesionInlineSpritePath).Append(Loc.T("UI.Nation.NationalStatTooltipHeader", new object[]
			{
				Loc.T("UI.Nation.Cohesion"),
				nation.GetCohesionDescriptiveStringAndValue(3)
			})).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.Cohesion"), nation.cohesion - nation.historyCohesion[31], true, NationInfoController.WhatIsGood.upIsGood, false, false, 0f))
				.AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.CohesionRestState"), nation.cohesionRestState - nation.historyCohesionRestState[31], true, NationInfoController.WhatIsGood.upIsGood, false, false, 0f))
				.AppendLine(NationInfoController.RestStateString(Loc.T("UI.Nation.Cohesion"), nation.cohesion, nation.cohesionRestState, Mathf.Abs(nation.GetMonthlyCohesionMovement()), NationInfoController.WhatIsGood.middleIsGood))
				.AppendLine()
				.AppendLine(TIGlobalConfig.globalConfig.verboseStatDescriptions ? Loc.T("UI.Nation.CohesionHelp1Short") : string.Empty)
				.AppendLine()
				.AppendLine(Loc.T("UI.Nation.CohesionHelp2", new object[]
				{
					(nation.unityPriorityCohesionChange > 0f) ? TIUtilities.GreenLine(TIUtilities.FormatSmallNumber(nation.unityPriorityCohesionChange, 7, 1, true, false)) : ((nation.unityPriorityCohesionChange < 0f) ? TIUtilities.RedLine(TIUtilities.FormatSmallNumber(nation.unityPriorityCohesionChange, 7, 1, true, false)) : TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(nation.unityPriorityCohesionChange, 7, 1, true, false))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Unity),
					(nation.knowledgePriorityCohesionChange > 0f) ? TIUtilities.GreenLine(TIUtilities.FormatSmallNumber(nation.knowledgePriorityCohesionChange, 7, 1, true, false)) : ((nation.knowledgePriorityCohesionChange < 0f) ? TIUtilities.RedLine(TIUtilities.FormatSmallNumber(nation.knowledgePriorityCohesionChange, 7, 1, true, false)) : TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(nation.knowledgePriorityCohesionChange, 7, 1, true, false))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Knowledge)
				}))
				.AppendLine()
				.AppendLine(nation.CohesionRestStateDetail)
				.ToString();
		}

		// Token: 0x060051C0 RID: 20928 RVA: 0x002401C0 File Offset: 0x0023E3C0
		public static string BuildInequalityTooltip(TINationState nation)
		{
			return new StringBuilder(TIGlobalConfig.globalConfig.inequalityInlineSpritePath).Append(Loc.T("UI.Nation.NationalStatTooltipHeader", new object[]
			{
				Loc.T("UI.Nation.Inequality"),
				nation.GetInequalityDescriptiveStringAndValue(3)
			})).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.Inequality"), nation.inequality - nation.historyInequality[31], true, NationInfoController.WhatIsGood.downIsGood, false, false, 0f))
				.AppendLine()
				.AppendLine(TIGlobalConfig.globalConfig.verboseStatDescriptions ? Loc.T("UI.Nation.InequalityHelp1") : string.Empty)
				.AppendLine()
				.AppendLine(Loc.T("UI.Nation.InequalityHelp2", new object[]
				{
					(nation.welfarePriorityInequalityChange < 0f) ? TIUtilities.GreenLine(TIUtilities.FormatSmallNumber(nation.welfarePriorityInequalityChange, 7, 1, true, false)) : ((nation.welfarePriorityInequalityChange > 0f) ? TIUtilities.RedLine(TIUtilities.FormatSmallNumber(nation.welfarePriorityInequalityChange, 7, 1, true, false)) : TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(nation.welfarePriorityInequalityChange, 7, 1, true, false))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Welfare)
				}))
				.ToString();
		}

		// Token: 0x060051C1 RID: 20929 RVA: 0x002402EC File Offset: 0x0023E4EC
		public static string BuildUnrestTooltip(TINationState nation)
		{
			string text = TIUtilities.FormatSmallNumber(nation.OppressionPriorityUnrestChange, 7, 1, true, false);
			return new StringBuilder(TIGlobalConfig.globalConfig.unrestInlineSpritePath).Append(Loc.T("UI.Nation.NationalStatTooltipHeader", new object[]
			{
				Loc.T("UI.Nation.Unrest"),
				nation.GetUnrestDescriptiveStringAndValue(3)
			})).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.Unrest"), nation.unrest - nation.historyUnrest[31], true, NationInfoController.WhatIsGood.downIsGood, false, false, 0f))
				.AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.UnrestRestState"), nation.unrestRestState - nation.historyUnrestRestState[31], true, NationInfoController.WhatIsGood.downIsGood, false, false, nation.unrestRestState))
				.AppendLine(NationInfoController.RestStateString(Loc.T("UI.Nation.Unrest"), nation.unrest, nation.unrestRestState, Mathf.Abs(nation.GetMonthlyUnrestMovement()), NationInfoController.WhatIsGood.downIsGood))
				.AppendLine()
				.AppendLine(TIGlobalConfig.globalConfig.verboseStatDescriptions ? Loc.T("UI.Nation.UnrestHelp1") : string.Empty)
				.AppendLine()
				.AppendLine(Loc.T("UI.Nation.UnrestHelp2", new object[]
				{
					(text == "0") ? TIUtilities.HighlightLine(text) : ((nation.OppressionPriorityUnrestChange < 0f) ? TIUtilities.GreenLine(text) : TIUtilities.RedLine(text)),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Military)
				}))
				.AppendLine()
				.AppendLine(nation.unrestRestStateDetail)
				.ToString();
		}

		// Token: 0x060051C2 RID: 20930 RVA: 0x0024046C File Offset: 0x0023E66C
		public static string BuildDemocracyTooltip(TINationState nation)
		{
			return new StringBuilder(TIGlobalConfig.globalConfig.democracyInlineSpritePath).Append(Loc.T("UI.Nation.NationalStatTooltipHeader", new object[]
			{
				Loc.T("UI.Nation.Democracy"),
				nation.GetDemocracyDescriptiveStringAndValue(3)
			})).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.Democracy"), nation.democracy - nation.historyDemocracy[31], true, NationInfoController.WhatIsGood.upIsGood, false, false, 0f))
				.AppendLine()
				.AppendLine(TIGlobalConfig.globalConfig.verboseStatDescriptions ? Loc.T("UI.Nation.DemocracyHelp1") : string.Empty)
				.AppendLine()
				.AppendLine(Loc.T("UI.Nation.DemocracyHelp2", new object[]
				{
					(nation.governmentPriorityDemocracyChange > 0f) ? TIUtilities.GreenLine(TIUtilities.FormatSmallNumber(nation.governmentPriorityDemocracyChange, 7, 1, true, false)) : ((nation.governmentPriorityDemocracyChange < 0f) ? TIUtilities.RedLine(TIUtilities.FormatSmallNumber(nation.governmentPriorityDemocracyChange, 7, 1, true, false)) : TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(nation.governmentPriorityDemocracyChange, 7, 1, true, false))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Government),
					(nation.OppressionPriorityDemocracyChange > 0f) ? TIUtilities.GreenLine(TIUtilities.FormatSmallNumber(nation.OppressionPriorityDemocracyChange, 7, 1, true, false)) : ((nation.OppressionPriorityDemocracyChange < 0f) ? TIUtilities.RedLine(TIUtilities.FormatSmallNumber(nation.OppressionPriorityDemocracyChange, 7, 1, true, false)) : TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(nation.OppressionPriorityDemocracyChange, 7, 1, true, false))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Oppression),
					(nation.spoilsPriorityDemocracyChange > 0f) ? TIUtilities.GreenLine(TIUtilities.FormatSmallNumber(nation.spoilsPriorityDemocracyChange, 7, 0, true, false)) : ((nation.spoilsPriorityDemocracyChange < 0f) ? TIUtilities.RedLine(TIUtilities.FormatSmallNumber(nation.spoilsPriorityDemocracyChange, 7, 0, true, false)) : TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(nation.spoilsPriorityDemocracyChange, 7, 0, true, false))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Spoils)
				}))
				.ToString();
		}

		// Token: 0x060051C3 RID: 20931 RVA: 0x00240668 File Offset: 0x0023E868
		public static string BuildPopulationTooltip(TINationState nation)
		{
			float num = nation.population_Millions - nation.historyPopulation[31];
			double num2 = (double)(num / nation.historyPopulation[31]);
			double num3 = (double)nation.annualNationalPopulationChange;
			return new StringBuilder(Loc.T("UI.Nation.NationalStatTooltipHeader", new object[]
			{
				Loc.T("UI.Nation.Population"),
				Loc.T("UI.Nation.PopulationValue", new object[] { nation.population_Millions.ToString("N1") })
			})).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.Population"), num, true, NationInfoController.WhatIsGood.upIsGood, false, true, 0f)).AppendLine(Loc.T("UI.Nation.PopulationGrowth", new object[]
			{
				(num2 > 0.0) ? TIUtilities.GreenLine(num2.ToPercent("P2")) : ((num2 < 0.0) ? TIUtilities.RedLine(num2.ToPercent("P2")) : TIUtilities.HighlightLine(num2.ToPercent("P2"))),
				(num3 > 0.0) ? TIUtilities.GreenLine(num3.ToPercent("P2")) : ((num3 < 0.0) ? TIUtilities.RedLine(num3.ToPercent("P2")) : TIUtilities.HighlightLine(num3.ToPercent("P2")))
			}))
				.ToString();
		}

		// Token: 0x060051C4 RID: 20932 RVA: 0x002407CC File Offset: 0x0023E9CC
		public static string BuildMiltechTooltip(TINationState nation)
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Nation.NationalStatTooltipHeader", new object[]
			{
				Loc.T("UI.Nation.Miltech"),
				nation.GetMilitaryDescriptiveStringAndValue(3)
			})).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.Miltech"), nation.militaryTechLevel - nation.historyMiltech[31], true, NationInfoController.WhatIsGood.upIsGood, false, false, 0f)).AppendLine()
				.AppendLine(TIGlobalConfig.globalConfig.verboseStatDescriptions ? Loc.T("UI.Nation.MiltechHelp1") : string.Empty)
				.AppendLine();
			if (nation.military)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.MiltechHelp2", new object[]
				{
					(nation.militaryPriorityTechLevelChange > 0f) ? TIUtilities.GreenLine(TIUtilities.FormatSmallNumber(nation.militaryPriorityTechLevelChange, 7, 1, true, false)) : ((nation.militaryPriorityTechLevelChange < 0f) ? TIUtilities.RedLine(TIUtilities.FormatSmallNumber(nation.militaryPriorityTechLevelChange, 7, 1, true, false)) : TIUtilities.HighlightLine(TIUtilities.FormatSmallNumber(nation.militaryPriorityTechLevelChange, 7, 1, true, false))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Military),
					nation.maxMilitaryTechLevel.ToString("N2")
				}));
			}
			else
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.MiltechHelp3"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051C5 RID: 20933 RVA: 0x00240924 File Offset: 0x0023EB24
		public static string BuildPerCapitaGDPTooltip(TINationState nation)
		{
			return new StringBuilder(Loc.T("UI.Nation.NationalStatTooltipHeader", new object[]
			{
				Loc.T("UI.Nation.PerCapitaGDP"),
				nation.perCapitaGDPstr
			})).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.PerCapitaGDP"), nation.perCapitaGDP - nation.HistoryPerCapitaGDP(31), true, NationInfoController.WhatIsGood.upIsGood, true, false, 0f)).AppendLine()
				.AppendLine(TIGlobalConfig.globalConfig.verboseStatDescriptions ? Loc.T("UI.Nation.PerCapitaGDPHelp1") : string.Empty)
				.AppendLine()
				.AppendLine(Loc.T("UI.Nation.PerCapitaGDPHelp2", new object[]
				{
					nation.economyPriorityPerCapitaIncomeChange.ToString("N2"),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Economy)
				}).Replace("$" + nation.economyPriorityPerCapitaIncomeChange.ToString("N2"), (nation.economyPriorityPerCapitaIncomeChange >= 0f) ? TIUtilities.GreenLine("$" + nation.economyPriorityPerCapitaIncomeChange.ToString("N2")) : TIUtilities.RedLine("$" + nation.economyPriorityPerCapitaIncomeChange.ToString("N2"))))
				.ToString();
		}

		// Token: 0x060051C6 RID: 20934 RVA: 0x00240A68 File Offset: 0x0023EC68
		public static string BuildGDPTooltip(TINationState nation)
		{
			float num = (float)((nation.GDP - nation.historyGDP[31]) / 1000000000.0);
			string text = new StringBuilder(TIGlobalConfig.globalConfig.investmentInlineSpritePath).Append(NationInfoController.numberToColor((double)num, NationInfoController.WhatIsGood.upIsGood, 0f, 5f)).Append(Loc.T("UI.Nation.AbbrBn", new object[] { TIUtilities.ForceValueSign(num, true, false, "") })).Append("</color>")
				.ToString();
			return new StringBuilder(nation.GDPstring).AppendLine().AppendLine(Loc.T("UI.Nation.RecentChangeMoney", new object[]
			{
				Loc.T("UI.Nation.GDP"),
				text
			})).AppendLine()
				.AppendLine(Loc.T("UI.Nation.GDPHelp1"))
				.ToString();
		}

		// Token: 0x060051C7 RID: 20935 RVA: 0x00240B40 File Offset: 0x0023ED40
		public static string BuildSustainabilityTooltip(TINationState nation)
		{
			Tuple<double, double, double> tuple = nation.GHGsFromEconomy_tons(false, 0f);
			return new StringBuilder(nation.SustainabilityIconInlinePath()).Append(Loc.T("UI.Nation.NationalStatTooltipHeader", new object[]
			{
				Loc.T("UI.Nation.Sustainability"),
				TINationState.SustainabilityValueForDisplay(nation.sustainability)
			})).AppendLine().AppendLine(NationInfoController.ChangeString_Sustainability(nation, nation.sustainability - nation.historySustainability[31], true))
				.AppendLine()
				.AppendLine(Loc.T("UI.Nation.SustainabilityHelp2", new object[]
				{
					(nation.environmentPrioritySustainabilityChange < 0f) ? TIUtilities.GreenLine(nation.SustainabilityChangeForDisplay(nation.environmentPrioritySustainabilityChange)) : ((nation.environmentPrioritySustainabilityChange > 0f) ? TIUtilities.RedLine(nation.SustainabilityChangeForDisplay(nation.environmentPrioritySustainabilityChange)) : TIUtilities.HighlightLine(nation.SustainabilityChangeForDisplay(nation.environmentPrioritySustainabilityChange))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Environment),
					nation.BestCurrentSustainabilityValueForDisplay(),
					(nation.spoilsSustainabilityChange < 0f) ? TIUtilities.GreenLine(nation.SustainabilityChangeForDisplay(nation.spoilsSustainabilityChange)) : ((nation.spoilsSustainabilityChange > 0f) ? TIUtilities.RedLine(nation.SustainabilityChangeForDisplay(nation.spoilsSustainabilityChange)) : TIUtilities.HighlightLine(nation.SustainabilityChangeForDisplay(nation.spoilsSustainabilityChange))),
					NationInfoController.requiredIPSummaryText(nation, PriorityType.Spoils)
				}))
				.AppendLine()
				.AppendLine(Loc.T("UI.Nation.SustainabilityHelp3", new object[]
				{
					TIUtilities.FormatBigNumber(tuple.Item1, 2, false),
					TIUtilities.FormatSmallNumber(TINationState.CO2toPPM(tuple.Item1), 7, 0, true, false),
					TIUtilities.FormatBigNumber(tuple.Item2, 2, false),
					TIUtilities.FormatSmallNumber(TINationState.CH4toPPM(tuple.Item2), 7, 0, true, false),
					TIUtilities.FormatBigNumber(tuple.Item3, 2, false),
					TIUtilities.FormatSmallNumber(TINationState.N2OtoPPM(tuple.Item3), 7, 0, true, false)
				}))
				.ToString();
		}

		// Token: 0x060051C8 RID: 20936 RVA: 0x00240D30 File Offset: 0x0023EF30
		public static string BuildInvestmentTooltip(TINationState nation)
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Nation.InvestmentPoints")).AppendLine();
			float economyScore = nation.economyScore;
			stringBuilder.Append(Loc.T("UI.Nation.BaseIPs", new object[] { economyScore.ToString("N2") }));
			float num = nation.BaseInvestmentPoints_month();
			if (num != economyScore)
			{
				stringBuilder.Append(Loc.T("UI.Nation.CurrentIPs", new object[] { num.ToString("N2") }));
			}
			stringBuilder.AppendLine();
			float adviserAdministrationBonus = nation.adviserAdministrationBonus;
			if (adviserAdministrationBonus > 0f)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.AdviserBonus", new object[] { adviserAdministrationBonus.ToPercent("P0") }));
			}
			float investmentPoints_occupationPenalty_frac = nation.investmentPoints_occupationPenalty_frac;
			if (investmentPoints_occupationPenalty_frac > 0f)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.IPOccupationPenalty", new object[] { investmentPoints_occupationPenalty_frac.ToPercent("P0") }));
			}
			float investmentPoints_unrestPenalty_frac = nation.investmentPoints_unrestPenalty_frac;
			if (investmentPoints_unrestPenalty_frac > 0f)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.IPUnrestPenalty", new object[] { investmentPoints_unrestPenalty_frac.ToPercent("P0") }));
			}
			int num2 = nation.armies.Count<TIArmyState>((TIArmyState x) => x.investmentArmyFactor > 0f && x.useHomeInvestmentFactor);
			if (num2 > 0)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.HomeArmiesPenalty", new object[]
				{
					TIUtilities.FormatSmallNumber(TemplateManager.global.nationalInvestmentArmyFactorHome, 7, 0, true, false),
					TIUtilities.FormatSmallNumber((float)num2 * TemplateManager.global.nationalInvestmentArmyFactorHome, 7, 0, true, false)
				}));
			}
			int num3 = nation.armies.Count<TIArmyState>((TIArmyState x) => x.investmentArmyFactor > 0f && !x.useHomeInvestmentFactor);
			if (num3 > 0)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.AwayArmiesPenalty", new object[]
				{
					TIUtilities.FormatSmallNumber(TemplateManager.global.nationalInvestmentArmyFactorAway, 7, 0, true, false),
					TIUtilities.FormatSmallNumber((float)num3 * TemplateManager.global.nationalInvestmentArmyFactorAway, 7, 0, true, false)
				}));
			}
			int num4 = nation.armies.Count<TIArmyState>((TIArmyState x) => x.deploymentType == DeploymentType.Naval && x.investmentNavyFactor > 0f);
			if (num4 > 0)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.NaviesPenalty", new object[]
				{
					TIUtilities.FormatSmallNumber(TemplateManager.global.nationalInvestmentNavyFactor, 7, 0, true, false),
					TIUtilities.FormatSmallNumber((float)num4 * TemplateManager.global.nationalInvestmentNavyFactor, 7, 0, true, false)
				}));
			}
			return stringBuilder.ToString().Trim();
		}

		// Token: 0x060051C9 RID: 20937 RVA: 0x00240FEC File Offset: 0x0023F1EC
		public static string BuildSpaceFundingTooltip(TINationState nation)
		{
			return new StringBuilder(Loc.T("UI.Nation.SpaceFunding", new object[] { (nation.maxFunding_year / 12f).ToString("N0") })).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.Priority_Funding"), nation.spaceFunding_month - nation.historySpaceFunding[31], true, NationInfoController.WhatIsGood.upIsGood, true, false, 0f)).ToString()
				.Trim();
		}

		// Token: 0x060051CA RID: 20938 RVA: 0x0024106C File Offset: 0x0023F26C
		public static string BuildResearchTooltip(TINationState nation)
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Nation.ResearchDescription")).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Nation.Research"), nation.research_month - nation.historyResearch[31], true, NationInfoController.WhatIsGood.upIsGood, false, false, 0f));
			float adviserScienceBonus = nation.adviserScienceBonus;
			if (adviserScienceBonus > 0f)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.AdviserResearchBonus", new object[] { adviserScienceBonus.ToPercent("P0") }));
			}
			return stringBuilder.ToString().Trim();
		}

		// Token: 0x060051CB RID: 20939 RVA: 0x00241104 File Offset: 0x0023F304
		public static string BuildBoostTooltip(TINationState nation)
		{
			return new StringBuilder(Loc.T("UI.Nation.Boost")).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Global.Boost"), nation.currentBoost_month - nation.historyBoost[31], true, NationInfoController.WhatIsGood.upIsGood, false, false, 0f)).ToString()
				.Trim();
		}

		// Token: 0x060051CC RID: 20940 RVA: 0x00241160 File Offset: 0x0023F360
		public static string BuildMissionControlTooltip(TINationState nation)
		{
			return new StringBuilder(Loc.T("UI.Nation.MissionControl")).AppendLine().AppendLine(NationInfoController.ChangeString(Loc.T("UI.Global.MissionControl"), (float)(nation.currentMissionControl - nation.historyMissionControl[31]), true, NationInfoController.WhatIsGood.upIsGood, false, false, 0f)).ToString()
				.Trim();
		}

		// Token: 0x060051CD RID: 20941 RVA: 0x002411C0 File Offset: 0x0023F3C0
		public static string BuildPoliciesTooltip(TINationState nation, bool includeDescription = true)
		{
			List<TIPolicyOption> list = nation.availableSetPolicyOptions(false);
			StringBuilder stringBuilder;
			if (includeDescription)
			{
				stringBuilder = new StringBuilder(Loc.T("UI.Nation.PoliciesDescription", new object[] { (list.Count > 0) ? Loc.T("UI.Nation.SomePolicies") : Loc.T("UI.Nation.NoPolicies") })).AppendLine().AppendLine();
			}
			else
			{
				stringBuilder = new StringBuilder((list.Count > 0) ? Loc.T("UI.Nation.SomePolicies") : Loc.T("UI.Nation.NoPolicies")).AppendLine().AppendLine();
			}
			if (!nation.ExecutivePowerConsolidated)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ExecutiveControlNotConsolidated", new object[]
				{
					nation.executiveFaction.displayNameCapitalizedWithColor,
					nation.daysUntilExecutivePowerConsolidated.ToString("N0")
				})).AppendLine();
			}
			foreach (TIPolicyOption tipolicyOption in nation.availableSetPolicyOptions(false))
			{
				IList<TIGameState> possibleTargets = tipolicyOption.GetPossibleTargets(nation);
				if (!tipolicyOption.RequiresTargets() || possibleTargets.Count > 0)
				{
					stringBuilder.AppendLine(TIUtilities.HighlightLine(tipolicyOption.GetDisplayName()));
					if (tipolicyOption.RequiresTargets() && (possibleTargets.Count > 1 || (possibleTargets.Count == 1 && possibleTargets[0] != nation)))
					{
						stringBuilder.Append(Loc.T("UI.Nation.PolicyCandidates"));
						int num = 1;
						foreach (TIGameState tigameState in possibleTargets)
						{
							if (num < possibleTargets.Count)
							{
								stringBuilder.Append(Loc.T("UI.Nation.PolicyCandidatesListItem", new object[] { tigameState.displayName }));
								num++;
							}
							else
							{
								stringBuilder.Append(" ").Append(tigameState.displayName);
								stringBuilder.AppendLine();
							}
						}
					}
					stringBuilder.AppendLine();
				}
			}
			if (nation.improveRelationsCooldowns.Any<KeyValuePair<TINationState, TIDateTime>>((KeyValuePair<TINationState, TIDateTime> x) => x.Key.extant && x.Value >= TITimeState.Now()))
			{
				stringBuilder.AppendLine(TIUtilities.HighlightLine(Loc.T("UI.Nation.Cooldowns")));
				IOrderedEnumerable<TINationState> orderedEnumerable = nation.improveRelationsCooldowns.Keys.OrderBy<TINationState, string>((TINationState x) => x.displayName);
				Func<TINationState, TIDateTime> <>9__2;
				Func<TINationState, TIDateTime> func;
				if ((func = <>9__2) == null)
				{
					func = (<>9__2 = (TINationState x) => nation.improveRelationsCooldowns[x]);
				}
				foreach (TINationState tinationState in orderedEnumerable.ThenByDescending<TINationState, TIDateTime>(func))
				{
					if (tinationState.extant && nation.improveRelationsCooldowns[tinationState] >= TITimeState.Now())
					{
						stringBuilder.AppendLine(Loc.T("UI.Nation.CooldownItem", new object[]
						{
							tinationState.displayName,
							nation.improveRelationsCooldowns[tinationState].ToCustomDateString()
						}));
					}
				}
			}
			return stringBuilder.ToString().Trim().Trim(new char[] { ',' });
		}

		// Token: 0x060051CE RID: 20942 RVA: 0x00241594 File Offset: 0x0023F794
		public static string BuildNavalTooltip(TINationState nation)
		{
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Nation.NavalTooltip", new object[]
			{
				nation.NavalFreedomStringValue(false),
				Loc.T("UI.Nation.NavalDetail")
			}));
			if (nation.atWar && nation.nationNavalScore > 0f && !nation.navalFreedom)
			{
				nation.currentWarStates.Where<TIWarState>((TIWarState x) => x.EnemyAlliance(nation).Sum<TINationState>((TINationState y) => y.nationNavalScore) > x.Alliance(nation).Sum<TINationState>((TINationState z) => z.nationNavalScore));
				stringBuilder.AppendLine().AppendLine().AppendLine(Loc.T("UI.Nation.WartimeEnemyNavalScore", new object[] { TIUtilities.ConstructTextList(nation.currentWarStates.Where<TIWarState>((TIWarState x) => x.EnemyAlliance(nation).Sum<TINationState>((TINationState y) => y.nationNavalScore) > x.Alliance(nation).Sum<TINationState>((TINationState z) => z.nationNavalScore)).Select<TIWarState, string>(delegate(TIWarState x)
				{
					string text = "UI.Nation.WartimeEnemyNavalScoreEntry";
					object[] array = new object[3];
					array[0] = x.displayNameWithArticle;
					array[1] = TIUtilities.RedLine(x.EnemyAlliance(nation).Sum<TINationState>((TINationState y) => y.nationNavalScore).ToString("N0"));
					array[2] = x.Alliance(nation).Sum<TINationState>((TINationState z) => z.nationNavalScore).ToString("N0");
					return Loc.T(text, array);
				}).ToList<string>(), false, false) }));
			}
			stringBuilder.AppendLine(Loc.T("UI.Nation.NavalLimits", new object[]
			{
				nation.numNavies,
				nation.maxNaviesCanBuild,
				nation.maxNavies,
				TIGlobalConfig.globalConfig.minControlPointsForNavy,
				TIGlobalConfig.globalConfig.minControlPointsForNavyException,
				TIGlobalConfig.globalConfig.PCGDPForNavyException.ToString("N0")
			}));
			return stringBuilder.ToString();
		}

		// Token: 0x060051CF RID: 20943 RVA: 0x00241720 File Offset: 0x0023F920
		public static string GetTrackedValueAtCell(TINationState nation, NationInfoController.TrackedValue value, string cellName)
		{
			int num = int.Parse(string.Concat<char>(cellName.Reverse<char>().TakeWhile<char>(new Func<char, bool>(char.IsNumber)).Reverse<char>()));
			int num2 = num / 10;
			switch (num % 10)
			{
			case 0:
				switch (value)
				{
				case NationInfoController.TrackedValue.GDP:
				{
					TINationState.GDPChangeReason gdpchangeReason = (TINationState.GDPChangeReason)num2;
					return Loc.T(gdpchangeReason.ToString());
				}
				case NationInfoController.TrackedValue.Inequality:
				{
					TINationState.InequalityChangeReason inequalityChangeReason = (TINationState.InequalityChangeReason)num2;
					return Loc.T(inequalityChangeReason.ToString());
				}
				case NationInfoController.TrackedValue.Cohesion:
				{
					TINationState.CohesionChangeReason cohesionChangeReason = (TINationState.CohesionChangeReason)num2;
					return Loc.T(cohesionChangeReason.ToString());
				}
				case NationInfoController.TrackedValue.Unrest:
				{
					TINationState.UnrestChangeReason unrestChangeReason = (TINationState.UnrestChangeReason)num2;
					return Loc.T(unrestChangeReason.ToString());
				}
				case NationInfoController.TrackedValue.Education:
				{
					TINationState.EducationChangeReason educationChangeReason = (TINationState.EducationChangeReason)num2;
					return Loc.T(educationChangeReason.ToString());
				}
				case NationInfoController.TrackedValue.Government:
				{
					TINationState.DemocracyChangeReason democracyChangeReason = (TINationState.DemocracyChangeReason)num2;
					return Loc.T(democracyChangeReason.ToString());
				}
				case NationInfoController.TrackedValue.GHGs:
					if (num2 == 4 && !GameControl.control.activePlayer.MilestoneCompleted(CampaignMilestone.DetectXenoforming))
					{
						return Loc.T("GHGChangeReason_Xenoforming_Early");
					}
					return Loc.T(new StringBuilder("GHGChangeReason_").Append((GHGSources)num2).ToString());
				}
				break;
			case 1:
				switch (value)
				{
				case NationInfoController.TrackedValue.GDP:
					return TIUtilities.ForceValueSign(nation.tracker_GDPChangeReason_CurrentTrackingPeriod[(TINationState.GDPChangeReason)num2], TIUtilities.FormatBigNumber((double)nation.tracker_GDPChangeReason_CurrentTrackingPeriod[(TINationState.GDPChangeReason)num2], 2, true), true, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.Inequality:
					return TIUtilities.ForceValueSign(nation.tracker_InequalityChangeReason_CurrentTrackingPeriod[(TINationState.InequalityChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_InequalityChangeReason_CurrentTrackingPeriod[(TINationState.InequalityChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.downIsGood);
				case NationInfoController.TrackedValue.Cohesion:
					return TIUtilities.ForceValueSign(nation.tracker_CohesionChangeReason_CurrentTrackingPeriod[(TINationState.CohesionChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_CohesionChangeReason_CurrentTrackingPeriod[(TINationState.CohesionChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.Unrest:
					return TIUtilities.ForceValueSign(nation.tracker_UnrestChangeReason_CurrentTrackingPeriod[(TINationState.UnrestChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_UnrestChangeReason_CurrentTrackingPeriod[(TINationState.UnrestChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.downIsGood);
				case NationInfoController.TrackedValue.Education:
					return TIUtilities.ForceValueSign(nation.tracker_EducationChangeReason_CurrentTrackingPeriod[(TINationState.EducationChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_EducationChangeReason_CurrentTrackingPeriod[(TINationState.EducationChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.Government:
					return TIUtilities.ForceValueSign(nation.tracker_DemocracyChangeReason_CurrentTrackingPeriod[(TINationState.DemocracyChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_DemocracyChangeReason_CurrentTrackingPeriod[(TINationState.DemocracyChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.GHGs:
					return TIUtilities.ForceValueSign((float)TIGlobalValuesState.GlobalValues.CO2SourcesRecord_ppm[(GHGSources)num2], TIUtilities.FormatBigOrSmallNumber(TIGlobalValuesState.GlobalValues.CO2SourcesRecord_ppm[(GHGSources)num2], 1, 7, 0, false, true), false, true, NationInfoController.WhatIsGood.downIsGood);
				}
				break;
			case 2:
				switch (value)
				{
				case NationInfoController.TrackedValue.GDP:
					return TIUtilities.ForceValueSign(nation.tracker_GDPChangeReason_PriorTrackingPeriod[(TINationState.GDPChangeReason)num2], TIUtilities.FormatBigNumber((double)nation.tracker_GDPChangeReason_PriorTrackingPeriod[(TINationState.GDPChangeReason)num2], 2, true), true, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.Inequality:
					return TIUtilities.ForceValueSign(nation.tracker_InequalityChangeReason_PriorTrackingPeriod[(TINationState.InequalityChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_InequalityChangeReason_PriorTrackingPeriod[(TINationState.InequalityChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.downIsGood);
				case NationInfoController.TrackedValue.Cohesion:
					return TIUtilities.ForceValueSign(nation.tracker_CohesionChangeReason_PriorTrackingPeriod[(TINationState.CohesionChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_CohesionChangeReason_PriorTrackingPeriod[(TINationState.CohesionChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.Unrest:
					return TIUtilities.ForceValueSign(nation.tracker_UnrestChangeReason_PriorTrackingPeriod[(TINationState.UnrestChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_UnrestChangeReason_PriorTrackingPeriod[(TINationState.UnrestChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.downIsGood);
				case NationInfoController.TrackedValue.Education:
					return TIUtilities.ForceValueSign(nation.tracker_EducationChangeReason_PriorTrackingPeriod[(TINationState.EducationChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_EducationChangeReason_PriorTrackingPeriod[(TINationState.EducationChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.Government:
					return TIUtilities.ForceValueSign(nation.tracker_DemocracyChangeReason_PriorTrackingPeriod[(TINationState.DemocracyChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_DemocracyChangeReason_PriorTrackingPeriod[(TINationState.DemocracyChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.GHGs:
					return TIUtilities.ForceValueSign((float)TIGlobalValuesState.GlobalValues.CH4SourcesRecord_ppm[(GHGSources)num2], TIUtilities.FormatBigOrSmallNumber(TIGlobalValuesState.GlobalValues.CH4SourcesRecord_ppm[(GHGSources)num2], 1, 7, 0, false, true), false, true, NationInfoController.WhatIsGood.downIsGood);
				}
				break;
			case 3:
				switch (value)
				{
				case NationInfoController.TrackedValue.GDP:
					return TIUtilities.ForceValueSign(nation.tracker_GDPChangeReason_AllTime[(TINationState.GDPChangeReason)num2], TIUtilities.FormatBigNumber((double)nation.tracker_GDPChangeReason_AllTime[(TINationState.GDPChangeReason)num2], 2, true), true, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.Inequality:
					return TIUtilities.ForceValueSign(nation.tracker_InequalityChangeReason_AllTime[(TINationState.InequalityChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_InequalityChangeReason_AllTime[(TINationState.InequalityChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.downIsGood);
				case NationInfoController.TrackedValue.Cohesion:
					return TIUtilities.ForceValueSign(nation.tracker_CohesionChangeReason_AllTime[(TINationState.CohesionChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_CohesionChangeReason_AllTime[(TINationState.CohesionChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.Unrest:
					return TIUtilities.ForceValueSign(nation.tracker_UnrestChangeReason_AllTime[(TINationState.UnrestChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_UnrestChangeReason_AllTime[(TINationState.UnrestChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.downIsGood);
				case NationInfoController.TrackedValue.Education:
					return TIUtilities.ForceValueSign(nation.tracker_EducationChangeReason_AllTime[(TINationState.EducationChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_EducationChangeReason_AllTime[(TINationState.EducationChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.Government:
					return TIUtilities.ForceValueSign(nation.tracker_DemocracyChangeReason_AllTime[(TINationState.DemocracyChangeReason)num2], TIUtilities.FormatSmallNumber(nation.tracker_DemocracyChangeReason_AllTime[(TINationState.DemocracyChangeReason)num2], 7, 0, true, true), false, true, NationInfoController.WhatIsGood.upIsGood);
				case NationInfoController.TrackedValue.GHGs:
					return TIUtilities.ForceValueSign((float)TIGlobalValuesState.GlobalValues.N2OSourcesRecord_ppm[(GHGSources)num2], TIUtilities.FormatBigOrSmallNumber(TIGlobalValuesState.GlobalValues.N2OSourcesRecord_ppm[(GHGSources)num2], 1, 7, 0, false, true), false, true, NationInfoController.WhatIsGood.downIsGood);
				}
				break;
			}
			return "Missing Value";
		}

		// Token: 0x060051D0 RID: 20944 RVA: 0x00241C6C File Offset: 0x0023FE6C
		public void SetTableTipDelegates(TooltipTrigger tip, NationInfoController.TrackedValue whatTracking)
		{
			if (whatTracking == NationInfoController.TrackedValue.GHGs)
			{
				NationInfoController.SetGHGTableTipDelegates(tip);
				return;
			}
			tip.SetDelegate("HeaderCol1", () => Loc.T("UI.Nation.Cause"));
			tip.SetDelegate("HeaderCol2", () => Loc.T("UI.Nation.MTD"));
			tip.SetDelegate("HeaderCol3", () => Loc.T("UI.Nation.LastMonth"));
			tip.SetDelegate("HeaderCol4", () => Loc.T("UI.Nation.AllTime"));
			int num = 0;
			switch (whatTracking)
			{
			case NationInfoController.TrackedValue.GDP:
				num = Enum.GetNames(typeof(TINationState.GDPChangeReason)).Length;
				break;
			case NationInfoController.TrackedValue.Inequality:
				num = Enum.GetNames(typeof(TINationState.InequalityChangeReason)).Length;
				break;
			case NationInfoController.TrackedValue.Cohesion:
				num = Enum.GetNames(typeof(TINationState.CohesionChangeReason)).Length;
				break;
			case NationInfoController.TrackedValue.Unrest:
				num = Enum.GetNames(typeof(TINationState.UnrestChangeReason)).Length - 2;
				break;
			case NationInfoController.TrackedValue.Education:
				num = Enum.GetNames(typeof(TINationState.EducationChangeReason)).Length;
				break;
			case NationInfoController.TrackedValue.Government:
				num = Enum.GetNames(typeof(TINationState.DemocracyChangeReason)).Length;
				break;
			}
			for (int i = 0; i < num; i++)
			{
				string text = "Row" + i.ToString();
				tip.TurnSectionOn(text);
				for (int j = 0; j <= 3; j++)
				{
					string cellName = "Cell" + i.ToString() + j.ToString();
					NationInfoController.TrackedValue tracking = whatTracking;
					tip.SetDelegate(cellName, () => NationInfoController.GetTrackedValueAtCell(this.nation, tracking, cellName));
				}
			}
			for (int k = num; k < 20; k++)
			{
				string text2 = "Row" + k.ToString();
				tip.TurnSectionOff(text2);
			}
		}

		// Token: 0x060051D1 RID: 20945 RVA: 0x00241E74 File Offset: 0x00240074
		public static void SetGHGTableTipDelegates(TooltipTrigger tip)
		{
			tip.SetDelegate("HeaderCol1", () => Loc.T("UI.GHGCause.Cause"));
			tip.SetDelegate("HeaderCol2", () => Loc.T("UI.GHGCause.CarbonDioxide"));
			tip.SetDelegate("HeaderCol3", () => Loc.T("UI.GHGCause.Methane"));
			tip.SetDelegate("HeaderCol4", () => Loc.T("UI.GHGCause.NitrousOxide"));
			int num = Enum.GetNames(typeof(GHGSources)).Length;
			for (int i = 0; i < num; i++)
			{
				string text = "Row" + i.ToString();
				tip.TurnSectionOn(text);
				for (int j = 0; j <= 3; j++)
				{
					string cellName = "Cell" + i.ToString() + j.ToString();
					NationInfoController.TrackedValue tracking = NationInfoController.TrackedValue.GHGs;
					tip.SetDelegate(cellName, () => NationInfoController.GetTrackedValueAtCell(null, tracking, cellName));
				}
			}
			for (int k = num; k < 20; k++)
			{
				string text2 = "Row" + k.ToString();
				tip.TurnSectionOff(text2);
			}
		}

		// Token: 0x060051D2 RID: 20946 RVA: 0x00241FE4 File Offset: 0x002401E4
		private void SetTooltips()
		{
			this.regionNameTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildRegionDataTooltip(this.region, base.activePlayer, this.region.nation));
			this.regionIconsTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildRegionDataTooltip(this.region, base.activePlayer, this.region.nation));
			this.educationTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildEducationTooltip(this.nation));
			this.SetTableTipDelegates(this.educationTooltipTrigger, NationInfoController.TrackedValue.Education);
			this.publicOpinionTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildPublicOpinionTooltip(this.nation));
			this.cohesionTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildCohesionTooltip(this.nation));
			this.SetTableTipDelegates(this.cohesionTooltipTrigger, NationInfoController.TrackedValue.Cohesion);
			this.stabilityTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildUnrestTooltip(this.nation));
			this.SetTableTipDelegates(this.stabilityTooltipTrigger, NationInfoController.TrackedValue.Unrest);
			this.inequalityTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildInequalityTooltip(this.nation));
			this.SetTableTipDelegates(this.inequalityTooltipTrigger, NationInfoController.TrackedValue.Inequality);
			this.democracyTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildDemocracyTooltip(this.nation));
			this.SetTableTipDelegates(this.democracyTooltipTrigger, NationInfoController.TrackedValue.Government);
			this.GDPPerCapitaTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildPerCapitaGDPTooltip(this.nation));
			this.milTechTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildMiltechTooltip(this.nation));
			this.navalScoreTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildNavalTooltip(this.nation));
			this.nukesTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildNukesTooltip(this.nation));
			this.numArmiesTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildnumArmiesTooltip(this.nation));
			this.numSTOFightersTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildSTOFightersTooltip(this.nation));
			this.GDPTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildGDPTooltip(this.nation));
			this.SetTableTipDelegates(this.GDPTooltipTrigger, NationInfoController.TrackedValue.GDP);
			this.sustainabilityTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildSustainabilityTooltip(this.nation));
			this.populationTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildPopulationTooltip(this.nation));
			this.investmentNationTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildInvestmentTooltip(this.nation));
			this.spaceFundingTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildSpaceFundingTooltip(this.nation));
			this.scienceNationTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildResearchTooltip(this.nation));
			this.boostNationTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildBoostTooltip(this.nation));
			this.missionControlNationTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildMissionControlTooltip(this.nation));
			this.policyTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildPoliciesTooltip(this.nation, true));
			this.specialRelationshipTooltipTrigger.SetDelegate("BodyText", () => NationInfoController.BuildSpecialRelationshipTooltip(this.nation));
		}

		// Token: 0x060051D3 RID: 20947 RVA: 0x002422E0 File Offset: 0x002404E0
		private void HideTooltips()
		{
			this.regionNameTooltipTrigger.ForceHideTooltip();
			this.regionIconsTooltipTrigger.ForceHideTooltip();
			this.educationTooltipTrigger.ForceHideTooltip();
			this.publicOpinionTooltipTrigger.ForceHideTooltip();
			this.cohesionTooltipTrigger.ForceHideTooltip();
			this.stabilityTooltipTrigger.ForceHideTooltip();
			this.inequalityTooltipTrigger.ForceHideTooltip();
			this.democracyTooltipTrigger.ForceHideTooltip();
			this.GDPPerCapitaTooltipTrigger.ForceHideTooltip();
			this.milTechTooltipTrigger.ForceHideTooltip();
			this.navalScoreTooltipTrigger.ForceHideTooltip();
			this.nukesTooltipTrigger.ForceHideTooltip();
			this.numArmiesTooltipTrigger.ForceHideTooltip();
			this.numSTOFightersTooltipTrigger.ForceHideTooltip();
			this.GDPTooltipTrigger.ForceHideTooltip();
			this.sustainabilityTooltipTrigger.ForceHideTooltip();
			this.populationTooltipTrigger.ForceHideTooltip();
			this.investmentNationTooltipTrigger.ForceHideTooltip();
			this.spaceFundingTooltipTrigger.ForceHideTooltip();
			this.scienceNationTooltipTrigger.ForceHideTooltip();
			this.boostNationTooltipTrigger.ForceHideTooltip();
			this.missionControlNationTooltipTrigger.ForceHideTooltip();
			this.policyTooltipTrigger.ForceHideTooltip();
			this.specialRelationshipTooltipTrigger.ForceHideTooltip();
		}

		// Token: 0x060051D4 RID: 20948 RVA: 0x002423F5 File Offset: 0x002405F5
		public void OnArmyMajorStatusUpdate(ArmyMajorStatusUpdate e)
		{
			this.UpdateNationPanel();
		}

		// Token: 0x060051D5 RID: 20949 RVA: 0x00242400 File Offset: 0x00240600
		protected void UpdateArmyList()
		{
			List<TIArmyState> list = this.nation.armies.Where<TIArmyState>((TIArmyState x) => !x.destroyed && x.armyType != ArmyType.AlienMegafauna).ToList<TIArmyState>();
			this.armyList.SetListSize<ArmyListItemController>(list.Count, false, false);
			if (this.nation.armies.Count > 0)
			{
				this.armyTabButtonObject.SetActive(true);
				int num = 0;
				float num2 = 0f;
				using (IEnumerator<object> enumerator = this.armyList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (NationInfoController.<>o__277.<>p__0 == null)
						{
							NationInfoController.<>o__277.<>p__0 = CallSite<Func<CallSite, object, ArmyListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ArmyListItemController), typeof(NationInfoController)));
						}
						ArmyListItemController armyListItemController = NationInfoController.<>o__277.<>p__0.Target(NationInfoController.<>o__277.<>p__0, enumerator.Current);
						armyListItemController.Initialize(list[num++], this);
						if (num2 == 0f)
						{
							num2 = armyListItemController.transform.GetComponent<RectTransform>().sizeDelta.y;
						}
					}
				}
				this.armiesTabController.SetSize(35f, 27f, 47f, list.Count);
				return;
			}
			this.armyTabButtonObject.SetActive(false);
			if (this.nationTabManager.activeTab == this.armiesTabController)
			{
				this.nationTabManager.Toggle(this.nationTabManager.activeTab);
				this.nationTabManager.ClearActiveTab();
			}
		}

		// Token: 0x060051D6 RID: 20950 RVA: 0x00242594 File Offset: 0x00240794
		protected void UpdatePoliciesPanel()
		{
			List<TIPolicyOption> list = this.nation.availableSetPolicyOptions(false);
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.nation.ExecutivePowerConsolidated)
			{
				stringBuilder.AppendLine(Loc.T("UI.Nation.ExecutiveControlNotConsolidated", new object[]
				{
					this.nation.executiveFaction.displayNameCapitalizedWithColor,
					this.nation.daysUntilExecutivePowerConsolidated.ToString("N0")
				})).AppendLine().AppendLine();
			}
			stringBuilder.Append((list.Count > 0) ? Loc.T("UI.Nation.SomePolicies") : Loc.T("UI.Nation.NoPolicies"));
			this.policyHeaderText.SetText(stringBuilder.ToString());
			bool flag = this.nation.improveRelationsCooldowns.Any<KeyValuePair<TINationState, TIDateTime>>((KeyValuePair<TINationState, TIDateTime> x) => x.Key.extant && x.Value >= TITimeState.Now());
			this.policyList.SetListSize<PolicyDisplayListItemController>(list.Count + (flag ? 1 : 0), false, false);
			this.policyList.gameObject.SetActive(list.Count != 0 || flag);
			int num = 0;
			using (IEnumerator<object> enumerator = this.policyList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationInfoController.<>o__278.<>p__0 == null)
					{
						NationInfoController.<>o__278.<>p__0 = CallSite<Func<CallSite, object, PolicyDisplayListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PolicyDisplayListItemController), typeof(NationInfoController)));
					}
					PolicyDisplayListItemController policyDisplayListItemController = NationInfoController.<>o__278.<>p__0.Target(NationInfoController.<>o__278.<>p__0, enumerator.Current);
					if (flag && num == list.Count)
					{
						policyDisplayListItemController.SetListItemAsCooldowns(this.nation);
					}
					else
					{
						policyDisplayListItemController.SetListItem(list[num++], this.nation);
					}
				}
			}
			this.policiesTabController.SetSize(412f, 0f, 0f, list.Count);
		}

		// Token: 0x060051D7 RID: 20951 RVA: 0x00242788 File Offset: 0x00240988
		public void UpdatePriorityList()
		{
			List<PriorityType> list = Enums.PriorityTypes.ToList<PriorityType>();
			int num = 0;
			using (IEnumerator<object> enumerator = this.priorityList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationInfoController.<>o__279.<>p__0 == null)
					{
						NationInfoController.<>o__279.<>p__0 = CallSite<Func<CallSite, object, PriorityListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PriorityListItemController), typeof(NationInfoController)));
					}
					PriorityListItemController priorityListItemController = NationInfoController.<>o__279.<>p__0.Target(NationInfoController.<>o__279.<>p__0, enumerator.Current);
					if (this.nation.ValidPriority(list[num]))
					{
						priorityListItemController.SetListItem(this.nation, list[num], base.activePlayer);
						priorityListItemController.gameObject.SetActive(true);
					}
					else
					{
						priorityListItemController.gameObject.SetActive(false);
					}
					num++;
				}
			}
			bool flag = this.nation.FactionHasControlPoint(base.activePlayer);
			this.priorityPresetDropdown.gameObject.SetActive(flag);
			this.priorityHeader1.gameObject.SetActive(!flag);
			this.priorityHeader2.gameObject.SetActive(!flag);
			this.SetPriorityValueColumnButtonText();
		}

		// Token: 0x060051D8 RID: 20952 RVA: 0x002428C4 File Offset: 0x00240AC4
		public static string GenericPriorityTipStr(PriorityType priority)
		{
			StringBuilder stringBuilder;
			if (priority != PriorityType.Military_BuildArmy)
			{
				if (priority != PriorityType.Military_BuildNavy)
				{
					stringBuilder = new StringBuilder(Loc.T(new StringBuilder("UI.Nation.").Append(priority.ToString()).Append("PriorityGeneric").ToString()));
				}
				else
				{
					stringBuilder = new StringBuilder(Loc.T("UI.Nation.Military_SealiftPriorityGeneric", new object[]
					{
						TemplateManager.global.minControlPointsForNavy.ToString(),
						TemplateManager.global.minControlPointsForNavyException.ToString(),
						TemplateManager.global.PCGDPForNavyException.ToString("N0")
					}));
				}
			}
			else
			{
				stringBuilder = new StringBuilder(Loc.T("UI.Nation.Military_BuildArmyPriorityGeneric", new object[]
				{
					TemplateManager.global.minPopulationForFirstArmy_millions.ToString(),
					TemplateManager.global.minPopulationForAdditionalArmiesPer_millions.ToString()
				}));
			}
			if (!TIGlobalValuesState.CanAnyHumanNationUsePriority(priority))
			{
				stringBuilder.AppendLine().AppendLine().AppendLine(TIUtilities.RedLine(Loc.T("UI.Nation.GenericPriorityNotAvailable")));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051D9 RID: 20953 RVA: 0x002429D8 File Offset: 0x00240BD8
		public static TIPriorityPresetTemplate GlobalPlayerPresetSetting(TINationState nation, out bool playerCPPresent)
		{
			List<TIPriorityPresetTemplate> list = new List<TIPriorityPresetTemplate>();
			playerCPPresent = false;
			bool flag = true;
			using (List<TIControlPoint>.Enumerator enumerator = nation.controlPoints.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.faction == GameControl.control.activePlayer)
					{
						playerCPPresent = true;
						break;
					}
				}
			}
			foreach (TIControlPoint ticontrolPoint in nation.controlPoints)
			{
				if (!playerCPPresent || ticontrolPoint.faction == GameControl.control.activePlayer)
				{
					TIPriorityPresetTemplate tipriorityPresetTemplate = nation.PlayerSettingsMatchTemplate(ticontrolPoint.positionInNation, true);
					if (tipriorityPresetTemplate != null)
					{
						list.AddUnique(tipriorityPresetTemplate);
					}
					else
					{
						flag = false;
					}
				}
			}
			if (flag && list.Count == 1)
			{
				return list[0];
			}
			return null;
		}

		// Token: 0x060051DA RID: 20954 RVA: 0x00242AD4 File Offset: 0x00240CD4
		public static void UpdatePriorityPresetFromChanges(TMP_Dropdown priorityPresetDropdown, TINationState nation, Dictionary<TIPriorityPresetTemplate, int> priorityPresetDictionary = null)
		{
			bool flag;
			TIPriorityPresetTemplate tipriorityPresetTemplate = NationInfoController.GlobalPlayerPresetSetting(nation, out flag);
			if (tipriorityPresetTemplate != null)
			{
				priorityPresetDropdown.captionText.text = tipriorityPresetTemplate.displayName;
				if (priorityPresetDictionary != null)
				{
					int num;
					if (priorityPresetDictionary.TryGetValue(tipriorityPresetTemplate, out num))
					{
						NationInfoController.playDropdownAudio = false;
						priorityPresetDropdown.value = num;
						NationInfoController.playDropdownAudio = true;
					}
				}
				else
				{
					for (int i = 0; i < priorityPresetDropdown.options.Count; i++)
					{
						if (priorityPresetDropdown.options[i].text == tipriorityPresetTemplate.displayName)
						{
							NationInfoController.playDropdownAudio = false;
							priorityPresetDropdown.value = i;
							NationInfoController.playDropdownAudio = true;
						}
					}
				}
			}
			else if (flag)
			{
				TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData
				{
					text = Loc.T("UI.Nation.Custom")
				};
				priorityPresetDropdown.options.Add(optionData);
				priorityPresetDropdown.captionText.SetText(optionData.text);
				priorityPresetDropdown.SetValueWithoutNotify(priorityPresetDropdown.options.Count - 1);
			}
			else
			{
				priorityPresetDropdown.captionText.SetText(Loc.T("UI.Nation.NoControl"));
			}
			priorityPresetDropdown.interactable = flag;
			priorityPresetDropdown.gameObject.SetActive(flag);
		}

		// Token: 0x060051DB RID: 20955 RVA: 0x00242BEC File Offset: 0x00240DEC
		public static void PopulateNationPriorityDropdown(TMP_Dropdown priorityPresetDropdown, TINationState nation, TIFactionState faction, ref Dictionary<TIPriorityPresetTemplate, int> priorityPresetDictionary)
		{
			priorityPresetDictionary = new Dictionary<TIPriorityPresetTemplate, int>();
			priorityPresetDropdown.options.Clear();
			new List<TIPriorityPresetTemplate>();
			IEnumerable<TIPriorityPresetTemplate> enumerable = from x in TemplateManager.IterateByClass<TIPriorityPresetTemplate>(true)
				orderby x.customDesign descending
				select x;
			int num = 0;
			foreach (TIPriorityPresetTemplate tipriorityPresetTemplate in enumerable)
			{
				if (tipriorityPresetTemplate.ValidPreset(nation, faction))
				{
					priorityPresetDictionary.Add(tipriorityPresetTemplate, num++);
					TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData
					{
						text = tipriorityPresetTemplate.displayName
					};
					priorityPresetDropdown.options.Add(optionData);
				}
			}
			priorityPresetDropdown.RefreshShownValue();
			NationInfoController.UpdatePriorityPresetFromChanges(priorityPresetDropdown, nation, priorityPresetDictionary);
		}

		// Token: 0x060051DC RID: 20956 RVA: 0x00242CB4 File Offset: 0x00240EB4
		public void OnPriorityTemplateChanged()
		{
			if (this.nation != null)
			{
				if (NationInfoController.playDropdownAudio)
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
				}
				using (IEnumerator<TIPriorityPresetTemplate> enumerator = TemplateManager.IterateByClass<TIPriorityPresetTemplate>(true).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.displayName == this.priorityPresetDropdown.options[this.priorityPresetDropdown.value].text)
						{
							TIPriorityPresetTemplate key = this.priorityPresetDictionary.FirstOrDefault<KeyValuePair<TIPriorityPresetTemplate, int>>((KeyValuePair<TIPriorityPresetTemplate, int> x) => x.Value == this.priorityPresetDropdown.value).Key;
							if (key != null)
							{
								using (List<TIControlPoint>.Enumerator enumerator2 = this.nation.controlPoints.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										TIControlPoint ticontrolPoint = enumerator2.Current;
										if (ticontrolPoint.faction == base.activePlayer && !key.MatchesPreset(ticontrolPoint.controlPointPriorities, ticontrolPoint.nation.InvalidPriorities))
										{
											PlayerAction playerAction = new ApplyPriorityPresetToControlPoint(ticontrolPoint, ticontrolPoint.faction, key.dataName);
											base.activePlayer.playerControl.StartAction(playerAction);
										}
									}
									break;
								}
							}
						}
					}
				}
				this.UpdatePriorityList();
				this.UpdateTinyControlPoints();
				NationInfoController.UpdatePriorityPresetFromChanges(this.priorityPresetDropdown, this.nation, this.priorityPresetDictionary);
				using (List<TIObjectiveTemplate>.Enumerator enumerator3 = base.activePlayer.GetObjectivesByTypeAndStatus(ObjectiveType.Tutorial, ObjectiveStatus.Unlocked).GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						if (enumerator3.Current.targetMilestone == CampaignMilestone.TutorialCheckNationalPriority)
						{
							base.activePlayer.CompleteMilestone(CampaignMilestone.TutorialCheckNationalPriority);
							break;
						}
					}
				}
			}
		}

		// Token: 0x060051DD RID: 20957 RVA: 0x00242E90 File Offset: 0x00241090
		public static string PrioritySummaryString(PriorityType priority, TINationState nation, bool includeIPSymbol = true)
		{
			TIGlobalConfig global = TemplateManager.global;
			StringBuilder stringBuilder = new StringBuilder();
			if (includeIPSymbol)
			{
				stringBuilder.Append(global.investmentInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.GetRequiredInvestmentPointsForPriority(priority), 7, 0, true, false)).Append(": ");
			}
			switch (priority)
			{
			case PriorityType.Economy:
				stringBuilder.Append(global.perCapitaGDPInlineSpritePath).Append(nation.economyPriorityPerCapitaIncomeChange.ToString("N2")).Append(" ")
					.Append(global.inequalityInlineSpritePath)
					.Append(TIUtilities.FormatSmallNumber(nation.economyPriorityInequalityChange, 7, 0, true, false));
				break;
			case PriorityType.Welfare:
				stringBuilder.Append(global.inequalityInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.welfarePriorityInequalityChange, 7, 1, true, false));
				break;
			case PriorityType.Environment:
				stringBuilder.Append(nation.SustainabilityIconInlinePath());
				if (nation.sustainability <= 0f)
				{
					stringBuilder.Append(Loc.T("UI.Nation.WelfareGHGReductionShort", new object[]
					{
						nation.EnvPriorityCO2Removed().ToString("0.000"),
						nation.EnvPriorityCH4Removed().ToString("0.000"),
						nation.EnvPriorityN2ORemoved().ToString("0.000")
					}));
				}
				else
				{
					stringBuilder.Append(nation.SustainabilityChangeForDisplay(nation.environmentPrioritySustainabilityChange));
				}
				break;
			case PriorityType.Knowledge:
				stringBuilder.Append(global.educationInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.knowledgePriorityEducationChange, 7, 1, true, false)).Append(" ")
					.Append(global.cohesionInlineSpritePath)
					.Append(TIUtilities.FormatSmallNumber(nation.knowledgePriorityCohesionChange, 7, 1, true, false));
				break;
			case PriorityType.Government:
				stringBuilder.Append(global.democracyInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.governmentPriorityDemocracyChange, 7, 1, true, false));
				break;
			case PriorityType.Unity:
				stringBuilder.Append(global.cohesionInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.unityPriorityCohesionChange, 7, 1, true, false)).Append(" ")
					.Append(global.educationInlineSpritePath)
					.Append(TIUtilities.FormatSmallNumber(nation.unityPriorityEducationChange, 7, 1, true, false));
				break;
			case PriorityType.Oppression:
				stringBuilder.Append(global.unrestInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.OppressionPriorityUnrestChange, 7, 1, true, false)).Append(" ")
					.Append(global.democracyInlineSpritePath)
					.Append(TIUtilities.FormatSmallNumber(nation.OppressionPriorityDemocracyChange, 7, 1, true, false));
				if (nation.OppressionPriorityCohesionChange != 0f)
				{
					stringBuilder.Append(" ").Append(global.cohesionInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.OppressionPriorityCohesionChange, 7, 1, true, false));
				}
				break;
			case PriorityType.Funding:
				stringBuilder.Append(global.moneyInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.spaceFundingPriorityIncomeChange, 7, 0, true, false)).Append(Loc.T("UI.Nation.Yearly"));
				break;
			case PriorityType.Spoils:
				stringBuilder.Append(global.moneyInlineSpritePath).Append(nation.spoilsPriorityMoney.ToString("N1")).Append(" ")
					.Append(global.inequalityInlineSpritePath)
					.Append(TIUtilities.FormatSmallNumber(nation.spoilsPriorityInequalityChange, 7, 1, true, false))
					.Append(" ")
					.Append(global.democracyInlineSpritePath)
					.Append(TIUtilities.FormatSmallNumber(nation.spoilsPriorityDemocracyChange, 7, 1, true, false))
					.Append(" ")
					.Append(global.sustainabilityInlineSpritePath_Red)
					.Append(nation.SustainabilityChangeForDisplay(nation.spoilsSustainabilityChange));
				break;
			case PriorityType.Civilian_InitiateSpaceflightProgram:
				stringBuilder.Append(global.boostInlineSpritePath).Append(nation.spaceflightInitialBoost);
				break;
			case PriorityType.LaunchFacilities:
			{
				float num = nation.BoostGainLow();
				float num2 = nation.BoostGainHigh();
				if (num != num2)
				{
					stringBuilder.Append(global.boostInlineSpritePath).Append(Loc.T("UI.Nation.BoostRange", new object[]
					{
						TIUtilities.FormatSmallNumber(num, 7, 0, true, false),
						TIUtilities.FormatSmallNumber(num2, 7, 0, true, false)
					})).Append(Loc.T("UI.Nation.Yearly"));
				}
				else
				{
					stringBuilder.Append(global.boostInlineSpritePath).Append(TIUtilities.FormatSmallNumber(num, 7, 0, true, false)).Append(Loc.T("UI.Nation.Yearly"));
				}
				break;
			}
			case PriorityType.MissionControl:
				stringBuilder.Append(global.missionControlInlineSpritePath).Append("1");
				break;
			case PriorityType.Military_FoundMilitary:
				stringBuilder.Append(global.miltechInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.MilitaryTechLevelOnFounding(), 7, 1, true, false));
				break;
			case PriorityType.Military:
				stringBuilder.Append(global.miltechInlineSpritePath).Append(TIUtilities.FormatSmallNumber(nation.militaryPriorityTechLevelChange, 7, 1, true, false));
				break;
			case PriorityType.Military_BuildArmy:
			{
				StringBuilder stringBuilder2 = stringBuilder;
				string text = "UI.Nation.NationalStatTooltipHeader";
				object[] array = new object[2];
				array[0] = global.armyInlineSpritePath;
				int num3 = 1;
				TIRegionState nextArmyRegion = nation.GetNextArmyRegion();
				array[num3] = ((nextArmyRegion != null) ? nextArmyRegion.displayName : null) ?? "Error";
				stringBuilder2.Append(Loc.T(text, array));
				break;
			}
			case PriorityType.Military_BuildNavy:
			{
				StringBuilder stringBuilder3 = stringBuilder;
				string text2 = "UI.Nation.NationalStatTooltipHeader";
				object[] array2 = new object[2];
				array2[0] = global.navyInlineSpritePath;
				int num4 = 1;
				TIArmyState nextNavy = nation.GetNextNavy();
				array2[num4] = ((nextNavy != null) ? nextNavy.displayName : null) ?? "Error";
				stringBuilder3.Append(Loc.T(text2, array2));
				break;
			}
			case PriorityType.Military_InitiateNuclearProgram:
				stringBuilder.Append(global.nukesInlineSpritePath).Append("1");
				break;
			case PriorityType.Military_BuildNuclearWeapons:
				stringBuilder.Append(global.nukesInlineSpritePath).Append("1");
				break;
			case PriorityType.Military_BuildSpaceDefenses:
			{
				StringBuilder stringBuilder4 = stringBuilder;
				string text3 = "UI.Nation.NationalStatTooltipHeader";
				object[] array3 = new object[2];
				array3[0] = global.antiSpaceDefensesInlineSpritePath;
				int num5 = 1;
				TIRegionState nextSpaceDefensesRegion = nation.GetNextSpaceDefensesRegion();
				array3[num5] = ((nextSpaceDefensesRegion != null) ? nextSpaceDefensesRegion.displayName : null) ?? "Error";
				stringBuilder4.Append(Loc.T(text3, array3));
				break;
			}
			case PriorityType.Military_BuildSTOSquadron:
			{
				StringBuilder stringBuilder5 = stringBuilder;
				string text4 = "UI.Nation.NationalStatTooltipHeader";
				object[] array4 = new object[2];
				array4[0] = global.STO_InlineSpritePath;
				int num6 = 1;
				TILaunchFacilityState nextSTOSquadronLocation = nation.GetNextSTOSquadronLocation();
				array4[num6] = ((nextSTOSquadronLocation != null) ? nextSTOSquadronLocation.displayName : null) ?? "Error";
				stringBuilder5.Append(Loc.T(text4, array4));
				break;
			}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060051DE RID: 20958 RVA: 0x002434BC File Offset: 0x002416BC
		private void SetPriorityValueColumnButtonText()
		{
			switch (this.proportionColumnSetting)
			{
			case 0:
				this.proportionColumnButtonText.SetText(Loc.T("UI.Nation.PriorityReadout1"));
				return;
			case 1:
				this.proportionColumnButtonText.SetText(Loc.T("UI.Nation.PriorityReadout2"));
				return;
			case 2:
				this.proportionColumnButtonText.SetText(Loc.T("UI.Nation.PriorityReadout3"));
				return;
			default:
				return;
			}
		}

		// Token: 0x060051DF RID: 20959 RVA: 0x00243524 File Offset: 0x00241724
		public void CyclePriorityValueColumn()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			this.proportionColumnSetting++;
			if (this.proportionColumnSetting > 2)
			{
				this.proportionColumnSetting = 0;
			}
			this.SetPriorityValueColumnButtonText();
			using (IEnumerator<object> enumerator = this.priorityList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationInfoController.<>o__288.<>p__0 == null)
					{
						NationInfoController.<>o__288.<>p__0 = CallSite<Func<CallSite, object, PriorityListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PriorityListItemController), typeof(NationInfoController)));
					}
					PriorityListItemController priorityListItemController = NationInfoController.<>o__288.<>p__0.Target(NationInfoController.<>o__288.<>p__0, enumerator.Current);
					if (priorityListItemController.gameObject.activeInHierarchy)
					{
						priorityListItemController.SetBonusColumnText(this.nation);
					}
				}
			}
		}

		// Token: 0x060051E0 RID: 20960 RVA: 0x002435F4 File Offset: 0x002417F4
		public void OpenDirectInvestPanel()
		{
			this.CloseAnySecondaryPanels(this.directInvestPanel, false);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.directInvestPanel.SetActive(true);
			GameControl.eventManager.AddListener<FactionResourcesUpdated>(new EventManager.EventDelegate<FactionResourcesUpdated>(this.OnFactionResourcesUpdated), null, base.activePlayer, true, false);
			this.UpdateDirectInvestList(this.nation);
		}

		// Token: 0x060051E1 RID: 20961 RVA: 0x00243652 File Offset: 0x00241852
		public void CloseDirectInvestPanel()
		{
			if (this.directInvestPanel != null)
			{
				this.directInvestPanel.SetActive(false);
				GameControl.eventManager.RemoveListener<FactionResourcesUpdated>(new EventManager.EventDelegate<FactionResourcesUpdated>(this.OnFactionResourcesUpdated), null);
			}
		}

		// Token: 0x060051E2 RID: 20962 RVA: 0x00243688 File Offset: 0x00241888
		private void OnFactionResourcesUpdated(FactionResourcesUpdated e)
		{
			if (this.directInvestPanel != null && this.directInvestPanel.activeInHierarchy && !this.TotalDirectInvestmentCosts().CanAfford(e.council, 1f, null, float.PositiveInfinity))
			{
				this.ResetDirectInvestPanel(this.nation);
			}
		}

		// Token: 0x060051E3 RID: 20963 RVA: 0x002436DC File Offset: 0x002418DC
		private void InitializeDirectInvestPanel()
		{
			this.DIHeader_PriorityName.SetText(Loc.T("UI.Nation.DIHeader_PriorityName"));
			this.DIHeader_PerIPCost.SetText(Loc.T("UI.Nation.DIHeader_PerIPCost"));
			this.DIHeader_CurrentSetting.SetText(Loc.T("UI.Nation.DIHeader_CurrentSetting"));
			this.DIHeader_PlannedCost.SetText(Loc.T("UI.Nation.DIHeader_PlannedCost"));
			this.DIHeader_CompletionOutcome.SetText(Loc.T("UI.Nation.DIHeader_CompletionOutcome"));
			this.directInvestConfirmButtonText.SetText(Loc.T("UI.Nation.DI.Confirm"));
			this.directInvestResetButtonText.SetText(Loc.T("UI.Nation.DI.Reset"));
			this.directInvestCancelButtonText.SetText(Loc.T("UI.Nation.DI.Cancel"));
			this.directInvestTotalSpendText.SetText(Loc.T("UI.Nation.DI.TotalSpend"));
			this.directInvestAnnualText.SetText(Loc.T("UI.Nation.DirectInvestAnnualIPs"));
			this.freeInfluenceHeadsUp.SetText(Loc.T("UI.Nation.DI.NoInfluence"));
			this.directInvestListManager.SetListSize<DirectInvestPriorityListItem>(Enums.PriorityTypes.Length, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.directInvestListManager.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationInfoController.<>o__310.<>p__0 == null)
					{
						NationInfoController.<>o__310.<>p__0 = CallSite<Func<CallSite, object, DirectInvestPriorityListItem>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(DirectInvestPriorityListItem), typeof(NationInfoController)));
					}
					NationInfoController.<>o__310.<>p__0.Target(NationInfoController.<>o__310.<>p__0, enumerator.Current).Init(this, Enums.PriorityTypes[num++]);
				}
			}
		}

		// Token: 0x060051E4 RID: 20964 RVA: 0x00243870 File Offset: 0x00241A70
		private void UpdateDirectInvestList(TINationState nation)
		{
			this.directInvestPanelHeader.SetText(Loc.T("UI.Nation.DI.Header", new object[] { nation.displayName }));
			using (IEnumerator<object> enumerator = this.directInvestListManager.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationInfoController.<>o__311.<>p__0 == null)
					{
						NationInfoController.<>o__311.<>p__0 = CallSite<Func<CallSite, object, DirectInvestPriorityListItem>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(DirectInvestPriorityListItem), typeof(NationInfoController)));
					}
					DirectInvestPriorityListItem directInvestPriorityListItem = NationInfoController.<>o__311.<>p__0.Target(NationInfoController.<>o__311.<>p__0, enumerator.Current);
					if (TINationState.EverAllowedForDirectInvest(directInvestPriorityListItem.priority) && nation.ValidPriority(directInvestPriorityListItem.priority))
					{
						directInvestPriorityListItem.SetListItem(nation);
						directInvestPriorityListItem.gameObject.SetActive(true);
					}
					else
					{
						directInvestPriorityListItem.gameObject.SetActive(false);
					}
				}
			}
			this.UpdateDirectInvestSummaryData();
		}

		// Token: 0x060051E5 RID: 20965 RVA: 0x00243964 File Offset: 0x00241B64
		private void ResetDirectInvestPanel(TINationState nation)
		{
			this.plannedDirectInvestments = new Dictionary<PriorityType, float>();
			this.freeInfluenceHeadsUp.gameObject.SetActive(nation.SkipDirectInvestInfluenceCost(GameControl.control.activePlayer));
			foreach (PriorityType priorityType in Enums.PriorityTypes)
			{
				this.plannedDirectInvestments.Add(priorityType, 0f);
			}
			this.UpdateDirectInvestList(nation);
		}

		// Token: 0x060051E6 RID: 20966 RVA: 0x002439CC File Offset: 0x00241BCC
		public void IncreaseDirectInvestment(PriorityType priority, int amount = 1)
		{
			if (this.nation == null)
			{
				return;
			}
			if (!this.plannedDirectInvestments.ContainsKey(priority))
			{
				this.plannedDirectInvestments.Add(priority, 0f);
			}
			TIResourcesCost tiresourcesCost = this.TotalDirectInvestmentCosts();
			TIResourcesCost tiresourcesCost2 = this.nation.SingleDirectInvestmentPrice(priority, amount, base.activePlayer);
			TIResourcesCost tiresourcesCost3 = new TIResourcesCost(tiresourcesCost);
			tiresourcesCost3.SumCosts_NoDuration(tiresourcesCost2);
			if (!tiresourcesCost3.CanAfford(base.activePlayer, 1f, null, float.PositiveInfinity))
			{
				for (int i = amount - 1; i > 0; i--)
				{
					tiresourcesCost2 = this.nation.SingleDirectInvestmentPrice(priority, i, base.activePlayer);
					TIResourcesCost tiresourcesCost4 = new TIResourcesCost(tiresourcesCost);
					tiresourcesCost4.SumCosts_NoDuration(tiresourcesCost2);
					if (tiresourcesCost4.CanAfford(base.activePlayer, 1f, null, float.PositiveInfinity))
					{
						amount = i;
						break;
					}
				}
			}
			int num;
			this.nation.CanDirectInvest(base.activePlayer, priority, out num);
			float num2 = this.plannedDirectInvestments.Sum<KeyValuePair<PriorityType, float>>((KeyValuePair<PriorityType, float> x) => x.Value);
			if (num2 + (float)amount > (float)num)
			{
				amount = Mathf.Max(0, Mathd.RoundToInt((double)((float)num - num2)));
			}
			Dictionary<PriorityType, float> dictionary = this.plannedDirectInvestments;
			dictionary[priority] += (float)amount;
			this.UpdateDirectInvestSummaryData();
		}

		// Token: 0x060051E7 RID: 20967 RVA: 0x00243B19 File Offset: 0x00241D19
		public void DecreaseDirectInvestment(PriorityType priority, float amount = 1f)
		{
			if (this.plannedDirectInvestments.ContainsKey(priority))
			{
				this.plannedDirectInvestments[priority] = Mathf.Max(this.plannedDirectInvestments[priority] - amount, 0f);
			}
			this.UpdateDirectInvestSummaryData();
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x00243B54 File Offset: 0x00241D54
		private void UpdateDirectInvestSummaryData()
		{
			this.directInvestTotalSpendValue.SetText(this.TotalDirectInvestmentCosts().ToString("Relevant", false, false, null, false, FactionResource.None));
			this.directInvestAnnualIPs.SetText(Loc.T("UI.Nation.DirectInvestAnnualIPsValues", new object[]
			{
				this.nation.directInvestmentedIPsThisYear + this.plannedDirectInvestments.Values.Sum(),
				this.nation.MaxAnnualDirectInvestIPs
			}));
			this.confirmButton.interactable = this.plannedDirectInvestments.Count > 0 && this.plannedDirectInvestments.Values.Max() > 0f && this.TotalDirectInvestmentCosts().CanAfford(GameControl.control.activePlayer, 1f, null, float.PositiveInfinity);
			using (IEnumerator<object> enumerator = this.directInvestListManager.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationInfoController.<>o__315.<>p__0 == null)
					{
						NationInfoController.<>o__315.<>p__0 = CallSite<Func<CallSite, object, DirectInvestPriorityListItem>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(DirectInvestPriorityListItem), typeof(NationInfoController)));
					}
					DirectInvestPriorityListItem directInvestPriorityListItem = NationInfoController.<>o__315.<>p__0.Target(NationInfoController.<>o__315.<>p__0, enumerator.Current);
					if (directInvestPriorityListItem.gameObject.activeInHierarchy)
					{
						directInvestPriorityListItem.UpdateDIButtonsInteractable();
					}
				}
			}
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x00243CB4 File Offset: 0x00241EB4
		public TIResourcesCost TotalDirectInvestmentCosts()
		{
			TIResourcesCost tiresourcesCost = new TIResourcesCost();
			foreach (PriorityType priorityType in this.plannedDirectInvestments.Keys)
			{
				tiresourcesCost.SumCosts_NoDuration(this.CurrentSingleDirectInvestmentCost(priorityType));
			}
			return tiresourcesCost;
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x00243D1C File Offset: 0x00241F1C
		public TIResourcesCost ProspectiveDirectInvestmentCosts(TIResourcesCost proposedCost)
		{
			TIResourcesCost tiresourcesCost = this.TotalDirectInvestmentCosts();
			tiresourcesCost.SumCosts_NoDuration(proposedCost);
			return tiresourcesCost;
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x00243D2B File Offset: 0x00241F2B
		public TIResourcesCost CurrentSingleDirectInvestmentCost(PriorityType priority)
		{
			if (this.nation == null)
			{
				return new TIResourcesCost();
			}
			return new TIResourcesCost(this.nation.InvestmentPointDirectPurchasePrice(priority, base.activePlayer)).MultiplyCost(this.plannedDirectInvestments[priority]);
		}

		// Token: 0x060051EC RID: 20972 RVA: 0x00243D6C File Offset: 0x00241F6C
		public void ResetDirectInvestments()
		{
			foreach (PriorityType priorityType in this.plannedDirectInvestments.Keys.ToList<PriorityType>())
			{
				this.plannedDirectInvestments[priorityType] = 0f;
			}
			this.UpdateDirectInvestSummaryData();
		}

		// Token: 0x060051ED RID: 20973 RVA: 0x00243DDC File Offset: 0x00241FDC
		public void OnClickDirectInvestConfirmButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			base.activePlayer.playerControl.StartAction(new DirectInvestAction(base.activePlayer, this.nation, this.plannedDirectInvestments));
			this.ResetDirectInvestments();
			this.UpdateNationPanel();
		}

		// Token: 0x060051EE RID: 20974 RVA: 0x00243E28 File Offset: 0x00242028
		public void OnClickDirectInvestResetButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			this.ResetDirectInvestments();
			this.UpdateNationPanel();
		}

		// Token: 0x060051EF RID: 20975 RVA: 0x00243E42 File Offset: 0x00242042
		public void OnClickDirectInvestExitButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.CloseDirectInvestPanel();
		}

		// Token: 0x060051F0 RID: 20976 RVA: 0x00243E56 File Offset: 0x00242056
		public void OnClickCancelDirectInvestButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.CloseDirectInvestPanel();
		}

		// Token: 0x060051F1 RID: 20977 RVA: 0x00243E6A File Offset: 0x0024206A
		public void OnDesignPresetButtonSelected()
		{
			this.CloseAnySecondaryPanels(this.designPresetPanel, true);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.UpdateDesignPresetPanel(true, true);
			this.designPresetPanel.SetActive(true);
			this.StartDesignPresetTutorial();
		}

		// Token: 0x060051F2 RID: 20978 RVA: 0x00243EA0 File Offset: 0x002420A0
		private void InitializeDesignPresetPanel()
		{
			this.CloseDesignPresetPanel();
			this.designPresetPanelButtonText.SetText(Loc.T("UI.Nations.DesignPresetButton"));
			this.presetBuilderHeaderText.SetText(Loc.T("UI.Nations.PresetBuilderHeader"));
			this.savePresetButtonText.SetText(Loc.T("UI.Nations.PresetSaveButtonText"));
			this.resetPresetButtonText.SetText(Loc.T("UI.Nations.PresetResetButtonText"));
			this.setAsDefaultPresetButtonText.SetText(Loc.T("UI.Nations.PresetSetAsDefaultButtonText"));
			this.setAsDefaultTip.SetText("BodyText", Loc.T("UI.Nations.PresetSetAsDefaultButtonHelp"));
			this.applyPresetGloballyButtonText.SetText(Loc.T("UI.Nations.PresetApplyToAll"));
			this.applyGloballyTip.SetText("BodyText", Loc.T("UI.Nations.PresetApplyToAllHelp"));
			this.inputPresetDefaultText.SetText(Loc.T("UI.Nations.EnterPresetName"));
			this.deleteTooltip.SetDelegate("BodyText", new ParameterizedTextField.BuildStringOnTooltipHover(this.GetDeleteTooltip));
			this.ResetCurrentPresets();
			this.designPriorityPresetListManager.SetListSize<PriorityPresetListItemController>(Enums.PriorityTypes.Length + 1, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.designPriorityPresetListManager.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (NationInfoController.<>o__350.<>p__0 == null)
					{
						NationInfoController.<>o__350.<>p__0 = CallSite<Func<CallSite, object, PriorityPresetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PriorityPresetListItemController), typeof(NationInfoController)));
					}
					NationInfoController.<>o__350.<>p__0.Target(NationInfoController.<>o__350.<>p__0, enumerator.Current).Init(this, Enums.PriorityTypes[num++]);
				}
			}
		}

		// Token: 0x060051F3 RID: 20979 RVA: 0x00244040 File Offset: 0x00242240
		private void UpdateDesignPresetPanel(bool updateList = true, bool init = false)
		{
			IOrderedEnumerable<TIPriorityPresetTemplate> orderedEnumerable = from x in base.activePlayer.ValidPresetsForFaction()
				orderby x.customDesign descending
				select x;
			bool flag = false;
			string text = string.Empty;
			int num = 0;
			this.duplicatedPreset = null;
			foreach (TIPriorityPresetTemplate tipriorityPresetTemplate in orderedEnumerable)
			{
				if (this.proposedPriorityPreset.MatchesPreset(tipriorityPresetTemplate.GetAllSettings(), new List<PriorityType>()))
				{
					this.duplicatedPreset = tipriorityPresetTemplate;
					text = this.duplicatedPreset.dataName;
					flag = true;
					break;
				}
				num++;
			}
			flag = flag || orderedEnumerable.Any<TIPriorityPresetTemplate>((TIPriorityPresetTemplate x) => x.displayName == this.proposedPriorityPreset.displayName);
			bool flag2 = this.proposedPriorityPreset.ValidPreset_Global() && this.proposedPriorityPreset.displayName != Loc.T("UI.Nation.Custom");
			this.savePresetButton.interactable = flag2 && !flag;
			this.resetPresetButton.interactable = true;
			bool flag3 = orderedEnumerable.Contains(this.duplicatedPreset);
			this.setAsDefaultPresetButton.interactable = flag3 && this.duplicatedPreset != base.activePlayer.defaultPriorityPreset;
			this.applyGloballyButton.interactable = flag3 && base.activePlayer.controlPoints.Count > 0;
			this.deletePresetButton.interactable = flag3 && this.duplicatedPreset.customDesign && this.duplicatedPreset != base.activePlayer.defaultPriorityPreset;
			this.BuildDeleteButtonTooltip(flag3 && this.duplicatedPreset.customDesign && this.duplicatedPreset != base.activePlayer.defaultPriorityPreset);
			int num2 = Mathf.Max(this.proposedPriorityPreset.TotalWeights, 1);
			using (IEnumerator<object> enumerator2 = this.designPriorityPresetListManager.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (NationInfoController.<>o__351.<>p__0 == null)
					{
						NationInfoController.<>o__351.<>p__0 = CallSite<Func<CallSite, object, PriorityPresetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PriorityPresetListItemController), typeof(NationInfoController)));
					}
					PriorityPresetListItemController priorityPresetListItemController = NationInfoController.<>o__351.<>p__0.Target(NationInfoController.<>o__351.<>p__0, enumerator2.Current);
					priorityPresetListItemController.UpdateListItem(this.proposedPriorityPreset.GetPreset(priorityPresetListItemController.priority), num2);
				}
			}
			if (updateList)
			{
				this.designPriorityPresetDictionary.Clear();
				this.designPriorityPresetDropdown.ClearOptions();
				int num3 = 0;
				foreach (TIPriorityPresetTemplate tipriorityPresetTemplate2 in orderedEnumerable)
				{
					this.designPriorityPresetDictionary.Add(num3++, tipriorityPresetTemplate2);
					TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData();
					StringBuilder stringBuilder = new StringBuilder(tipriorityPresetTemplate2.displayName);
					if (tipriorityPresetTemplate2 == base.activePlayer.defaultPriorityPreset)
					{
						stringBuilder.Append(" ").Append(Loc.T("UI.Nations.Default"));
					}
					optionData.text = stringBuilder.ToString();
					this.designPriorityPresetDropdown.options.Add(optionData);
				}
			}
			if (!string.IsNullOrEmpty(this.proposedPriorityPreset.displayName))
			{
				this.inputPresetName.SetTextWithoutNotify(this.proposedPriorityPreset.displayName);
				this.inputPresetDefaultText.SetText(string.Empty);
			}
			else
			{
				this.inputPresetName.text = string.Empty;
				this.inputPresetDefaultText.SetText(Loc.T("UI.Nations.EnterPresetName"));
			}
			if (flag && text != string.Empty)
			{
				StringBuilder stringBuilder2 = new StringBuilder(this.duplicatedPreset.displayName);
				if (flag && this.duplicatedPreset == base.activePlayer.defaultPriorityPreset)
				{
					stringBuilder2.Append(" ").Append(Loc.T("UI.Nations.Default"));
				}
				this.designPriorityPresetDropdown.SetValueWithoutNotify(num);
				this.designPriorityPresetDropdownLabel.SetText(stringBuilder2.ToString());
			}
			else
			{
				this.designPriorityPresetDropdown.SetValueWithoutNotify(this.designPriorityPresetDropdown.options.Count - 1);
				this.designPriorityPresetDropdownLabel.SetText(Loc.T("UI.Nations.Custom"));
			}
			if (init)
			{
				this.designPriorityPresetDropdown.SetValueWithoutNotify(0);
				this.OnPresetDropdownChanged(false);
			}
		}

		// Token: 0x060051F4 RID: 20980 RVA: 0x002444B4 File Offset: 0x002426B4
		private void ResetCurrentPresets()
		{
			this.proposedPriorityPreset = new TIPriorityPresetTemplate(TemplateManager.GenerateDataName("priorityPresetTemplate"));
			this.proposedPriorityPreset.SetDisplayName(string.Empty);
			this.inputPresetName.text = string.Empty;
			this.inputPresetDefaultText.SetText(Loc.T("UI.Nations.EnterPresetName"));
			this.proposedPriorityPreset.customDesign = true;
			this.proposedPriorityPreset.factionName = base.activePlayer.templateName;
			this.proposedPriorityPreset.nationalAIOption = false;
			TIPriorityPresetTemplate.ResetPreset(this.proposedPriorityPreset);
		}

		// Token: 0x060051F5 RID: 20981 RVA: 0x00244544 File Offset: 0x00242744
		private void DuplicateSelectedPreset(TIPriorityPresetTemplate presetToDuplicate)
		{
			this.proposedPriorityPreset = new TIPriorityPresetTemplate(TemplateManager.GenerateDataName("priorityPresetTemplate"));
			this.proposedPriorityPreset.SetDisplayName(string.Empty);
			this.inputPresetName.text = string.Empty;
			this.inputPresetDefaultText.SetText(Loc.T("UI.Nations.EnterPresetName"));
			this.proposedPriorityPreset.customDesign = true;
			TIPriorityPresetTemplate.DuplicatePreset(presetToDuplicate, ref this.proposedPriorityPreset);
			this.proposedPriorityPreset.factionName = base.activePlayer.templateName;
			this.proposedPriorityPreset.nationalAIOption = false;
		}

		// Token: 0x060051F6 RID: 20982 RVA: 0x002445D8 File Offset: 0x002427D8
		private int SetChangeValue(int initialValue, int valueChange)
		{
			int num = initialValue + valueChange;
			if (num > 3)
			{
				num = 0;
			}
			else if (num < 0)
			{
				num = 3;
			}
			return num;
		}

		// Token: 0x060051F7 RID: 20983 RVA: 0x002445F8 File Offset: 0x002427F8
		public void ChangePresetValue(PriorityType preset, int valueChange)
		{
			int num = this.SetChangeValue(this.proposedPriorityPreset.GetPreset(preset), valueChange);
			this.proposedPriorityPreset.SetPreset(preset, num);
			this.UpdateDesignPresetPanel(true, false);
		}

		// Token: 0x060051F8 RID: 20984 RVA: 0x00244630 File Offset: 0x00242830
		public void OnSavePresetButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", true, false);
			base.activePlayer.playerControl.StartAction(new SavePriorityPresetTemplateAction(base.activePlayer, this.proposedPriorityPreset));
			this.inputPresetDefaultText.SetText(Loc.T("UI.Nations.EnterPresetName"));
			this.inputPresetName.text = string.Empty;
			this.DuplicateSelectedPreset(this.proposedPriorityPreset);
			this.UpdateDesignPresetPanel(true, false);
		}

		// Token: 0x060051F9 RID: 20985 RVA: 0x002446A3 File Offset: 0x002428A3
		public void OnResetPresetButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			this.ResetCurrentPresets();
			this.UpdateDesignPresetPanel(true, false);
		}

		// Token: 0x060051FA RID: 20986 RVA: 0x002446BF File Offset: 0x002428BF
		public void DeletePresetButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			base.activePlayer.playerControl.StartAction(new DeletePriorityPresetTemplateAction(base.activePlayer, this.duplicatedPreset));
			this.ResetCurrentPresets();
			this.UpdateDesignPresetPanel(true, false);
		}

		// Token: 0x060051FB RID: 20987 RVA: 0x002446FC File Offset: 0x002428FC
		public void OnPresetDropdownChanged(bool playAudio = true)
		{
			if (playAudio)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			}
			this.DuplicateSelectedPreset(this.designPriorityPresetDictionary[this.designPriorityPresetDropdown.value]);
			this.UpdateDesignPresetPanel(false, false);
		}

		// Token: 0x060051FC RID: 20988 RVA: 0x00244731 File Offset: 0x00242931
		public void OnSetPresetAsDefaultButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			base.activePlayer.playerControl.StartAction(new SetDefaultPriorityPresetTemplate(base.activePlayer, this.duplicatedPreset.dataName));
			this.UpdateDesignPresetPanel(true, false);
		}

		// Token: 0x060051FD RID: 20989 RVA: 0x00244770 File Offset: 0x00242970
		public void OnApplyPresetToAllButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			foreach (TIControlPoint ticontrolPoint in base.activePlayer.controlPoints)
			{
				base.activePlayer.playerControl.StartAction(new ApplyPriorityPresetToControlPoint(ticontrolPoint, base.activePlayer, this.duplicatedPreset.dataName));
			}
			this.UpdateDesignPresetPanel(true, false);
		}

		// Token: 0x060051FE RID: 20990 RVA: 0x002447FC File Offset: 0x002429FC
		public void OnNewPresetNameEntered()
		{
			string proposedPresetName = string.Empty;
			proposedPresetName = this.inputPresetName.text.Trim();
			IOrderedEnumerable<TIPriorityPresetTemplate> orderedEnumerable = from x in base.activePlayer.ValidPresetsForFaction()
				orderby x.customDesign descending
				select x;
			if (proposedPresetName == string.Empty || proposedPresetName.Length == 0 || orderedEnumerable.Any<TIPriorityPresetTemplate>((TIPriorityPresetTemplate x) => x.displayName == proposedPresetName))
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				this.inputPresetName.SetTextWithoutNotify(string.Empty);
			}
			else
			{
				this.proposedPriorityPreset.SetDisplayName(proposedPresetName);
			}
			this.UpdateDesignPresetPanel(true, false);
		}

		// Token: 0x060051FF RID: 20991 RVA: 0x002448CA File Offset: 0x00242ACA
		public void TextEntryMode_Enter()
		{
			TIInputManager.BlockKeybindings();
		}

		// Token: 0x06005200 RID: 20992 RVA: 0x002448D1 File Offset: 0x00242AD1
		public void TextEntryMode_End()
		{
			TIInputManager.RestoreKeybindings();
		}

		// Token: 0x06005201 RID: 20993 RVA: 0x002448D8 File Offset: 0x00242AD8
		private string GetDeleteTooltip()
		{
			return this.deleteTooltipText;
		}

		// Token: 0x06005202 RID: 20994 RVA: 0x002448E0 File Offset: 0x00242AE0
		private void BuildDeleteButtonTooltip(bool canDeleteTemplate)
		{
			if (canDeleteTemplate)
			{
				this.deleteTooltipText = Loc.T("UI.Nations.TemplateDelete");
				return;
			}
			this.deleteTooltipText = Loc.T("UI.Nations.CannotTemplateDelete");
		}

		// Token: 0x06005203 RID: 20995 RVA: 0x00244906 File Offset: 0x00242B06
		public void OnClickCloseDesignPresetPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.CloseDesignPresetPanel();
		}

		// Token: 0x06005204 RID: 20996 RVA: 0x0024491A File Offset: 0x00242B1A
		public void CloseDesignPresetPanel()
		{
			if (this.designPresetPanel != null)
			{
				this.designPresetPanel.SetActive(false);
				this.DesignPresetUITutorialController.HideTutorial();
			}
		}

		// Token: 0x06005205 RID: 20997 RVA: 0x00244944 File Offset: 0x00242B44
		private void UpdateRegionList()
		{
			if (base.activePlayer.permanentAlly(GameStateManager.AlienFaction()))
			{
				if (base.activePlayer.councilors.Any<TICouncilorState>((TICouncilorState x) => x.GetPossibleMissionList(false, false, false, null, false).Contains(TIFactionState.abductionsMission)) && this.region.abductions > 0)
				{
					this.abductionsHeader.enabled = true;
					goto IL_006B;
				}
			}
			this.abductionsHeader.enabled = false;
			IL_006B:
			List<TIRegionState> list = (from x in new List<TIRegionState>(this.nation.regions)
				orderby x.isCapital descending, x.population descending
				select x).ToList<TIRegionState>();
			List<TIRegionState> list2 = this.nation.ExternalClaims();
			if (!this.nation.alienNation)
			{
				list.AddRange(list2.OrderByDescending<TIRegionState, float>((TIRegionState x) => x.population));
			}
			this.regionListItemModels.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].ref_nation.extant)
				{
					NationInfoRegionListItemModel nationInfoRegionListItemModel = new NationInfoRegionListItemModel();
					RegionListItem_Data regionListItem_Data = new RegionListItem_Data();
					regionListItem_Data.showInList = true;
					regionListItem_Data.SetRegionData(list[i], list2.Contains(list[i]), this.nation.hostileClaims.Contains(list[i]), !this.nation.hostileClaims.Contains(list[i]) && this.nation.ClaimWillBeHostile(list[i]), this.nation);
					nationInfoRegionListItemModel.regionListItemData = regionListItem_Data;
					this.regionListItemModels.Add(nationInfoRegionListItemModel);
				}
			}
			this.nationInfoRegionListAdapter.SetItems(this.regionListItemModels);
			this.regionsTabController.SetSize(35f, 27f, 23f, list.Count);
		}

		// Token: 0x06005206 RID: 20998 RVA: 0x00244B58 File Offset: 0x00242D58
		public void UpdateCouncilorList()
		{
			List<TICouncilorState> list = new List<TICouncilorState>();
			foreach (TIRegionState tiregionState in this.nation.regions)
			{
				List<TICouncilorState> visibleCouncilorsAtLocation = TIMissionPhaseState.GetVisibleCouncilorsAtLocation(base.activePlayer, tiregionState, TemplateManager.global.intelToSeeNeutralPawn, 1f, false);
				list.AddRange(visibleCouncilorsAtLocation);
			}
			this.councilorList.SetListSize<CouncilorsListItemController>(list.Count, false, false);
			if (list.Count > 0)
			{
				this.councilorsTabButtonObject.SetActive(true);
				int num = 0;
				float num2 = 0f;
				using (IEnumerator<object> enumerator2 = this.councilorList.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (NationInfoController.<>o__370.<>p__0 == null)
						{
							NationInfoController.<>o__370.<>p__0 = CallSite<Func<CallSite, object, CouncilorsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CouncilorsListItemController), typeof(NationInfoController)));
						}
						CouncilorsListItemController councilorsListItemController = NationInfoController.<>o__370.<>p__0.Target(NationInfoController.<>o__370.<>p__0, enumerator2.Current);
						councilorsListItemController.Init(list[num++]);
						councilorsListItemController.UpdateListItem();
						if (num2 == 0f)
						{
							num2 = councilorsListItemController.transform.GetComponent<RectTransform>().sizeDelta.y;
						}
					}
				}
				this.councilorsTabController.SetSize(39f, 0f, 23f, list.Count);
				return;
			}
			this.councilorsTabButtonObject.SetActive(false);
			if (this.nationTabManager.activeTab == this.councilorsTabController)
			{
				this.nationTabManager.Toggle(this.nationTabManager.activeTab);
				this.nationTabManager.ClearActiveTab();
			}
		}

		// Token: 0x06005207 RID: 20999 RVA: 0x00244D2C File Offset: 0x00242F2C
		public void UpdateAllyGrid()
		{
			int childCount = this.allyGrid.transform.childCount;
			List<GameObject> list = new List<GameObject>();
			List<AlliesGridItemController> list2 = new List<AlliesGridItemController>();
			for (int i = 0; i < childCount; i++)
			{
				GameObject gameObject = this.allyGrid.transform.GetChild(i).gameObject;
				list.Add(gameObject);
				list2.Add(gameObject.GetComponent<AlliesGridItemController>());
			}
			int num = 0;
			foreach (TINationState tinationState in this.nation.allies)
			{
				if (tinationState.extant)
				{
					if (num < childCount && list2[num] != null)
					{
						list2[num].UpdateGridItem(this.nation, tinationState);
					}
					else
					{
						GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.allyGridItem);
						gameObject2.transform.SetParent(this.allyGrid.transform, false);
						gameObject2.name = tinationState.templateName;
						gameObject2.GetComponent<AlliesGridItemController>().UpdateGridItem(this.nation, tinationState);
					}
					num++;
				}
			}
			for (int j = num; j < childCount; j++)
			{
				global::UnityEngine.Object.Destroy(list[j]);
			}
		}

		// Token: 0x06005208 RID: 21000 RVA: 0x00244E78 File Offset: 0x00243078
		public void UpdateWarGrid()
		{
			int childCount = this.warGrid.transform.childCount;
			List<GameObject> list = new List<GameObject>();
			List<WarGridItemController> list2 = new List<WarGridItemController>();
			for (int i = 0; i < childCount; i++)
			{
				GameObject gameObject = this.warGrid.transform.GetChild(i).gameObject;
				list.Add(gameObject);
				list2.Add(gameObject.GetComponent<WarGridItemController>());
			}
			int num = 0;
			foreach (TINationState tinationState in this.nation.wars.Distinct<TINationState>())
			{
				if (!tinationState.extant)
				{
					if (!tinationState.alienNation)
					{
						continue;
					}
					if (tinationState.armies.Count<TIArmyState>((TIArmyState x) => x.AlienRegularArmy) <= 0)
					{
						if (!this.nation.regions.Any<TIRegionState>((TIRegionState x) => x.alienLanding.Extant()))
						{
							continue;
						}
					}
				}
				if (num < childCount && list2[num] != null)
				{
					list2[num].UpdateGridItem(this.nation, tinationState);
				}
				else
				{
					GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.warGridItem);
					gameObject2.transform.SetParent(this.warGrid.transform, false);
					gameObject2.name = tinationState.templateName;
					gameObject2.GetComponent<WarGridItemController>().UpdateGridItem(this.nation, tinationState);
				}
				num++;
			}
			for (int j = num; j < childCount; j++)
			{
				global::UnityEngine.Object.Destroy(list[j]);
			}
		}

		// Token: 0x06005209 RID: 21001 RVA: 0x00245030 File Offset: 0x00243230
		public void UpdateRivalryGrid()
		{
			int childCount = this.rivalGrid.transform.childCount;
			List<GameObject> list = new List<GameObject>();
			List<RivalsGridItemController> list2 = new List<RivalsGridItemController>();
			for (int i = 0; i < childCount; i++)
			{
				GameObject gameObject = this.rivalGrid.transform.GetChild(i).gameObject;
				list.Add(gameObject);
				list2.Add(gameObject.GetComponent<RivalsGridItemController>());
			}
			int num = 0;
			foreach (TINationState tinationState in this.nation.rivals)
			{
				if (tinationState.extant)
				{
					if (num < childCount && list2[num] != null)
					{
						list2[num].UpdateGridItem(this.nation, tinationState);
					}
					else
					{
						GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.rivalGridItem);
						gameObject2.transform.SetParent(this.rivalGrid.transform, false);
						gameObject2.name = tinationState.templateName;
						gameObject2.GetComponent<RivalsGridItemController>().UpdateGridItem(this.nation, tinationState);
					}
					num++;
				}
			}
			for (int j = num; j < childCount; j++)
			{
				global::UnityEngine.Object.Destroy(list[j]);
			}
		}

		// Token: 0x0600520A RID: 21002 RVA: 0x0024517C File Offset: 0x0024337C
		public void OpenSelfDisablePanel()
		{
			this.CloseAnySecondaryPanels(this.confirmDisableControlPointPanel, false);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Query", false, false);
			this.confirmDisableControlPointBodyText.SetText(Loc.T("UI.Nation.DisableControlPointsText", new object[] { TemplateManager.global.selfDisableControlPointDuration_months.ToString("N0") }));
			this.confirmDisableControlPointPanel.SetActive(true);
		}

		// Token: 0x0600520B RID: 21003 RVA: 0x002451E1 File Offset: 0x002433E1
		public void CloseSelfDisablePanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			this.confirmDisableControlPointPanel.SetActive(false);
		}

		// Token: 0x0600520C RID: 21004 RVA: 0x002451FC File Offset: 0x002433FC
		public void ConfirmSelfDisableControlPoints()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			base.activePlayer.playerControl.StartAction(new SelfDisableControlPoints(base.activePlayer, this.nation));
			this.AssignControlPoints();
			this.confirmDisableControlPointPanel.SetActive(false);
		}

		// Token: 0x0600520D RID: 21005 RVA: 0x00245248 File Offset: 0x00243448
		public void OnToggleAutoAbandon()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			base.activePlayer.playerControl.StartAction(new SetNationAutoAbandon(base.activePlayer, this.nation, this.autoAbandonToggle.isOn));
		}

		// Token: 0x0600520E RID: 21006 RVA: 0x00245284 File Offset: 0x00243484
		private void ShowMapObjectPanel(TIRegionEntityState regionEntity)
		{
			if (!this.Visible() || !this.mapObjectDetailCanvas.enabled)
			{
				if (!this.Visible())
				{
					this.Show();
				}
				this.mapObjectDetailCanvas.enabled = true;
				base.canvasManager.SetActiveInfoPanel(InfoPanel.EarthMapObjectDetail, 0f);
				GameControl.eventManager.AddListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.AutocloseMapObjectPanel), null, null, true, false);
				GameControl.eventManager.AddListener<RegionDataUpdated>(new EventManager.EventDelegate<RegionDataUpdated>(this.UpdateMapObjectPanel), null, null, true, false);
			}
			this.displayedRegionLocationState = regionEntity;
			this.UpdateMapObjectPanel(regionEntity);
			this.HideTutorials();
		}

		// Token: 0x0600520F RID: 21007 RVA: 0x0024531C File Offset: 0x0024351C
		private void CloseMapObjectPanel()
		{
			if (this.mapObjectDetailCanvas != null)
			{
				GeneralControlsController.ConditionalCancelSelectedOtherState(this.displayedRegionLocationState);
				this.mapObjectDetailCanvas.enabled = false;
				this.displayedRegionLocationState = null;
				GameControl.eventManager.RemoveListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.AutocloseMapObjectPanel), null);
				GameControl.eventManager.RemoveListener<RegionDataUpdated>(new EventManager.EventDelegate<RegionDataUpdated>(this.UpdateMapObjectPanel), null);
				GameControl.eventManager.RemoveListener<AlienRegionEntityUpdated>(new EventManager.EventDelegate<AlienRegionEntityUpdated>(this.OnRegionEntityUpdated), null);
				this.CheckforMainCanvasClose();
				this.HideTutorials();
			}
		}

		// Token: 0x06005210 RID: 21008 RVA: 0x002453A8 File Offset: 0x002435A8
		private void UpdateMapObjectPanel(TIRegionEntityState regionEntity)
		{
			GameControl.eventManager.RemoveListener<AlienRegionEntityUpdated>(new EventManager.EventDelegate<AlienRegionEntityUpdated>(this.OnRegionEntityUpdated), null);
			if (!regionEntity.Extant())
			{
				this.CloseMapObjectPanel();
				return;
			}
			this.mapObjectDetailMainHeadline.SetText(regionEntity.displayName);
			this.mapObjectFlag.sprite = regionEntity.ref_region.nation.flag;
			this.mapObjectDetailHeader.SetText(regionEntity.descriptor);
			this.mapObjectDetailLocation.SetText(Loc.T("UI.Nation.MapObjectLocation", new object[]
			{
				regionEntity.ref_region.displayName,
				regionEntity.ref_region.nation.displayNameWithArticle
			}));
			this.mapObjectDetailExplainerText.SetText(regionEntity.description);
			if (regionEntity.isRegionSpaceFacility)
			{
				TIRegionSpaceFacilityState ref_regionSpaceFacility = regionEntity.ref_regionSpaceFacility;
				switch (ref_regionSpaceFacility.spaceFacilityType)
				{
				case SpaceFacilityType.launchFacility:
					GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathBoostIcon, this.statPanelIcon);
					this.statPanelValueText.SetText(TIUtilities.FormatBigOrSmallNumber(regionEntity.ref_region.boostPerYear_dekatons, 1, 7, 0, false, false));
					this.statPanelObject.SetActive(true);
					if (regionEntity.ref_region.nation.canBuildSTOSquadrons)
					{
						this.statPanelObject2.SetActive(true);
						this.statPanelValueText2.SetText(Loc.T("UI.NationPriorityAccumulation", new object[]
						{
							ref_regionSpaceFacility.region.availableSTOFighters.ToString(),
							ref_regionSpaceFacility.region.numSTOFighters.ToString()
						}));
						this.mapObjectButtonPanelButton2.gameObject.SetActive(true);
						LaunchSTOInterceptorsOperation launchSTOInterceptorsOperation = new LaunchSTOInterceptorsOperation();
						this.mapObjectButtonPanelButton2.interactable = ref_regionSpaceFacility.region.numSTOFighters > 0 && ref_regionSpaceFacility.region.nation.executiveFaction == base.activePlayer && launchSTOInterceptorsOperation.OpVisibleToActor(base.activePlayer, ref_regionSpaceFacility.ref_spaceBody);
					}
					else
					{
						this.statPanelObject2.SetActive(false);
						this.mapObjectButtonPanelButton2.gameObject.SetActive(false);
					}
					this.mapObjectButtonPanelObject.SetActive(true);
					this.mapObjectButtonPanelButton.interactable = regionEntity.ref_region.nation.FactionHasControlPoint(base.activePlayer);
					this.mapObjectButtonText.SetText(Loc.T("UI.Nation.MapObjectPanelLaunch"));
					this.mapObjectButtonText2.SetText(Loc.T("UI.Nation.MapObjectPanelFighters"));
					break;
				case SpaceFacilityType.missionControlFacility:
					GameControl.assetLoader.LoadAssetForImageAssignment(TemplateManager.global.pathMissionControlIcon, this.statPanelIcon);
					this.statPanelValueText.SetText(regionEntity.ref_region.missionControl.ToString("N0"));
					this.statPanelObject.SetActive(true);
					this.statPanelObject2.SetActive(false);
					this.mapObjectButtonPanelObject.SetActive(false);
					break;
				case SpaceFacilityType.spaceDefenseFacility:
					this.statPanelObject.SetActive(false);
					this.statPanelObject2.SetActive(false);
					this.mapObjectButtonPanelObject.SetActive(false);
					break;
				}
			}
			else
			{
				TIRegionAlienEntityState tiregionAlienEntityState = regionEntity as TIRegionAlienEntityState;
				if (tiregionAlienEntityState != null)
				{
					GameControl.eventManager.AddListener<AlienRegionEntityUpdated>(new EventManager.EventDelegate<AlienRegionEntityUpdated>(this.OnRegionEntityUpdated), null, tiregionAlienEntityState, false, false);
				}
				this.statPanelObject.SetActive(false);
				this.statPanelObject2.SetActive(false);
				this.mapObjectButtonPanelObject.SetActive(false);
			}
			if (!string.IsNullOrEmpty(regionEntity.GetIllustrationPath(base.activePlayer)))
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(regionEntity.GetIllustrationPath(base.activePlayer), this.mapObjectDetailIllustration);
				this.mapObjectDetailIllustration.color = Color.white;
				return;
			}
			this.mapObjectDetailIllustration.color = Color.black;
		}

		// Token: 0x06005211 RID: 21009 RVA: 0x00245740 File Offset: 0x00243940
		public string RegionSTOFightersTip(TIRegionState region)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(Loc.T("UI.Nation.MapObjectPanelFightersTip", new object[]
			{
				region.availableSTOFighters.ToString(),
				region.numSTOFighters.ToString(),
				region.maxSTOFighters.ToString()
			}));
			if (region.STOFighterCooldownExpiry.Count > 0)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.Nation.FighterAvailDate", new object[]
				{
					region.STOFighterCooldownExpiry.Min<TIDateTime>().ToCustomDateString(),
					region.STOFighterCooldownExpiry.Max<TIDateTime>().ToCustomDateString()
				}));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06005212 RID: 21010 RVA: 0x002457F0 File Offset: 0x002439F0
		public void OnRegionEntityUpdated(AlienRegionEntityUpdated e)
		{
			if (e.alienEntityState == this.displayedRegionLocationState && !e.alienEntityState.VisibleToFaction(GameControl.control.activePlayer))
			{
				this.CloseMapObjectPanel();
			}
		}

		// Token: 0x06005213 RID: 21011 RVA: 0x00245822 File Offset: 0x00243A22
		public void OnMapObjectLaunchButtonPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			TIUtilities.GotoGameState(this.displayedRegionLocationState.ref_region.ref_spaceBody, true, true, true, false, true, -1f);
		}

		// Token: 0x06005214 RID: 21012 RVA: 0x0024584F File Offset: 0x00243A4F
		public void OnMapObjectLaunchButton2Pressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			TIUtilities.GotoGameState(this.displayedRegionLocationState.ref_region.ref_spaceBody, true, true, true, false, true, -1f);
		}

		// Token: 0x06005215 RID: 21013 RVA: 0x0024587C File Offset: 0x00243A7C
		public void OnMapObjectPanelExitSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06005216 RID: 21014 RVA: 0x0024589B File Offset: 0x00243A9B
		public void OnMapObjectFlagSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			TIUtilities.GotoGameState(this.displayedRegionLocationState.ref_region, true, true, true, true, false, -1f);
		}

		// Token: 0x06005217 RID: 21015 RVA: 0x002458C3 File Offset: 0x00243AC3
		public void OnGotoMapObjectSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericSelect", false, false);
			TIUtilities.GotoGameState(this.displayedRegionLocationState, true, false, true, true, false, -1f);
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06005218 RID: 21016 RVA: 0x002458E6 File Offset: 0x00243AE6
		private float policyChangeInfluenceCost
		{
			get
			{
				return TIFactionState.setPolicyMission.cost.value;
			}
		}

		// Token: 0x06005219 RID: 21017 RVA: 0x002458F8 File Offset: 0x00243AF8
		public void InitializeRelationsPanel()
		{
			this.nationRelationsManagerPanel.SetActive(false);
			int num = GameStateManager.AllFactions().Length;
			this.relationsTabIndices = new Dictionary<int, TIFactionState>();
			this.relationsTabIndices.Add(0, base.activePlayer);
			int num2 = 1;
			foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
			{
				if (tifactionState != base.activePlayer)
				{
					this.relationsTabIndices.Add(num2++, tifactionState);
				}
			}
			this.relationsTabIndices.Add(8, null);
			for (int j = 0; j < num; j++)
			{
				GameControl.assetLoader.LoadAssetForImageAssignment(this.relationsTabIndices[j].factionIcon64path, this.relationsTabImages[j]);
			}
			for (int k = 0; k < this.relationsTabButtonObjects.Count; k++)
			{
				if (k >= num && k != 8)
				{
					this.relationsTabButtonObjects[k].SetActive(false);
				}
			}
			this.unalignedNationsTabText.SetText(Loc.T("UI.Nation.Relations.Unaligned"));
			this.massChangesText.SetText(Loc.T("UI.Nation.Relations.ChangeAll"));
			this.allyText.SetText(Loc.T("UI.Nation.Relations.Ally"));
			this.normalText.SetText(Loc.T("UI.Nation.Relations.Normal"));
			this.rivalText.SetText(Loc.T("UI.Nation.Relations.Rival"));
			this.warText.SetText(Loc.T("UI.Nation.Relations.Wars"));
			this.improveRelationsColumnHeaderText.SetText(Loc.T("UI.Nation.Relations.Cooldown"));
			this.relations_acceptButtonText.SetText(Loc.T("UI.Nation.DI.Confirm"));
			this.relations_resetButtonText.SetText(Loc.T("UI.Nation.DI.Reset"));
			this.relations_closeButtonText.SetText(Loc.T("UI.Nation.DI.Cancel"));
		}

		// Token: 0x0600521A RID: 21018 RVA: 0x00245AC4 File Offset: 0x00243CC4
		public void OpenRelationsPanel()
		{
			this.CloseAnySecondaryPanels(this.nationRelationsManagerPanel, false);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.nationRelationsHeader.SetText(Loc.T("UI.Nation.Relations.Header", new object[] { this.nation.displayName }));
			GameStateManager.AllFactions().ToDictionary<TIFactionState, TIFactionState, List<TINationState>>((TIFactionState x) => x, (TIFactionState x) => new List<TINationState>(x.executiveNations));
			int num = GameStateManager.AllFactions().Length;
			for (int i = 0; i <= 8; i++)
			{
				if (i == 8)
				{
					this.factionRelationsPaneControllers[i].SetFactionAndNation(this.relationsTabIndices[8], this.nation, this);
				}
				else if (i < num)
				{
					if (this.relationsTabIndices[i].IsAlienFaction)
					{
						this.relationsTabButtonObjects[i].SetActive(GameStateManager.AlienNation().extant);
					}
					this.factionRelationsPaneControllers[i].SetFactionAndNation(this.relationsTabIndices[i], this.nation, this);
				}
			}
			this.ResetProposedChanges();
			this.nationRelationsManagerPanel.SetActive(true);
			this.tabManager.Toggle(this.factionRelationsPaneControllers[0].gameObject.GetComponent<TabbedPaneController>());
			this.ignoreToggles = true;
			this.AllyAllToggle.isOn = false;
			this.AllyToNormalAllToggle.isOn = false;
			this.RivalToNormalAllToggle.isOn = false;
			this.RivalAllToggle.isOn = false;
			this.ignoreToggles = false;
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x00245C68 File Offset: 0x00243E68
		public void UpdateRelationsPanel()
		{
			this.ignoreToggles = true;
			if (this.proposedRelationsChanges.Count > 0)
			{
				this.costProposalText.SetText(Loc.T("UI.Nation.Relations.TotalCost", new object[] { this.relationshipChangesCost.ToString("Relevant", false, false, null, false, FactionResource.None) }));
				this.acceptChangesButton.interactable = this.relationshipChangesCost.CanAfford(base.activePlayer, 1f, null, float.PositiveInfinity);
				this.ignoreToggles = true;
				NationRelationsPaneController component = this.tabManager.activeTab.gameObject.GetComponent<NationRelationsPaneController>();
				Toggle allyAllToggle = this.AllyAllToggle;
				bool flag;
				if (component.Allof(RelationChange.NormalToAlly))
				{
					flag = this.proposedRelationsChanges.All<KeyValuePair<TINationState, RelationChange>>((KeyValuePair<TINationState, RelationChange> x) => x.Value == RelationChange.NormalToAlly);
				}
				else
				{
					flag = false;
				}
				allyAllToggle.isOn = flag;
				Toggle allyToNormalAllToggle = this.AllyToNormalAllToggle;
				bool flag2;
				if (component.Allof(RelationChange.AllyToNormal))
				{
					flag2 = this.proposedRelationsChanges.All<KeyValuePair<TINationState, RelationChange>>((KeyValuePair<TINationState, RelationChange> x) => x.Value == RelationChange.AllyToNormal);
				}
				else
				{
					flag2 = false;
				}
				allyToNormalAllToggle.isOn = flag2;
				Toggle rivalToNormalAllToggle = this.RivalToNormalAllToggle;
				bool flag3;
				if (component.Allof(RelationChange.RivalToNormal))
				{
					flag3 = this.proposedRelationsChanges.All<KeyValuePair<TINationState, RelationChange>>((KeyValuePair<TINationState, RelationChange> x) => x.Value == RelationChange.RivalToNormal);
				}
				else
				{
					flag3 = false;
				}
				rivalToNormalAllToggle.isOn = flag3;
				Toggle rivalAllToggle = this.RivalAllToggle;
				bool flag4;
				if (component.Allof(RelationChange.NormalToRival))
				{
					flag4 = this.proposedRelationsChanges.All<KeyValuePair<TINationState, RelationChange>>((KeyValuePair<TINationState, RelationChange> x) => x.Value == RelationChange.NormalToRival);
				}
				else
				{
					flag4 = false;
				}
				rivalAllToggle.isOn = flag4;
			}
			else
			{
				this.costProposalText.SetText(string.Empty);
				this.acceptChangesButton.interactable = false;
				this.AllyAllToggle.isOn = false;
				this.AllyToNormalAllToggle.isOn = false;
				this.RivalToNormalAllToggle.isOn = false;
				this.RivalAllToggle.isOn = false;
			}
			this.ignoreToggles = false;
		}

		// Token: 0x0600521C RID: 21020 RVA: 0x00245E5D File Offset: 0x0024405D
		public void UpdateRelationsList()
		{
			if (this.tabManager.activeTab != null)
			{
				this.tabManager.activeTab.gameObject.GetComponent<NationRelationsPaneController>().UpdateNationRelationsList();
			}
		}

		// Token: 0x0600521D RID: 21021 RVA: 0x00245E8C File Offset: 0x0024408C
		public void ResetProposedChanges()
		{
			this.proposedRelationsChanges = new Dictionary<TINationState, RelationChange>();
			this.relationshipChangesCost = new TIResourcesCost();
			if (this.tabManager.activeTab != null)
			{
				this.tabManager.activeTab.gameObject.GetComponent<NationRelationsPaneController>().UpdateNationRelationsList();
			}
			this.UpdateRelationsPanel();
		}

		// Token: 0x0600521E RID: 21022 RVA: 0x00245EE2 File Offset: 0x002440E2
		public void AddProposedRelationshipChange(TINationState nation, RelationChange change)
		{
			this.proposedRelationsChanges[nation] = change;
			this.relationshipChangesCost.AddCost(FactionResource.Influence, this.policyChangeInfluenceCost, true);
			this.UpdateRelationsPanel();
		}

		// Token: 0x0600521F RID: 21023 RVA: 0x00245F0A File Offset: 0x0024410A
		public void RemoveProposedRelationshipChange(TINationState nation)
		{
			this.proposedRelationsChanges.Remove(nation);
			this.relationshipChangesCost.AddCost(FactionResource.Influence, -this.policyChangeInfluenceCost, true);
			this.UpdateRelationsPanel();
		}

		// Token: 0x06005220 RID: 21024 RVA: 0x00245F34 File Offset: 0x00244134
		public void OnClickAllyAllToggle()
		{
			if (!this.ignoreToggles && this.tabManager.activeTab != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				using (IEnumerator<object> enumerator = this.tabManager.activeTab.gameObject.GetComponent<NationRelationsPaneController>().nationsList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (NationInfoController.<>o__438.<>p__0 == null)
						{
							NationInfoController.<>o__438.<>p__0 = CallSite<Func<CallSite, object, NationRelationsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(NationRelationsListItemController), typeof(NationInfoController)));
						}
						NationRelationsListItemController nationRelationsListItemController = NationInfoController.<>o__438.<>p__0.Target(NationInfoController.<>o__438.<>p__0, enumerator.Current);
						if (this.nation.CanAlly(nationRelationsListItemController.otherNation, false))
						{
							nationRelationsListItemController.AllyToggleChange();
						}
					}
				}
			}
		}

		// Token: 0x06005221 RID: 21025 RVA: 0x00246018 File Offset: 0x00244218
		public void OnClickAllyToNormalAllToggle()
		{
			if (!this.ignoreToggles && this.tabManager.activeTab != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				using (IEnumerator<object> enumerator = this.tabManager.activeTab.gameObject.GetComponent<NationRelationsPaneController>().nationsList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (NationInfoController.<>o__439.<>p__0 == null)
						{
							NationInfoController.<>o__439.<>p__0 = CallSite<Func<CallSite, object, NationRelationsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(NationRelationsListItemController), typeof(NationInfoController)));
						}
						NationRelationsListItemController nationRelationsListItemController = NationInfoController.<>o__439.<>p__0.Target(NationInfoController.<>o__439.<>p__0, enumerator.Current);
						if (this.nation.CanEndAlliance(nationRelationsListItemController.otherNation))
						{
							nationRelationsListItemController.NormalToggleChange();
						}
					}
				}
			}
		}

		// Token: 0x06005222 RID: 21026 RVA: 0x002460F8 File Offset: 0x002442F8
		public void OnClickRivalToNormalAllToggle()
		{
			if (!this.ignoreToggles && this.tabManager.activeTab != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				using (IEnumerator<object> enumerator = this.tabManager.activeTab.gameObject.GetComponent<NationRelationsPaneController>().nationsList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (NationInfoController.<>o__440.<>p__0 == null)
						{
							NationInfoController.<>o__440.<>p__0 = CallSite<Func<CallSite, object, NationRelationsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(NationRelationsListItemController), typeof(NationInfoController)));
						}
						NationRelationsListItemController nationRelationsListItemController = NationInfoController.<>o__440.<>p__0.Target(NationInfoController.<>o__440.<>p__0, enumerator.Current);
						if (this.nation.CanEndRivalry(nationRelationsListItemController.otherNation))
						{
							nationRelationsListItemController.NormalToggleChange();
						}
					}
				}
			}
		}

		// Token: 0x06005223 RID: 21027 RVA: 0x002461D8 File Offset: 0x002443D8
		public void OnClickRivalAllToggle()
		{
			if (!this.ignoreToggles && this.tabManager.activeTab != null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
				using (IEnumerator<object> enumerator = this.tabManager.activeTab.gameObject.GetComponent<NationRelationsPaneController>().nationsList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (NationInfoController.<>o__441.<>p__0 == null)
						{
							NationInfoController.<>o__441.<>p__0 = CallSite<Func<CallSite, object, NationRelationsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(NationRelationsListItemController), typeof(NationInfoController)));
						}
						NationRelationsListItemController nationRelationsListItemController = NationInfoController.<>o__441.<>p__0.Target(NationInfoController.<>o__441.<>p__0, enumerator.Current);
						if (this.nation.CanRival(nationRelationsListItemController.otherNation))
						{
							nationRelationsListItemController.RivalToggleChange();
						}
					}
				}
			}
		}

		// Token: 0x06005224 RID: 21028 RVA: 0x002462B8 File Offset: 0x002444B8
		public void OnClickAcceptRelationsChangesButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			foreach (TINationState tinationState in this.proposedRelationsChanges.Keys)
			{
				this.nation.HandleFactionLevelRelationshipChanges(tinationState, this.proposedRelationsChanges[tinationState]);
			}
			this.ResetProposedChanges();
		}

		// Token: 0x06005225 RID: 21029 RVA: 0x00246334 File Offset: 0x00244534
		public void OnClickResetRelationsButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			this.ResetProposedChanges();
		}

		// Token: 0x06005226 RID: 21030 RVA: 0x00246348 File Offset: 0x00244548
		public void OnClickCloseRelationsPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.CloseRelationsPanel();
		}

		// Token: 0x06005227 RID: 21031 RVA: 0x0024635C File Offset: 0x0024455C
		public void CloseRelationsPanel()
		{
			if (this.nationRelationsManagerPanel != null)
			{
				this.nationRelationsManagerPanel.SetActive(false);
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06005228 RID: 21032 RVA: 0x00246378 File Offset: 0x00244578
		private bool currentlyNuclearTargeting
		{
			get
			{
				return this.nuclearTargeting != null && this.nuclearTargeting.activated;
			}
		}

		// Token: 0x06005229 RID: 21033 RVA: 0x0024638F File Offset: 0x0024458F
		private void InitNuclearOption()
		{
			this.nuclearWeaponsPanel.SetActive(false);
			this.nuclearConfirmButtonText.SetText(Loc.T("UI.Nation.Nuclear.Confirm"));
			this.nuclearCancelButtonText.SetText(Loc.T("UI.Nation.Nuclear.Cancel"));
		}

		// Token: 0x0600522A RID: 21034 RVA: 0x002463C8 File Offset: 0x002445C8
		public void OnNuclearWeaponsSelected()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Query", false, false);
			this.nukingNation = this.nation;
			this.CloseAnySecondaryPanels(this.nuclearWeaponsPanel, false);
			if (GeneralControlsController.UIPlayerInTargetingMode)
			{
				if (GeneralControlsController.UITargetingMode is TIOperationTargeting)
				{
					(base.canvasManager.OperationCanvasController as OperationCanvasController).DisableCurrentOperation(true);
				}
				else if (GeneralControlsController.UITargetingMode is TIMissionTargeting)
				{
					(base.canvasManager.CouncilorMissionController as CouncilorMissionCanvasController).ShutdownTargetSelection(true);
				}
			}
			this.nuclearWeaponsPanelHeader.SetText(Loc.T("UI.Nation.Nuclear.Header", new object[] { this.nation.displayName }));
			this.nationFlag.sprite = this.nation.flag;
			this.nationFlag2.sprite = this.nation.flag;
			this.currentNuclearTarget = null;
			if (this.nuclearTargeting == null)
			{
				this.nuclearTargeting = Activator.CreateInstance(typeof(TIOperationTargeting_Region)) as TIOperationTargeting_Region;
			}
			this.nuclearTargeting.Init(OperationsManager.nationOperations[0], this.nation, null);
			this.nuclearTargeting.Activate(null);
			GameControl.eventManager.AddListener<OperationTargettedEvent>(new EventManager.EventDelegate<OperationTargettedEvent>(this.NewNuclearTarget), null, null, true, false);
			this.nuclearConfirmButton.interactable = false;
			this.nuclearWeaponsPanel.SetActive(true);
			string text;
			if (!this.nation.spaceFlightProgram)
			{
				if (this.nation.navalFreedom)
				{
					text = Loc.T("UI.Nation.Nuclear.Desc.Naval");
				}
				else
				{
					text = Loc.T("UI.Nation.Nuclear.Desc.Adjacent");
				}
			}
			else
			{
				text = Loc.T("UI.Nation.Nuclear.Desc.ICBM");
			}
			this.nuclearWeaponsPanelText.SetText(Loc.T("UI.Nation.Nuclear.Desc", new object[] { text }));
			if (this.nuclearTargeting.GetPossibleTargets.Count == 0)
			{
				this.nuclearWeaponsTargetText.SetText(TIUtilities.HighlightLine(Loc.T("UI.Nation.Nuclear.NoTargets")));
				return;
			}
			this.nuclearWeaponsTargetText.SetText(Loc.T("UI.Nation.Nuclear.CurrentTarget", new object[] { Loc.T("UI.Nation.Nuclear.NoTarget") }));
		}

		// Token: 0x0600522B RID: 21035 RVA: 0x002465D4 File Offset: 0x002447D4
		public void NewNuclearTarget(OperationTargettedEvent e)
		{
			this.currentNuclearTarget = e.target.ref_region;
			this.nuclearConfirmButton.interactable = this.currentNuclearTarget != null;
			if (this.currentNuclearTarget == null)
			{
				this.nuclearWeaponsTargetText.SetText(Loc.T("UI.Nation.Nuclear.CurrentTarget", new object[] { Loc.T("UI.Nation.Nuclear.NoTarget") }));
				return;
			}
			this.nuclearWeaponsTargetText.SetText(TIUtilities.RedLine(Loc.T("UI.Nation.Nuclear.CurrentTarget", new object[] { Loc.T("UI.Nation.Nuclear.Target", new object[]
			{
				this.currentNuclearTarget.displayName,
				this.currentNuclearTarget.nation.displayName
			}) })));
		}

		// Token: 0x0600522C RID: 21036 RVA: 0x00246694 File Offset: 0x00244894
		public void OnConfirmLaunch()
		{
			if (this.nukingNation.executiveFaction == GameControl.control.activePlayer)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ConfirmArmyOperation", false, false);
				TIPolicyOption tipolicyOption = new EmployNuclearWeaponsOption();
				this.nuclearTargeting.Shutdown();
				this.nuclearWeaponsPanel.SetActive(false);
				tipolicyOption.OnConfirm(this.nukingNation, this.currentNuclearTarget);
				base.activePlayer.UnlockAchievement("fireNukeBarrage");
				MusicController.Instance.PlayFanfare("event:/Music/Fanfares/trig_Nuclear_Warfare");
				GameControl.eventManager.RemoveListener<OperationTargettedEvent>(new EventManager.EventDelegate<OperationTargettedEvent>(this.NewNuclearTarget), null);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
			this.CloseNuclearWeaponsPanel();
		}

		// Token: 0x0600522D RID: 21037 RVA: 0x0024673F File Offset: 0x0024493F
		public void OnCancelLaunch()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.CloseNuclearWeaponsPanel();
		}

		// Token: 0x0600522E RID: 21038 RVA: 0x00246753 File Offset: 0x00244953
		public void CloseNuclearWeaponsPanel()
		{
			this.nuclearWeaponsPanel.SetActive(false);
			if (this.nuclearTargeting != null)
			{
				GameControl.eventManager.RemoveListener<OperationTargettedEvent>(new EventManager.EventDelegate<OperationTargettedEvent>(this.NewNuclearTarget), null);
				this.nuclearTargeting.Shutdown();
			}
		}

		// Token: 0x0600522F RID: 21039 RVA: 0x0024678B File Offset: 0x0024498B
		public void StartPrioritiesTutorial()
		{
			this.NationInfoCanvasPrioritiesUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_NationsInfoCanvas_Priorities, false, true);
		}

		// Token: 0x06005230 RID: 21040 RVA: 0x0024679F File Offset: 0x0024499F
		public void StartNationPanelTutorial()
		{
			this.NationInfoCanvasUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_NationsInfoCanvas_NationPanel, false, true);
		}

		// Token: 0x06005231 RID: 21041 RVA: 0x002467B3 File Offset: 0x002449B3
		public void StartBuildExofighterTutorial()
		{
			this.ExofightersUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_NationInfoCanvas_BuildExofighters, false, true);
		}

		// Token: 0x06005232 RID: 21042 RVA: 0x002467C7 File Offset: 0x002449C7
		public void StartDesignPresetTutorial()
		{
			this.DesignPresetUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_NationsScreenCanvas_DesignPreset, true, true);
		}

		// Token: 0x06005233 RID: 21043 RVA: 0x002467DB File Offset: 0x002449DB
		public void HidePrioritiesTutorial()
		{
			this.NationInfoCanvasPrioritiesUITutorialController.HideTutorial();
		}

		// Token: 0x06005234 RID: 21044 RVA: 0x002467E8 File Offset: 0x002449E8
		public void HideTutorials()
		{
			this.NationInfoCanvasUITutorialController.HideTutorial();
			this.HidePrioritiesTutorial();
			this.ExofightersUITutorialController.HideTutorial();
			this.DesignPresetUITutorialController.HideTutorial();
		}

		// Token: 0x06005235 RID: 21045 RVA: 0x00246811 File Offset: 0x00244A11
		public void OpenPrioritiesTab()
		{
			if (this.nationTabManager.activeTab != this.prioritiesTabController)
			{
				this.prioritiesTabButtonObject.GetComponent<Button>().onClick.Invoke();
			}
		}

		// Token: 0x06005236 RID: 21046 RVA: 0x00246840 File Offset: 0x00244A40
		public void OpenPolicyTab()
		{
			if (this.nationTabManager.activeTab != this.policiesTabController)
			{
				this.policyTabButtonObject.GetComponent<Button>().onClick.Invoke();
			}
		}

		// Token: 0x06005237 RID: 21047 RVA: 0x0024686F File Offset: 0x00244A6F
		public void OpenRegionsTab()
		{
			if (this.nationTabManager.activeTab != this.regionsTabController)
			{
				this.regionsTabButtonObject.GetComponent<Button>().onClick.Invoke();
			}
		}

		// Token: 0x06005238 RID: 21048 RVA: 0x0024689E File Offset: 0x00244A9E
		public void OpenRelationsTab()
		{
			if (this.nationTabManager.activeTab != this.relationsTabController)
			{
				this.relationsTabButtonObject.GetComponent<Button>().onClick.Invoke();
			}
		}

		// Token: 0x06005239 RID: 21049 RVA: 0x002468CD File Offset: 0x00244ACD
		public void OpenArmiesTab()
		{
			if (this.armyTabButtonObject.activeSelf && this.nationTabManager.activeTab != this.armiesTabController)
			{
				this.armyTabButtonObject.GetComponent<Button>().onClick.Invoke();
			}
		}

		// Token: 0x0600523A RID: 21050 RVA: 0x00246909 File Offset: 0x00244B09
		public void OpenCouncilorsTab()
		{
			if (this.councilorsTabButtonObject.activeSelf && this.nationTabManager.activeTab != this.councilorsTabController)
			{
				this.councilorsTabButtonObject.GetComponent<Button>().onClick.Invoke();
			}
		}

		// Token: 0x0600523B RID: 21051 RVA: 0x00246948 File Offset: 0x00244B48
		public void Tutorial_TargetConstructOrbitalFightersPriority()
		{
			this.OpenPrioritiesTab();
			GameObject gameObject = null;
			bool flag = false;
			if (this.priorityList != null && this.priorityList.size > 0)
			{
				using (IEnumerator<object> enumerator = this.priorityList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (NationInfoController.<>o__478.<>p__0 == null)
						{
							NationInfoController.<>o__478.<>p__0 = CallSite<Func<CallSite, object, PriorityListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PriorityListItemController), typeof(NationInfoController)));
						}
						PriorityListItemController priorityListItemController = NationInfoController.<>o__478.<>p__0.Target(NationInfoController.<>o__478.<>p__0, enumerator.Current);
						if (priorityListItemController.priority == PriorityType.Military_BuildSTOSquadron)
						{
							gameObject = priorityListItemController.gameObject;
							flag = true;
							break;
						}
					}
				}
			}
			if (!flag)
			{
				return;
			}
			if (gameObject != null)
			{
				RectTransform rectTransform = this.constructExofighterPriorityHighlightDummy.transform as RectTransform;
				if (rectTransform != null)
				{
					rectTransform.SetParent(gameObject.transform, false);
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.offsetMin = Vector2.zero;
					rectTransform.offsetMax = Vector2.zero;
				}
			}
		}

		// Token: 0x0400361A RID: 13850
		public Canvas nationPanelCanvas;

		// Token: 0x0400361B RID: 13851
		[Header("Tutorials")]
		public UITutorialController NationInfoCanvasUITutorialController;

		// Token: 0x0400361C RID: 13852
		public UITutorialController NationInfoCanvasPrioritiesUITutorialController;

		// Token: 0x0400361D RID: 13853
		public UITutorialController ExofightersUITutorialController;

		// Token: 0x0400361E RID: 13854
		public GameObject constructExofighterPriorityHighlightDummy;

		// Token: 0x0400361F RID: 13855
		[Header("NationInfo")]
		public TMP_Text nationNameText;

		// Token: 0x04003620 RID: 13856
		public TMP_Text regionNameText;

		// Token: 0x04003621 RID: 13857
		public TMP_Text regionIconsText;

		// Token: 0x04003622 RID: 13858
		public TooltipTrigger regionNameTooltipTrigger;

		// Token: 0x04003623 RID: 13859
		public TooltipTrigger regionIconsTooltipTrigger;

		// Token: 0x04003624 RID: 13860
		public Image flagImage;

		// Token: 0x04003625 RID: 13861
		public GameObject executiveLeaderImageObject;

		// Token: 0x04003626 RID: 13862
		public Image executiveLeaderImage;

		// Token: 0x04003627 RID: 13863
		public Image executiveLeaderBackground;

		// Token: 0x04003628 RID: 13864
		public TooltipTrigger executiveLeaderTooltipTrigger;

		// Token: 0x04003629 RID: 13865
		public Button executiveLeaderRelationsButton;

		// Token: 0x0400362A RID: 13866
		public Image executiveLeaderConsolidatedVisualization;

		// Token: 0x0400362B RID: 13867
		public TMP_Text executiveLeaderCountdown;

		// Token: 0x0400362C RID: 13868
		public GameObject nukeButtonPanel;

		// Token: 0x0400362D RID: 13869
		public GameObject nukeChevrons;

		// Token: 0x0400362E RID: 13870
		public Button nukeButton;

		// Token: 0x0400362F RID: 13871
		public TMP_Text overviewHeaderText;

		// Token: 0x04003630 RID: 13872
		public TMP_Text militaryHeaderText;

		// Token: 0x04003631 RID: 13873
		public TMP_Text developmentHeaderText;

		// Token: 0x04003632 RID: 13874
		public TMP_Text peopleHeaderText;

		// Token: 0x04003633 RID: 13875
		public TMP_Text publicOpinionText;

		// Token: 0x04003634 RID: 13876
		public GameObject specialRelationshipPanelObject;

		// Token: 0x04003635 RID: 13877
		public Image specialRelationshipImage;

		// Token: 0x04003636 RID: 13878
		public TMP_Text specialRelationshipName;

		// Token: 0x04003637 RID: 13879
		public TooltipTrigger specialRelationshipTooltipTrigger;

		// Token: 0x04003638 RID: 13880
		public Image headerBackground;

		// Token: 0x04003639 RID: 13881
		public Color breakawayColor;

		// Token: 0x0400363A RID: 13882
		public TooltipTrigger policyTooltipTrigger;

		// Token: 0x0400363B RID: 13883
		public TMP_Text democracyText;

		// Token: 0x0400363C RID: 13884
		public TooltipTrigger democracyTooltipTrigger;

		// Token: 0x0400363D RID: 13885
		public TMP_Text stabilityText;

		// Token: 0x0400363E RID: 13886
		public TooltipTrigger stabilityTooltipTrigger;

		// Token: 0x0400363F RID: 13887
		public TMP_Text GDPValue;

		// Token: 0x04003640 RID: 13888
		public TooltipTrigger GDPTooltipTrigger;

		// Token: 0x04003641 RID: 13889
		public Image conflictStatusImage;

		// Token: 0x04003642 RID: 13890
		public TooltipTrigger conflictStatusTooltipTrigger;

		// Token: 0x04003643 RID: 13891
		public TMP_Text milTechText;

		// Token: 0x04003644 RID: 13892
		public TooltipTrigger milTechTooltipTrigger;

		// Token: 0x04003645 RID: 13893
		public TMP_Text numNukesValue;

		// Token: 0x04003646 RID: 13894
		public TooltipTrigger nukesTooltipTrigger;

		// Token: 0x04003647 RID: 13895
		public Image navalStatusIcon;

		// Token: 0x04003648 RID: 13896
		public TMP_Text navalScoreText;

		// Token: 0x04003649 RID: 13897
		public TooltipTrigger navalScoreTooltipTrigger;

		// Token: 0x0400364A RID: 13898
		public TMP_Text numArmiesText;

		// Token: 0x0400364B RID: 13899
		public GameObject numSTOsIconObject;

		// Token: 0x0400364C RID: 13900
		public TooltipTrigger numArmiesTooltipTrigger;

		// Token: 0x0400364D RID: 13901
		public TMP_Text numSTOsText;

		// Token: 0x0400364E RID: 13902
		public GameObject numSTOsObject;

		// Token: 0x0400364F RID: 13903
		public TooltipTrigger numSTOFightersTooltipTrigger;

		// Token: 0x04003650 RID: 13904
		public Image[] tinyControlPointImage;

		// Token: 0x04003651 RID: 13905
		public TooltipTrigger[] tinyControlPointTooltip;

		// Token: 0x04003652 RID: 13906
		public Button[] tinyControlPointButton;

		// Token: 0x04003653 RID: 13907
		public TMP_Text GDPPerCapitaValue;

		// Token: 0x04003654 RID: 13908
		public TooltipTrigger GDPPerCapitaTooltipTrigger;

		// Token: 0x04003655 RID: 13909
		public TMP_Text inequalityText;

		// Token: 0x04003656 RID: 13910
		public TooltipTrigger inequalityTooltipTrigger;

		// Token: 0x04003657 RID: 13911
		public TMP_Text populationValueText;

		// Token: 0x04003658 RID: 13912
		public TooltipTrigger populationTooltipTrigger;

		// Token: 0x04003659 RID: 13913
		public List<Image> nationIdeologyPortions;

		// Token: 0x0400365A RID: 13914
		public TooltipTrigger publicOpinionTooltipTrigger;

		// Token: 0x0400365B RID: 13915
		public TMP_Text cohesionText;

		// Token: 0x0400365C RID: 13916
		public TooltipTrigger cohesionTooltipTrigger;

		// Token: 0x0400365D RID: 13917
		public TMP_Text educationText;

		// Token: 0x0400365E RID: 13918
		public TooltipTrigger educationTooltipTrigger;

		// Token: 0x0400365F RID: 13919
		public Image sustainabilityIcon;

		// Token: 0x04003660 RID: 13920
		public TMP_Text sustainabilityText;

		// Token: 0x04003661 RID: 13921
		public TooltipTrigger sustainabilityTooltipTrigger;

		// Token: 0x04003662 RID: 13922
		public Image statsFlagImage;

		// Token: 0x04003663 RID: 13923
		public GameObject statsFederationImageObject;

		// Token: 0x04003664 RID: 13924
		public Image statsFederationImage;

		// Token: 0x04003665 RID: 13925
		public Image statsCouncilImage;

		// Token: 0x04003666 RID: 13926
		public TooltipTrigger developmentSummaryTooltipTrigger;

		// Token: 0x04003667 RID: 13927
		public GameObject federationValuesObject;

		// Token: 0x04003668 RID: 13928
		public TMP_Text spaceFundingNationValue;

		// Token: 0x04003669 RID: 13929
		public TMP_Text spaceFundingFederationValue;

		// Token: 0x0400366A RID: 13930
		public TMP_Text spaceFundingCouncilValue;

		// Token: 0x0400366B RID: 13931
		public TooltipTrigger spaceFundingTooltipTrigger;

		// Token: 0x0400366C RID: 13932
		public TMP_Text investmentNationValue;

		// Token: 0x0400366D RID: 13933
		public TMP_Text investmentCouncilValue;

		// Token: 0x0400366E RID: 13934
		public TooltipTrigger investmentNationTooltipTrigger;

		// Token: 0x0400366F RID: 13935
		public TMP_Text scienceNationValue;

		// Token: 0x04003670 RID: 13936
		public TMP_Text scienceCouncilValue;

		// Token: 0x04003671 RID: 13937
		public TooltipTrigger scienceNationTooltipTrigger;

		// Token: 0x04003672 RID: 13938
		public TMP_Text boostNationValue;

		// Token: 0x04003673 RID: 13939
		public TMP_Text boostFederationValue;

		// Token: 0x04003674 RID: 13940
		public TMP_Text boostCouncilValue;

		// Token: 0x04003675 RID: 13941
		public TooltipTrigger boostNationTooltipTrigger;

		// Token: 0x04003676 RID: 13942
		public TMP_Text missionControlNationValue;

		// Token: 0x04003677 RID: 13943
		public TMP_Text missionControlCouncilValue;

		// Token: 0x04003678 RID: 13944
		public TooltipTrigger missionControlNationTooltipTrigger;

		// Token: 0x04003679 RID: 13945
		public TabbedPaneManager nationTabManager;

		// Token: 0x0400367A RID: 13946
		public TabbedPaneController armiesTabController;

		// Token: 0x0400367B RID: 13947
		public TabbedPaneController policiesTabController;

		// Token: 0x0400367C RID: 13948
		public TabbedPaneController regionsTabController;

		// Token: 0x0400367D RID: 13949
		public TabbedPaneController councilorsTabController;

		// Token: 0x0400367E RID: 13950
		public TabbedPaneController prioritiesTabController;

		// Token: 0x0400367F RID: 13951
		public TabbedPaneController relationsTabController;

		// Token: 0x04003680 RID: 13952
		public GameObject prioritiesTabButtonObject;

		// Token: 0x04003681 RID: 13953
		public GameObject policyTabButtonObject;

		// Token: 0x04003682 RID: 13954
		public GameObject regionsTabButtonObject;

		// Token: 0x04003683 RID: 13955
		public GameObject relationsTabButtonObject;

		// Token: 0x04003684 RID: 13956
		public GameObject armyTabButtonObject;

		// Token: 0x04003685 RID: 13957
		public GameObject councilorsTabButtonObject;

		// Token: 0x04003686 RID: 13958
		public Button relationsButton1;

		// Token: 0x04003687 RID: 13959
		public TMP_Text manageRelationsButtonText;

		// Token: 0x04003688 RID: 13960
		public TooltipTrigger manageRelationsButtonTooltipTrigger;

		// Token: 0x04003689 RID: 13961
		[Header("Tabs")]
		public TMP_Text armiesTabText;

		// Token: 0x0400368A RID: 13962
		public TMP_Text prioritiesTabText;

		// Token: 0x0400368B RID: 13963
		public TMP_Text regionsTabText;

		// Token: 0x0400368C RID: 13964
		public TMP_Text policiesTabText;

		// Token: 0x0400368D RID: 13965
		public TMP_Text councilorsTabText;

		// Token: 0x0400368E RID: 13966
		public TMP_Text relationsTabText;

		// Token: 0x0400368F RID: 13967
		public ListManagerBase armyList;

		// Token: 0x04003690 RID: 13968
		public List<NationInfoRegionListItemModel> regionListItemModels = new List<NationInfoRegionListItemModel>();

		// Token: 0x04003691 RID: 13969
		public NationInfoRegionListAdapter nationInfoRegionListAdapter;

		// Token: 0x04003692 RID: 13970
		public ListManagerBase councilorList;

		// Token: 0x04003693 RID: 13971
		public ListManagerBase priorityList;

		// Token: 0x04003694 RID: 13972
		public ListManagerBase policyList;

		// Token: 0x04003695 RID: 13973
		public TMP_Text policyHeaderText;

		// Token: 0x04003696 RID: 13974
		public TooltipTrigger armyTabTooltipTrigger;

		// Token: 0x04003697 RID: 13975
		public TooltipTrigger prioritiesTabTooltipTrigger;

		// Token: 0x04003698 RID: 13976
		public TooltipTrigger policiesTabTooltipTrigger;

		// Token: 0x04003699 RID: 13977
		public TooltipTrigger regionTabTooltipTrigger;

		// Token: 0x0400369A RID: 13978
		public TooltipTrigger councilorTabTooltipTrigger;

		// Token: 0x0400369B RID: 13979
		public TooltipTrigger relationsTabTooltipTrigger;

		// Token: 0x0400369C RID: 13980
		public Image abductionsHeader;

		// Token: 0x0400369D RID: 13981
		public TMP_Text populationHeaderText;

		// Token: 0x0400369E RID: 13982
		public TMP_Text claimsHeaderText;

		// Token: 0x0400369F RID: 13983
		public TooltipTrigger occupationHeaderTooltipTrigger;

		// Token: 0x040036A0 RID: 13984
		public TooltipTrigger boostHeaderTooltipTrigger;

		// Token: 0x040036A1 RID: 13985
		public TooltipTrigger MCHeaderTooltipTrigger;

		// Token: 0x040036A2 RID: 13986
		public TooltipTrigger claimsHeaderTooltipTrigger;

		// Token: 0x040036A3 RID: 13987
		[Header("Priorities Tab")]
		public TabbedPaneController prioritiesTab;

		// Token: 0x040036A4 RID: 13988
		public TMP_Dropdown priorityPresetDropdown;

		// Token: 0x040036A5 RID: 13989
		private Dictionary<TIPriorityPresetTemplate, int> priorityPresetDictionary;

		// Token: 0x040036A6 RID: 13990
		public TMP_Text priorityHeader1;

		// Token: 0x040036A7 RID: 13991
		public TMP_Text priorityHeader2;

		// Token: 0x040036A8 RID: 13992
		public TMP_Text directInvestButtonText;

		// Token: 0x040036A9 RID: 13993
		public TMP_Text proportionColumnButtonText;

		// Token: 0x040036AB RID: 13995
		[Header("Relations Display")]
		public GameObject allyGrid;

		// Token: 0x040036AC RID: 13996
		public GameObject allyGridItem;

		// Token: 0x040036AD RID: 13997
		public GameObject rivalGrid;

		// Token: 0x040036AE RID: 13998
		public GameObject rivalGridItem;

		// Token: 0x040036AF RID: 13999
		public GameObject warGrid;

		// Token: 0x040036B0 RID: 14000
		public GameObject warGridItem;

		// Token: 0x040036B1 RID: 14001
		public TMP_Text alliesHeader;

		// Token: 0x040036B2 RID: 14002
		public TMP_Text rivalsHeaders;

		// Token: 0x040036B3 RID: 14003
		public TMP_Text warsHeader;

		// Token: 0x040036B4 RID: 14004
		public ListManagerBase controlPointGrid;

		// Token: 0x040036B5 RID: 14005
		public static readonly string[] weightStr = new string[4];

		// Token: 0x040036B6 RID: 14006
		public static readonly Sprite[] weightSprite = new Sprite[4];

		// Token: 0x040036B7 RID: 14007
		[Header("Earth Map Object Detail Panel")]
		public Canvas mapObjectDetailCanvas;

		// Token: 0x040036B8 RID: 14008
		public Image mapObjectDetailIllustration;

		// Token: 0x040036B9 RID: 14009
		public Image mapObjectFlag;

		// Token: 0x040036BA RID: 14010
		public TMP_Text mapObjectDetailHeader;

		// Token: 0x040036BB RID: 14011
		public GameObject statPanelObject;

		// Token: 0x040036BC RID: 14012
		public Image statPanelIcon;

		// Token: 0x040036BD RID: 14013
		public TMP_Text statPanelValueText;

		// Token: 0x040036BE RID: 14014
		public GameObject statPanelObject2;

		// Token: 0x040036BF RID: 14015
		public Image statPanelIcon2;

		// Token: 0x040036C0 RID: 14016
		public TMP_Text statPanelValueText2;

		// Token: 0x040036C1 RID: 14017
		public TMP_Text mapObjectDetailMainHeadline;

		// Token: 0x040036C2 RID: 14018
		public TMP_Text mapObjectDetailLocation;

		// Token: 0x040036C3 RID: 14019
		public TMP_Text mapObjectDetailExplainerText;

		// Token: 0x040036C4 RID: 14020
		public GameObject mapObjectButtonPanelObject;

		// Token: 0x040036C5 RID: 14021
		public GameObject mapObjectButtonPanelObject2;

		// Token: 0x040036C6 RID: 14022
		public Button mapObjectButtonPanelButton;

		// Token: 0x040036C7 RID: 14023
		public Button mapObjectButtonPanelButton2;

		// Token: 0x040036C8 RID: 14024
		public TMP_Text mapObjectButtonText;

		// Token: 0x040036C9 RID: 14025
		public TMP_Text mapObjectButtonText2;

		// Token: 0x040036CA RID: 14026
		private TIRegionEntityState displayedRegionLocationState;

		// Token: 0x040036CB RID: 14027
		[HideInInspector]
		public bool targetingOwnedCPs;

		// Token: 0x040036CC RID: 14028
		[HideInInspector]
		public bool targetingNeutralCP;

		// Token: 0x040036CD RID: 14029
		[HideInInspector]
		public TIMissionTemplate currentMission;

		// Token: 0x040036CE RID: 14030
		[HideInInspector]
		public TICouncilorState currentMissionCouncilor;

		// Token: 0x040036CF RID: 14031
		private float timeToNextUpdate_s;

		// Token: 0x040036D0 RID: 14032
		private const float updateDelta_s = 15f;

		// Token: 0x040036D1 RID: 14033
		[SerializeField]
		private bool wasActive;

		// Token: 0x040036D2 RID: 14034
		private TIRegionState region;

		// Token: 0x040036D4 RID: 14036
		private bool nationDataDirty;

		// Token: 0x040036D5 RID: 14037
		private bool councilorListDataDirty;

		// Token: 0x040036D6 RID: 14038
		private static bool playDropdownAudio = true;

		// Token: 0x040036D7 RID: 14039
		[Header("Direct Invest UI")]
		public GameObject directInvestPanel;

		// Token: 0x040036D8 RID: 14040
		public ListManagerBase directInvestListManager;

		// Token: 0x040036D9 RID: 14041
		public TMP_Text directInvestPanelHeader;

		// Token: 0x040036DA RID: 14042
		public TMP_Text DIHeader_PriorityName;

		// Token: 0x040036DB RID: 14043
		public TMP_Text DIHeader_PerIPCost;

		// Token: 0x040036DC RID: 14044
		public TMP_Text DIHeader_CurrentSetting;

		// Token: 0x040036DD RID: 14045
		public TMP_Text DIHeader_PlannedCost;

		// Token: 0x040036DE RID: 14046
		public TMP_Text DIHeader_CompletionOutcome;

		// Token: 0x040036DF RID: 14047
		public Button confirmButton;

		// Token: 0x040036E0 RID: 14048
		public TMP_Text directInvestConfirmButtonText;

		// Token: 0x040036E1 RID: 14049
		public TMP_Text directInvestResetButtonText;

		// Token: 0x040036E2 RID: 14050
		public TMP_Text directInvestCancelButtonText;

		// Token: 0x040036E3 RID: 14051
		public TMP_Text directInvestTotalSpendText;

		// Token: 0x040036E4 RID: 14052
		public TMP_Text directInvestTotalSpendValue;

		// Token: 0x040036E5 RID: 14053
		public TMP_Text directInvestAnnualText;

		// Token: 0x040036E6 RID: 14054
		public TMP_Text directInvestAnnualIPs;

		// Token: 0x040036E7 RID: 14055
		public TMP_Text freeInfluenceHeadsUp;

		// Token: 0x040036E8 RID: 14056
		public Dictionary<PriorityType, float> plannedDirectInvestments;

		// Token: 0x040036E9 RID: 14057
		[Header("Priority Preset Builder")]
		public UITutorialController DesignPresetUITutorialController;

		// Token: 0x040036EA RID: 14058
		public GameObject designPresetPanel;

		// Token: 0x040036EB RID: 14059
		public TMP_Text designPresetPanelButtonText;

		// Token: 0x040036EC RID: 14060
		private TIPriorityPresetTemplate proposedPriorityPreset;

		// Token: 0x040036ED RID: 14061
		private TIPriorityPresetTemplate duplicatedPreset;

		// Token: 0x040036EE RID: 14062
		public TMP_Text presetBuilderHeaderText;

		// Token: 0x040036EF RID: 14063
		public TMP_InputField inputPresetName;

		// Token: 0x040036F0 RID: 14064
		public TMP_Text inputPresetDefaultText;

		// Token: 0x040036F1 RID: 14065
		public TMP_Text designPriorityPresetDropdownLabel;

		// Token: 0x040036F2 RID: 14066
		public TMP_Text savePresetButtonText;

		// Token: 0x040036F3 RID: 14067
		public TMP_Text resetPresetButtonText;

		// Token: 0x040036F4 RID: 14068
		public TMP_Text setAsDefaultPresetButtonText;

		// Token: 0x040036F5 RID: 14069
		public TMP_Text applyPresetGloballyButtonText;

		// Token: 0x040036F6 RID: 14070
		public Button savePresetButton;

		// Token: 0x040036F7 RID: 14071
		public Button resetPresetButton;

		// Token: 0x040036F8 RID: 14072
		public Button deletePresetButton;

		// Token: 0x040036F9 RID: 14073
		public Button setAsDefaultPresetButton;

		// Token: 0x040036FA RID: 14074
		public Button applyGloballyButton;

		// Token: 0x040036FB RID: 14075
		public TMP_Dropdown designPriorityPresetDropdown;

		// Token: 0x040036FC RID: 14076
		private Dictionary<int, TIPriorityPresetTemplate> designPriorityPresetDictionary = new Dictionary<int, TIPriorityPresetTemplate>();

		// Token: 0x040036FD RID: 14077
		public ListManagerBase designPriorityPresetListManager;

		// Token: 0x040036FE RID: 14078
		public TooltipTrigger applyGloballyTip;

		// Token: 0x040036FF RID: 14079
		public TooltipTrigger setAsDefaultTip;

		// Token: 0x04003700 RID: 14080
		public TooltipTrigger deleteTooltip;

		// Token: 0x04003701 RID: 14081
		private string deleteTooltipText;

		// Token: 0x04003702 RID: 14082
		public Button disableControlPointsButton;

		// Token: 0x04003703 RID: 14083
		public TMP_Text disableControlPointsButtonText;

		// Token: 0x04003704 RID: 14084
		public GameObject confirmDisableControlPointPanel;

		// Token: 0x04003705 RID: 14085
		public TMP_Text confirmDisableControlPointHeaderText;

		// Token: 0x04003706 RID: 14086
		public TMP_Text confirmDisableControlPointBodyText;

		// Token: 0x04003707 RID: 14087
		public TMP_Text confirmDisableControlConfirmButtonText;

		// Token: 0x04003708 RID: 14088
		public TMP_Text confirmDisableControlCancelButtonText;

		// Token: 0x04003709 RID: 14089
		public TooltipTrigger disbaleControlPointsTip;

		// Token: 0x0400370A RID: 14090
		public TMP_Text autoAbandonToggleText;

		// Token: 0x0400370B RID: 14091
		public Toggle autoAbandonToggle;

		// Token: 0x0400370C RID: 14092
		[Header("Relations Manager")]
		public GameObject nationRelationsManagerPanel;

		// Token: 0x0400370D RID: 14093
		private const int maxFactions = 8;

		// Token: 0x0400370E RID: 14094
		public Dictionary<TINationState, RelationChange> proposedRelationsChanges;

		// Token: 0x0400370F RID: 14095
		public TabbedPaneManager tabManager;

		// Token: 0x04003710 RID: 14096
		public TMP_Text nationRelationsHeader;

		// Token: 0x04003711 RID: 14097
		public TMP_Text costProposalText;

		// Token: 0x04003712 RID: 14098
		public TMP_Text massChangesText;

		// Token: 0x04003713 RID: 14099
		public TMP_Text unalignedNationsTabText;

		// Token: 0x04003714 RID: 14100
		public Button acceptChangesButton;

		// Token: 0x04003715 RID: 14101
		public TMP_Text relations_acceptButtonText;

		// Token: 0x04003716 RID: 14102
		public TMP_Text relations_resetButtonText;

		// Token: 0x04003717 RID: 14103
		public TMP_Text relations_closeButtonText;

		// Token: 0x04003718 RID: 14104
		public TMP_Text improveRelationsColumnHeaderText;

		// Token: 0x04003719 RID: 14105
		public TMP_Text allyText;

		// Token: 0x0400371A RID: 14106
		public TMP_Text normalText;

		// Token: 0x0400371B RID: 14107
		public TMP_Text rivalText;

		// Token: 0x0400371C RID: 14108
		public TMP_Text warText;

		// Token: 0x0400371D RID: 14109
		public Dictionary<int, TIFactionState> relationsTabIndices;

		// Token: 0x0400371E RID: 14110
		public List<GameObject> relationsTabButtonObjects;

		// Token: 0x0400371F RID: 14111
		public List<Image> relationsTabImages;

		// Token: 0x04003720 RID: 14112
		public List<NationRelationsPaneController> factionRelationsPaneControllers;

		// Token: 0x04003721 RID: 14113
		public Toggle AllyAllToggle;

		// Token: 0x04003722 RID: 14114
		public Toggle AllyToNormalAllToggle;

		// Token: 0x04003723 RID: 14115
		public Toggle RivalToNormalAllToggle;

		// Token: 0x04003724 RID: 14116
		public Toggle RivalAllToggle;

		// Token: 0x04003725 RID: 14117
		public Image AllyAllCheckmark;

		// Token: 0x04003726 RID: 14118
		public Image AllyToNormalAllCheckmark;

		// Token: 0x04003727 RID: 14119
		public Image RivalToNormalAllCheckmark;

		// Token: 0x04003728 RID: 14120
		public Image RivalAllCheckmark;

		// Token: 0x04003729 RID: 14121
		public TIResourcesCost relationshipChangesCost;

		// Token: 0x0400372A RID: 14122
		private bool ignoreToggles;

		// Token: 0x0400372B RID: 14123
		public GameObject nuclearWeaponsPanel;

		// Token: 0x0400372C RID: 14124
		public TMP_Text nuclearWeaponsPanelHeader;

		// Token: 0x0400372D RID: 14125
		public TMP_Text nuclearWeaponsPanelText;

		// Token: 0x0400372E RID: 14126
		public TMP_Text nuclearWeaponsTargetText;

		// Token: 0x0400372F RID: 14127
		public TMP_Text nuclearConfirmButtonText;

		// Token: 0x04003730 RID: 14128
		public TMP_Text nuclearCancelButtonText;

		// Token: 0x04003731 RID: 14129
		public TIRegionState currentNuclearTarget;

		// Token: 0x04003732 RID: 14130
		public Button nuclearConfirmButton;

		// Token: 0x04003733 RID: 14131
		public Image nationFlag;

		// Token: 0x04003734 RID: 14132
		public Image nationFlag2;

		// Token: 0x04003735 RID: 14133
		private TINationState nukingNation;

		// Token: 0x04003736 RID: 14134
		private TIOperationTargeting_Region nuclearTargeting;

		// Token: 0x020010C7 RID: 4295
		public enum WhatIsGood
		{
			// Token: 0x04006479 RID: 25721
			upIsGood,
			// Token: 0x0400647A RID: 25722
			downIsGood,
			// Token: 0x0400647B RID: 25723
			middleIsGood,
			// Token: 0x0400647C RID: 25724
			upOrMiddleIsGood
		}

		// Token: 0x020010C8 RID: 4296
		public enum TrackedValue
		{
			// Token: 0x0400647E RID: 25726
			GDP,
			// Token: 0x0400647F RID: 25727
			Inequality,
			// Token: 0x04006480 RID: 25728
			Cohesion,
			// Token: 0x04006481 RID: 25729
			Unrest,
			// Token: 0x04006482 RID: 25730
			Education,
			// Token: 0x04006483 RID: 25731
			Government,
			// Token: 0x04006484 RID: 25732
			GHGs
		}
	}
}
