using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CSharp.RuntimeBinder;
using ModelShark;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Audio;
using PavonisInteractive.TerraInvicta.Systems.Camera;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using TMPro.Examples;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000856 RID: 2134
	public class GeneralControlsController : CanvasControllerBase, IHud, ICanvas
	{
		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06004E41 RID: 20033 RVA: 0x0021A0D5 File Offset: 0x002182D5
		private float finderLargeUIScaleHeightFactor
		{
			get
			{
				return (float)TemplateManager.global.uiScaleValues[TIPlayerProfileManager.uiScaleSetting] / 1080f;
			}
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06004E42 RID: 20034 RVA: 0x0021A0EE File Offset: 0x002182EE
		// (set) Token: 0x06004E43 RID: 20035 RVA: 0x0021A0F5 File Offset: 0x002182F5
		[HideInInspector]
		public static bool UIPlayerInTargetingMode { get; private set; }

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06004E44 RID: 20036 RVA: 0x0021A0FD File Offset: 0x002182FD
		// (set) Token: 0x06004E45 RID: 20037 RVA: 0x0021A104 File Offset: 0x00218304
		[HideInInspector]
		public static TITargeting UITargetingMode { get; private set; }

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06004E46 RID: 20038 RVA: 0x0021A10C File Offset: 0x0021830C
		// (set) Token: 0x06004E47 RID: 20039 RVA: 0x0021A113 File Offset: 0x00218313
		[HideInInspector]
		public static TIGameState UISelectedAssetState { get; private set; }

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06004E48 RID: 20040 RVA: 0x0021A11B File Offset: 0x0021831B
		// (set) Token: 0x06004E49 RID: 20041 RVA: 0x0021A122 File Offset: 0x00218322
		[HideInInspector]
		public static TIGameState UIOtherSelectedState { get; private set; }

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06004E4A RID: 20042 RVA: 0x0021A12A File Offset: 0x0021832A
		// (set) Token: 0x06004E4B RID: 20043 RVA: 0x0021A131 File Offset: 0x00218331
		[HideInInspector]
		public static TIGameState UITargetedState { get; private set; }

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06004E4C RID: 20044 RVA: 0x0021A139 File Offset: 0x00218339
		// (set) Token: 0x06004E4D RID: 20045 RVA: 0x0021A140 File Offset: 0x00218340
		public static GeneralControlsController Singleton { get; private set; }

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06004E4E RID: 20046 RVA: 0x0021A148 File Offset: 0x00218348
		// (set) Token: 0x06004E4F RID: 20047 RVA: 0x0021A14F File Offset: 0x0021834F
		public static Sprite redReticle { get; private set; }

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06004E50 RID: 20048 RVA: 0x0021A157 File Offset: 0x00218357
		// (set) Token: 0x06004E51 RID: 20049 RVA: 0x0021A15E File Offset: 0x0021835E
		public static Sprite cyanReticle { get; private set; }

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06004E52 RID: 20050 RVA: 0x0021A166 File Offset: 0x00218366
		// (set) Token: 0x06004E53 RID: 20051 RVA: 0x0021A16D File Offset: 0x0021836D
		public static Sprite greenReticle { get; private set; }

		// Token: 0x06004E54 RID: 20052 RVA: 0x0021A178 File Offset: 0x00218378
		public override void Initialize()
		{
			base.Initialize();
			GeneralControlsController.Singleton = this;
			this.cameraManager = World.Active.GetExistingManager<CameraManager>();
			if (this.notifications == null)
			{
				this.notifications = base.canvasManager.Notifications as NotificationScreenController;
			}
			this.targetingHeaderString.SetText(Loc.T("UI.GeneralControls.Targeting"));
			this.showAssignedCouncilorsText.SetText(Loc.T("UI.GeneralControls.ShowAssignedCouncilors"));
			this.resourceSaleHeader.SetText(Loc.T("UI.GeneralControls.SellResourcesHeader"));
			this.confirmSaleButtonText.SetText(Loc.T("UI.GeneralControls.ConfirmSale"));
			this.resetButtonText.SetText(Loc.T("UI.GeneralControls.ResetSale"));
			this.cancelButtonText.SetText(Loc.T("UI.GeneralControls.CancelSale"));
			this.totalSaleText.SetText(Loc.T("UI.GeneralControls.TotalSale"));
			this.resourceSalePanel.SetActive(false);
			this.targetingPanel.gameObject.SetActive(true);
			this.councilorChatAnimator.gameObject.SetActive(true);
			this.targetingPanel.enabled = false;
			this.speedTooltipTrigger.enabled = true;
			GameControl.eventManager.AddListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null, null, true, false);
			GameControl.eventManager.AddListener<MissionOptionsForTargetRequested>(new EventManager.EventDelegate<MissionOptionsForTargetRequested>(this.OnMissionOptionsForTargetRequested), null, null, true, false);
			GameControl.eventManager.AddListener<MyAssetPanelOpened>(new EventManager.EventDelegate<MyAssetPanelOpened>(this.OnAssetPanelOpened), null, null, false, false);
			GameControl.eventManager.AddListener<MyAssetPanelEntirelyClosed>(new EventManager.EventDelegate<MyAssetPanelEntirelyClosed>(this.OnAssetPanelClosed), null, null, false, false);
			GameControl.eventManager.AddListener<MyActiveAssetPanelResized>(new EventManager.EventDelegate<MyActiveAssetPanelResized>(this.OnAssetPanelResized), null, null, false, false);
			GameControl.eventManager.AddListener<GameStateNameChanged>(new EventManager.EventDelegate<GameStateNameChanged>(this.OnGameStateNameChanged), null, null, false, false);
			GameControl.eventManager.AddListener<MapActivationChangedEvent>(new EventManager.EventDelegate<MapActivationChangedEvent>(this.MapViewChanged), null, null, false, false);
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnMissionPhaseStart), "CouncilorMissionUpdate", null, true, false);
			GameControl.eventManager.AddListener<TimeEventComplete>(new EventManager.EventDelegate<TimeEventComplete>(this.OnMissionPhaseComplete), "CouncilorMissionUpdate", null, false, false);
			GameControl.eventManager.AddListener<CouncilCompositionChanged>(new EventManager.EventDelegate<CouncilCompositionChanged>(this.OnCouncilCompositionChanged), null, null, true, false);
			GameControl.eventManager.AddListener<CouncilorMissionAssigned>(new EventManager.EventDelegate<CouncilorMissionAssigned>(this.OnCouncilorMissionAssigned), null, null, true, false);
			GameControl.eventManager.AddListener<GameStateArchived>(new EventManager.EventDelegate<GameStateArchived>(this.OnGameStateArchived), null, null, true, false);
			GameControl.eventManager.AddListener<GameTimeSpeedChanged>(new EventManager.EventDelegate<GameTimeSpeedChanged>(this.OnGameTimeSpeedChanged), null, null, false, false);
			GameControl.eventManager.AddListener<BlockingPromptUpdated>(new EventManager.EventDelegate<BlockingPromptUpdated>(this.OnBlockingPromptUpdated), null, null, false, false);
			GameControl.eventManager.AddListener<PromptQueueCleared>(new EventManager.EventDelegate<PromptQueueCleared>(this.OnPromptQueueCleared), null, null, false, false);
			GameControl.eventManager.AddListener<MilestoneComplete>(new EventManager.EventDelegate<MilestoneComplete>(this.OnMilestoneCompleted), null, null, true, false);
			GameControl.eventManager.AddListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.OnHabConstructionStatusChanged), null, null, true, false);
			this.targetListForLocation = new List<TIGameState>();
			this.notificationQueue = GameStateManager.NotificationQueue();
			this.InitializeFinderList();
			GeneralControlsController.greenReticle = Resources.LoadAll<Sprite>("Square Reticle/GreenSquare/GreenSquareReticleSS")[0];
			GeneralControlsController.redReticle = Resources.LoadAll<Sprite>("Square Reticle/RedSquare/RedSquareReticleSS")[0];
			GeneralControlsController.cyanReticle = Resources.LoadAll<Sprite>("Square Reticle/CyanSquare/CyanSquareReticleSS")[0];
			this.earthButtonTooltip.SetText("BodyText", Loc.T("UI.GeneralControls.EarthButtonTooltip"));
			this.spaceButtonTooltip.SetText("BodyText", Loc.T("UI.GeneralControls.SpaceButtonTooltip"));
			this.councilButtonTooltip.SetText("BodyText", Loc.T("UI.GeneralControls.CouncilButtonTooltip"));
			this.nationsButtonTooltip.SetText("BodyText", Loc.T("UI.GeneralControls.NationsButtonTooltip"));
			this.habsButtonTooltip.SetText("BodyText", Loc.T("UI.GeneralControls.HabsButtonTooltip"));
			this.fleetsButtonTooltip.SetText("BodyText", Loc.T("UI.GeneralControls.FleetsButtonTooltip"));
			this.researchButtonTooltip.SetText("BodyText", Loc.T("UI.GeneralControls.ScienceButtonTooltip"));
			this.intelButtonTooltip.SetText("BodyText", Loc.T("UI.GeneralControls.IntelButtonTooltip"));
			this.eventSummaryButtonTooltipExpand.SetText("BodyText", Loc.T("UI.GeneralControls.EventsSummaryButtonTooltip"));
			this.eventSummaryButtonTooltipMinimize.SetText("BodyText", Loc.T("UI.GeneralControls.EventsSummaryButtonTooltip"));
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.Nations"));
			this.finderTitleText.SetText(Loc.T("UI.GeneralControls.FinderTitle"));
			this.globalSearchTextTitle.SetText(Loc.T("UI.GeneralControls.GlobalSearch"));
			this.playButtonComponent = this.PlayButton.GetComponent<Button>();
			GameControl.eventManager.AddListener<StartupComplete>(new EventManager.EventDelegate<StartupComplete>(this.OnStartupComplete), null, null, false, true);
			this.speedTooltipTrigger.SetDelegate("BodyText", () => this.SetSpeedTooltipTrigger());
			this.finderMaxHeight = 845f - (float)((TIUtilities.GetScreenRatio() > 2.3f) ? 90 : 0);
			GeneralControlsController.ShutdownUIGlobalTargetingMode(GameControl.control.activePlayer);
			this.UpdateMapColorDropDownOptions();
			this.RecolorEarthMap(base.activePlayer.mapColorationStyle);
			this.RefreshMilestoneUI();
			this.UpdateActivePlayerUIElements(true);
			this.missionPhaseReportButtonExpand.SetActive(true);
			this.missionPhaseReportButtonMinimize.SetActive(false);
			this.alienThreatPanel.SetActive(false);
			this.alienAlertAlienIcon.sprite = GameStateManager.AlienFaction().factionIcon64UI;
			this.alienAlertTip.SetDelegate("BodyText", () => this.alienThreatTip);
			this.TimePipsList.SetListSize<PipListItemController>(GameTimeManager.Singleton.currentSpeeds.Count - 1, false, false);
			if (TIPlayerProfileManager.displaySystemClock)
			{
				if (!this.SystemClockObject.activeInHierarchy)
				{
					this.SystemClockObject.SetActive(true);
				}
				this.SystemClockText.SetText(DateTime.Now.ToShortTimeString());
			}
			else if (this.SystemClockObject.activeInHierarchy)
			{
				this.SystemClockObject.SetActive(false);
			}
			this.UpdateResearchLeadersLights();
			this.InitializeAlarmPanel();
			this.searchObject.SetActive(true);
			CoroutineDummy.Singleton.StartCoroutine(this.HideSearchAfterInit());
			CoroutineDummy.Singleton.StartCoroutine(this.CheckSellResourcesTutorialStartup());
		}

		// Token: 0x06004E55 RID: 20053 RVA: 0x0021A78C File Offset: 0x0021898C
		private void UpdateMapColorDropDownOptions()
		{
			this.mapModeDropdown.ClearOptions();
			TMP_Dropdown.OptionDataList optionDataList = new TMP_Dropdown.OptionDataList();
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.Nations")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.Terrain")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.FactionExecutive")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.FactionPopularity")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.Population")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.InvestmentPoints")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.PerCapitaGDP")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.ControlPoints")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.MilitaryTechLevel")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.BoostIncome")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.Unrest")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.Democracy")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.Sustainability")));
			if (base.activePlayer.MilestoneCompleted(CampaignMilestone.DetectXenoforming))
			{
				optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.XenoformingLevel")));
			}
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.IsFederatedNation")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.SelectedNationAlliances")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.SelectedNationClaims")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.SelectedNationFederation")));
			optionDataList.options.Add(new TMP_Dropdown.OptionData(Loc.T("UI.GeneralControls.MapMode.SelectedNationCanJoinFederation")));
			this.mapModeDropdown.AddOptions(optionDataList.options);
		}

		// Token: 0x06004E56 RID: 20054 RVA: 0x0021A9B8 File Offset: 0x00218BB8
		public override void UpdateActivePlayerUIElements(bool startup)
		{
			if (!startup)
			{
				GameControl.eventManager.RemoveListener<SellSpaceResourcesRequested>(new EventManager.EventDelegate<SellSpaceResourcesRequested>(this.OnSellSpaceResourcesRequested), null);
				GameControl.eventManager.RemoveListener<ArmyAssignedToFaction>(new EventManager.EventDelegate<ArmyAssignedToFaction>(this.OnArmyAssignedToFaction), null);
				GameControl.eventManager.RemoveListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnSectorAssignedToFaction), null);
				GameControl.eventManager.RemoveListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.OnFleetCoreStatusChanged), null);
				GameControl.eventManager.RemoveListener<AlienThreatUpdated>(new EventManager.EventDelegate<AlienThreatUpdated>(this.RefreshAlienThreatPanel), null);
			}
			this.factionIcon.sprite = base.activePlayer.factionIcon64UI;
			this.objectivesTooltipTrigger.SetText("BodyText", Loc.T("UI.GeneralControls.Objectives", new object[] { base.activePlayer.adjective }));
			GameControl.eventManager.AddListener<SellSpaceResourcesRequested>(new EventManager.EventDelegate<SellSpaceResourcesRequested>(this.OnSellSpaceResourcesRequested), null, base.activePlayer, false, false);
			GameControl.eventManager.AddListener<ArmyAssignedToFaction>(new EventManager.EventDelegate<ArmyAssignedToFaction>(this.OnArmyAssignedToFaction), null, base.activePlayer, true, false);
			GameControl.eventManager.AddListener<SectorAssignedToFaction>(new EventManager.EventDelegate<SectorAssignedToFaction>(this.OnSectorAssignedToFaction), null, base.activePlayer, true, false);
			GameControl.eventManager.AddListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.OnFleetCoreStatusChanged), null, base.activePlayer, true, false);
			GameControl.eventManager.AddListener<AlienThreatUpdated>(new EventManager.EventDelegate<AlienThreatUpdated>(this.RefreshAlienThreatPanel), null, base.activePlayer, true, false);
			this.SetResourceTooltipDelegates(base.activePlayer);
			TIInputManager.SetDefaultCursor(true);
			this.controlPointImage.color = base.activePlayer.template.color;
		}

		// Token: 0x06004E57 RID: 20055 RVA: 0x0021AB47 File Offset: 0x00218D47
		public void OnStartupComplete(StartupComplete e)
		{
			if (TIPlayerProfileManager.uiScaleSetting > 0)
			{
				this.finderMaxHeight *= this.finderLargeUIScaleHeightFactor;
			}
			this.OpenFinderCanvas();
			this.UpdateSpeedText();
		}

		// Token: 0x06004E58 RID: 20056 RVA: 0x0021AB70 File Offset: 0x00218D70
		public override void Show()
		{
			base.Show();
			this.UpdateResourceData(base.activePlayer);
			this.finderRootCanvas.enabled = true;
			this.finderDataDirty = true;
			base.gameTime.SpeedChanged += this.UpdateSpeed;
			GameControl.eventManager.AddListener<FactionResourcesUpdated>(new EventManager.EventDelegate<FactionResourcesUpdated>(this.UpdateResourceData), null, base.activePlayer, true, false);
			GameControl.eventManager.AddListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.UpdateResourceData), null, base.activePlayer, true, false);
			GameControl.eventManager.AddListener<ShipConstructionCompleted>(new EventManager.EventDelegate<ShipConstructionCompleted>(this.UpdateResourceData), null, base.activePlayer, true, false);
			this.RefreshAlienThreatPanel();
		}

		// Token: 0x06004E59 RID: 20057 RVA: 0x0021AC1C File Offset: 0x00218E1C
		public override void Hide()
		{
			base.Hide();
			base.gameTime.SpeedChanged -= this.UpdateSpeed;
			GameControl.eventManager.RemoveListener<FactionResourcesUpdated>(new EventManager.EventDelegate<FactionResourcesUpdated>(this.UpdateResourceData), null);
			GameControl.eventManager.RemoveListener<HabModuleConstructionStatusChange>(new EventManager.EventDelegate<HabModuleConstructionStatusChange>(this.UpdateResourceData), null);
			GameControl.eventManager.RemoveListener<ShipConstructionCompleted>(new EventManager.EventDelegate<ShipConstructionCompleted>(this.UpdateResourceData), null);
			this.alienThreatPanel.SetActive(false);
			this.finderCanvas.enabled = false;
			this.finderRootCanvas.enabled = false;
			this.targetingPanel.enabled = false;
		}

		// Token: 0x06004E5A RID: 20058 RVA: 0x0021ACBC File Offset: 0x00218EBC
		public override void Refresh()
		{
			if (TIFrameCounter.FrameCount % 17 == 0)
			{
				DateTime dateTime = base.gameTime.currentTime.ExportTime();
				if (dateTime != this.displayedSimTime)
				{
					this.displayedSimTime = dateTime;
					this.timeText.SetText(base.gameTime.currentTime.ToCustomTimeString());
					this.dateText.SetText(base.gameTime.currentTime.ToCustomDateString());
				}
				if (TIPlayerProfileManager.displaySystemClock)
				{
					if (!this.SystemClockObject.activeInHierarchy)
					{
						this.SystemClockObject.SetActive(true);
					}
					this.SystemClockText.SetText(DateTime.Now.ToShortTimeString());
				}
				else if (this.SystemClockObject.activeInHierarchy)
				{
					this.SystemClockObject.SetActive(false);
				}
			}
			if (TIFrameCounter.FrameCount % 1217 == 0)
			{
				this.CouncilorChat();
			}
			if (this.resourcesDataDirty)
			{
				this.UpdateResourceData(base.activePlayer);
				this.UpdateResearchLeadersLights();
				this.resourcesDataDirty = false;
			}
			if (this.finderDataDirty)
			{
				this.UpdateFinderList();
				this.finderDataDirty = false;
			}
			this.CheckKeys();
			if (Input.GetKey(KeyCode.LeftControl))
			{
				Input.GetKeyUp(KeyCode.U);
			}
		}

		// Token: 0x06004E5B RID: 20059 RVA: 0x0021ADE8 File Offset: 0x00218FE8
		public void Cleanup()
		{
			this.finderListModels.Clear();
			if (this.infoScreenOpen)
			{
				base.canvasManager.CloseActiveInfoScreen();
			}
			GeneralControlsController.UITargetingMode = null;
			GeneralControlsController.UISelectedAssetState = null;
			GeneralControlsController.UIOtherSelectedState = null;
			GeneralControlsController.UITargetedState = null;
		}

		// Token: 0x06004E5C RID: 20060 RVA: 0x0021AE20 File Offset: 0x00219020
		public static bool ActivePlayerAsset(TIGameState state)
		{
			return state != null && (state.isCouncilorState || state.isArmyState || state.isSpaceFleetState) && state.ref_faction == GameControl.control.activePlayer;
		}

		// Token: 0x06004E5D RID: 20061 RVA: 0x0021AE5A File Offset: 0x0021905A
		private static bool SelectableState(TIGameState state)
		{
			return state.isCouncilorState || state.isRegionState || state.isNationState || state.isArmyState || state.isSpaceObjectState || state.isRegionAlienEntity || state.isRegionSpaceFacility;
		}

		// Token: 0x06004E5E RID: 20062 RVA: 0x0021AE94 File Offset: 0x00219094
		public static void SetSelectedState(TIGameState state, bool setTargetAsOther)
		{
			if (state == null || GeneralControlsController.SelectableState(state))
			{
				bool flag = GeneralControlsController.ActivePlayerAsset(state);
				if (GeneralControlsController.UIPlayerInTargetingMode && setTargetAsOther && !flag)
				{
					GeneralControlsController.SetUIOtherSelectedState(state);
					return;
				}
				if (flag)
				{
					GeneralControlsController.SetUISelectedAssetState(state);
					return;
				}
				GeneralControlsController.SetUIOtherSelectedState(state);
			}
		}

		// Token: 0x06004E5F RID: 20063 RVA: 0x0021AEDC File Offset: 0x002190DC
		public static void SetUIGlobalTargetingMode(TIGameState state, TITargeting targetingMode)
		{
			GeneralControlsController.UIPlayerInTargetingMode = true;
			GeneralControlsController.UITargetingMode = targetingMode;
			GeneralControlsController.SetUITargetedState(state);
			if (!TIGlobalValuesState.isSpaceCombatEnabled)
			{
				TIInputManager.SetCursor(TIInputManager.targetCursorValid, true);
				return;
			}
			TIInputManager.SetCursor(TIInputManager.targetCursor, true);
		}

		// Token: 0x06004E60 RID: 20064 RVA: 0x0021AF10 File Offset: 0x00219110
		public static void ShutdownUIGlobalTargetingMode(TIFactionState faction)
		{
			GeneralControlsController.UIPlayerInTargetingMode = false;
			GeneralControlsController.UITargetingMode = null;
			GeneralControlsController.SetUITargetedState(null);
			TIInputManager.inTargetingMode = false;
			if (GameControl.control.activePlayer == faction)
			{
				TIInputManager.SetCursor(TIInputManager.GetFactionCursor(GameControl.control.activePlayer.template.defaultPresetName), false);
			}
		}

		// Token: 0x06004E61 RID: 20065 RVA: 0x0021AF66 File Offset: 0x00219166
		public static void ConditionalCancelSelectedAsset(TIGameState state)
		{
			if (GeneralControlsController.UISelectedAssetState == state)
			{
				GeneralControlsController.SetUISelectedAssetState(null);
			}
		}

		// Token: 0x06004E62 RID: 20066 RVA: 0x0021AF7C File Offset: 0x0021917C
		public static void SetUISelectedAssetState(TIGameState state)
		{
			TIGameState uiselectedAssetState = GeneralControlsController.UISelectedAssetState;
			TIGameState uiselectedAssetState2 = GeneralControlsController.UISelectedAssetState;
			if (uiselectedAssetState2 != null && uiselectedAssetState2.isArmyState)
			{
				GeneralControlsController.UISelectedAssetState.ref_army.SetArmyDataDirty();
			}
			GeneralControlsController.UISelectedAssetState = state;
			TIGameState uiselectedAssetState3 = GeneralControlsController.UISelectedAssetState;
			if (uiselectedAssetState3 != null && uiselectedAssetState3.isArmyState)
			{
				GeneralControlsController.UISelectedAssetState.ref_army.SetArmyDataDirty();
			}
			if (uiselectedAssetState != null)
			{
				GameControl.eventManager.TriggerEvent(new CurrentAssetDeSelected(uiselectedAssetState, state), null, new object[] { uiselectedAssetState });
				if (uiselectedAssetState.isSpaceAssetState)
				{
					SpaceObjectSelection existingManager = World.Active.GetExistingManager<SpaceObjectSelection>();
					if (existingManager.spaceObjectStateSelected == uiselectedAssetState && !uiselectedAssetState.ref_spaceObject.controller.symbolController.isActiveAndEnabled && !uiselectedAssetState.ref_spaceObject.controller.modelLink.activeInHierarchy)
					{
						existingManager.SelectObject(uiselectedAssetState.ref_spaceObject.barycenter.gameObjectLink, false, false);
					}
				}
			}
			if (state != null)
			{
				GeneralControlsController generalControlsController = GameControl.canvasStack.StrategyHud as GeneralControlsController;
				if (generalControlsController != null)
				{
					generalControlsController.SetFinderIndex(state);
				}
			}
		}

		// Token: 0x06004E63 RID: 20067 RVA: 0x0021B091 File Offset: 0x00219291
		public static void ConditionalCancelSelectedOtherState(TIGameState state)
		{
			if (GeneralControlsController.UIOtherSelectedState == state)
			{
				GeneralControlsController.SetUIOtherSelectedState(null);
			}
		}

		// Token: 0x06004E64 RID: 20068 RVA: 0x0021B0A8 File Offset: 0x002192A8
		public static void SetUIOtherSelectedState(TIGameState state)
		{
			TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
			if (uiotherSelectedState != null)
			{
				if (uiotherSelectedState == state)
				{
					return;
				}
				if (GeneralControlsController.UIOtherSelectedState.isArmyState)
				{
					GeneralControlsController.UIOtherSelectedState.ref_army.SetArmyDataDirty();
				}
				else if (GeneralControlsController.UIOtherSelectedState.isRegionSpaceFacility)
				{
					GeneralControlsController.UIOtherSelectedState.ref_regionSpaceFacility.SetRegionEntityDataDirty();
				}
				else if (GeneralControlsController.UIOtherSelectedState.isRegionAlienEntity)
				{
					GeneralControlsController.UIOtherSelectedState.ref_regionAlienEntity.SetRegionEntityDataDirty();
				}
			}
			GeneralControlsController.UIOtherSelectedState = state;
			if (state != null)
			{
				if (GeneralControlsController.UIOtherSelectedState.isArmyState)
				{
					GeneralControlsController.UIOtherSelectedState.ref_army.SetArmyDataDirty();
				}
				else if (GeneralControlsController.UIOtherSelectedState.isRegionSpaceFacility)
				{
					GeneralControlsController.UIOtherSelectedState.ref_regionSpaceFacility.SetRegionEntityDataDirty();
				}
				else if (GeneralControlsController.UIOtherSelectedState.isRegionAlienEntity)
				{
					GeneralControlsController.UIOtherSelectedState.ref_regionAlienEntity.SetRegionEntityDataDirty();
				}
			}
			if (uiotherSelectedState != null && uiotherSelectedState != state)
			{
				GameControl.eventManager.TriggerEvent(new CurrentOtherStateDeselected(uiotherSelectedState, state), null, new object[] { uiotherSelectedState });
				if (uiotherSelectedState.isRegionState)
				{
					GameControl.eventManager.TriggerEvent(new CurrentOtherStateDeselected(uiotherSelectedState.ref_nation, state), null, new object[] { uiotherSelectedState.ref_nation });
				}
				else if (uiotherSelectedState.isSpaceAssetState)
				{
					SpaceObjectSelection existingManager = World.Active.GetExistingManager<SpaceObjectSelection>();
					if (existingManager.spaceObjectStateSelected == uiotherSelectedState && !uiotherSelectedState.ref_spaceObject.controller.symbolController.isActiveAndEnabled && !uiotherSelectedState.ref_spaceObject.controller.modelLink.activeInHierarchy)
					{
						existingManager.SelectObject(uiotherSelectedState.ref_spaceObject.barycenter.gameObjectLink, false, false);
					}
				}
			}
			if ((state == null && GeneralControlsController.IsMapColorationStyleNationMapMode(GeneralControlsController.mapColorationStyle)) || (state != null && !state.isRegionState && GeneralControlsController.IsMapColorationStyleNationMapMode(GeneralControlsController.mapColorationStyle)))
			{
				GeneralControlsController generalControlsController = GameControl.canvasStack.StrategyHud as GeneralControlsController;
				if (generalControlsController != null)
				{
					generalControlsController.suppressCycleMapModeAudio = true;
					generalControlsController.CycleRecolorEarthMap(true);
					generalControlsController.suppressCycleMapModeAudio = false;
				}
			}
			if (state != null && state.isRegionState)
			{
				GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
			}
			if (GeneralControlsController.IsMapColorationStyleNationMapMode(GeneralControlsController.mapColorationStyle) && state != null && state.isRegionState && state.ref_nation != null)
			{
				GeneralControlsController generalControlsController2 = GameControl.canvasStack.StrategyHud as GeneralControlsController;
				if (generalControlsController2 != null)
				{
					generalControlsController2.SetSelectedNationFlag(state.ref_nation);
				}
			}
		}

		// Token: 0x06004E65 RID: 20069 RVA: 0x0021B334 File Offset: 0x00219534
		public static void SetUITargetedState(TIGameState state)
		{
			TIGameState uitargetedState = GeneralControlsController.UITargetedState;
			if (uitargetedState != null)
			{
				if (uitargetedState.isArmyState)
				{
					GeneralControlsController.UITargetedState.ref_army.SetArmyDataDirty();
				}
				else if (GeneralControlsController.UITargetedState.isRegionSpaceFacility)
				{
					GeneralControlsController.UITargetedState.ref_regionSpaceFacility.SetRegionEntityDataDirty();
				}
				else if (GeneralControlsController.UITargetedState.isRegionAlienEntity)
				{
					GeneralControlsController.UITargetedState.ref_regionAlienEntity.SetRegionEntityDataDirty();
				}
			}
			GeneralControlsController.UITargetedState = state;
			if (state != null)
			{
				if (GeneralControlsController.UITargetedState.isArmyState)
				{
					GeneralControlsController.UITargetedState.ref_army.SetArmyDataDirty();
				}
				else if (GeneralControlsController.UITargetedState.isRegionSpaceFacility)
				{
					GeneralControlsController.UITargetedState.ref_regionSpaceFacility.SetRegionEntityDataDirty();
				}
				else if (GeneralControlsController.UITargetedState.isRegionAlienEntity)
				{
					GeneralControlsController.UITargetedState.ref_regionAlienEntity.SetRegionEntityDataDirty();
				}
			}
			if (uitargetedState != null)
			{
				GameControl.eventManager.TriggerEvent(new CurrentTargetDetargeted(uitargetedState, state), null, new object[] { uitargetedState });
			}
		}

		// Token: 0x06004E66 RID: 20070 RVA: 0x0021B42A File Offset: 0x0021962A
		public static void UpdateBlockedPause()
		{
			(World.Active.GetExistingManager<CanvasManager>().StrategyHud as GeneralControlsController).UpdateSpeedText();
		}

		// Token: 0x06004E67 RID: 20071 RVA: 0x0021B445 File Offset: 0x00219645
		public static bool CurrentlyTargetingStateType(Type stateType)
		{
			if (GeneralControlsController.UIPlayerInTargetingMode)
			{
				TITargeting uitargetingMode = GeneralControlsController.UITargetingMode;
				return uitargetingMode != null && uitargetingMode.TargetedGameStates().Contains(stateType);
			}
			return false;
		}

		// Token: 0x06004E68 RID: 20072 RVA: 0x0021B468 File Offset: 0x00219668
		public static bool CurrentValidTarget(TIGameState state)
		{
			if (GeneralControlsController.UIPlayerInTargetingMode)
			{
				TITargeting uitargetingMode = GeneralControlsController.UITargetingMode;
				bool? flag;
				if (uitargetingMode == null)
				{
					flag = null;
				}
				else
				{
					IList<TIGameState> getPossibleTargets = uitargetingMode.GetPossibleTargets;
					flag = ((getPossibleTargets != null) ? new bool?(getPossibleTargets.Contains(state)) : null);
				}
				bool? flag2 = flag;
				return flag2.GetValueOrDefault();
			}
			return false;
		}

		// Token: 0x06004E69 RID: 20073 RVA: 0x0021B4B9 File Offset: 0x002196B9
		public static bool IsMapColorationStyleNationMapMode(MapColorationStyle style)
		{
			return style == MapColorationStyle.bySelectedNationAlliances || style == MapColorationStyle.bySelectedNationCanJoinFederation || style == MapColorationStyle.bySelectedNationClaims || style == MapColorationStyle.bySelectedNationFederation;
		}

		// Token: 0x06004E6A RID: 20074 RVA: 0x0021B4D4 File Offset: 0x002196D4
		public void MainMenu()
		{
			if (base.canvasManager.OptionsScreen.Visible())
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_UnPause", false, false);
				base.canvasManager.OptionsScreen.Hide();
				TIInputManager.acceptingInput = true;
				CoroutineDummy.Singleton.UnpauseAll();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_Pause", false, false);
			base.canvasManager.OptionsScreen.Show();
			CodexController.HideCodexPanel();
			TIInputManager.acceptingInput = false;
			CoroutineDummy.Singleton.PauseAll();
		}

		// Token: 0x06004E6B RID: 20075 RVA: 0x0021B551 File Offset: 0x00219751
		public void SolarSystem()
		{
			base.canvasManager.CloseActiveInfoScreen();
			GameControl.control.viewMgr.GotoView(ViewType.SolarSystem);
			this.cameraManager.Zoom(1047185094900.0, true);
		}

		// Token: 0x06004E6C RID: 20076 RVA: 0x0021B583 File Offset: 0x00219783
		public void PoliticalMap()
		{
			base.canvasManager.CloseActiveInfoScreen();
			GameControl.control.viewMgr.GotoView(ViewType.PoliticalMap);
		}

		// Token: 0x06004E6D RID: 20077 RVA: 0x0021B5A0 File Offset: 0x002197A0
		public void Nations()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenLarge", false, false);
			base.canvasManager.ToggleInfoScreen<NationsScreenController>();
		}

		// Token: 0x06004E6E RID: 20078 RVA: 0x0021B5B9 File Offset: 0x002197B9
		public void Councilors()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenLarge", false, false);
			base.canvasManager.ToggleInfoScreen<CouncilGridController>();
		}

		// Token: 0x06004E6F RID: 20079 RVA: 0x0021B5D2 File Offset: 0x002197D2
		public void Research()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenLarge", false, false);
			base.canvasManager.ToggleInfoScreen<ResearchScreenController>();
		}

		// Token: 0x06004E70 RID: 20080 RVA: 0x0021B5EB File Offset: 0x002197EB
		public void Intel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenLarge", false, false);
			base.canvasManager.ToggleInfoScreen<IntelScreenController>();
		}

		// Token: 0x06004E71 RID: 20081 RVA: 0x0021B604 File Offset: 0x00219804
		public void Habitats()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenLarge", false, false);
			base.canvasManager.ToggleInfoScreen<HabitatsScreenController>();
		}

		// Token: 0x06004E72 RID: 20082 RVA: 0x0021B620 File Offset: 0x00219820
		public void Fleets()
		{
			if (!FleetsScreenController.gotoConstructionManager && !FleetsScreenController.gotoDesigner)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenLarge", false, false);
			}
			if (!base.canvasManager.IsShowingInfoScreen<FleetsScreenController>())
			{
				base.canvasManager.ToggleInfoScreen<FleetsScreenController>();
				return;
			}
			if (FleetsScreenController.gotoDesigner)
			{
				(base.canvasManager.ActiveInfoScreen as FleetsScreenController).OnDesignShipButtonFromFleetListClicked();
				FleetsScreenController.gotoDesigner = false;
				return;
			}
			if (FleetsScreenController.gotoConstructionManager)
			{
				(base.canvasManager.ActiveInfoScreen as FleetsScreenController).OpenConstructionManager();
				FleetsScreenController.gotoConstructionManager = false;
				return;
			}
			if (base.canvasManager.IsShowingInfoScreen<FleetsScreenController>())
			{
				base.canvasManager.ToggleInfoScreen<FleetsScreenController>();
			}
		}

		// Token: 0x06004E73 RID: 20083 RVA: 0x0021B6BE File Offset: 0x002198BE
		public void Objectives()
		{
			if (!base.canvasManager.OptionsScreen.Visible())
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenLarge", false, false);
				base.canvasManager.ToggleInfoScreen<ObjectivesScreenController>();
			}
		}

		// Token: 0x06004E74 RID: 20084 RVA: 0x0021B6EC File Offset: 0x002198EC
		public void PauseSpeed()
		{
			if (this.NotificationDelayingSpeedChange())
			{
				return;
			}
			if (base.gameTime.TogglePause())
			{
				if (base.gameTime.currentSpeedIndex == 0)
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_Pause", false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_UnPause", false, false);
				}
				this.UpdateSpeedText();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x06004E75 RID: 20085 RVA: 0x0021B749 File Offset: 0x00219949
		private IEnumerator DelayedUnpauseAssignmentPhaseEnd()
		{
			yield return null;
			this.PauseSpeed();
			yield break;
		}

		// Token: 0x06004E76 RID: 20086 RVA: 0x0021B758 File Offset: 0x00219958
		public void PauseSpeedNoToggle()
		{
			base.gameTime.Pause();
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_Pause", false, false);
			this.UpdateSpeedText();
		}

		// Token: 0x06004E77 RID: 20087 RVA: 0x0021B777 File Offset: 0x00219977
		public void SetSpeed(int speedIndex)
		{
			if (this.NotificationDelayingSpeedChange())
			{
				return;
			}
			base.gameTime.SetSpeed(speedIndex, true);
		}

		// Token: 0x06004E78 RID: 20088 RVA: 0x0021B78F File Offset: 0x0021998F
		public void IncreaseSpeed()
		{
			if (base.gameTime.IncreaseSpeed())
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_SpeedUp", false, false);
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
			}
			this.UpdateSpeedText();
		}

		// Token: 0x06004E79 RID: 20089 RVA: 0x0021B7BE File Offset: 0x002199BE
		public void DecreaseSpeed()
		{
			if (base.gameTime.DecreaseSpeed())
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/NEW_UI_SFX/trig_SFX_SlowDown", false, false);
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
			}
			this.UpdateSpeedText();
		}

		// Token: 0x06004E7A RID: 20090 RVA: 0x0021B7F0 File Offset: 0x002199F0
		private bool NotificationDelayingSpeedChange()
		{
			if (this.notifications == null)
			{
				this.notifications = base.canvasManager.Notifications as NotificationScreenController;
			}
			return this.notifications.singleAlertBox.activeInHierarchy && Time.time <= this.notifications.notificationPushTime + TemplateManager.global.notificationReceiveInputDelay;
		}

		// Token: 0x06004E7B RID: 20091 RVA: 0x0021B853 File Offset: 0x00219A53
		private void OnGameTimeSpeedChanged(GameTimeSpeedChanged e)
		{
			this.UpdateSpeedText();
		}

		// Token: 0x06004E7C RID: 20092 RVA: 0x0021B85B File Offset: 0x00219A5B
		private void OnBlockingPromptUpdated(BlockingPromptUpdated e)
		{
			this.UpdateSpeedText();
		}

		// Token: 0x06004E7D RID: 20093 RVA: 0x0021B863 File Offset: 0x00219A63
		private void OnPromptQueueCleared(PromptQueueCleared e)
		{
			this.UpdateSpeedText();
		}

		// Token: 0x06004E7E RID: 20094 RVA: 0x0021B86C File Offset: 0x00219A6C
		private void OnHabConstructionStatusChanged(HabModuleConstructionStatusChange e)
		{
			if (e.habModule.moduleTemplate == null)
			{
				return;
			}
			if (e.habModule.moduleTemplate.coreModule && e.habModule.constructionCompleted && e.hab.ref_faction == GameControl.control.activePlayer && e.hab.IsStation && e.hab.orbitState.interfaceOrbit && e.hab.orbitState.ref_spaceBody.isEarth)
			{
				this.sellResourcesTutorialController.HoldTutorial(CampaignMilestone.UITutorial_GeneralControlsCanvas_SellResources, false, true);
			}
		}

		// Token: 0x06004E7F RID: 20095 RVA: 0x0021B90A File Offset: 0x00219B0A
		private IEnumerator CheckSellResourcesTutorialStartup()
		{
			yield return new WaitUntil(() => GameControl.loadcycle100);
			yield return new WaitForSeconds(3f);
			if (base.activePlayer.CanSellSpaceResourcesOnEarth)
			{
				this.sellResourcesTutorialController.HoldTutorial(CampaignMilestone.UITutorial_GeneralControlsCanvas_SellResources, false, true);
			}
			yield break;
		}

		// Token: 0x06004E80 RID: 20096 RVA: 0x0021B919 File Offset: 0x00219B19
		private void UpdateSpeed(SpeedSetting speed)
		{
			this.UpdateSpeedText();
		}

		// Token: 0x06004E81 RID: 20097 RVA: 0x0021B924 File Offset: 0x00219B24
		private void UpdateSpeedText()
		{
			SpeedSetting currentSpeedSetting = base.gameTime.CurrentSpeedSetting;
			if (currentSpeedSetting.multiplier == 0f)
			{
				this.speedText.text = currentSpeedSetting.description;
			}
			else
			{
				this.speedText.text = "";
			}
			int num = 1;
			using (IEnumerator<object> enumerator = this.TimePipsList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (GeneralControlsController.<>o__233.<>p__0 == null)
					{
						GeneralControlsController.<>o__233.<>p__0 = CallSite<Func<CallSite, object, PipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PipListItemController), typeof(GeneralControlsController)));
					}
					PipListItemController pipListItemController = GeneralControlsController.<>o__233.<>p__0.Target(GeneralControlsController.<>o__233.<>p__0, enumerator.Current);
					if (currentSpeedSetting.multiplier != 0f)
					{
						if (base.gameTime.currentSpeedIndex < num)
						{
							pipListItemController.SetPipStatus(false, false);
						}
						else
						{
							pipListItemController.SetPipStatus(true, false);
						}
					}
					else if (base.gameTime.lastSpeedIndex < num)
					{
						pipListItemController.SetPipStatus(false, false);
					}
					else
					{
						pipListItemController.SetPipStatus(true, base.gameTime.isBlockedByPrompt);
					}
					num++;
				}
			}
			if (base.gameTime.CurrentSpeedSetting.multiplier == 0f)
			{
				this.PauseButton.SetActive(false);
				this.PlayButton.SetActive(true);
				if (base.gameTime.isBlockedByPrompt)
				{
					this.playButtonComponent.interactable = false;
					this.pauseBlockedImage.gameObject.SetActive(true);
					this.speedText.color = TIUtilities.UIColorIndicatorNegative;
				}
				if (!base.gameTime.isBlockedByPrompt)
				{
					this.playButtonComponent.interactable = true;
					this.pauseBlockedImage.gameObject.SetActive(false);
					this.speedText.color = TIUtilities.UIColorIndicatorNeutral;
					return;
				}
			}
			else
			{
				this.PauseButton.SetActive(true);
				this.PlayButton.SetActive(false);
			}
		}

		// Token: 0x06004E82 RID: 20098 RVA: 0x0021BB0C File Offset: 0x00219D0C
		private string SetSpeedTooltipTrigger()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (TIPromptQueueState.anyBlockingPrompt)
			{
				stringBuilder.AppendLine(TIPromptQueueState.GetBlockingDetailStr());
			}
			if (!TIMissionPhaseState.InMissionPhase())
			{
				TIDateTime nextMissionPhase = TIMissionPhaseState.nextMissionPhase;
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.NextMissionPhase", new object[] { nextMissionPhase.ToCustomDateString() }));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004E83 RID: 20099 RVA: 0x0021BB68 File Offset: 0x00219D68
		public void ToggleFPSWidget()
		{
			if (base.gameObject.GetComponent<TMP_FrameRateCounter>() != null)
			{
				if (base.gameObject.GetComponent<TMP_FrameRateCounter>().enabled)
				{
					base.gameObject.GetComponent<TMP_FrameRateCounter>().Clear();
					base.gameObject.GetComponent<TMP_FrameRateCounter>().enabled = false;
					return;
				}
				if (!base.gameObject.GetComponent<TMP_FrameRateCounter>().enabled)
				{
					base.gameObject.GetComponent<TMP_FrameRateCounter>().enabled = true;
					return;
				}
			}
		}

		// Token: 0x06004E84 RID: 20100 RVA: 0x0021BBE0 File Offset: 0x00219DE0
		public void ToggleMapColorControlPanel()
		{
			if (this.mapColorControlPanel.activeSelf)
			{
				this.mapColorControlPanel.SetActive(false);
				return;
			}
			if (!this.mapColorControlPanel.activeSelf)
			{
				this.mapColorControlPanel.SetActive(true);
			}
		}

		// Token: 0x06004E85 RID: 20101 RVA: 0x0021BC18 File Offset: 0x00219E18
		public void CycleRecolorEarthMap(bool forward = true)
		{
			if (!this.suppressCycleMapModeAudio)
			{
				AudioManager.PlayOneShot(forward ? "event:/SFX/UI_SFX/trig_SFX_CycleForward" : "event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			}
			Dictionary<MapColorationStyle, Action> dictionary = new Dictionary<MapColorationStyle, Action>();
			dictionary[MapColorationStyle.byNation] = new Action(this.SetColorMapByNation);
			dictionary[MapColorationStyle.byPopulation] = new Action(this.SetColorMapByPopulation);
			dictionary[MapColorationStyle.byInvestmentPoints] = new Action(this.SetColorMapByInvestmentPoints);
			dictionary[MapColorationStyle.byPerCapitaGDP] = new Action(this.SetColorMapByPerCapitaGDP);
			dictionary[MapColorationStyle.byControlPoints] = new Action(this.SetColorMapByControlPoints);
			dictionary[MapColorationStyle.byMilitaryTechLevel] = new Action(this.SetColorMapByMilitaryTechLevel);
			dictionary[MapColorationStyle.byBoostIncome] = new Action(this.SetColorMapByBoostIncome);
			dictionary[MapColorationStyle.byUnrest] = new Action(this.SetColorMapByUnrest);
			dictionary[MapColorationStyle.byDemocracy] = new Action(this.SetColorMapByDemocracy);
			dictionary[MapColorationStyle.bySustainability] = new Action(this.SetColorMapBySustainability);
			dictionary[MapColorationStyle.byXenoformingLevel] = new Action(this.SetColorMapByXenoformingLevel);
			dictionary[MapColorationStyle.byFactionPopularity] = new Action(this.SetColorMapByFactionPopularity);
			dictionary[MapColorationStyle.byExecutiveFaction] = new Action(this.SetColorMapByExecutiveFaction);
			dictionary[MapColorationStyle.byTerrain] = new Action(this.SetColorMapByTerrain);
			dictionary[MapColorationStyle.byIsFederatedNation] = new Action(this.SetColorMapByIsFederatedNation);
			dictionary[MapColorationStyle.bySelectedNationAlliances] = new Action(this.SetColorMapBySelectedNationAlliances);
			dictionary[MapColorationStyle.bySelectedNationClaims] = new Action(this.SetColorMapBySelectedNationClaims);
			dictionary[MapColorationStyle.bySelectedNationFederation] = new Action(this.SetColorMapBySelectedNationFederation);
			dictionary[MapColorationStyle.bySelectedNationCanJoinFederation] = new Action(this.SetColorMapBySelectedNationCanJoinFederation);
			List<MapColorationStyle> list = dictionary.Keys.ToList<MapColorationStyle>();
			int num = list.IndexOf(GeneralControlsController.mapColorationStyle);
			if (forward)
			{
				num++;
				if (num >= list.Count)
				{
					num = 0;
				}
				if (list[num] == MapColorationStyle.byXenoformingLevel && !GameControl.control.activePlayer.MilestoneCompleted(CampaignMilestone.DetectXenoforming))
				{
					num++;
					if (num >= list.Count)
					{
						num = 0;
					}
				}
				if ((list[num] == MapColorationStyle.bySelectedNationAlliances || list[num] == MapColorationStyle.bySelectedNationClaims || list[num] == MapColorationStyle.bySelectedNationFederation || list[num] == MapColorationStyle.bySelectedNationCanJoinFederation) && (GeneralControlsController.UIOtherSelectedState == null || !GeneralControlsController.UIOtherSelectedState.isRegionState))
				{
					num += 4;
					if (num >= list.Count)
					{
						num = 0;
					}
				}
			}
			else
			{
				num--;
				if (num < 0)
				{
					num = list.Count - 1;
				}
				if (list[num] == MapColorationStyle.byXenoformingLevel && !GameControl.control.activePlayer.MilestoneCompleted(CampaignMilestone.DetectXenoforming))
				{
					num--;
					if (num < 0)
					{
						num = list.Count - 1;
					}
				}
				if ((list[num] == MapColorationStyle.bySelectedNationAlliances || list[num] == MapColorationStyle.bySelectedNationClaims || list[num] == MapColorationStyle.bySelectedNationFederation || list[num] == MapColorationStyle.bySelectedNationCanJoinFederation) && (GeneralControlsController.UIOtherSelectedState == null || !GeneralControlsController.UIOtherSelectedState.isRegionState))
				{
					num -= 4;
					if (num < 0)
					{
						num = list.Count - 1;
					}
				}
			}
			dictionary[list[num]]();
			base.activePlayer.mapColorationStyle = list[num];
			if (GeneralControlsController.IsMapColorationStyleNationMapMode(base.activePlayer.mapColorationStyle))
			{
				this.MapModeFlagObject.SetActive(true);
				this.MapModeEarthObject.SetActive(false);
				TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
				this.SetSelectedNationFlag((uiotherSelectedState != null) ? uiotherSelectedState.ref_nation : null);
			}
			else
			{
				this.MapModeEarthObject.SetActive(true);
				this.MapModeFlagObject.SetActive(false);
			}
			GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
		}

		// Token: 0x06004E86 RID: 20102 RVA: 0x0021BFAC File Offset: 0x0021A1AC
		private void RecolorEarthMap(MapColorationStyle colorMode)
		{
			switch (colorMode)
			{
			case MapColorationStyle.byNation:
				this.SetColorMapByNation();
				break;
			case MapColorationStyle.byTerrain:
				this.SetColorMapByTerrain();
				break;
			case MapColorationStyle.byExecutiveFaction:
				this.SetColorMapByExecutiveFaction();
				break;
			case MapColorationStyle.byFactionPopularity:
				this.SetColorMapByFactionPopularity();
				break;
			case MapColorationStyle.byPopulation:
				this.SetColorMapByPopulation();
				break;
			case MapColorationStyle.byInvestmentPoints:
				this.SetColorMapByInvestmentPoints();
				break;
			case MapColorationStyle.byPerCapitaGDP:
				this.SetColorMapByPerCapitaGDP();
				break;
			case MapColorationStyle.byControlPoints:
				this.SetColorMapByControlPoints();
				break;
			case MapColorationStyle.byMilitaryTechLevel:
				this.SetColorMapByMilitaryTechLevel();
				break;
			case MapColorationStyle.byBoostIncome:
				this.SetColorMapByBoostIncome();
				break;
			case MapColorationStyle.byUnrest:
				this.SetColorMapByUnrest();
				break;
			case MapColorationStyle.byDemocracy:
				this.SetColorMapByDemocracy();
				break;
			case MapColorationStyle.bySustainability:
				this.SetColorMapBySustainability();
				break;
			case MapColorationStyle.byXenoformingLevel:
				this.SetColorMapByXenoformingLevel();
				break;
			case MapColorationStyle.byIsFederatedNation:
				this.SetColorMapByIsFederatedNation();
				break;
			case MapColorationStyle.bySelectedNationAlliances:
				this.SetColorMapBySelectedNationAlliances();
				break;
			case MapColorationStyle.bySelectedNationClaims:
				this.SetColorMapBySelectedNationClaims();
				break;
			case MapColorationStyle.bySelectedNationFederation:
				this.SetColorMapBySelectedNationFederation();
				break;
			case MapColorationStyle.bySelectedNationCanJoinFederation:
				this.SetColorMapBySelectedNationCanJoinFederation();
				break;
			}
			base.activePlayer.mapColorationStyle = GeneralControlsController.mapColorationStyle;
		}

		// Token: 0x06004E87 RID: 20103 RVA: 0x0021C0BC File Offset: 0x0021A2BC
		public void OnDropdownChangedMapColorMode(int mapMode)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			if (!base.activePlayer.MilestoneCompleted(CampaignMilestone.DetectXenoforming) && mapMode > 12)
			{
				mapMode++;
			}
			this.RecolorEarthMap((MapColorationStyle)mapMode);
			TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
			this.SetSelectedNationFlag((uiotherSelectedState != null) ? uiotherSelectedState.ref_nation : null);
			GameControl.control.viewMgr.earthObject.GetComponent<SpaceObjectController>().mapController.ResetMapColors();
		}

		// Token: 0x06004E88 RID: 20104 RVA: 0x0021C12A File Offset: 0x0021A32A
		private void UpdateMapDropDownValue(int mapMode)
		{
			if (!base.activePlayer.MilestoneCompleted(CampaignMilestone.DetectXenoforming) && mapMode > 12)
			{
				mapMode--;
			}
			this.mapModeDropdown.SetValueWithoutNotify(mapMode);
		}

		// Token: 0x06004E89 RID: 20105 RVA: 0x0021C151 File Offset: 0x0021A351
		public void SetColorMapByNation()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.Nations"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byNation;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E8A RID: 20106 RVA: 0x0021C179 File Offset: 0x0021A379
		public void SetColorMapByTerrain()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.Terrain"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byTerrain;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E8B RID: 20107 RVA: 0x0021C1A1 File Offset: 0x0021A3A1
		public void SetColorMapByExecutiveFaction()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.FactionExecutive"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byExecutiveFaction;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E8C RID: 20108 RVA: 0x0021C1C9 File Offset: 0x0021A3C9
		public void SetColorMapByFactionPopularity()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.FactionPopularity"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byFactionPopularity;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E8D RID: 20109 RVA: 0x0021C1F1 File Offset: 0x0021A3F1
		public void SetColorMapByPopulation()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.Population"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byPopulation;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E8E RID: 20110 RVA: 0x0021C219 File Offset: 0x0021A419
		public void SetColorMapByInvestmentPoints()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.InvestmentPoints"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byInvestmentPoints;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E8F RID: 20111 RVA: 0x0021C241 File Offset: 0x0021A441
		public void SetColorMapByPerCapitaGDP()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.PerCapitaGDP"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byPerCapitaGDP;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E90 RID: 20112 RVA: 0x0021C269 File Offset: 0x0021A469
		public void SetColorMapByControlPoints()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.ControlPoints"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byControlPoints;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E91 RID: 20113 RVA: 0x0021C291 File Offset: 0x0021A491
		public void SetColorMapByMilitaryTechLevel()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.MilitaryTechLevel"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byMilitaryTechLevel;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x0021C2B9 File Offset: 0x0021A4B9
		public void SetColorMapByBoostIncome()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.BoostIncome"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byBoostIncome;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E93 RID: 20115 RVA: 0x0021C2E2 File Offset: 0x0021A4E2
		public void SetColorMapByUnrest()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.Unrest"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byUnrest;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E94 RID: 20116 RVA: 0x0021C30B File Offset: 0x0021A50B
		public void SetColorMapByDemocracy()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.Democracy"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byDemocracy;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E95 RID: 20117 RVA: 0x0021C334 File Offset: 0x0021A534
		public void SetColorMapBySustainability()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.Sustainability"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.bySustainability;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E96 RID: 20118 RVA: 0x0021C35D File Offset: 0x0021A55D
		public void SetColorMapByXenoformingLevel()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.XenoformingLevel"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byXenoformingLevel;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E97 RID: 20119 RVA: 0x0021C386 File Offset: 0x0021A586
		public void SetColorMapByIsFederatedNation()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.IsFederatedNation"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.byIsFederatedNation;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E98 RID: 20120 RVA: 0x0021C3AF File Offset: 0x0021A5AF
		public void SetColorMapBySelectedNationAlliances()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.SelectedNationAlliances"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.bySelectedNationAlliances;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E99 RID: 20121 RVA: 0x0021C3D8 File Offset: 0x0021A5D8
		public void SetColorMapBySelectedNationClaims()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.SelectedNationClaims"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.bySelectedNationClaims;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E9A RID: 20122 RVA: 0x0021C401 File Offset: 0x0021A601
		public void SetColorMapBySelectedNationFederation()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.SelectedNationFederation"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.bySelectedNationFederation;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E9B RID: 20123 RVA: 0x0021C42A File Offset: 0x0021A62A
		public void SetColorMapBySelectedNationCanJoinFederation()
		{
			this.mapColorDescText.SetText(Loc.T("UI.GeneralControls.MapMode.SelectedNationCanJoinFederation"));
			GeneralControlsController.mapColorationStyle = MapColorationStyle.bySelectedNationCanJoinFederation;
			this.UpdateMapDropDownValue((int)GeneralControlsController.mapColorationStyle);
		}

		// Token: 0x06004E9C RID: 20124 RVA: 0x0021C454 File Offset: 0x0021A654
		public void SetSelectedNationFlag(TINationState nation)
		{
			if (nation != null && GeneralControlsController.IsMapColorationStyleNationMapMode(GeneralControlsController.mapColorationStyle))
			{
				this.MapModeFlagSprite.sprite = nation.flag;
				this.MapModeFlagObject.SetActive(true);
				this.MapModeEarthObject.SetActive(false);
				return;
			}
			this.MapModeFlagObject.SetActive(false);
			this.MapModeEarthObject.SetActive(true);
		}

		// Token: 0x06004E9D RID: 20125 RVA: 0x0021C4B8 File Offset: 0x0021A6B8
		private void MapViewChanged(MapActivationChangedEvent e)
		{
			this.ToggleMapColorControlPanel();
			if (!e.active && !GeneralControlsController.UIPlayerInTargetingMode && !TIGlobalValuesState.isSpaceCombatEnabled)
			{
				TIGameState uiselectedAssetState = GeneralControlsController.UISelectedAssetState;
				if (uiselectedAssetState == null || !uiselectedAssetState.isSpaceObjectState)
				{
					TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
					if (uiotherSelectedState == null || !uiotherSelectedState.isSpaceObjectState)
					{
						InfoPanel activeInfoPanel = base.canvasManager.GetActiveInfoPanel();
						if (activeInfoPanel <= InfoPanel.NationDetail)
						{
							if (activeInfoPanel != InfoPanel.None)
							{
								if (activeInfoPanel != InfoPanel.NationDetail)
								{
									return;
								}
								if ((base.canvasManager.NationInfo as NationInfoController).nation.ref_spaceBody.isEarth)
								{
									TIUtilities.GotoGameState(GameStateManager.Earth(), false, true, !TIMissionPhaseState.InMissionPhase(), false, true, -1f);
									return;
								}
								return;
							}
						}
						else if (activeInfoPanel != InfoPanel.CouncilorDetail)
						{
							if (activeInfoPanel != InfoPanel.EarthMapObjectDetail)
							{
								return;
							}
						}
						else
						{
							if ((base.canvasManager.CouncilorMissionController as CouncilorMissionCanvasController).enemyCouncilor.OnEarth)
							{
								TIUtilities.GotoGameState(GameStateManager.Earth(), false, true, !TIMissionPhaseState.InMissionPhase(), false, true, -1f);
								return;
							}
							return;
						}
						SpaceObjectSelection existingManager = World.Active.GetExistingManager<SpaceObjectSelection>();
						if (!existingManager.HasSelection || existingManager.spaceObjectStateSelected.isEarth)
						{
							TIUtilities.GotoGameState(GameStateManager.Earth(), false, true, !TIMissionPhaseState.InMissionPhase(), false, true, -1f);
							return;
						}
					}
				}
			}
		}

		// Token: 0x06004E9E RID: 20126 RVA: 0x0021C5F5 File Offset: 0x0021A7F5
		public void ToggleOrbitTrails()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			GameControl.solarSystem.ToggleOrbitTrails();
		}

		// Token: 0x06004E9F RID: 20127 RVA: 0x0021C60D File Offset: 0x0021A80D
		public void ToggleDistantSymbols()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			GameControl.solarSystem.ToggleDistantSymbols();
		}

		// Token: 0x06004EA0 RID: 20128 RVA: 0x0021C625 File Offset: 0x0021A825
		public void ToggleProspectData()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			GameControl.solarSystem.ToggleProspectData();
		}

		// Token: 0x06004EA1 RID: 20129 RVA: 0x0021C63D File Offset: 0x0021A83D
		public void ToggleShowAllColonizedNames()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			GameControl.solarSystem.ToggleShowAllColonizedBodyNames();
		}

		// Token: 0x06004EA2 RID: 20130 RVA: 0x0021C655 File Offset: 0x0021A855
		public void OnClickResources()
		{
			if (!this.resourceSalePanel.activeInHierarchy && base.activePlayer.CanSellSpaceResourcesOnEarth)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
				this.ShowResourcesPanel();
			}
		}

		// Token: 0x06004EA3 RID: 20131 RVA: 0x0021C683 File Offset: 0x0021A883
		private bool IsButtonClickable(Button button)
		{
			return button.gameObject.activeInHierarchy && button.enabled && button.interactable && button.GetComponentInParent<Canvas>().enabled;
		}

		// Token: 0x06004EA4 RID: 20132 RVA: 0x0021C6B0 File Offset: 0x0021A8B0
		public void CheckKeys()
		{
			if (TIInputManager.acceptingInput && !GameControl.handlingException)
			{
				if (this.notifications == null)
				{
					this.notifications = base.canvasManager.Notifications as NotificationScreenController;
				}
				if (Input.GetKeyDown(KeyCode.Escape) && !this.notifications.cinematicObject.activeSelf)
				{
					CodexController.HideCodexPanel();
					if (this.infoScreenOpen)
					{
						base.canvasManager.CloseActiveInfoScreen();
					}
					else if (this.notifications.singleAlertBox.activeInHierarchy && Time.time > this.notifications.notificationPushTime + TemplateManager.global.notificationReceiveInputDelay)
					{
						if (this.IsButtonClickable(this.notifications.closeButton))
						{
							this.notifications.CloseButtonPressed();
						}
						else if (this.IsButtonClickable(this.notifications.okayButton))
						{
							this.notifications.OkayButtonPressed();
						}
					}
					else if (this.resourceSalePanel.activeInHierarchy)
					{
						this.OnCloseSellResourcesPanelClicked();
					}
					else if (this.notifications.IsSummaryPanelOpen())
					{
						this.notifications.CloseSummaryReportPanel();
					}
					else if (base.canvasManager.GetActiveInfoPanel() != InfoPanel.None)
					{
						bool flag = false;
						InfoPanel activeInfoPanel = base.canvasManager.GetActiveInfoPanel();
						if (activeInfoPanel != InfoPanel.NationDetail)
						{
							if (activeInfoPanel - InfoPanel.SpaceBodyDetail > 6)
							{
							}
						}
						else
						{
							flag = (base.canvasManager.NationInfo as NationInfoController).CloseAnySecondaryPanels(null, false);
							TooltipManager.Instance.HideAll();
						}
						if (!flag)
						{
							base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
						}
					}
					else if (base.canvasManager.GetActiveAssetPanel() != AssetPanel.None)
					{
						if (GeneralControlsController.UIPlayerInTargetingMode)
						{
							AssetPanel activeAssetPanel = base.canvasManager.GetActiveAssetPanel();
							if (activeAssetPanel != AssetPanel.MyCouncilor)
							{
								if (activeAssetPanel - AssetPanel.MyArmy <= 1)
								{
									(base.canvasManager.OperationCanvasController as OperationCanvasController).Shutdown();
								}
							}
							else
							{
								(base.canvasManager.CouncilorMissionController as CouncilorMissionCanvasController).OnClickCloseTargetSelectionButton();
							}
						}
						else
						{
							base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
						}
					}
					else
					{
						this.MainMenu();
					}
				}
				if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
				{
					NotificationScreenController notificationScreenController = base.canvasManager.Notifications as NotificationScreenController;
					if (!notificationScreenController.cinematicObject.activeSelf && notificationScreenController.singleAlertBox.activeInHierarchy)
					{
						if (this.IsButtonClickable(notificationScreenController.okayButton))
						{
							notificationScreenController.OkayButtonPressed();
						}
						else if (this.IsButtonClickable(notificationScreenController.closeButton))
						{
							notificationScreenController.CloseButtonPressed();
						}
					}
				}
				if (Input.GetKeyUp(KeyCode.Tab) && !(GeneralControlsController.UITargetingMode is TIMissionTargeting) && !(GeneralControlsController.UITargetingMode is TIOperationTargeting))
				{
					if (TIInputManager.IsShiftKeyDown)
					{
						this.FinderCycleBackward();
					}
					else
					{
						this.FinderCycleForward();
					}
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.Objectives, TIInputManager.KeyPressMode.Down))
				{
					this.Objectives();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.PoliticalEarth, TIInputManager.KeyPressMode.Down))
				{
					this.PoliticalMap();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.SolarSystem, TIInputManager.KeyPressMode.Down))
				{
					this.SolarSystem();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.Councilors, TIInputManager.KeyPressMode.Down))
				{
					this.Councilors();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.Nations, TIInputManager.KeyPressMode.Down))
				{
					this.Nations();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.Habitats, TIInputManager.KeyPressMode.Down))
				{
					this.Habitats();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.Fleets, TIInputManager.KeyPressMode.Down))
				{
					this.Fleets();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.OpenShipDesigner, TIInputManager.KeyPressMode.Down))
				{
					if (FleetsScreenController.CanDesignShips(base.activePlayer, false))
					{
						FleetsScreenController.gotoDesigner = true;
						this.Fleets();
					}
					else
					{
						AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
					}
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.OpenConstructionManager, TIInputManager.KeyPressMode.Down))
				{
					FleetsScreenController.gotoConstructionManager = true;
					this.Fleets();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.Research, TIInputManager.KeyPressMode.Down))
				{
					this.Research();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.Intel, TIInputManager.KeyPressMode.Down))
				{
					this.Intel();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.CycleRecolorEarthMap, TIInputManager.KeyPressMode.Down))
				{
					this.CycleRecolorEarthMap(true);
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.ToggleOrbitTrails, TIInputManager.KeyPressMode.Down))
				{
					this.ToggleOrbitTrails();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.IncreaseSpeed, TIInputManager.KeyPressMode.Up))
				{
					this.IncreaseSpeed();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.DecreaseSpeed, TIInputManager.KeyPressMode.Up))
				{
					this.DecreaseSpeed();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.PauseSpeedNoToggle, TIInputManager.KeyPressMode.Up))
				{
					this.PauseSpeedNoToggle();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.PauseSpeed, TIInputManager.KeyPressMode.Up))
				{
					this.PauseSpeed();
				}
				if (!TIInputManager.receivingInputForNarrativeHotkeys)
				{
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.SetSpeedIndex1, TIInputManager.KeyPressMode.Up))
					{
						this.SetSpeed(1);
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.SetSpeedIndex2, TIInputManager.KeyPressMode.Up))
					{
						this.SetSpeed(2);
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.SetSpeedIndex3, TIInputManager.KeyPressMode.Up))
					{
						this.SetSpeed(3);
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.SetSpeedIndex4, TIInputManager.KeyPressMode.Up))
					{
						this.SetSpeed(4);
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.SetSpeedIndex5, TIInputManager.KeyPressMode.Up))
					{
						this.SetSpeed(5);
					}
					if (TIInputManager.IsHotkeyTriggered(TIInputManager.SetSpeedIndex6, TIInputManager.KeyPressMode.Up))
					{
						this.SetSpeed(6);
					}
				}
				if (Input.GetKeyUp(KeyCode.Alpha1))
				{
					(base.canvasManager.Notifications as NotificationScreenController).OnOptionButtonPressed(0);
				}
				if (Input.GetKeyUp(KeyCode.Alpha2))
				{
					(base.canvasManager.Notifications as NotificationScreenController).OnOptionButtonPressed(1);
				}
				if (Input.GetKeyUp(KeyCode.Alpha3))
				{
					(base.canvasManager.Notifications as NotificationScreenController).OnOptionButtonPressed(2);
				}
				if (Input.GetKeyUp(KeyCode.Alpha4))
				{
					(base.canvasManager.Notifications as NotificationScreenController).OnOptionButtonPressed(3);
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.ToggleExpandNewsFeed, TIInputManager.KeyPressMode.Up))
				{
					(base.canvasManager.Notifications as NotificationScreenController).ToggleExpandedNewsFeed();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.ToggleDistanceSymbols, TIInputManager.KeyPressMode.Up))
				{
					this.ToggleDistantSymbols();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.ToggleProspectData, TIInputManager.KeyPressMode.Up))
				{
					this.ToggleProspectData();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.ToggleShowAllColonizedBodyNames, TIInputManager.KeyPressMode.Up))
				{
					this.ToggleShowAllColonizedNames();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.QuickSave, TIInputManager.KeyPressMode.Down))
				{
					if (!SaveMenuController.SavingIsBlocked())
					{
						GameStateManager.SaveAllGameStates(StartMenuController.quickSaveFilepath, false);
						AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
						this.OnChatButtonClicked();
						base.StartCoroutine(this.SendQuicksaveNotification());
					}
					else
					{
						AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
					}
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.ToggleHelper, TIInputManager.KeyPressMode.Down))
				{
					this.OnFinderButtonSelected();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.toggleFPSWidget, TIInputManager.KeyPressMode.Up))
				{
					this.ToggleFPSWidget();
				}
				if (TIInputManager.IsHotkeyTriggered(TIInputManager.OpenGlobalSearch, TIInputManager.KeyPressMode.Down))
				{
					this.ShowGlobalSearchPanel();
					return;
				}
			}
			else if (Input.GetKeyDown(KeyCode.Escape) && base.canvasManager.OptionsScreen.Visible() && !GameControl.handlingException)
			{
				this.MainMenu();
			}
		}

		// Token: 0x06004EA5 RID: 20133 RVA: 0x0021CCC8 File Offset: 0x0021AEC8
		public void DebugToggleUI()
		{
			if (base.canvasManager.StrategyHud.Visible())
			{
				base.canvasManager.StrategyHud.Hide();
				base.canvasManager.Notifications.Hide();
				return;
			}
			base.canvasManager.StrategyHud.Show();
			base.canvasManager.Notifications.Show();
		}

		// Token: 0x06004EA6 RID: 20134 RVA: 0x0021CD28 File Offset: 0x0021AF28
		private void OnInfoScreenOpened(InfoScreenOpened e)
		{
			this.storedFinderStatus = this.finderCanvas.enabled;
			this.EnableFinderCanvas(false);
			this.DisableTargetingPanel();
			this.infoScreenOpen = true;
			GameControl.eventManager.RemoveListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null);
			GameControl.eventManager.AddListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.OnInfoScreenClosed), null, null, false, false);
		}

		// Token: 0x06004EA7 RID: 20135 RVA: 0x0021CD8C File Offset: 0x0021AF8C
		private void OnInfoScreenClosed(InfoScreenClosed e)
		{
			this.EnableFinderCanvas(this.storedFinderStatus);
			this.infoScreenOpen = false;
			GameControl.eventManager.AddListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null, null, false, false);
			GameControl.eventManager.RemoveListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.OnInfoScreenClosed), null);
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x0021CDDD File Offset: 0x0021AFDD
		private void OnCouncilCompositionChanged(CouncilCompositionChanged e)
		{
			if (e.council == base.activePlayer)
			{
				this.finderDataDirty = true;
				if (this.targetingPanel.enabled)
				{
					this.RefreshTargetingPanel();
				}
			}
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x0021CE0C File Offset: 0x0021B00C
		private void OnCouncilorMissionAssigned(CouncilorMissionAssigned e)
		{
			if (e.councilor.faction == base.activePlayer && this.targetingPanel.enabled)
			{
				this.RefreshTargetingPanel();
			}
		}

		// Token: 0x06004EAA RID: 20138 RVA: 0x0021CE39 File Offset: 0x0021B039
		private void OnArmyAssignedToFaction(ArmyAssignedToFaction e)
		{
			this.finderDataDirty = true;
		}

		// Token: 0x06004EAB RID: 20139 RVA: 0x0021CE42 File Offset: 0x0021B042
		private void OnSectorAssignedToFaction(SectorAssignedToFaction e)
		{
			this.finderDataDirty = true;
		}

		// Token: 0x06004EAC RID: 20140 RVA: 0x0021CE4B File Offset: 0x0021B04B
		private void OnFleetCoreStatusChanged(FleetCoreStatusChange e)
		{
			this.finderDataDirty = true;
		}

		// Token: 0x06004EAD RID: 20141 RVA: 0x0021CE54 File Offset: 0x0021B054
		private void OnMissionOptionsForTargetRequested(MissionOptionsForTargetRequested e)
		{
			GameControl.eventManager.ClearPendingEvents(e, null, Array.Empty<object>());
			if (!(e.target != null))
			{
				this.targetingPanel.enabled = false;
				return;
			}
			TIGameState tigameState = TIUtilities.ObjectToExactLocation(e.target);
			if (tigameState == null)
			{
				Log.Error(e.target.templateName, Array.Empty<object>());
				this.targetingPanel.enabled = false;
				return;
			}
			if (e.target == this.originalTarget)
			{
				if (tigameState.isRegionState && this.targetListForLocation.Count > 0)
				{
					this.GetNextTargetableGameStateInRegion(this.targetListForLocation);
				}
			}
			else
			{
				this.currentTarget = e.target;
				TIGameState tigameState2 = this.currentTarget;
				if (this.originalTarget != null)
				{
					tigameState2 = TIUtilities.ObjectToExactLocation(this.originalTarget);
				}
				this.originalTarget = this.currentTarget;
				if (this.currentTarget.isRegionState)
				{
					this.targetListForLocation = this.GetTargetableGameStatesInRegion(this.currentTarget.ref_region);
				}
				else if (tigameState2 != tigameState && tigameState.isRegionState)
				{
					this.targetListForLocation = this.GetTargetableGameStatesInRegion(tigameState.ref_region);
				}
			}
			this.targetingPanel.enabled = true;
			if (this.targetingPanelMaxItems < 3)
			{
				base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
			}
			this.RefreshTargetingPanel();
		}

		// Token: 0x06004EAE RID: 20142 RVA: 0x0021CFB8 File Offset: 0x0021B1B8
		public void OnFinderButtonSelected()
		{
			this.DisableTargetingPanel();
			if (base.canvasManager.IsShowingInfoScreen())
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenFinder", false, false);
				base.canvasManager.CloseActiveInfoScreen();
				return;
			}
			if (this.finderCanvas.enabled)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseFinder", false, false);
				this.storedFinderStatus = false;
				this.EnableFinderCanvas(false);
			}
			else
			{
				if (this.finderMaxItems < 3)
				{
					base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
				}
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenFinder", false, false);
				this.OpenFinderCanvas();
			}
			TIUtilities.UpdateButtonSpritesPlusMinus(this.finderMinimizeButton, this.finderCanvas.enabled, false);
		}

		// Token: 0x06004EAF RID: 20143 RVA: 0x0021D05C File Offset: 0x0021B25C
		public void RefreshMilestoneUI()
		{
			foreach (TIObjectiveTemplate tiobjectiveTemplate in base.activePlayer.GetObjectivesByTypeAndStatus(ObjectiveType.Tutorial, ObjectiveStatus.Unlocked))
			{
				if (!base.activePlayer.milestones.Contains(base.activePlayer.GetMileStoneFromObjective(tiobjectiveTemplate)) && (tiobjectiveTemplate.isChildObjective || TIObjectiveTemplate.HasChildMilestone(base.activePlayer, tiobjectiveTemplate)))
				{
					this.milestoneText.SetText(new StringBuilder(TemplateManager.global.tutorialInlineSpritePath).Append(tiobjectiveTemplate.displayName(base.activePlayer)).ToString());
					this.milestoneTooltip.SetText("BodyText", new StringBuilder(TemplateManager.global.tutorialInlineSpritePath).Append(tiobjectiveTemplate.milestoneDescription(base.activePlayer)).ToString());
					this.milestonePanel.SetActive(true);
					return;
				}
			}
			this.milestonePanel.SetActive(false);
		}

		// Token: 0x06004EB0 RID: 20144 RVA: 0x0021D16C File Offset: 0x0021B36C
		public void OnMilestoneCompleted(MilestoneComplete e)
		{
			this.RefreshMilestoneUI();
			if (e.milestone == CampaignMilestone.DetectXenoforming)
			{
				this.UpdateMapColorDropDownOptions();
			}
		}

		// Token: 0x06004EB1 RID: 20145 RVA: 0x0021D184 File Offset: 0x0021B384
		public void OnOpenTutorialClicked(int index)
		{
			if (this.isHoldingTutorial && this.heldTutorialItem.Count > index)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
				GeneralControlsController.HeldTutorialItem heldTutorialItem = this.heldTutorialItem[index];
				if (heldTutorialItem == null)
				{
					return;
				}
				UITutorialController uitutorialController = ((heldTutorialItem != null) ? heldTutorialItem.heldTutorialController : null);
				if (uitutorialController == null)
				{
					return;
				}
				heldTutorialItem.heldTutorialController.ShowTutorialTips(heldTutorialItem.heldTutorialMilestone, heldTutorialItem.heldTutorialOverrideMilestone, heldTutorialItem.heldTutorialNextFrame);
				this.ClearHeldTutorial(uitutorialController);
			}
		}

		// Token: 0x06004EB2 RID: 20146 RVA: 0x0021D200 File Offset: 0x0021B400
		public void OnCloseTutorialClicked(int index)
		{
			if (UITutorialController.tutorialMilestone == CampaignMilestone.UITutorial_Intro)
			{
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			if (this.isHoldingTutorial && this.heldTutorialItem.Count > index)
			{
				UITutorialController.SetTutorialMilestone(this.heldTutorialItem[index].heldTutorialMilestone);
				this.heldTutorialItem[index].heldTutorialController.CompleteTutorial(true);
			}
		}

		// Token: 0x06004EB3 RID: 20147 RVA: 0x0021D26C File Offset: 0x0021B46C
		public void HoldUITutorial(UITutorialController controller, CampaignMilestone milestone, bool overrideMilestone, bool nextFrame)
		{
			int num = (((float)Screen.width / (float)Screen.height < 1.75f) ? 2 : 3);
			if (TIPlayerProfileManager.uiScaleSetting > 0)
			{
				num--;
			}
			if (this.heldTutorialItem.Count >= num)
			{
				return;
			}
			using (List<GeneralControlsController.HeldTutorialItem>.Enumerator enumerator = this.heldTutorialItem.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.heldTutorialController == controller)
					{
						return;
					}
				}
			}
			GeneralControlsController.HeldTutorialItem heldTutorialItem = new GeneralControlsController.HeldTutorialItem
			{
				heldTutorialController = controller,
				heldTutorialMilestone = milestone,
				heldTutorialOverrideMilestone = overrideMilestone,
				heldTutorialNextFrame = nextFrame
			};
			this.heldTutorialItem.Add(heldTutorialItem);
			this.isHoldingTutorial = true;
			this.RefreshHeldTutorialTooltips();
		}

		// Token: 0x06004EB4 RID: 20148 RVA: 0x0021D338 File Offset: 0x0021B538
		public void ClearHeldTutorial(UITutorialController controller)
		{
			if (this.heldTutorialItem.Count == 0)
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < this.heldTutorialItem.Count; i++)
			{
				if (this.heldTutorialItem[i].heldTutorialController == controller)
				{
					this.heldTutorialItem.Remove(this.heldTutorialItem[i]);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
			if (this.heldTutorialItem.Count == 0)
			{
				this.isHoldingTutorial = false;
			}
			for (int j = 0; j < this.openTutorialObject.Count; j++)
			{
				if (j > this.heldTutorialItem.Count - 1)
				{
					this.openTutorialObject[j].SetActive(false);
				}
			}
			this.RefreshHeldTutorialTooltips();
		}

		// Token: 0x06004EB5 RID: 20149 RVA: 0x0021D3F8 File Offset: 0x0021B5F8
		private void RefreshHeldTutorialTooltips()
		{
			for (int i = 0; i < this.heldTutorialItem.Count; i++)
			{
				StringBuilder stringBuilder = new StringBuilder(this.heldTutorialItem[i].heldTutorialController.uiTutorialTip[0].tipLOCName).Append("Short");
				this.openTutorialObject[i].GetComponentInChildren<TooltipTrigger>().SetText("BodyText", Loc.T(stringBuilder.ToString()));
				this.tutorialDescriptorText[i].SetText(Loc.T(stringBuilder.ToString()));
				this.openTutorialObject[i].SetActive(true);
			}
		}

		// Token: 0x06004EB6 RID: 20150 RVA: 0x0021D4A8 File Offset: 0x0021B6A8
		public void Tutorial_HighlightIntroOptin()
		{
			GameObject gameObject = null;
			if (this.heldTutorialItem != null && this.heldTutorialItem.Count > 0)
			{
				for (int i = 0; i < this.heldTutorialItem.Count; i++)
				{
					if (this.heldTutorialItem[i].heldTutorialMilestone == CampaignMilestone.UITutorial_GeneralControlsCanvas && this.openTutorialObject[i].activeInHierarchy)
					{
						gameObject = this.openTutorialObject[i];
						break;
					}
				}
			}
			if (gameObject != null)
			{
				RectTransform rectTransform = this.introOptinHighlightDummy.transform as RectTransform;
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

		// Token: 0x06004EB7 RID: 20151 RVA: 0x0021D573 File Offset: 0x0021B773
		public void EnableFinderCanvas(bool setting)
		{
			this.finderCanvas.enabled = setting;
			if (setting)
			{
				this.DisableTargetingPanel();
			}
		}

		// Token: 0x06004EB8 RID: 20152 RVA: 0x0021D58A File Offset: 0x0021B78A
		public void OpenFinderCanvas()
		{
			this.UpdateFinderList();
			this.EnableFinderCanvas(true);
		}

		// Token: 0x06004EB9 RID: 20153 RVA: 0x0021D599 File Offset: 0x0021B799
		private void OnMissionPhaseStart(TimeEventStart e)
		{
			if (TIPlayerProfileManager.missionPhaseReportStartOpen)
			{
				(base.canvasManager.Notifications as NotificationScreenController).ToggleSummaryLogPanel(SummaryCategory.None, false);
			}
			base.StartCoroutine(this.WaitFiveAndCall());
		}

		// Token: 0x06004EBA RID: 20154 RVA: 0x0021D5C6 File Offset: 0x0021B7C6
		private IEnumerator WaitFiveAndCall()
		{
			yield return this.fewSecs;
			this.CouncilorChat();
			yield break;
		}

		// Token: 0x06004EBB RID: 20155 RVA: 0x0021D5D8 File Offset: 0x0021B7D8
		private void OnMissionPhaseComplete(TimeEventComplete e)
		{
			this.DisableTargetingPanel();
			this.missionPhaseReportButtonExpand.SetActive(true);
			this.missionPhaseReportButtonMinimize.SetActive(false);
			(base.canvasManager.Notifications as NotificationScreenController).summaryLogReportObject.SetActive(false);
			if (TIPlayerProfileManager.unpauseAfterMissionAssignment)
			{
				base.StartCoroutine(this.DelayedUnpauseAssignmentPhaseEnd());
			}
			List<TIFactionState.Advice> list = new List<TIFactionState.Advice>
			{
				TIFactionState.Advice.CouncilorTargetedByEnemyMission,
				TIFactionState.Advice.FactionTargetedByEnemyMission
			};
			foreach (TICouncilorState ticouncilorState in base.activePlayer.activeCouncilors)
			{
				TIFactionState.AdviceData adviceData = TIFactionState.GetAdvice(ticouncilorState, 1, new List<TIFactionState.Advice>(list)).FirstOrDefault<TIFactionState.AdviceData>();
				if (!string.IsNullOrEmpty(adviceData.adviceText))
				{
					GameStateManager.NotificationQueue().councilorMessages.Enqueue(new CouncilorMessage(ticouncilorState, adviceData.adviceText));
					if (adviceData.adviceType == TIFactionState.Advice.FactionTargetedByEnemyMission)
					{
						list.Remove(adviceData.adviceType);
					}
				}
			}
		}

		// Token: 0x06004EBC RID: 20156 RVA: 0x0021D6DC File Offset: 0x0021B8DC
		public void OnClickToggleMissionPhaseReport()
		{
			(base.canvasManager.Notifications as NotificationScreenController).ToggleSummaryLogPanel(SummaryCategory.None, true);
		}

		// Token: 0x06004EBD RID: 20157 RVA: 0x0021D6F8 File Offset: 0x0021B8F8
		public void SetSummaryLogReportButton()
		{
			if ((base.canvasManager.Notifications as NotificationScreenController).summaryLogReportObject.activeSelf)
			{
				this.missionPhaseReportButtonExpand.SetActive(false);
				this.missionPhaseReportButtonMinimize.SetActive(true);
				return;
			}
			this.missionPhaseReportButtonExpand.SetActive(true);
			this.missionPhaseReportButtonMinimize.SetActive(false);
		}

		// Token: 0x06004EBE RID: 20158 RVA: 0x0021D752 File Offset: 0x0021B952
		private void OnSellSpaceResourcesRequested(SellSpaceResourcesRequested e)
		{
			this.ShowResourcesPanel();
		}

		// Token: 0x06004EBF RID: 20159 RVA: 0x0021D75A File Offset: 0x0021B95A
		private void UpdateResourceData(FactionResourcesUpdated e)
		{
			this.UpdateResourceData();
			if (this.resourceSalePanel.activeInHierarchy)
			{
				this.ResetResourcesPanel();
			}
		}

		// Token: 0x06004EC0 RID: 20160 RVA: 0x0021D775 File Offset: 0x0021B975
		private void UpdateResourceData(HabModuleConstructionStatusChange e)
		{
			this.UpdateResourceData();
		}

		// Token: 0x06004EC1 RID: 20161 RVA: 0x0021D77D File Offset: 0x0021B97D
		private void UpdateResourceData(ShipConstructionCompleted e)
		{
			this.UpdateResourceData();
		}

		// Token: 0x06004EC2 RID: 20162 RVA: 0x0021D785 File Offset: 0x0021B985
		private void UpdateResourceData()
		{
			this.resourcesDataDirty = true;
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06004EC3 RID: 20163 RVA: 0x0021D78E File Offset: 0x0021B98E
		private int finderMaxItems
		{
			get
			{
				return (int)(this.finderMaxHeight - 6f) / 29;
			}
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06004EC4 RID: 20164 RVA: 0x0021D7A0 File Offset: 0x0021B9A0
		private int targetingPanelMaxItems
		{
			get
			{
				return (int)(this.finderMaxHeight - 80f) / 50;
			}
		}

		// Token: 0x06004EC5 RID: 20165 RVA: 0x0021D7B4 File Offset: 0x0021B9B4
		public void OnAssetPanelOpened(MyAssetPanelOpened e)
		{
			float height_px = e.height_px;
			this.finderMaxHeight = 845f - height_px - 10f - (float)((TIUtilities.GetScreenRatio() > 2.3f) ? 90 : 0);
			if (TIPlayerProfileManager.uiScaleSetting > 0)
			{
				this.finderMaxHeight *= this.finderLargeUIScaleHeightFactor;
			}
			if (this.finderMaxHeight < 200f)
			{
				this.storedFinderStatus = this.finderCanvas.enabled;
				this.frameCheckedStoredFinderStatus = TIFrameCounter.FrameCount;
				this.EnableFinderCanvas(false);
				this.DisableTargetingPanel();
				return;
			}
			if (this.finderCanvas.enabled || this.storedFinderStatus)
			{
				this.UpdateFinderList();
				return;
			}
			if (this.targetingPanel.enabled)
			{
				this.RefreshTargetingPanel();
			}
		}

		// Token: 0x06004EC6 RID: 20166 RVA: 0x0021D870 File Offset: 0x0021BA70
		public void OnAssetPanelClosed(MyAssetPanelEntirelyClosed e)
		{
			this.finderMaxHeight = 845f - (float)((TIUtilities.GetScreenRatio() > 2.3f) ? 90 : 0);
			if (TIPlayerProfileManager.uiScaleSetting > 0)
			{
				this.finderMaxHeight *= this.finderLargeUIScaleHeightFactor;
			}
			if (this.targetingPanel.enabled)
			{
				this.RefreshTargetingPanel();
				return;
			}
			if (this.finderCanvas.enabled)
			{
				this.UpdateFinderList();
				return;
			}
			if (this.storedFinderStatus && !this.infoScreenOpen)
			{
				this.OpenFinderCanvas();
				this.storedFinderStatus = false;
			}
		}

		// Token: 0x06004EC7 RID: 20167 RVA: 0x0021D8FC File Offset: 0x0021BAFC
		public void OnAssetPanelResized(MyActiveAssetPanelResized e)
		{
			this.finderMaxHeight = 845f - e.height_px - 25f - (float)((TIUtilities.GetScreenRatio() > 2.3f) ? 90 : 0);
			if (TIPlayerProfileManager.uiScaleSetting > 0)
			{
				this.finderMaxHeight *= this.finderLargeUIScaleHeightFactor;
			}
			if (this.finderMaxHeight <= 200f)
			{
				if (TIFrameCounter.FrameCount != this.frameCheckedStoredFinderStatus)
				{
					this.storedFinderStatus = this.finderCanvas.enabled;
				}
				this.frameCheckedStoredFinderStatus = TIFrameCounter.FrameCount;
				this.EnableFinderCanvas(false);
				this.DisableTargetingPanel();
				return;
			}
			if (this.storedFinderStatus)
			{
				this.finderCanvas.enabled = true;
			}
			if (this.finderCanvas.enabled)
			{
				this.UpdateFinderList();
				return;
			}
			if (this.targetingPanel.enabled)
			{
				this.RefreshTargetingPanel();
			}
		}

		// Token: 0x06004EC8 RID: 20168 RVA: 0x0021D9D0 File Offset: 0x0021BBD0
		private void OnGameStateArchived(GameStateArchived e)
		{
			if (e.gameState == GeneralControlsController.UISelectedAssetState)
			{
				GeneralControlsController.SetUISelectedAssetState(null);
			}
			else if (e.gameState == GeneralControlsController.UIOtherSelectedState)
			{
				GeneralControlsController.SetUIOtherSelectedState(null);
			}
			if ((e.gameState.isArmyState || e.gameState.isCouncilorState || e.gameState.isHabState || e.gameState.isSpaceFleetState) && e.gameState.ref_faction == base.activePlayer)
			{
				this.UpdateFinderList();
			}
		}

		// Token: 0x06004EC9 RID: 20169 RVA: 0x0021DA61 File Offset: 0x0021BC61
		public static bool IsCurrentlySelectedGameState(TIGameState state)
		{
			return state != null && (GeneralControlsController.UISelectedAssetState == state || GeneralControlsController.UIOtherSelectedState == state || GeneralControlsController.UITargetedState == state);
		}

		// Token: 0x06004ECA RID: 20170 RVA: 0x0021DA95 File Offset: 0x0021BC95
		public void OnGameStateNameChanged(GameStateNameChanged e)
		{
			this.UpdateFinderList();
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06004ECB RID: 20171 RVA: 0x0021DAA0 File Offset: 0x0021BCA0
		private bool ChatAnimatorIsPlaying
		{
			get
			{
				return !this.councilorChatAnimator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Idle");
			}
		}

		// Token: 0x06004ECC RID: 20172 RVA: 0x0021DACC File Offset: 0x0021BCCC
		private void CouncilorChat()
		{
			if (this.notificationQueue.councilorMessages.Count > 0 && !this.ChatAnimatorIsPlaying && !base.canvasManager.IsShowingInfoScreen() && GameStateManager.NotificationQueue() != null)
			{
				CouncilorMessage nextCouncilorMessage = TINotificationQueueState.GetNextCouncilorMessage();
				TIGameState speaker = nextCouncilorMessage.speaker;
				if (speaker != null && speaker.isCouncilorState)
				{
					TICouncilorState ref_councilor = nextCouncilorMessage.speaker.ref_councilor;
					if (ref_councilor == null || !ref_councilor.active)
					{
						return;
					}
					string text = TINotificationQueueState.councilorGUIIconPath(nextCouncilorMessage.speaker.ref_councilor);
					GameControl.assetLoader.LoadAssetForImageAssignment(text, this.councilorChatImage);
				}
				else
				{
					TIGameState speaker2 = nextCouncilorMessage.speaker;
					if (speaker2 == null || !speaker2.isFactionState)
					{
						return;
					}
					this.councilorChatImage.sprite = nextCouncilorMessage.speaker.ref_faction.leaderIcon;
				}
				this.councilorChatText.SetText(nextCouncilorMessage.message);
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_IncomingChatMessage", false, false);
				this.councilorChatAnimator.SetTrigger("Slide");
			}
		}

		// Token: 0x06004ECD RID: 20173 RVA: 0x0021DBD1 File Offset: 0x0021BDD1
		public void OnChatButtonClicked()
		{
			if (this.ChatAnimatorIsPlaying)
			{
				this.councilorChatAnimator.SetTrigger("CloseNow");
			}
		}

		// Token: 0x06004ECE RID: 20174 RVA: 0x0021DBEB File Offset: 0x0021BDEB
		private IEnumerator SendQuicksaveNotification()
		{
			yield return new WaitForSeconds(1f);
			TINotificationQueueState.AddCouncilorMessage(base.activePlayer, CouncilorChatType.GameQuicksaved, base.activePlayer);
			this.CouncilorChat();
			yield break;
		}

		// Token: 0x06004ECF RID: 20175 RVA: 0x0021DBFC File Offset: 0x0021BDFC
		private string AssembleFivePointReport(TIFactionState faction, FactionResource resourceType, string summaryTooltipPath, string detailTooltipPath, string incomeTooltipPath)
		{
			float currentResourceAmount = faction.GetCurrentResourceAmount(resourceType);
			float dailyIncome = faction.GetDailyIncome(resourceType, false, false);
			string resourceString = TIUtilities.GetResourceString(resourceType);
			StringBuilder stringBuilder = new StringBuilder(Loc.T(summaryTooltipPath, new object[] { TIUtilities.FormatSmallNumber(currentResourceAmount, 7, 0, (double)Mathf.Abs(currentResourceAmount) >= 1E-07, false) })).AppendLine();
			if (dailyIncome == 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.NoIncomeTip", new object[] { resourceString }));
			}
			else
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.IncomeTip", new object[] { dailyIncome.ToString("N2") }));
				float dailyIncomeFromHQ = faction.GetDailyIncomeFromHQ(resourceType);
				float dailyIncomeFromCouncilors = faction.GetDailyIncomeFromCouncilors(resourceType);
				float dailyIncomeFromNations = faction.GetDailyIncomeFromNations(resourceType, false);
				float dailyIncomeFromHabs = faction.GetDailyIncomeFromHabs(resourceType);
				float negativeDailyIncomeFromUnassignedOrgs = faction.GetNegativeDailyIncomeFromUnassignedOrgs(resourceType);
				if (dailyIncomeFromHQ != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.BaseIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromHQ, 7, 0, (double)dailyIncomeFromHQ >= 0.001, false) }));
				}
				if (dailyIncomeFromCouncilors != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.CouncilIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromCouncilors, 7, 0, (double)dailyIncomeFromCouncilors >= 0.001, false) }));
				}
				if (dailyIncomeFromNations != 0f)
				{
					if (resourceType == FactionResource.Influence)
					{
						stringBuilder.AppendLine(Loc.T("UI.GeneralControls.NationInfluenceIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromNations, 7, 0, (double)dailyIncomeFromNations >= 0.001, false) }));
						float num = -base.activePlayer.GetAnnualControlPointMaintenanceCost() / 365.2422f;
						if (num < 0f)
						{
							stringBuilder.AppendLine(Loc.T("UI.GeneralControls.InfluenceCPCost", new object[] { TIUtilities.FormatSmallNumber(num, 7, 0, true, false) }));
						}
					}
					else
					{
						stringBuilder.AppendLine(Loc.T("UI.GeneralControls.NationIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromNations, 7, 0, (double)dailyIncomeFromNations >= 0.001, false) }));
					}
				}
				if (dailyIncomeFromHabs != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.HabIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromHabs, 7, 0, (double)dailyIncomeFromHabs >= 0.001, false) }));
				}
				if (negativeDailyIncomeFromUnassignedOrgs != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.UnassignedOrgIncomeTip", new object[] { TIUtilities.FormatSmallNumber(negativeDailyIncomeFromUnassignedOrgs, 7, 0, (double)negativeDailyIncomeFromUnassignedOrgs >= 0.001, false) }));
				}
				if (TISpaceShipState.relevantIncomeResources.Contains(resourceType))
				{
					float dailyNetIncomeFromShips = faction.GetDailyNetIncomeFromShips(resourceType);
					if (dailyNetIncomeFromShips != 0f)
					{
						stringBuilder.AppendLine(Loc.T("UI.GeneralControls.ShipIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyNetIncomeFromShips, 7, 0, (double)dailyNetIncomeFromShips >= 0.001, false) }));
					}
				}
				if (resourceType == FactionResource.Money)
				{
					float dailyIncomeFromExcessMissionControl = faction.GetDailyIncomeFromExcessMissionControl(resourceType);
					if (dailyIncomeFromExcessMissionControl != 0f)
					{
						stringBuilder.AppendLine(Loc.T("UI.GeneralControls.ExcessMissionControlTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromExcessMissionControl, 7, 0, true, false) }));
					}
					if (faction.lastWeeksSpoils > 0f)
					{
						stringBuilder.AppendLine().AppendLine(Loc.T("UI.GeneralControls.Spoils", new object[] { TIUtilities.FormatSmallNumber(faction.recentDailySpoilsIncome, 7, 0, true, false) }));
					}
				}
				float monthlyIncome = faction.GetMonthlyIncome(resourceType, false, false);
				float yearlyIncome = faction.GetYearlyIncome(resourceType, false, false, false);
				stringBuilder.AppendLine(TIUtilities.separator).AppendLine(Loc.T("UI.GeneralControls.Monthly", new object[]
				{
					TIUtilities.FormatSmallNumber(monthlyIncome, 7, 0, (double)monthlyIncome >= 1E-06, false),
					TIUtilities.InlineResourceStr(resourceType)
				})).AppendLine(Loc.T("UI.GeneralControls.Annual", new object[]
				{
					TIUtilities.FormatSmallNumber(yearlyIncome, 7, 0, (double)yearlyIncome >= 1E-06, false),
					TIUtilities.InlineResourceStr(resourceType)
				}));
			}
			stringBuilder.AppendLine(TIUtilities.separator);
			stringBuilder.Append(Loc.T(detailTooltipPath));
			if (incomeTooltipPath != string.Empty)
			{
				stringBuilder.Append(" ").Append(Loc.T(incomeTooltipPath)).AppendLine();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004ED0 RID: 20176 RVA: 0x0021E03C File Offset: 0x0021C23C
		private string AssembleResearchReport(TIFactionState faction)
		{
			float dailyIncome = faction.GetDailyIncome(FactionResource.Research, false, false);
			StringBuilder stringBuilder = new StringBuilder();
			if (dailyIncome == 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.NoResearchIncomeTip", new object[] { TIUtilities.GetResourceString(FactionResource.Research) }));
			}
			else
			{
				float num = dailyIncome * faction.BonusPctFromDistribution;
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.ResearchIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncome + num, 7, 0, true, false) }));
				float dailyIncomeFromHQ = faction.GetDailyIncomeFromHQ(FactionResource.Research);
				float dailyIncomeFromCouncilors = faction.GetDailyIncomeFromCouncilors(FactionResource.Research);
				float dailyIncomeFromNations = faction.GetDailyIncomeFromNations(FactionResource.Research, true);
				float dailyIncomeFromHabs = faction.GetDailyIncomeFromHabs(FactionResource.Research);
				float dailyIncomeFromExcessMissionControl = faction.GetDailyIncomeFromExcessMissionControl(FactionResource.Research);
				if (dailyIncomeFromHQ != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.BaseIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromHQ, 7, 0, true, false) }));
				}
				if (dailyIncomeFromCouncilors != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.CouncilIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromCouncilors, 7, 0, true, false) }));
				}
				if (dailyIncomeFromNations != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.NationIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromNations, 7, 0, true, false) }));
				}
				if (dailyIncomeFromHabs != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.HabIncomeTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromHabs, 7, 0, true, false) }));
				}
				if (dailyIncomeFromExcessMissionControl != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.ExcessMissionControlTip", new object[] { TIUtilities.FormatSmallNumber(dailyIncomeFromExcessMissionControl, 7, 0, true, false) }));
				}
				if (num != 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.TechDistributionBonus", new object[]
					{
						TIUtilities.FormatSmallNumber(num, 7, 0, true, false),
						faction.ContributingToSlots(faction.OrgProjectAllowed(), faction.HabProjectAllowed()).ToString()
					}));
				}
				stringBuilder.AppendLine(TIUtilities.separator).AppendLine(Loc.T("UI.GeneralControls.Monthly", new object[]
				{
					TIUtilities.FormatBigOrSmallNumber(faction.GetMonthlyIncome(FactionResource.Research, false, false) * (1f + faction.BonusPctFromDistribution), 1, 7, 0, false, false),
					TemplateManager.global.researchInlineSpritePath
				})).AppendLine(Loc.T("UI.GeneralControls.Annual", new object[]
				{
					TIUtilities.FormatBigOrSmallNumber(faction.GetYearlyIncome(FactionResource.Research, false, false, false) * (1f + faction.BonusPctFromDistribution), 1, 7, 0, false, false),
					TemplateManager.global.researchInlineSpritePath
				}));
				stringBuilder.AppendLine(TIUtilities.separator).AppendLine(Loc.T("UI.GeneralControls.ResearchDetail"));
			}
			StringBuilder stringBuilder2 = new StringBuilder(Loc.T("UI.GeneralControls.ResearchBonusesTip")).AppendLine();
			bool flag = false;
			foreach (TechCategory techCategory in Enums.TechCategories)
			{
				float num2 = faction.SumCategoryModifiers(techCategory);
				if (num2 != 0f)
				{
					flag = true;
					stringBuilder2.AppendLine(Loc.T("UI.GeneralControls.ResearchBonusesListItem", new object[]
					{
						TIGenericTechTemplate.GetTechCategoryString(techCategory),
						num2.ToPercent("P0")
					}));
				}
			}
			if (flag)
			{
				stringBuilder.Append(stringBuilder2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004ED1 RID: 20177 RVA: 0x0021E358 File Offset: 0x0021C558
		private string AssembleMissionControlReport(TIFactionState faction)
		{
			float num = (float)faction.GetMaxMissionControl();
			float num2 = (float)(faction.GetMissionControlRequirementFromShips() + faction.GetMissionControlFromRefits());
			float num3 = (float)faction.GetMissionControlRequirementFromHabs(false);
			float num4 = (float)faction.GetMissionControlRequirementFromMineNetwork(-1);
			float num5 = num2 + num3;
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.GeneralControls.MissionControlTip", new object[]
			{
				num.ToString("N0"),
				num5.ToString()
			})).AppendLine();
			float yearlyIncomeFromHQ = faction.GetYearlyIncomeFromHQ(FactionResource.MissionControl);
			float num6 = (float)faction.GetMissionControlFromCouncilors();
			float num7 = (float)faction.GetMissionControlFromNations();
			float num8 = (float)faction.GetMissionControlContributionFromHabs();
			float num9 = TIEffectsState.SumEffectsModifiers(Context.MissionControlDisruption_PCT, faction, 1f, null);
			if (yearlyIncomeFromHQ != 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.BaseIncomeTip", new object[] { yearlyIncomeFromHQ.ToString("N0") }));
			}
			if (num6 != 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.CouncilIncomeTip", new object[] { num6.ToString("N0") }));
			}
			if (num7 != 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.NationIncomeTip", new object[] { num7.ToString("N0") }));
			}
			if (num8 != 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.HabIncomeTip", new object[] { num8.ToString("N0") }));
			}
			if (num9 != 0f)
			{
				stringBuilder.AppendLine().AppendLine(TIUtilities.RedLine(Loc.T("UI.GeneralControls.MissionControlDisruption", new object[] { Mathf.Abs(num9).ToPercent("P0") }))).AppendLine();
			}
			if (num5 > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.MissionControlBreakdown"));
				if (num2 > 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.ShipCostTip", new object[] { num2.ToString("N0") }));
				}
				if (num3 > 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.HabCostTip", new object[] { num3.ToString("N0") }));
				}
				if (num4 > 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.MiningOverage", new object[] { num4.ToString("N0") }));
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.GeneralControls.ManyMinesExtraCost", new object[]
					{
						num4,
						(float)faction.GetMissionControlRequirementFromNextMine(null) + num4,
						faction.SafeMineNextworkSize,
						TemplateManager.global.missionControlInlineSpritePath
					}));
				}
				else if (faction.SafeMineNextworkSize > 0)
				{
					stringBuilder.AppendLine();
					stringBuilder.Append(Loc.T("UI.GeneralControls.MineNetwork", new object[]
					{
						faction.MineNetworkSize,
						faction.SafeMineNextworkSize,
						TemplateManager.global.missionControlInlineSpritePath
					}));
					if (faction.MineNetworkSize == faction.SafeMineNextworkSize)
					{
						stringBuilder.Append(Loc.T("UI.GeneralControls.MineNetworkNext", new object[]
						{
							faction.GetMissionControlRequirementFromNextMine(null),
							TemplateManager.global.missionControlInlineSpritePath
						}));
					}
					stringBuilder.AppendLine();
				}
			}
			if (faction.habModules.Any<TIHabModuleState>((TIHabModuleState x) => x.underConstruction && x.moduleTemplate.missionControl != 0))
			{
				int num10 = faction.habModules.Where<TIHabModuleState>((TIHabModuleState x) => x.underConstruction && x.hab.coreModule != x).Sum<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.missionControl);
				if (num10 > 0)
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.GeneralControls.MCNetGainUnderConstruction", new object[]
					{
						TIUtilities.GreenLine(num10.ToString("N0")),
						TemplateManager.global.missionControlInlineSpritePath
					}));
				}
				else if (num10 < 0)
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.GeneralControls.MCNetSpendUnderConstruction", new object[]
					{
						TIUtilities.RedLine((-num10).ToString("N0")),
						TemplateManager.global.missionControlInlineSpritePath
					}));
				}
			}
			if (faction.habModules.Any<TIHabModuleState>((TIHabModuleState x) => x.functional && !x.powered && x.moduleTemplate.missionControl != 0))
			{
				int num11 = faction.habModules.Where<TIHabModuleState>((TIHabModuleState x) => x.functional && !x.powered).Sum<TIHabModuleState>((TIHabModuleState x) => x.moduleTemplate.missionControl);
				if (num11 >= 0)
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.GeneralControls.MCNetGainTurnedOff", new object[]
					{
						TIUtilities.GreenLine(num11.ToString("N0")),
						TemplateManager.global.missionControlInlineSpritePath
					}));
				}
				else if (num11 < 0)
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.GeneralControls.MCNetSpendTurnedOff", new object[]
					{
						TIUtilities.RedLine((-num11).ToString("N0")),
						TemplateManager.global.missionControlInlineSpritePath
					}));
				}
			}
			int futureMissionControlfromUnderConstructionShips = faction.GetFutureMissionControlfromUnderConstructionShips(false);
			if (futureMissionControlfromUnderConstructionShips != 0)
			{
				stringBuilder.AppendLine().AppendLine(Loc.T("UI.GeneralControls.MCFromUnderConstructionShips", new object[]
				{
					TIUtilities.RedLine(futureMissionControlfromUnderConstructionShips.ToString("N0")),
					TemplateManager.global.missionControlInlineSpritePath
				}));
			}
			stringBuilder.AppendLine(TIUtilities.separator).AppendLine(Loc.T("UI.GeneralControls.MissionControlDetail"));
			return stringBuilder.ToString();
		}

		// Token: 0x06004ED2 RID: 20178 RVA: 0x0021E928 File Offset: 0x0021CB28
		private string AssembleProjectsReport(TIFactionState faction)
		{
			float num = (float)faction.GetMaxSimultaneousProjects();
			if (num == 1f)
			{
				return Loc.T("UI.GeneralControls.EngineeringTipSingle", new object[] { faction.displayNameCapitalized });
			}
			StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.GeneralControls.EngineeringTipMult", new object[]
			{
				faction.displayNameCapitalized,
				num.ToString("N0")
			})).AppendLine();
			stringBuilder.AppendLine(Loc.T("UI.GeneralControls.BaseIncomeTip", new object[] { "1" }));
			if (faction.OrgProjectAllowed())
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.CouncilIncomeTip", new object[] { "1" }));
			}
			if (faction.HabProjectAllowed())
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.HabIncomeTip", new object[] { "1" }));
			}
			float num2 = faction.MultipleFacilitiesMultiplier(faction.TraitProjectCount(), faction.OrgProjectCount(), faction.HabProjectCount());
			stringBuilder.AppendLine(TIUtilities.separator);
			if (num2 > 0f)
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.EngineeringDetail", new object[] { num2.ToPercent("P0") }));
			}
			else
			{
				stringBuilder.AppendLine(Loc.T("UI.GeneralControls.EngineeringDetailNone"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06004ED3 RID: 20179 RVA: 0x0021EA6A File Offset: 0x0021CC6A
		private static bool showMonthlyIncomes
		{
			get
			{
				return GameControl.control.activePlayer.showMonthlyIncomesInTopBarAndIntel;
			}
		}

		// Token: 0x06004ED4 RID: 20180 RVA: 0x0021EA7C File Offset: 0x0021CC7C
		public static string ResourceReportString(TIFactionState faction, FactionResource resourceType)
		{
			string text = string.Empty;
			switch (resourceType)
			{
			case FactionResource.Money:
			case FactionResource.Influence:
			case FactionResource.Operations:
			case FactionResource.Boost:
			case FactionResource.Water:
			case FactionResource.Volatiles:
			case FactionResource.Metals:
			case FactionResource.NobleMetals:
			case FactionResource.Fissiles:
			case FactionResource.Exotics:
			{
				float num;
				if (GeneralControlsController.showMonthlyIncomes)
				{
					num = faction.GetMonthlyIncome(resourceType, false, false);
				}
				else
				{
					num = faction.GetDailyIncome(resourceType, false, false);
				}
				float currentResourceAmount = faction.GetCurrentResourceAmount(resourceType);
				if (num == 0f)
				{
					text = TIUtilities.FormatBigOrSmallNumber(currentResourceAmount, 1, 7, 0, false, false);
				}
				else if (num > 0f)
				{
					int num2 = ((num >= 100f) ? 0 : 2);
					text = Loc.T("UI.GeneralControls.ResourcesGain", new object[]
					{
						TIUtilities.FormatBigNumber((double)currentResourceAmount, 1, false),
						TIUtilities.FormatBigOrSmallNumber(num, 1, num2, 0, false, false)
					});
				}
				else if (num <= -0.01f)
				{
					text = Loc.T("UI.GeneralControls.ResourcesLoss", new object[]
					{
						TIUtilities.FormatBigNumber((double)currentResourceAmount, 1, false),
						TIUtilities.FormatBigOrSmallNumber(num, 0, 2, 0, false, false)
					});
				}
				else
				{
					text = Loc.T("UI.GeneralControls.ResourcesSmallLoss", new object[]
					{
						TIUtilities.FormatBigNumber((double)currentResourceAmount, 1, false),
						"0"
					});
				}
				break;
			}
			case FactionResource.Research:
			{
				float num3;
				if (GeneralControlsController.showMonthlyIncomes)
				{
					num3 = faction.GetMonthlyIncome(resourceType, false, false) * (1f + faction.BonusPctFromDistribution);
				}
				else
				{
					num3 = faction.GetDailyIncome(resourceType, false, false) * (1f + faction.BonusPctFromDistribution);
				}
				text = TIUtilities.FormatBigNumber((double)num3, 1, false);
				break;
			}
			case FactionResource.Projects:
				text = faction.GetDailyIncome(resourceType, false, false).ToString("N0");
				break;
			case FactionResource.MissionControl:
			{
				float dailyIncome = faction.GetDailyIncome(resourceType, false, false);
				float num4 = (float)faction.GetMissionControlUsage();
				if (num4 > dailyIncome)
				{
					text = Loc.T("UI.GeneralControls.ResourcesUsage", new object[]
					{
						new StringBuilder("<color=#B26A60>").Append(num4.ToString()).Append("</color>"),
						dailyIncome.ToString("N0")
					});
				}
				else if (faction.MineNetworkSize > faction.SafeMineNextworkSize)
				{
					text = Loc.T("UI.GeneralControls.ResourcesUsage", new object[]
					{
						new StringBuilder("<color=#EC9933>").Append(num4.ToString()).Append("</color>"),
						dailyIncome.ToString("N0")
					});
				}
				else
				{
					text = Loc.T("UI.GeneralControls.ResourcesUsage", new object[]
					{
						num4.ToString("N0"),
						dailyIncome.ToString("N0")
					});
				}
				break;
			}
			case FactionResource.Antimatter:
			{
				float num5;
				if (GeneralControlsController.showMonthlyIncomes)
				{
					num5 = faction.GetMonthlyIncome(resourceType, false, false);
				}
				else
				{
					num5 = faction.GetDailyIncome(resourceType, false, false);
				}
				float currentResourceAmount2 = faction.GetCurrentResourceAmount(resourceType);
				if (num5 == 0f)
				{
					text = TIUtilities.FormatBigOrSmallNumber(currentResourceAmount2, 1, 7, 0, true, false);
				}
				else if (num5 > 0f)
				{
					text = Loc.T("UI.GeneralControls.ResourcesGain", new object[]
					{
						TIUtilities.FormatBigOrSmallNumber(currentResourceAmount2, 1, 7, 0, true, false),
						TIUtilities.FormatBigOrSmallNumber(num5, 1, 7, 0, true, false)
					});
				}
				else if (num5 <= -1f)
				{
					text = Loc.T("UI.GeneralControls.ResourcesLoss", new object[]
					{
						TIUtilities.FormatBigOrSmallNumber(currentResourceAmount2, 1, 7, 0, true, false),
						Math.Truncate((double)num5).ToString("N0")
					});
				}
				else
				{
					text = Loc.T("UI.GeneralControls.ResourcesSmallLoss", new object[]
					{
						TIUtilities.FormatBigOrSmallNumber(currentResourceAmount2, 1, 7, 0, true, false),
						TIUtilities.FormatBigOrSmallNumber(num5, 1, 7, 0, true, false)
					});
				}
				break;
			}
			}
			return text;
		}

		// Token: 0x06004ED5 RID: 20181 RVA: 0x0021EDF8 File Offset: 0x0021CFF8
		private void SetSpaceResourceValuesInBar(TIFactionState faction, FactionResource resourceType, TMP_Text reportText, Transform panel)
		{
			if ((float)Screen.width / (float)Screen.height >= 1.5f)
			{
				panel.gameObject.GetComponent<LayoutElement>().preferredWidth = 100f;
				reportText.SetText(GeneralControlsController.ResourceReportString(faction, resourceType));
				return;
			}
			panel.gameObject.GetComponent<LayoutElement>().preferredWidth = 65f;
			float currentResourceAmount = faction.GetCurrentResourceAmount(resourceType);
			if (resourceType == FactionResource.Antimatter)
			{
				reportText.SetText(TIUtilities.FormatBigOrSmallNumber(currentResourceAmount, 1, 7, 0, false, false));
				return;
			}
			reportText.SetText(TIUtilities.FormatBigNumber((double)currentResourceAmount, 1, false));
		}

		// Token: 0x06004ED6 RID: 20182 RVA: 0x0021EE84 File Offset: 0x0021D084
		private string AssembleControlPointMaintenanceTooltip(TIFactionState faction)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Loc.T("UI.GeneralControls.CPCapDetails1", new object[]
			{
				TIUtilities.FormatSmallNumber(faction.GetBaselineControlPointMaintenanceCost(false), 7, 1, true, false),
				TIUtilities.FormatSmallNumber(faction.GetControlPointMaintenanceFreebieCap(), 7, 0, true, false)
			}));
			float annualControlPointMaintenanceCost = faction.GetAnnualControlPointMaintenanceCost();
			if (annualControlPointMaintenanceCost > 0f)
			{
				stringBuilder.Append(Loc.T("UI.GeneralControls.CPCapDetailsCost", new object[]
				{
					TemplateManager.global.influenceInlineSpritePath,
					TIUtilities.FormatSmallNumber(annualControlPointMaintenanceCost / 365.2422f, 7, 0, true, false)
				}));
			}
			else
			{
				stringBuilder.Append(Loc.T("UI.GeneralControls.CPCapDetailsWarn", new object[] { TemplateManager.global.influenceInlineSpritePath }));
			}
			float averagedControlPointCapPenaltyToMissions = faction.GetAveragedControlPointCapPenaltyToMissions();
			if (averagedControlPointCapPenaltyToMissions > 0f)
			{
				stringBuilder.Append(Loc.T("UI.GeneralControls.CPCapOverageCurrent", new object[] { TIUtilities.FormatSmallNumber(averagedControlPointCapPenaltyToMissions, 7, 0, true, false) }));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06004ED7 RID: 20183 RVA: 0x0021EF78 File Offset: 0x0021D178
		private string AssembleSpaceResourceTooltip(TIFactionState faction, FactionResource resourceType, string detailTooltipPath)
		{
			float currentResourceAmount = faction.GetCurrentResourceAmount(resourceType);
			float dailyIncome = faction.GetDailyIncome(resourceType, false, false);
			StringBuilder stringBuilder;
			if (currentResourceAmount > 0f && (double)currentResourceAmount < 1E-06)
			{
				if (dailyIncome > 0f && (double)dailyIncome < 1E-06)
				{
					stringBuilder = new StringBuilder(Loc.T("UI.GeneralControls.SpaceResourcesTooltip", new object[]
					{
						TIUtilities.FormatSmallNumber(currentResourceAmount, 7, 0, false, false),
						TIUtilities.GetResourceString(resourceType),
						TIUtilities.FormatSmallNumber(dailyIncome, 7, 0, false, false),
						Loc.T("UI.GeneralControls.SpaceResourcesParentheticalValue", new object[] { currentResourceAmount.ToString() }),
						Loc.T("UI.GeneralControls.SpaceResourcesParentheticalValue", new object[] { dailyIncome.ToString() })
					})).AppendLine();
				}
				else
				{
					stringBuilder = new StringBuilder(Loc.T("UI.GeneralControls.SpaceResourcesTooltip", new object[]
					{
						TIUtilities.FormatSmallNumber(currentResourceAmount, 7, 0, false, false),
						TIUtilities.GetResourceString(resourceType),
						TIUtilities.FormatSmallNumber(dailyIncome, 7, 0, true, false),
						Loc.T("UI.GeneralControls.SpaceResourcesParentheticalValue", new object[] { currentResourceAmount.ToString() }),
						string.Empty
					})).AppendLine();
				}
			}
			else if (dailyIncome > 0f && (double)dailyIncome < 1E-06)
			{
				stringBuilder = new StringBuilder(Loc.T("UI.GeneralControls.SpaceResourcesTooltip", new object[]
				{
					TIUtilities.FormatSmallNumber(currentResourceAmount, 7, 0, false, false),
					TIUtilities.GetResourceString(resourceType),
					TIUtilities.FormatSmallNumber(dailyIncome, 7, 0, true, false),
					string.Empty,
					Loc.T("UI.GeneralControls.SpaceResourcesParentheticalValue", new object[] { dailyIncome.ToString() })
				})).AppendLine();
			}
			else
			{
				stringBuilder = new StringBuilder(Loc.T("UI.GeneralControls.SpaceResourcesTooltip", new object[]
				{
					TIUtilities.FormatSmallNumber(currentResourceAmount, 7, 0, true, false),
					TIUtilities.GetResourceString(resourceType),
					TIUtilities.FormatSmallNumber(dailyIncome, 7, 0, true, false),
					string.Empty,
					string.Empty
				})).AppendLine();
			}
			if (dailyIncome < 0f && currentResourceAmount <= 0f)
			{
				stringBuilder.AppendLine();
				if (faction.DailyHabBoostShortage() <= 0f)
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.InsufficientSpaceResource"));
				}
				else
				{
					stringBuilder.AppendLine(Loc.T("UI.GeneralControls.InsufficientBoost"));
				}
			}
			if (dailyIncome != 0f)
			{
				float monthlyIncome = faction.GetMonthlyIncome(resourceType, false, false);
				float yearlyIncome = faction.GetYearlyIncome(resourceType, false, false, false);
				stringBuilder.AppendLine(TIUtilities.separator).AppendLine(Loc.T("UI.GeneralControls.Monthly", new object[]
				{
					TIUtilities.FormatSmallNumber(monthlyIncome, 7, 0, (double)monthlyIncome >= 1E-06, false),
					TIUtilities.InlineResourceStr(resourceType)
				})).AppendLine(Loc.T("UI.GeneralControls.Annual", new object[]
				{
					TIUtilities.FormatSmallNumber(yearlyIncome, 7, 0, (double)yearlyIncome < 1E-06, false),
					TIUtilities.InlineResourceStr(resourceType)
				}));
			}
			if (resourceType - FactionResource.Water <= 4)
			{
				float num = faction.GetCurrentMiningMultiplierFromOrgsAndEffects(resourceType) - 1f;
				if (num != 0f)
				{
					stringBuilder.AppendLine().AppendLine(Loc.T("UI.GeneralControls.MiningMultiplier", new object[]
					{
						num.ToPercent("P0"),
						TIUtilities.InlineResourceStr(resourceType)
					}));
				}
			}
			stringBuilder.AppendLine(TIUtilities.separator).AppendLine(Loc.T(detailTooltipPath));
			return stringBuilder.ToString();
		}

		// Token: 0x06004ED8 RID: 20184 RVA: 0x0021F2D0 File Offset: 0x0021D4D0
		public static string ControlPointMaintenanceString(TIFactionState faction)
		{
			float baselineControlPointMaintenanceCost = faction.GetBaselineControlPointMaintenanceCost(false);
			float controlPointMaintenanceFreebieCap = faction.GetControlPointMaintenanceFreebieCap();
			string text = Loc.T("UI.GeneralControls.ResourcesUsage", new object[]
			{
				baselineControlPointMaintenanceCost.ToString("N0"),
				controlPointMaintenanceFreebieCap.ToString("N0")
			});
			if (baselineControlPointMaintenanceCost > controlPointMaintenanceFreebieCap)
			{
				text = TIUtilities.RedLine(text);
			}
			return text;
		}

		// Token: 0x06004ED9 RID: 20185 RVA: 0x0021F328 File Offset: 0x0021D528
		private void SetResourceTooltipDelegates(TIFactionState faction)
		{
			this.moneyTooltipTrigger.SetDelegate("BodyText", () => this.AssembleFivePointReport(this.activePlayer, FactionResource.Money, "UI.GeneralControls.MoneyTip", "UI.GeneralControls.MoneyDetail", "UI.GeneralControls.MoneySource"));
			this.influenceTooltipTrigger.SetDelegate("BodyText", () => this.AssembleFivePointReport(faction, FactionResource.Influence, "UI.GeneralControls.InfluenceTip", "UI.GeneralControls.InfluenceDetail", "UI.GeneralControls.InfluenceSource"));
			this.opsTooltipTrigger.SetDelegate("BodyText", () => this.AssembleFivePointReport(faction, FactionResource.Operations, "UI.GeneralControls.OpsTip", "UI.GeneralControls.OpsDetail", "UI.GeneralControls.OpsSource"));
			this.boostTooltipTrigger.SetDelegate("BodyText", () => this.AssembleFivePointReport(faction, FactionResource.Boost, "UI.GeneralControls.BoostTip", "UI.GeneralControls.BoostDetail", "UI.GeneralControls.BoostSource"));
			this.missionControlTooltipTrigger.SetDelegate("BodyText", () => this.AssembleMissionControlReport(faction));
			this.researchTooltipTrigger.SetDelegate("BodyText", () => this.AssembleResearchReport(faction));
			this.controlPointMaintenanceTrigger.SetDelegate("BodyText", () => this.AssembleControlPointMaintenanceTooltip(faction));
			this.waterTooltipTrigger.SetDelegate("BodyText", () => this.AssembleSpaceResourceTooltip(faction, FactionResource.Water, "UI.GeneralControls.WaterDetail"));
			this.volatilesTooltipTrigger.SetDelegate("BodyText", () => this.AssembleSpaceResourceTooltip(faction, FactionResource.Volatiles, "UI.GeneralControls.VolatilesDetail"));
			this.baseMetalsTooltipTrigger.SetDelegate("BodyText", () => this.AssembleSpaceResourceTooltip(faction, FactionResource.Metals, "UI.GeneralControls.BaseMetalsDetail"));
			this.nobleMetalsTooltipTrigger.SetDelegate("BodyText", () => this.AssembleSpaceResourceTooltip(faction, FactionResource.NobleMetals, "UI.GeneralControls.NobleMetalsDetail"));
			this.fissilesTooltipTrigger.SetDelegate("BodyText", () => this.AssembleSpaceResourceTooltip(faction, FactionResource.Fissiles, "UI.GeneralControls.FissilesDetail"));
			this.antimatterTooltipTrigger.SetDelegate("BodyText", () => this.AssembleSpaceResourceTooltip(faction, FactionResource.Antimatter, "UI.GeneralControls.AntimatterDetail"));
			this.exoticsTooltipTrigger.SetDelegate("BodyText", () => this.AssembleSpaceResourceTooltip(faction, FactionResource.Exotics, "UI.GeneralControls.ExoticsDetail"));
		}

		// Token: 0x06004EDA RID: 20186 RVA: 0x0021F4D4 File Offset: 0x0021D6D4
		private void UpdateResourceData(TIFactionState faction)
		{
			this.incomeInfoText.SetText(GeneralControlsController.ResourceReportString(faction, FactionResource.Money));
			this.influenceInfoText.SetText(GeneralControlsController.ResourceReportString(faction, FactionResource.Influence));
			this.operationInfoText.SetText(GeneralControlsController.ResourceReportString(faction, FactionResource.Operations));
			this.boostInfoText.SetText(GeneralControlsController.ResourceReportString(faction, FactionResource.Boost));
			this.researchInfoText.SetText(GeneralControlsController.ResourceReportString(faction, FactionResource.Research));
			this.missionControlInfoText.SetText(GeneralControlsController.ResourceReportString(faction, FactionResource.MissionControl));
			this.controlPointMaintenanceText.SetText(GeneralControlsController.ControlPointMaintenanceString(faction));
			bool unlockedSpaceResources = faction.UnlockedSpaceResources;
			bool unlockedAntimatter = faction.UnlockedAntimatter;
			bool unlockedExotics = faction.UnlockedExotics;
			this.waterPanel.gameObject.SetActive(unlockedSpaceResources);
			this.volatilesPanel.gameObject.SetActive(unlockedSpaceResources);
			this.baseMetalsPanel.gameObject.SetActive(unlockedSpaceResources);
			this.nobleMetalsPanel.gameObject.SetActive(unlockedSpaceResources);
			this.fissilesPanel.gameObject.SetActive(unlockedSpaceResources);
			this.antimatterPanel.gameObject.SetActive(unlockedAntimatter);
			this.exoticsPanel.gameObject.SetActive(unlockedExotics);
			if (unlockedSpaceResources)
			{
				this.SetSpaceResourceValuesInBar(faction, FactionResource.Water, this.waterInfoText, this.waterPanel);
				this.SetSpaceResourceValuesInBar(faction, FactionResource.Volatiles, this.volatilesInfoText, this.volatilesPanel);
				this.SetSpaceResourceValuesInBar(faction, FactionResource.Metals, this.baseMetalsInfoText, this.baseMetalsPanel);
				this.SetSpaceResourceValuesInBar(faction, FactionResource.NobleMetals, this.nobleMetalsInfoText, this.nobleMetalsPanel);
				this.SetSpaceResourceValuesInBar(faction, FactionResource.Fissiles, this.fissilesInfoText, this.fissilesPanel);
			}
			if (unlockedAntimatter)
			{
				this.SetSpaceResourceValuesInBar(faction, FactionResource.Antimatter, this.antimatterInfoText, this.antimatterPanel);
			}
			if (unlockedExotics)
			{
				this.SetSpaceResourceValuesInBar(faction, FactionResource.Exotics, this.exoticsInfoText, this.exoticsPanel);
			}
		}

		// Token: 0x06004EDB RID: 20187 RVA: 0x0021F688 File Offset: 0x0021D888
		private void UpdateResearchLeadersLights()
		{
			for (int i = 0; i < 3; i++)
			{
				TechProgress techProgress = GameStateManager.GlobalResearch().GetTechProgress(i);
				if (techProgress.accumulatedResearch > 0f)
				{
					TIFactionState key = techProgress.factionContributions.Aggregate<KeyValuePair<TIFactionState, float>>(delegate(KeyValuePair<TIFactionState, float> l, KeyValuePair<TIFactionState, float> r)
					{
						if (l.Value <= r.Value)
						{
							return r;
						}
						return l;
					}).Key;
					if (key != null)
					{
						this.techWinnerLights[i].color = key.template.color;
						bool flag = (double)(key.template.color.r * 255f * 0.2126f + key.template.color.g * 255f * 0.7152f) + (double)(key.template.color.b * 255f) * 0.0722 >= 128.0;
						if (techProgress.CantLose(GameControl.control.activePlayer))
						{
							this.techWinnerIndicators[i].enabled = false;
							this.techWinnerIndicators[i + 3].enabled = false;
							this.techWinnerIndicators[i].color = (flag ? Color.black : Color.white);
						}
						else if (techProgress.CantWin(GameControl.control.activePlayer))
						{
							this.techWinnerIndicators[i].enabled = false;
							this.techWinnerIndicators[i + 3].enabled = true;
							this.techWinnerIndicators[i + 3].color = (flag ? Color.black : Color.white);
						}
						else
						{
							this.techWinnerIndicators[i].enabled = true;
							this.techWinnerIndicators[i + 3].enabled = false;
						}
					}
					else
					{
						this.techWinnerLights[i].color = Color.gray;
						this.techWinnerIndicators[i].enabled = false;
						this.techWinnerIndicators[i + 3].enabled = false;
					}
				}
				else
				{
					this.techWinnerLights[i].color = Color.gray;
					this.techWinnerIndicators[i].enabled = false;
					this.techWinnerIndicators[i + 3].enabled = false;
				}
			}
		}

		// Token: 0x06004EDC RID: 20188 RVA: 0x0021F8B0 File Offset: 0x0021DAB0
		public void ActivateTargetingPanel(List<MissionOption> missionOptions, TIGameState baseTarget)
		{
			this.storedFinderStatus = this.finderCanvas.enabled;
			this.EnableFinderCanvas(false);
			this.targetingList.SetListSize<TargetingListItemController>(missionOptions.Count, false, false);
			if (missionOptions.Count > 0)
			{
				this.targetingHeaderTargetString.SetText(TIUtilities.GetStateDisplayName(missionOptions[0].target, base.activePlayer, false, true, false, false, true));
				int num = 0;
				using (IEnumerator<object> enumerator = this.targetingList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (GeneralControlsController.<>o__339.<>p__0 == null)
						{
							GeneralControlsController.<>o__339.<>p__0 = CallSite<Func<CallSite, object, TargetingListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TargetingListItemController), typeof(GeneralControlsController)));
						}
						TargetingListItemController targetingListItemController = GeneralControlsController.<>o__339.<>p__0.Target(GeneralControlsController.<>o__339.<>p__0, enumerator.Current);
						MissionOption missionOption = missionOptions[num++];
						targetingListItemController.UpdateListItem(missionOption.mission, missionOption.councilor, missionOption.baseChanceString, missionOption.target);
					}
					goto IL_010D;
				}
			}
			this.targetingHeaderTargetString.SetText(TIUtilities.GetStateDisplayName(baseTarget, base.activePlayer, false, true, false, false, true));
			IL_010D:
			this.targetingPanelTransform.sizeDelta = new Vector2(this.targetingPanelTransform.sizeDelta.x, (float)(80 + 50 * Mathf.Min(this.targetingPanelMaxItems, Math.Max(missionOptions.Count, 1))));
			this.targetingPanel.enabled = true;
		}

		// Token: 0x06004EDD RID: 20189 RVA: 0x0021FA24 File Offset: 0x0021DC24
		public void RefreshTargetingPanel()
		{
			if (this.targetingPanel.enabled)
			{
				if (this.currentTarget != null)
				{
					List<MissionOption> missionOptionsForTarget = base.activePlayer.GetMissionOptionsForTarget(this.currentTarget);
					List<MissionOption> list;
					if (this.showAssignedCouncilorsInTargetingPanel)
					{
						list = missionOptionsForTarget.Where<MissionOption>((MissionOption x) => x.mission.CanAfford(x.councilor.faction, x.councilor)).ToList<MissionOption>();
					}
					else
					{
						list = missionOptionsForTarget.Where<MissionOption>((MissionOption x) => !x.councilor.HasMission && x.mission.CanAfford(x.councilor.faction, x.councilor)).ToList<MissionOption>();
					}
					this.ActivateTargetingPanel(list, this.currentTarget);
					return;
				}
				this.targetingPanel.enabled = false;
			}
		}

		// Token: 0x06004EDE RID: 20190 RVA: 0x0021FAD8 File Offset: 0x0021DCD8
		public void ToggleShowAssignedCouncilorsInTargetingPanel()
		{
			this.showAssignedCouncilorsInTargetingPanel = !this.showAssignedCouncilorsInTargetingPanel;
			this.RefreshTargetingPanel();
		}

		// Token: 0x06004EDF RID: 20191 RVA: 0x0021FAF0 File Offset: 0x0021DCF0
		private List<TIGameState> GetTargetableGameStatesInRegion(TIRegionState selectedRegion)
		{
			List<TIGameState> list = new List<TIGameState> { selectedRegion, selectedRegion.nation };
			list.AddRange(selectedRegion.nation.EnemyControlPoints(base.activePlayer));
			list.AddRange(selectedRegion.GetVisibleCouncilorsInRegion(base.activePlayer));
			list.AddRange(selectedRegion.spaceFacilities.Where<TIRegionSpaceFacilityState>((TIRegionSpaceFacilityState x) => x.Extant()).ToList<TIRegionSpaceFacilityState>());
			if (selectedRegion.alienActivity.VisibleToFaction(base.activePlayer))
			{
				list.Add(selectedRegion.alienActivity);
			}
			if (selectedRegion.alienCrashdown.Extant() && selectedRegion.alienCrashdown.VisibleToFaction(base.activePlayer))
			{
				list.Add(selectedRegion.alienCrashdown);
			}
			if (selectedRegion.alienLanding.Extant() && selectedRegion.alienLanding.VisibleToFaction(base.activePlayer))
			{
				list.Add(selectedRegion.alienLanding);
			}
			if (selectedRegion.alienFacility.Extant() && selectedRegion.alienFacility.VisibleToFaction(base.activePlayer))
			{
				list.Add(selectedRegion.alienFacility);
			}
			if (selectedRegion.xenoforming.Extant() && selectedRegion.xenoforming.VisibleToFaction(base.activePlayer))
			{
				list.Add(selectedRegion.xenoforming);
			}
			return list;
		}

		// Token: 0x06004EE0 RID: 20192 RVA: 0x0021FC44 File Offset: 0x0021DE44
		private void GetNextTargetableGameStateInRegion(List<TIGameState> targetListForRegion)
		{
			int num = targetListForRegion.FindIndex((TIGameState x) => x == this.currentTarget);
			if (num == targetListForRegion.Count - 1)
			{
				this.currentTarget = targetListForRegion[0];
				return;
			}
			this.currentTarget = targetListForRegion[num + 1];
		}

		// Token: 0x06004EE1 RID: 20193 RVA: 0x0021FC8C File Offset: 0x0021DE8C
		public void DisableTargetingPanel()
		{
			if (this.targetingPanel.enabled)
			{
				this.targetingPanel.enabled = false;
				this.originalTarget = null;
				if (this.storedFinderStatus)
				{
					this.OpenFinderCanvas();
				}
			}
		}

		// Token: 0x06004EE2 RID: 20194 RVA: 0x0021FCBC File Offset: 0x0021DEBC
		private void InitializeFinderList()
		{
			this.finderInit = true;
			this.showFinderArmies = TIGlobalValuesState.GlobalValues.showFinderArmies;
			this.showFinderCouncilors = TIGlobalValuesState.GlobalValues.showFinderCouncilors;
			this.showFinderFleets = TIGlobalValuesState.GlobalValues.showFinderFleets;
			this.showFinderHabs = TIGlobalValuesState.GlobalValues.showFinderHabs;
			this.UpdateFinderToggleSprites();
			base.StartCoroutine(this.UpdateFinderWithDelay());
		}

		// Token: 0x06004EE3 RID: 20195 RVA: 0x0021FD23 File Offset: 0x0021DF23
		private IEnumerator UpdateFinderWithDelay()
		{
			yield return null;
			this.UpdateFinderList();
			yield break;
		}

		// Token: 0x06004EE4 RID: 20196 RVA: 0x0021FD34 File Offset: 0x0021DF34
		public void UpdateFinderList()
		{
			if (!this.finderInit)
			{
				return;
			}
			List<TIGameState> list = this.FinderItems(true);
			int num = list.Count;
			this.finderListModels.Clear();
			foreach (TIGameState tigameState in list)
			{
				FinderListItemModel finderListItemModel = new FinderListItemModel();
				FinderListItem_Data finderListItem_Data = new FinderListItem_Data();
				bool flag = false;
				if (tigameState.isCouncilorState && !this.showFinderCouncilors)
				{
					flag = true;
				}
				if (tigameState.isArmyState && !this.showFinderArmies)
				{
					flag = true;
				}
				if (tigameState.isHabState && !this.showFinderHabs)
				{
					flag = true;
				}
				if (tigameState.isSpaceFleetState && !this.showFinderFleets)
				{
					flag = true;
				}
				finderListItem_Data.gameState = tigameState;
				finderListItem_Data.showInList = !flag;
				finderListItem_Data.controller = this;
				finderListItem_Data.showEditMode = this.finderEditModeEnabled;
				if (flag)
				{
					num--;
				}
				finderListItemModel.finderListItemData = finderListItem_Data;
				this.finderListModels.Add(finderListItemModel);
			}
			this.finderListAdapter.SetItems(this.finderListModels);
			int num2 = Mathf.Min(this.finderMaxItems, num);
			this.finderTransform.sizeDelta = new Vector2(this.finderTransform.sizeDelta.x, (float)((num2 > 0) ? (6 + 29 * num2) : 29));
		}

		// Token: 0x06004EE5 RID: 20197 RVA: 0x0021FE94 File Offset: 0x0021E094
		public void OnToggleFinderEditMode()
		{
			AudioManager.PlayOneShot(this.finderEditModeEnabled ? "event:/SFX/UI_SFX/trig_SFX_CloseSmall" : "event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.finderEditModeEnabled = !this.finderEditModeEnabled;
			this.UpdateFinderList();
		}

		// Token: 0x06004EE6 RID: 20198 RVA: 0x0021FEC6 File Offset: 0x0021E0C6
		public void UpdateFinderMaxHeight()
		{
			if (TIPlayerProfileManager.uiScaleSetting > 0)
			{
				this.finderMaxHeight *= this.finderLargeUIScaleHeightFactor;
				return;
			}
			this.finderMaxHeight /= this.finderLargeUIScaleHeightFactor;
		}

		// Token: 0x06004EE7 RID: 20199 RVA: 0x0021FEF7 File Offset: 0x0021E0F7
		public override void UpdateUIScaling()
		{
			base.UpdateUIScaling();
			this.UpdateFinderMaxHeight();
			this.UpdateFinderList();
		}

		// Token: 0x06004EE8 RID: 20200 RVA: 0x0021FF0C File Offset: 0x0021E10C
		private void UpdateFinderToggleSprites()
		{
			this.finderArmiesButton.image.sprite = (this.showFinderArmies ? this.finderFilterOnSprite : this.finderFilterOffSprite);
			this.finderCouncilorsButton.image.sprite = (this.showFinderCouncilors ? this.finderFilterOnSprite : this.finderFilterOffSprite);
			this.finderFleetsButton.image.sprite = (this.showFinderFleets ? this.finderFilterOnSprite : this.finderFilterOffSprite);
			this.finderHabsButton.image.sprite = (this.showFinderHabs ? this.finderFilterOnSprite : this.finderFilterOffSprite);
		}

		// Token: 0x06004EE9 RID: 20201 RVA: 0x0021FFB4 File Offset: 0x0021E1B4
		public void ToggleFinderCouncilors(bool onlyThis = false)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			if (!this.showFinderCouncilors)
			{
				if (!this.showFinderCouncilors)
				{
					if (!onlyThis)
					{
						this.showFinderCouncilors = true;
						TIGlobalValuesState.GlobalValues.showFinderCouncilors = true;
						this.finderCouncilorsButton.image.sprite = this.finderFilterOnSprite;
						this.UpdateFinderList();
						return;
					}
					this.FinderFilterExclusiveCouncilors();
				}
				return;
			}
			if (!onlyThis)
			{
				this.showFinderCouncilors = false;
				TIGlobalValuesState.GlobalValues.showFinderCouncilors = false;
				this.finderCouncilorsButton.image.sprite = this.finderFilterOffSprite;
				this.UpdateFinderList();
				return;
			}
			if (!this.finderToggleExclusive)
			{
				this.ToggleAllFinderFiltersOn();
				return;
			}
			this.FinderFilterExclusiveCouncilors();
			this.finderToggleExclusive = false;
		}

		// Token: 0x06004EEA RID: 20202 RVA: 0x00220064 File Offset: 0x0021E264
		public void ToggleFinderArmies(bool onlyThis = false)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			if (!this.showFinderArmies)
			{
				if (!this.showFinderArmies)
				{
					if (!onlyThis)
					{
						this.showFinderArmies = true;
						TIGlobalValuesState.GlobalValues.showFinderArmies = true;
						this.finderArmiesButton.image.sprite = this.finderFilterOnSprite;
						this.UpdateFinderList();
						return;
					}
					this.FinderFilterExclusiveArmies();
				}
				return;
			}
			if (!onlyThis)
			{
				this.showFinderArmies = false;
				TIGlobalValuesState.GlobalValues.showFinderArmies = false;
				this.finderArmiesButton.image.sprite = this.finderFilterOffSprite;
				this.UpdateFinderList();
				return;
			}
			if (!this.finderToggleExclusive)
			{
				this.ToggleAllFinderFiltersOn();
				return;
			}
			this.FinderFilterExclusiveArmies();
			this.finderToggleExclusive = false;
		}

		// Token: 0x06004EEB RID: 20203 RVA: 0x00220114 File Offset: 0x0021E314
		public void ToggleFinderHabs(bool onlyThis = false)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			if (!this.showFinderHabs)
			{
				if (!this.showFinderHabs)
				{
					if (!onlyThis)
					{
						this.showFinderHabs = true;
						TIGlobalValuesState.GlobalValues.showFinderHabs = true;
						this.finderHabsButton.image.sprite = this.finderFilterOnSprite;
						this.UpdateFinderList();
						return;
					}
					this.FinderFilterExclusiveHabs();
				}
				return;
			}
			if (!onlyThis)
			{
				this.showFinderHabs = false;
				TIGlobalValuesState.GlobalValues.showFinderHabs = false;
				this.finderHabsButton.image.sprite = this.finderFilterOffSprite;
				this.UpdateFinderList();
				return;
			}
			if (!this.finderToggleExclusive)
			{
				this.ToggleAllFinderFiltersOn();
				return;
			}
			this.FinderFilterExclusiveHabs();
			this.finderToggleExclusive = false;
		}

		// Token: 0x06004EEC RID: 20204 RVA: 0x002201C4 File Offset: 0x0021E3C4
		public void ToggleFinderFleets(bool onlyThis = false)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			if (!this.showFinderFleets)
			{
				if (!this.showFinderFleets)
				{
					if (!onlyThis)
					{
						this.showFinderFleets = true;
						TIGlobalValuesState.GlobalValues.showFinderFleets = true;
						this.finderFleetsButton.image.sprite = this.finderFilterOnSprite;
						this.UpdateFinderList();
						return;
					}
					this.FinderFilterExclusiveFleets();
				}
				return;
			}
			if (!onlyThis)
			{
				this.showFinderFleets = false;
				TIGlobalValuesState.GlobalValues.showFinderFleets = false;
				this.finderFleetsButton.image.sprite = this.finderFilterOffSprite;
				this.UpdateFinderList();
				return;
			}
			if (!this.finderToggleExclusive)
			{
				this.ToggleAllFinderFiltersOn();
				return;
			}
			this.FinderFilterExclusiveFleets();
			this.finderToggleExclusive = false;
		}

		// Token: 0x06004EED RID: 20205 RVA: 0x00220274 File Offset: 0x0021E474
		private void ToggleAllFinderFiltersOn()
		{
			this.showFinderArmies = true;
			this.showFinderCouncilors = true;
			this.showFinderFleets = true;
			this.showFinderHabs = true;
			TIGlobalValuesState.GlobalValues.showFinderArmies = true;
			TIGlobalValuesState.GlobalValues.showFinderCouncilors = true;
			TIGlobalValuesState.GlobalValues.showFinderFleets = true;
			TIGlobalValuesState.GlobalValues.showFinderHabs = true;
			this.UpdateFinderToggleSprites();
			this.finderToggleExclusive = true;
			this.UpdateFinderList();
		}

		// Token: 0x06004EEE RID: 20206 RVA: 0x002202DC File Offset: 0x0021E4DC
		private void FinderFilterExclusiveArmies()
		{
			this.showFinderArmies = true;
			this.showFinderCouncilors = false;
			this.showFinderFleets = false;
			this.showFinderHabs = false;
			TIGlobalValuesState.GlobalValues.showFinderArmies = true;
			TIGlobalValuesState.GlobalValues.showFinderCouncilors = false;
			TIGlobalValuesState.GlobalValues.showFinderFleets = false;
			TIGlobalValuesState.GlobalValues.showFinderHabs = false;
			this.UpdateFinderToggleSprites();
			this.UpdateFinderList();
		}

		// Token: 0x06004EEF RID: 20207 RVA: 0x00220340 File Offset: 0x0021E540
		private void FinderFilterExclusiveCouncilors()
		{
			this.showFinderArmies = false;
			this.showFinderCouncilors = true;
			this.showFinderFleets = false;
			this.showFinderHabs = false;
			TIGlobalValuesState.GlobalValues.showFinderArmies = false;
			TIGlobalValuesState.GlobalValues.showFinderCouncilors = true;
			TIGlobalValuesState.GlobalValues.showFinderFleets = false;
			TIGlobalValuesState.GlobalValues.showFinderHabs = false;
			this.UpdateFinderToggleSprites();
			this.UpdateFinderList();
		}

		// Token: 0x06004EF0 RID: 20208 RVA: 0x002203A4 File Offset: 0x0021E5A4
		private void FinderFilterExclusiveHabs()
		{
			this.showFinderArmies = false;
			this.showFinderCouncilors = false;
			this.showFinderFleets = false;
			this.showFinderHabs = true;
			TIGlobalValuesState.GlobalValues.showFinderArmies = false;
			TIGlobalValuesState.GlobalValues.showFinderCouncilors = false;
			TIGlobalValuesState.GlobalValues.showFinderFleets = false;
			TIGlobalValuesState.GlobalValues.showFinderHabs = true;
			this.UpdateFinderToggleSprites();
			this.UpdateFinderList();
		}

		// Token: 0x06004EF1 RID: 20209 RVA: 0x00220408 File Offset: 0x0021E608
		private void FinderFilterExclusiveFleets()
		{
			this.showFinderArmies = false;
			this.showFinderCouncilors = false;
			this.showFinderFleets = true;
			this.showFinderHabs = false;
			TIGlobalValuesState.GlobalValues.showFinderArmies = false;
			TIGlobalValuesState.GlobalValues.showFinderCouncilors = false;
			TIGlobalValuesState.GlobalValues.showFinderFleets = true;
			TIGlobalValuesState.GlobalValues.showFinderHabs = false;
			this.UpdateFinderToggleSprites();
			this.UpdateFinderList();
		}

		// Token: 0x06004EF2 RID: 20210 RVA: 0x00220469 File Offset: 0x0021E669
		public void FinderCycleForward()
		{
		}

		// Token: 0x06004EF3 RID: 20211 RVA: 0x0022046B File Offset: 0x0021E66B
		public void FinderCycleBackward()
		{
		}

		// Token: 0x06004EF4 RID: 20212 RVA: 0x00220470 File Offset: 0x0021E670
		public void SetFinderIndex(TIGameState gameState)
		{
			List<TIGameState> list = this.FinderItems(true).ToList<TIGameState>();
			for (int i = 0; i < list.Count; i++)
			{
				if (gameState == list[i])
				{
					this.finderSelectedIndex = i;
				}
			}
		}

		// Token: 0x06004EF5 RID: 20213 RVA: 0x002204B1 File Offset: 0x0021E6B1
		public void HighlightFinderItem(bool reset = false)
		{
		}

		// Token: 0x06004EF6 RID: 20214 RVA: 0x002204B3 File Offset: 0x0021E6B3
		private int VisibleFinderItems()
		{
			return this.finderListModels.Count<FinderListItemModel>((FinderListItemModel x) => x.finderListItemData.showInList);
		}

		// Token: 0x06004EF7 RID: 20215 RVA: 0x002204E0 File Offset: 0x0021E6E0
		public List<TIGameState> FinderItems(bool init = true)
		{
			List<TIGameState> list = new List<TIGameState>();
			List<TIGameState> list2 = new List<TIGameState>();
			List<TIGameState> list3 = new List<TIGameState>();
			List<TIGameState> list4 = new List<TIGameState>();
			List<TIGameState> list5 = new List<TIGameState>();
			list2.AddRange(base.activePlayer.councilors);
			list2.AddRange(base.activePlayer.turnedCouncilors);
			list3.AddRange(from x in base.activePlayer.armies
				orderby x.AlienMegafaunaArmy descending
				orderby x.AlienRegularArmy descending
				orderby x.techLevel descending
				select x);
			list4.AddRange(from x in base.activePlayer.habs
				orderby x.IsStation descending
				orderby x.ref_hab.tier descending
				select x);
			list5.AddRange(base.activePlayer.fleets);
			if (init)
			{
				this.InitSortOverrides(list2);
				this.InitSortOverrides(list3);
				this.InitSortOverrides(list4);
				this.InitSortOverrides(list5);
			}
			list.AddRange(list2.OrderBy<TIGameState, int>((TIGameState x) => x.finderSortOverride));
			if (base.activePlayer.armies != null)
			{
				list.AddRange(list3.OrderBy<TIGameState, int>((TIGameState x) => x.finderSortOverride));
			}
			list.AddRange(list4.OrderBy<TIGameState, int>((TIGameState x) => x.finderSortOverride));
			list.AddRange(list5.OrderBy<TIGameState, int>((TIGameState x) => x.finderSortOverride));
			return list;
		}

		// Token: 0x06004EF8 RID: 20216 RVA: 0x002206F4 File Offset: 0x0021E8F4
		public void InitSortOverrides(List<TIGameState> gameStates)
		{
			foreach (TIGameState tigameState in gameStates)
			{
				if (tigameState.finderSortOverride == -1)
				{
					tigameState.finderSortOverride = gameStates.OrderByDescending<TIGameState, int>((TIGameState x) => x.finderSortOverride).FirstOrDefault<TIGameState>().finderSortOverride + 1;
				}
			}
			this.CleanFinderSortIndices(gameStates);
		}

		// Token: 0x06004EF9 RID: 20217 RVA: 0x00220784 File Offset: 0x0021E984
		public void CleanFinderSortIndices(List<TIGameState> gameStates)
		{
			List<TIGameState> list = gameStates.OrderBy<TIGameState, int>((TIGameState x) => x.finderSortOverride).ToList<TIGameState>();
			int num = -1;
			for (int i = 0; i < list.Count; i++)
			{
				if (num >= 0 && list[i].finderSortOverride != num + 1)
				{
					int num2 = list[i].finderSortOverride - num;
					list[i].finderSortOverride -= num2 - 1;
				}
				num = list[i].finderSortOverride;
			}
		}

		// Token: 0x06004EFA RID: 20218 RVA: 0x00220816 File Offset: 0x0021EA16
		private IEnumerator HideSearchAfterInit()
		{
			yield return null;
			this.HideGlobalSearchPanel(false);
			yield break;
		}

		// Token: 0x06004EFB RID: 20219 RVA: 0x00220825 File Offset: 0x0021EA25
		public void ShowGlobalSearchPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.searchObject.SetActive(true);
			this.OnGlobalSearchInputUpdated();
			this.searchInputField.ActivateInputField();
		}

		// Token: 0x06004EFC RID: 20220 RVA: 0x00220850 File Offset: 0x0021EA50
		public void HideGlobalSearchPanel(bool playAudio = true)
		{
			if (playAudio)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			}
			this.searchObject.SetActive(false);
		}

		// Token: 0x06004EFD RID: 20221 RVA: 0x00220870 File Offset: 0x0021EA70
		public void OnGlobalSearchInputUpdated()
		{
			string searchString = this.searchInputField.text.ToLower();
			searchString = TIUtilities.StripDiacriticsFromString(searchString);
			if (this.searchInputField.text.Length > 1)
			{
				List<TIGameState> list = (from x in GameStateManager.IterateByClass<TIGameState>(true)
					where x.GetDisplayName(this.activePlayer) != null && TIUtilities.StripDiacriticsFromString(x.GetDisplayName(this.activePlayer).ToLower()).Contains(searchString) && x.searchable > Searchable.never
					select x).ToList<TIGameState>();
				this.SetGlobalSearchListModelData(list);
				return;
			}
			this.globalSearchListItemModels.Clear();
			this.globalSearchListAdapter.SetItems(this.globalSearchListItemModels);
		}

		// Token: 0x06004EFE RID: 20222 RVA: 0x00220908 File Offset: 0x0021EB08
		public void SetGlobalSearchListModelData(List<TIGameState> gameStates)
		{
			this.globalSearchListItemModels.Clear();
			for (int i = 0; i < gameStates.Count; i++)
			{
				TIGameState tigameState = gameStates[i];
				if (tigameState.searchable != Searchable.withIntel || (this.CanDisplaySearchableGameStateWithIntel(tigameState) && (!tigameState.isSpaceShipState || TIGameState.Valid(tigameState.ref_fleet))))
				{
					GlobalSearchListItemModel globalSearchListItemModel = new GlobalSearchListItemModel();
					globalSearchListItemModel.globalSearchListItemData = new GlobalSearchListItem_Data
					{
						gameState = gameStates[i],
						controller = this
					};
					this.globalSearchListItemModels.Add(globalSearchListItemModel);
				}
			}
			this.globalSearchListAdapter.SetItems(this.globalSearchListItemModels);
		}

		// Token: 0x06004EFF RID: 20223 RVA: 0x002209A4 File Offset: 0x0021EBA4
		public bool CanDisplaySearchableGameStateWithIntel(TIGameState gameState)
		{
			if (gameState.isSpaceAssetState && !base.activePlayer.HasIntelOnSpaceAssetLocation(gameState.ref_spaceAsset))
			{
				return false;
			}
			if (gameState.isCouncilorState && !base.activePlayer.HasIntelOnCouncilorLocation(gameState.ref_councilor))
			{
				return false;
			}
			if (gameState.isOrgState)
			{
				if (gameState.ref_org.assignedCouncilor != null && !base.activePlayer.HasIntelOnCouncilorDetails(gameState.ref_org.ref_councilor))
				{
					return false;
				}
				if (gameState.ref_org.factionOrbit != null && (gameState.ref_org.factionOrbit.unassignedOrgs.Contains(gameState.ref_org) || base.activePlayer != gameState.ref_org.factionOrbit))
				{
					return false;
				}
				if (gameState.ref_org.factionOrbit == null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06004F00 RID: 20224 RVA: 0x00220A84 File Offset: 0x0021EC84
		private void ShowResourcesPanel()
		{
			this.resourceSalePanel.SetActive(true);
			this.proposedResourceSales = new Dictionary<FactionResource, int>();
			List<FactionResource> list = base.activePlayer.SellableResourcesOnEarth();
			foreach (FactionResource factionResource in list)
			{
				this.proposedResourceSales.Add(factionResource, 0);
			}
			this.resourceSalesList.SetListSize<SellResourceListItemController>(this.proposedResourceSales.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator2 = this.resourceSalesList.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (GeneralControlsController.<>o__376.<>p__0 == null)
					{
						GeneralControlsController.<>o__376.<>p__0 = CallSite<Func<CallSite, object, SellResourceListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SellResourceListItemController), typeof(GeneralControlsController)));
					}
					SellResourceListItemController sellResourceListItemController = GeneralControlsController.<>o__376.<>p__0.Target(GeneralControlsController.<>o__376.<>p__0, enumerator2.Current);
					sellResourceListItemController.Initialize(this, list[num++]);
					sellResourceListItemController.UpdateListItem(0);
				}
			}
			this.totalSaleValueText.SetText("0");
			this.confirmSaleButton.interactable = false;
			base.gameTime.Pause();
		}

		// Token: 0x06004F01 RID: 20225 RVA: 0x00220BD0 File Offset: 0x0021EDD0
		private void UpdateResourcesPanel()
		{
			using (IEnumerator<object> enumerator = this.resourceSalesList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (GeneralControlsController.<>o__377.<>p__0 == null)
					{
						GeneralControlsController.<>o__377.<>p__0 = CallSite<Func<CallSite, object, SellResourceListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SellResourceListItemController), typeof(GeneralControlsController)));
					}
					SellResourceListItemController sellResourceListItemController = GeneralControlsController.<>o__377.<>p__0.Target(GeneralControlsController.<>o__377.<>p__0, enumerator.Current);
					if (sellResourceListItemController.resource != FactionResource.None)
					{
						sellResourceListItemController.UpdateListItem(this.proposedResourceSales[sellResourceListItemController.resource]);
					}
				}
			}
			float num = this.proposedResourceSales.Sum<KeyValuePair<FactionResource, int>>((KeyValuePair<FactionResource, int> x) => (float)x.Value * TIGlobalValuesState.GlobalValues.GetModifiedResourceMarketValueForSelling(base.activePlayer, x.Key));
			this.totalSaleValueText.SetText(TIUtilities.FormatSmallNumber(num, 7, 0, true, false));
			this.confirmSaleButton.interactable = num > 0f;
		}

		// Token: 0x06004F02 RID: 20226 RVA: 0x00220CB8 File Offset: 0x0021EEB8
		private void ResetResourcesPanel()
		{
			using (IEnumerator<object> enumerator = this.resourceSalesList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (GeneralControlsController.<>o__378.<>p__0 == null)
					{
						GeneralControlsController.<>o__378.<>p__0 = CallSite<Func<CallSite, object, SellResourceListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SellResourceListItemController), typeof(GeneralControlsController)));
					}
					SellResourceListItemController sellResourceListItemController = GeneralControlsController.<>o__378.<>p__0.Target(GeneralControlsController.<>o__378.<>p__0, enumerator.Current);
					this.proposedResourceSales[sellResourceListItemController.resource] = 0;
				}
			}
			this.UpdateResourcesPanel();
		}

		// Token: 0x06004F03 RID: 20227 RVA: 0x00220D58 File Offset: 0x0021EF58
		public void OnSelectInputField()
		{
			TIInputManager.BlockKeybindings();
		}

		// Token: 0x06004F04 RID: 20228 RVA: 0x00220D5F File Offset: 0x0021EF5F
		public void OnDeSelectInputField()
		{
			TIInputManager.RestoreKeybindings();
		}

		// Token: 0x06004F05 RID: 20229 RVA: 0x00220D68 File Offset: 0x0021EF68
		public void ChangeProposedSale(FactionResource resource, int value, bool increment = true)
		{
			if (increment)
			{
				Dictionary<FactionResource, int> dictionary = this.proposedResourceSales;
				dictionary[resource] += value;
			}
			else
			{
				this.proposedResourceSales[resource] = value;
			}
			this.proposedResourceSales[resource] = Mathf.Clamp(this.proposedResourceSales[resource], 0, (int)Math.Truncate((double)base.activePlayer.GetCurrentResourceAmount(resource)));
			this.UpdateResourcesPanel();
		}

		// Token: 0x06004F06 RID: 20230 RVA: 0x00220DD7 File Offset: 0x0021EFD7
		public void OnResetSaleClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			this.ResetResourcesPanel();
		}

		// Token: 0x06004F07 RID: 20231 RVA: 0x00220DEB File Offset: 0x0021EFEB
		public void OnConfirmSaleClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			base.activePlayer.playerControl.StartAction(new SellSpaceResourcesToEarthAction(base.activePlayer, this.proposedResourceSales));
			this.ResetResourcesPanel();
		}

		// Token: 0x06004F08 RID: 20232 RVA: 0x00220E20 File Offset: 0x0021F020
		public void OnCloseSellResourcesPanelClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.resourceSalePanel.SetActive(false);
		}

		// Token: 0x06004F09 RID: 20233 RVA: 0x00220E3A File Offset: 0x0021F03A
		public void RefreshAlienThreatPanel(AlienThreatUpdated e)
		{
			this.RefreshAlienThreatPanel();
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06004F0A RID: 20234 RVA: 0x00220E44 File Offset: 0x0021F044
		public string alienThreatTip
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder(Loc.T("UI.Intel.AlienThreatTip"));
				if (base.activePlayer.GetLastDateofFixedAlienHate() != null)
				{
					stringBuilder.AppendLine().AppendLine().AppendLine(Loc.T("UI.Intel.AlienThreatFixed", new object[] { base.activePlayer.GetLastDateofFixedAlienHate().ToCustomDateString() }));
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06004F0B RID: 20235 RVA: 0x00220EB0 File Offset: 0x0021F0B0
		public void RefreshAlienThreatPanel()
		{
			if (!base.activePlayer.IsAlienProxy && TIEffectsState.SumEffectsModifiers(Context.DetectAlienActivity, base.activePlayer, 0f, null) >= 3f && !TIGlobalValuesState.isSpaceCombatEnabled)
			{
				this.alienThreatPanel.SetActive(true);
				float alienFactionHateWarValue = TemplateManager.global.alienFactionHateWarValue;
				float estimatedAlienHate = base.activePlayer.GetEstimatedAlienHate();
				TIFactionGoalState tifactionGoalState = GameStateManager.AlienFaction().FindGoals(GoalType.WarOnFaction, GameStateManager.AlienFaction(), base.activePlayer, TIFactionState.GoalFilter.none, true).FirstOrDefault<TIFactionGoalState>();
				float num = ((tifactionGoalState != null) ? 1f : (estimatedAlienHate / alienFactionHateWarValue));
				if (tifactionGoalState != null)
				{
					FactionGoal_WarOnFaction factionGoal_WarOnFaction = tifactionGoalState as FactionGoal_WarOnFaction;
					if (factionGoal_WarOnFaction != null && factionGoal_WarOnFaction.IsTotalWar)
					{
						this.alienAlertLights[0].color = new Color(1f, 0.2f, 0.2f);
						this.alienAlertLights[1].color = new Color(1f, 0.2f, 0.2f);
						this.alienAlertLights[2].color = new Color(1f, 0.2f, 0.2f);
						this.alienAlertLights[3].color = new Color(1f, 0.2f, 0.2f);
						this.alienAlertLights[4].color = new Color(1f, 0.2f, 0.2f);
						goto IL_0298;
					}
				}
				this.alienAlertLights[0].color = ((num >= 0.2f) ? new Color(0f, 0.5f, 0f) : new Color(0.25f, 0.25f, 0.25f));
				this.alienAlertLights[1].color = ((num >= 0.4f) ? new Color(1f, 1f, 0f) : new Color(0.25f, 0.25f, 0.25f));
				this.alienAlertLights[2].color = ((num >= 0.6f) ? new Color(1f, 0.8f, 0f) : new Color(0.25f, 0.25f, 0.25f));
				this.alienAlertLights[3].color = ((num >= 0.8f) ? new Color(1f, 0.6f, 0f) : new Color(0.25f, 0.25f, 0.25f));
				this.alienAlertLights[4].color = ((num >= 1f) ? new Color(1f, 0.2f, 0.2f) : new Color(0.25f, 0.25f, 0.25f));
				IL_0298:
				this.alienThreatUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_IntelScreenCanvas_AlienThreat, false, true);
				return;
			}
			this.alienThreatPanel.SetActive(false);
		}

		// Token: 0x06004F0C RID: 20236 RVA: 0x00221174 File Offset: 0x0021F374
		private void InitializeAlarmPanel()
		{
			this.alarmPanel.SetActive(false);
			this.alarmPanelHeader.SetText(Loc.T("UI.GeneralControls.Alarm.SetAlarmHeader"));
			this.resetProposedAlarmTimeButtonText.SetText(Loc.T("UI.GeneralControls.Alarm.ResetTime"));
			this.confirmAlarmAndCloseButtonText.SetText(Loc.T("UI.GeneralControls.Alarm.ConfirmAlarmAndCloseButtonText"));
			this.confirmAlarmAndDoAnotherButtonText.SetText(Loc.T("UI.GeneralControls.Alarm.ConfirmAlarmAndDoAnotherButtonText"));
			this.cancelAlarmButtonText.SetText(Loc.T("UI.GeneralControls.Alarm.CancelAlarmButtonText"));
			this.proposedAlarmText.SetTextWithoutNotify(Loc.T("UI.GeneralControls.Alarm.Helper"));
			this.placeholderText.SetText(Loc.T("UI.GeneralControls.Alarm.Helper"));
			this.openCalendarButtonText.SetText(Loc.T("UI.GeneralControls.Alarm.OpenCalendarButtonText"));
			this.alarmMinuteDropdown.ClearOptions();
			for (int i = 0; i <= 59; i++)
			{
				this.alarmMinuteDropdown.options.Add(new TMP_Dropdown.OptionData
				{
					text = i.ToString("D2")
				});
			}
			this.alarmHourDropdown.ClearOptions();
			for (int j = 0; j < 24; j++)
			{
				DateTime dateTime = new DateTime(2000, 1, 1, j, 0, 0);
				this.alarmHourDropdown.options.Add(new TMP_Dropdown.OptionData
				{
					text = dateTime.ToString("HH")
				});
			}
			this.alarmMonthDropdown.ClearOptions();
			for (int k = 1; k <= 12; k++)
			{
				this.alarmMonthDropdown.options.Add(new TMP_Dropdown.OptionData
				{
					text = TIDateTime.GetMonthString(k)
				});
			}
		}

		// Token: 0x06004F0D RID: 20237 RVA: 0x00221300 File Offset: 0x0021F500
		public void OpenAlarmPanel(TIDateTime setTime, string defaultString = "")
		{
			TIInputManager.BlockKeybindings();
			base.gameTime.PauseAndBlock();
			this.alarmYearDropdown.ClearOptions();
			for (int i = 0; i < 5; i++)
			{
				this.alarmYearDropdown.options.Add(new TMP_Dropdown.OptionData
				{
					text = (TITimeState.Now().year + i).ToString()
				});
			}
			this.SetDayDropdown(setTime.month, setTime.year);
			this.ProposeAlarm(setTime);
			if (defaultString != "")
			{
				this.proposedAlarmText.text = defaultString;
			}
			else
			{
				this.proposedAlarmText.SetTextWithoutNotify(string.Empty);
			}
			this.openCalendarButton.gameObject.SetActive(!base.canvasManager.IsShowingInfoScreen<CouncilGridController>());
			this.alarmPanel.SetActive(true);
		}

		// Token: 0x06004F0E RID: 20238 RVA: 0x002213D4 File Offset: 0x0021F5D4
		public void OnResetAlarmPanelTime()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			TIDateTime tidateTime = TITimeState.Now();
			tidateTime.AddHours(1.0);
			this.ProposeAlarm(tidateTime);
		}

		// Token: 0x06004F0F RID: 20239 RVA: 0x0022140C File Offset: 0x0021F60C
		public void OnOpenAlarmPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			TIDateTime tidateTime = TITimeState.Now();
			tidateTime.AddHours(1.0);
			this.OpenAlarmPanel(tidateTime, "");
		}

		// Token: 0x06004F10 RID: 20240 RVA: 0x00221448 File Offset: 0x0021F648
		private void ProposeAlarm(TIDateTime setTime)
		{
			TIDateTime tidateTime = TITimeState.Now();
			if (setTime <= tidateTime)
			{
				setTime = new TIDateTime(tidateTime);
				setTime.AddSeconds(60.0);
			}
			TIDateTime tidateTime2 = new TIDateTime(tidateTime);
			tidateTime2.AddYears(5);
			tidateTime2.AddSeconds(60.0);
			if (setTime > tidateTime2)
			{
				setTime = new TIDateTime(tidateTime2);
				setTime.AddSeconds(-60.0);
			}
			this.proposedAlarmTime = new TIDateTime(setTime);
			this.SetDayDropdown(setTime.month, setTime.year);
			this.alarmMinuteDropdown.SetValueWithoutNotify(this.proposedAlarmTime.minute);
			this.alarmMinuteDropdown.captionText.SetText(this.proposedAlarmTime.minute.ToString("D2"));
			this.alarmMinuteDropdown.RefreshShownValue();
			this.alarmHourDropdown.SetValueWithoutNotify(this.proposedAlarmTime.hour);
			this.alarmHourDropdown.captionText.SetText(this.proposedAlarmTime.hour.ToString("HH"));
			this.alarmHourDropdown.RefreshShownValue();
			this.alarmDayDropdown.SetValueWithoutNotify(this.proposedAlarmTime.day - 1);
			this.alarmDayDropdown.captionText.SetText(this.proposedAlarmTime.day.ToString());
			this.alarmDayDropdown.RefreshShownValue();
			this.alarmMonthDropdown.SetValueWithoutNotify(this.proposedAlarmTime.month - 1);
			this.alarmMonthDropdown.captionText.SetText(TIDateTime.GetMonthString(this.proposedAlarmTime.month));
			this.alarmMonthDropdown.RefreshShownValue();
			this.alarmYearDropdown.SetValueWithoutNotify(this.proposedAlarmTime.year - tidateTime.year);
			this.alarmYearDropdown.captionText.SetText(this.proposedAlarmTime.year.ToString());
			this.alarmYearDropdown.RefreshShownValue();
			this.confirmCloseButton.interactable = this.proposedAlarmTime > tidateTime && this.proposedAlarmTime < tidateTime2;
			this.confirmContinueButton.interactable = this.proposedAlarmTime > tidateTime && this.proposedAlarmTime < tidateTime2;
			this.decreaseMinuteButton.interactable = this.proposedAlarmTime > tidateTime;
			this.increaseMinuteButton.interactable = this.proposedAlarmTime < tidateTime2;
			this.decreaseHourButton.interactable = this.proposedAlarmTime > tidateTime;
			this.increaseHourButton.interactable = this.proposedAlarmTime < tidateTime2;
			this.decreaseDayButton.interactable = this.proposedAlarmTime > tidateTime;
			this.increaseDayButton.interactable = this.proposedAlarmTime < tidateTime2;
			this.decreaseMonthButton.interactable = this.proposedAlarmTime > tidateTime;
			this.increaseMonthButton.interactable = this.proposedAlarmTime < tidateTime2;
			this.decreaseYearButton.interactable = this.proposedAlarmTime > tidateTime;
			this.increaseYearButton.interactable = this.proposedAlarmTime < tidateTime2;
		}

		// Token: 0x06004F11 RID: 20241 RVA: 0x00221768 File Offset: 0x0021F968
		public void ProposeAlarmFromSettings()
		{
			if (this.proposedAlarmTime.month != this.alarmMonthDropdown.value + 1 || (this.alarmMonthDropdown.value == 1 && this.proposedAlarmTime.year - TITimeState.Now().year != this.alarmYearDropdown.value))
			{
				int day = this.proposedAlarmTime.day;
				this.proposedAlarmTime.month = this.alarmMonthDropdown.value + 1;
				int num = this.SetDayDropdown(this.proposedAlarmTime.month, this.proposedAlarmTime.year);
				if (day > num)
				{
					this.proposedAlarmTime.day = num;
				}
				else
				{
					this.proposedAlarmTime.day = day;
					this.alarmDayDropdown.SetValueWithoutNotify(this.proposedAlarmTime.day);
				}
			}
			TIDateTime tidateTime = new TIDateTime
			{
				minute = this.alarmMinuteDropdown.value,
				hour = this.alarmHourDropdown.value,
				day = this.alarmDayDropdown.value + 1,
				month = this.alarmMonthDropdown.value + 1,
				year = TITimeState.Now().year + this.alarmYearDropdown.value
			};
			this.ProposeAlarm(tidateTime);
		}

		// Token: 0x06004F12 RID: 20242 RVA: 0x002218A9 File Offset: 0x0021FAA9
		public void OnAlarmDropdownChanged()
		{
			this.ProposeAlarmFromSettings();
		}

		// Token: 0x06004F13 RID: 20243 RVA: 0x002218B4 File Offset: 0x0021FAB4
		private int SetDayDropdown(int month, int year)
		{
			int num = DateTime.DaysInMonth(year, month);
			this.alarmDayDropdown.ClearOptions();
			for (int i = 1; i <= num; i++)
			{
				this.alarmDayDropdown.options.Add(new TMP_Dropdown.OptionData
				{
					text = i.ToString()
				});
			}
			return num;
		}

		// Token: 0x06004F14 RID: 20244 RVA: 0x00221903 File Offset: 0x0021FB03
		public void OnOpenCalendarFromAlarmPanel()
		{
			this.Councilors();
			base.canvasManager.GetInfoScreen<CouncilGridController>().ForceOpenCalendar();
			this.openCalendarButton.gameObject.SetActive(false);
		}

		// Token: 0x06004F15 RID: 20245 RVA: 0x0022192C File Offset: 0x0021FB2C
		public void OnCloseAlarmPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.alarmPanel.SetActive(false);
			base.gameTime.UnBlock();
			TIInputManager.RestoreKeybindings();
		}

		// Token: 0x06004F16 RID: 20246 RVA: 0x00221958 File Offset: 0x0021FB58
		public void OnConfirmAlarm(bool alsoClose)
		{
			if (!(this.proposedAlarmTime > TITimeState.Now()))
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				return;
			}
			base.activePlayer.playerControl.StartAction(new SetUserAlarmAction(base.activePlayer, base.activePlayer, AlarmType.PlayerAlarm, this.proposedAlarmTime, this.proposedAlarmText.text));
			if (alsoClose)
			{
				this.OnCloseAlarmPanel();
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
		}

		// Token: 0x06004F17 RID: 20247 RVA: 0x002219D0 File Offset: 0x0021FBD0
		public void CycleMinute(bool forward)
		{
			TIDateTime tidateTime = new TIDateTime(this.proposedAlarmTime);
			tidateTime.AddSeconds((double)(forward ? 60 : (-60)));
			AudioManager.PlayOneShot(forward ? "event:/SFX/UI_SFX/trig_SFX_CycleForward" : "event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.ProposeAlarm(tidateTime);
		}

		// Token: 0x06004F18 RID: 20248 RVA: 0x00221A18 File Offset: 0x0021FC18
		public void CycleHour(bool forward)
		{
			TIDateTime tidateTime = new TIDateTime(this.proposedAlarmTime);
			tidateTime.AddHours((double)(forward ? 1 : (-1)));
			AudioManager.PlayOneShot(forward ? "event:/SFX/UI_SFX/trig_SFX_CycleForward" : "event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.ProposeAlarm(tidateTime);
		}

		// Token: 0x06004F19 RID: 20249 RVA: 0x00221A5C File Offset: 0x0021FC5C
		public void CycleDay(bool forward)
		{
			TIDateTime tidateTime = new TIDateTime(this.proposedAlarmTime);
			tidateTime.AddDays((float)(forward ? 1 : (-1)));
			AudioManager.PlayOneShot(forward ? "event:/SFX/UI_SFX/trig_SFX_CycleForward" : "event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.ProposeAlarm(tidateTime);
		}

		// Token: 0x06004F1A RID: 20250 RVA: 0x00221AA0 File Offset: 0x0021FCA0
		public void CycleMonth(bool forward)
		{
			TIDateTime tidateTime = new TIDateTime(this.proposedAlarmTime);
			tidateTime.AddMonths(forward ? 1 : (-1));
			AudioManager.PlayOneShot(forward ? "event:/SFX/UI_SFX/trig_SFX_CycleForward" : "event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.ProposeAlarm(tidateTime);
		}

		// Token: 0x06004F1B RID: 20251 RVA: 0x00221AE4 File Offset: 0x0021FCE4
		public void CycleYear(bool forward)
		{
			TIDateTime tidateTime = new TIDateTime(this.proposedAlarmTime);
			tidateTime.AddYears(forward ? 1 : (-1));
			AudioManager.PlayOneShot(forward ? "event:/SFX/UI_SFX/trig_SFX_CycleForward" : "event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			this.ProposeAlarm(tidateTime);
		}

		// Token: 0x06004F1C RID: 20252 RVA: 0x00221B27 File Offset: 0x0021FD27
		public override void SetUltraWideScaling()
		{
			base.SetUltraWideScaling();
			if (!TutorialTip.InstanceNull)
			{
				TutorialTip.Instance.SetCanvasScaling();
			}
		}

		// Token: 0x040031AA RID: 12714
		public Image factionIcon;

		// Token: 0x040031AB RID: 12715
		public TooltipTrigger objectivesTooltipTrigger;

		// Token: 0x040031AC RID: 12716
		[Header("Tutorials")]
		public UITutorialController mainHUDTutorialController;

		// Token: 0x040031AD RID: 12717
		public UITutorialController introTutorialNewController;

		// Token: 0x040031AE RID: 12718
		public UITutorialController sellResourcesTutorialController;

		// Token: 0x040031AF RID: 12719
		public GameObject fakeTutorialWindow;

		// Token: 0x040031B0 RID: 12720
		public GameObject introOptinHighlightDummy;

		// Token: 0x040031B1 RID: 12721
		[Header("Resources Data")]
		public TMP_Text incomeInfoText;

		// Token: 0x040031B2 RID: 12722
		public TooltipTrigger moneyTooltipTrigger;

		// Token: 0x040031B3 RID: 12723
		public TMP_Text influenceInfoText;

		// Token: 0x040031B4 RID: 12724
		public TooltipTrigger influenceTooltipTrigger;

		// Token: 0x040031B5 RID: 12725
		public TMP_Text operationInfoText;

		// Token: 0x040031B6 RID: 12726
		public TooltipTrigger opsTooltipTrigger;

		// Token: 0x040031B7 RID: 12727
		public TMP_Text researchInfoText;

		// Token: 0x040031B8 RID: 12728
		public TooltipTrigger researchTooltipTrigger;

		// Token: 0x040031B9 RID: 12729
		public Image controlPointImage;

		// Token: 0x040031BA RID: 12730
		public TMP_Text controlPointMaintenanceText;

		// Token: 0x040031BB RID: 12731
		public TooltipTrigger controlPointMaintenanceTrigger;

		// Token: 0x040031BC RID: 12732
		public TMP_Text boostInfoText;

		// Token: 0x040031BD RID: 12733
		public TooltipTrigger boostTooltipTrigger;

		// Token: 0x040031BE RID: 12734
		public TMP_Text missionControlInfoText;

		// Token: 0x040031BF RID: 12735
		public TooltipTrigger missionControlTooltipTrigger;

		// Token: 0x040031C0 RID: 12736
		public TMP_Text waterInfoText;

		// Token: 0x040031C1 RID: 12737
		public TooltipTrigger waterTooltipTrigger;

		// Token: 0x040031C2 RID: 12738
		public TMP_Text volatilesInfoText;

		// Token: 0x040031C3 RID: 12739
		public TooltipTrigger volatilesTooltipTrigger;

		// Token: 0x040031C4 RID: 12740
		public TMP_Text baseMetalsInfoText;

		// Token: 0x040031C5 RID: 12741
		public TooltipTrigger baseMetalsTooltipTrigger;

		// Token: 0x040031C6 RID: 12742
		public TMP_Text nobleMetalsInfoText;

		// Token: 0x040031C7 RID: 12743
		public TooltipTrigger nobleMetalsTooltipTrigger;

		// Token: 0x040031C8 RID: 12744
		public TMP_Text fissilesInfoText;

		// Token: 0x040031C9 RID: 12745
		public TooltipTrigger fissilesTooltipTrigger;

		// Token: 0x040031CA RID: 12746
		public TMP_Text antimatterInfoText;

		// Token: 0x040031CB RID: 12747
		public TooltipTrigger antimatterTooltipTrigger;

		// Token: 0x040031CC RID: 12748
		public TMP_Text exoticsInfoText;

		// Token: 0x040031CD RID: 12749
		public TooltipTrigger exoticsTooltipTrigger;

		// Token: 0x040031CE RID: 12750
		public Transform waterPanel;

		// Token: 0x040031CF RID: 12751
		public Transform volatilesPanel;

		// Token: 0x040031D0 RID: 12752
		public Transform baseMetalsPanel;

		// Token: 0x040031D1 RID: 12753
		public Transform nobleMetalsPanel;

		// Token: 0x040031D2 RID: 12754
		public Transform fissilesPanel;

		// Token: 0x040031D3 RID: 12755
		public Transform antimatterPanel;

		// Token: 0x040031D4 RID: 12756
		public Transform exoticsPanel;

		// Token: 0x040031D5 RID: 12757
		private bool resourcesDataDirty;

		// Token: 0x040031D6 RID: 12758
		[Header("Button Tips")]
		public TooltipTrigger earthButtonTooltip;

		// Token: 0x040031D7 RID: 12759
		public TooltipTrigger spaceButtonTooltip;

		// Token: 0x040031D8 RID: 12760
		public TooltipTrigger councilButtonTooltip;

		// Token: 0x040031D9 RID: 12761
		public TooltipTrigger nationsButtonTooltip;

		// Token: 0x040031DA RID: 12762
		public TooltipTrigger habsButtonTooltip;

		// Token: 0x040031DB RID: 12763
		public TooltipTrigger fleetsButtonTooltip;

		// Token: 0x040031DC RID: 12764
		public TooltipTrigger researchButtonTooltip;

		// Token: 0x040031DD RID: 12765
		public TooltipTrigger intelButtonTooltip;

		// Token: 0x040031DE RID: 12766
		public TooltipTrigger eventSummaryButtonTooltipExpand;

		// Token: 0x040031DF RID: 12767
		public TooltipTrigger eventSummaryButtonTooltipMinimize;

		// Token: 0x040031E0 RID: 12768
		public Image[] techWinnerLights;

		// Token: 0x040031E1 RID: 12769
		public Image[] techWinnerIndicators;

		// Token: 0x040031E2 RID: 12770
		[Header("Speed Controls")]
		public TMP_Text timeText;

		// Token: 0x040031E3 RID: 12771
		public TMP_Text dateText;

		// Token: 0x040031E4 RID: 12772
		public TMP_Text speedText;

		// Token: 0x040031E5 RID: 12773
		public TMP_Text speedPausedText;

		// Token: 0x040031E6 RID: 12774
		public ListManagerBase TimePipsList;

		// Token: 0x040031E7 RID: 12775
		public TooltipTrigger speedTooltipTrigger;

		// Token: 0x040031E8 RID: 12776
		public Image pauseBlockedImage;

		// Token: 0x040031E9 RID: 12777
		private DateTime displayedSimTime;

		// Token: 0x040031EA RID: 12778
		[Header("Finder")]
		public Canvas finderCanvas;

		// Token: 0x040031EB RID: 12779
		public Canvas finderRootCanvas;

		// Token: 0x040031EC RID: 12780
		public RectTransform finderTransform;

		// Token: 0x040031ED RID: 12781
		public RectTransform finderViewport;

		// Token: 0x040031EE RID: 12782
		public RectTransform finderContent;

		// Token: 0x040031EF RID: 12783
		public FinderListAdapter finderListAdapter;

		// Token: 0x040031F0 RID: 12784
		public List<FinderListItemModel> finderListModels = new List<FinderListItemModel>();

		// Token: 0x040031F1 RID: 12785
		public TMP_Dropdown mapModeDropdown;

		// Token: 0x040031F2 RID: 12786
		public TMP_Text mapColorDescText;

		// Token: 0x040031F3 RID: 12787
		public TMP_Text finderTitleText;

		// Token: 0x040031F4 RID: 12788
		public GameObject mapColorControlPanel;

		// Token: 0x040031F5 RID: 12789
		public GameObject MapModeFlagObject;

		// Token: 0x040031F6 RID: 12790
		public GameObject MapModeEarthObject;

		// Token: 0x040031F7 RID: 12791
		public Image MapModeFlagSprite;

		// Token: 0x040031F8 RID: 12792
		public Button finderMinimizeButton;

		// Token: 0x040031F9 RID: 12793
		public Button finderCouncilorsButton;

		// Token: 0x040031FA RID: 12794
		public Button finderArmiesButton;

		// Token: 0x040031FB RID: 12795
		public Button finderHabsButton;

		// Token: 0x040031FC RID: 12796
		public Button finderFleetsButton;

		// Token: 0x040031FD RID: 12797
		public Sprite finderFilterOffSprite;

		// Token: 0x040031FE RID: 12798
		public Sprite finderFilterOnSprite;

		// Token: 0x040031FF RID: 12799
		private int finderSelectedIndex;

		// Token: 0x04003200 RID: 12800
		private bool showFinderCouncilors = true;

		// Token: 0x04003201 RID: 12801
		private bool showFinderArmies = true;

		// Token: 0x04003202 RID: 12802
		private bool showFinderHabs = true;

		// Token: 0x04003203 RID: 12803
		private bool showFinderFleets = true;

		// Token: 0x04003204 RID: 12804
		private bool finderEditModeEnabled;

		// Token: 0x04003205 RID: 12805
		private bool storedFinderStatus;

		// Token: 0x04003206 RID: 12806
		private bool finderDataDirty;

		// Token: 0x04003207 RID: 12807
		private bool finderToggleExclusive;

		// Token: 0x04003208 RID: 12808
		private bool finderInit;

		// Token: 0x04003209 RID: 12809
		[Header("Targeting Panel")]
		public Canvas targetingPanel;

		// Token: 0x0400320A RID: 12810
		public RectTransform targetingPanelTransform;

		// Token: 0x0400320B RID: 12811
		public TMP_Text targetingHeaderString;

		// Token: 0x0400320C RID: 12812
		public TMP_Text targetingHeaderTargetString;

		// Token: 0x0400320D RID: 12813
		public ListManagerBase targetingList;

		// Token: 0x0400320E RID: 12814
		private TIGameState originalTarget;

		// Token: 0x0400320F RID: 12815
		private TIGameState currentTarget;

		// Token: 0x04003210 RID: 12816
		private List<TIGameState> targetListForLocation;

		// Token: 0x04003211 RID: 12817
		private bool showAssignedCouncilorsInTargetingPanel;

		// Token: 0x04003212 RID: 12818
		public TMP_Text showAssignedCouncilorsText;

		// Token: 0x04003213 RID: 12819
		[Header("Councilor Chat")]
		private TINotificationQueueState notificationQueue;

		// Token: 0x04003214 RID: 12820
		public Animator councilorChatAnimator;

		// Token: 0x04003215 RID: 12821
		public Image councilorChatImage;

		// Token: 0x04003216 RID: 12822
		public TMP_Text councilorChatText;

		// Token: 0x04003217 RID: 12823
		[Header("Resource Sale Panel")]
		public GameObject resourceSalePanel;

		// Token: 0x04003218 RID: 12824
		public TMP_Text resourceSaleHeader;

		// Token: 0x04003219 RID: 12825
		public TMP_Text confirmSaleButtonText;

		// Token: 0x0400321A RID: 12826
		public TMP_Text resetButtonText;

		// Token: 0x0400321B RID: 12827
		public TMP_Text cancelButtonText;

		// Token: 0x0400321C RID: 12828
		public TMP_Text totalSaleText;

		// Token: 0x0400321D RID: 12829
		public TMP_Text totalSaleValueText;

		// Token: 0x0400321E RID: 12830
		private Dictionary<FactionResource, int> proposedResourceSales;

		// Token: 0x0400321F RID: 12831
		public ListManagerBase resourceSalesList;

		// Token: 0x04003220 RID: 12832
		public Button confirmSaleButton;

		// Token: 0x04003221 RID: 12833
		[Header("Alien Threat Panel")]
		public UITutorialController alienThreatUITutorialController;

		// Token: 0x04003222 RID: 12834
		public GameObject alienThreatPanel;

		// Token: 0x04003223 RID: 12835
		public Image alienAlertAlienIcon;

		// Token: 0x04003224 RID: 12836
		public Image[] alienAlertLights;

		// Token: 0x04003225 RID: 12837
		public TooltipTrigger alienAlertTip;

		// Token: 0x04003226 RID: 12838
		[Header("Global Search Panel")]
		public GameObject searchObject;

		// Token: 0x04003227 RID: 12839
		public TMP_Text globalSearchTextTitle;

		// Token: 0x04003228 RID: 12840
		public GlobalSearchListAdapter globalSearchListAdapter;

		// Token: 0x04003229 RID: 12841
		public List<GlobalSearchListItemModel> globalSearchListItemModels = new List<GlobalSearchListItemModel>();

		// Token: 0x0400322A RID: 12842
		public TMP_InputField searchInputField;

		// Token: 0x0400322B RID: 12843
		[Header("Other")]
		public GameObject PauseButton;

		// Token: 0x0400322C RID: 12844
		public GameObject PlayButton;

		// Token: 0x0400322D RID: 12845
		public Button playButtonComponent;

		// Token: 0x0400322E RID: 12846
		public GameObject missionPhaseReportButtonExpand;

		// Token: 0x0400322F RID: 12847
		public GameObject missionPhaseReportButtonMinimize;

		// Token: 0x04003230 RID: 12848
		public GameObject milestonePanel;

		// Token: 0x04003231 RID: 12849
		public Image milestoneIcon;

		// Token: 0x04003232 RID: 12850
		public TMP_Text milestoneText;

		// Token: 0x04003233 RID: 12851
		public TooltipTrigger milestoneTooltip;

		// Token: 0x04003234 RID: 12852
		public List<GameObject> openTutorialObject = new List<GameObject>();

		// Token: 0x04003235 RID: 12853
		public List<TMP_Text> tutorialDescriptorText = new List<TMP_Text>();

		// Token: 0x04003236 RID: 12854
		public GameObject SystemClockObject;

		// Token: 0x04003237 RID: 12855
		public TMP_Text SystemClockText;

		// Token: 0x04003238 RID: 12856
		private NotificationScreenController notifications;

		// Token: 0x04003239 RID: 12857
		public List<GeneralControlsController.HeldTutorialItem> heldTutorialItem = new List<GeneralControlsController.HeldTutorialItem>();

		// Token: 0x0400323A RID: 12858
		public bool isHoldingTutorial;

		// Token: 0x0400323B RID: 12859
		[HideInInspector]
		public static MapColorationStyle mapColorationStyle;

		// Token: 0x04003241 RID: 12865
		private bool infoScreenOpen;

		// Token: 0x04003242 RID: 12866
		private CameraManager cameraManager;

		// Token: 0x04003244 RID: 12868
		private static readonly GeneralControlsController.FinderItemComparer comparer = new GeneralControlsController.FinderItemComparer();

		// Token: 0x04003248 RID: 12872
		private bool suppressCycleMapModeAudio;

		// Token: 0x04003249 RID: 12873
		private readonly WaitForSeconds fewSecs = new WaitForSeconds(3f);

		// Token: 0x0400324A RID: 12874
		private const int finderPanelBaseSize = 6;

		// Token: 0x0400324B RID: 12875
		private const int finderItemHeight = 29;

		// Token: 0x0400324C RID: 12876
		private const int targetingPanelBaseSize = 80;

		// Token: 0x0400324D RID: 12877
		private const int targetingPanelItemHeight = 50;

		// Token: 0x0400324E RID: 12878
		private const int finderMaxHeightUltraWideReduction = 90;

		// Token: 0x0400324F RID: 12879
		private const float finderMinMaxHeightToShutOff = 200f;

		// Token: 0x04003250 RID: 12880
		private const float finderMaxMaxHeight = 845f;

		// Token: 0x04003251 RID: 12881
		public float finderMaxHeight;

		// Token: 0x04003252 RID: 12882
		private int frameCheckedStoredFinderStatus;

		// Token: 0x04003253 RID: 12883
		[Header("Alarm Panel")]
		public GameObject alarmPanel;

		// Token: 0x04003254 RID: 12884
		public TMP_Text alarmPanelHeader;

		// Token: 0x04003255 RID: 12885
		public TMP_Dropdown alarmMinuteDropdown;

		// Token: 0x04003256 RID: 12886
		public TMP_Dropdown alarmHourDropdown;

		// Token: 0x04003257 RID: 12887
		public TMP_Dropdown alarmDayDropdown;

		// Token: 0x04003258 RID: 12888
		public TMP_Dropdown alarmMonthDropdown;

		// Token: 0x04003259 RID: 12889
		public TMP_Dropdown alarmYearDropdown;

		// Token: 0x0400325A RID: 12890
		public TMP_Text resetProposedAlarmTimeButtonText;

		// Token: 0x0400325B RID: 12891
		public TMP_Text confirmAlarmAndCloseButtonText;

		// Token: 0x0400325C RID: 12892
		public TMP_Text confirmAlarmAndDoAnotherButtonText;

		// Token: 0x0400325D RID: 12893
		public TMP_Text cancelAlarmButtonText;

		// Token: 0x0400325E RID: 12894
		public Button confirmCloseButton;

		// Token: 0x0400325F RID: 12895
		public Button confirmContinueButton;

		// Token: 0x04003260 RID: 12896
		public Button decreaseMinuteButton;

		// Token: 0x04003261 RID: 12897
		public Button increaseMinuteButton;

		// Token: 0x04003262 RID: 12898
		public Button decreaseHourButton;

		// Token: 0x04003263 RID: 12899
		public Button increaseHourButton;

		// Token: 0x04003264 RID: 12900
		public Button decreaseDayButton;

		// Token: 0x04003265 RID: 12901
		public Button increaseDayButton;

		// Token: 0x04003266 RID: 12902
		public Button decreaseMonthButton;

		// Token: 0x04003267 RID: 12903
		public Button increaseMonthButton;

		// Token: 0x04003268 RID: 12904
		public Button decreaseYearButton;

		// Token: 0x04003269 RID: 12905
		public Button increaseYearButton;

		// Token: 0x0400326A RID: 12906
		public Button openCalendarButton;

		// Token: 0x0400326B RID: 12907
		public TMP_Text openCalendarButtonText;

		// Token: 0x0400326C RID: 12908
		private TIDateTime proposedAlarmTime;

		// Token: 0x0400326D RID: 12909
		public TMP_InputField proposedAlarmText;

		// Token: 0x0400326E RID: 12910
		public TMP_Text placeholderText;

		// Token: 0x02001079 RID: 4217
		public class HeldTutorialItem
		{
			// Token: 0x040062B8 RID: 25272
			public UITutorialController heldTutorialController;

			// Token: 0x040062B9 RID: 25273
			public CampaignMilestone heldTutorialMilestone;

			// Token: 0x040062BA RID: 25274
			public bool heldTutorialOverrideMilestone;

			// Token: 0x040062BB RID: 25275
			public bool heldTutorialNextFrame;
		}

		// Token: 0x0200107A RID: 4218
		private class FinderItemComparer : IComparer<TIGameState>
		{
			// Token: 0x060082F9 RID: 33529 RVA: 0x00321F76 File Offset: 0x00320176
			public int Compare(TIGameState a, TIGameState b)
			{
				return GeneralControlsController.FinderItemComparer.Weight(a) - GeneralControlsController.FinderItemComparer.Weight(b);
			}

			// Token: 0x060082FA RID: 33530 RVA: 0x00321F88 File Offset: 0x00320188
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			private static int Weight(TIGameState state)
			{
				if (state.isCouncilorState)
				{
					return state.ID + (1 + ((state.ref_faction == GameControl.control.activePlayer) ? 0 : 1) << 24);
				}
				if (state.isArmyState)
				{
					if (state.ref_army.AlienMegafaunaArmy)
					{
						return state.ID + 83886080;
					}
					if (state.ref_army.AlienRegularArmy)
					{
						return state.ID + 67108864;
					}
					return state.ID + (29 - (int)state.ref_army.techLevel << 24);
				}
				else
				{
					if (state.isSpaceFleetState)
					{
						return state.ID + 503316480;
					}
					if (state.isHabState)
					{
						return state.ID + (31 + (state.ref_hab.IsStation ? 3 : 6) - state.ref_hab.tier << 24);
					}
					return state.ID + 536870912;
				}
			}
		}
	}
}
