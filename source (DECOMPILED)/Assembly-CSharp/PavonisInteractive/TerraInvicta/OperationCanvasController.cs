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
using PavonisInteractive.TerraInvicta.Entities;
using PavonisInteractive.TerraInvicta.TIVirtualFleetState;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008A7 RID: 2215
	public class OperationCanvasController : CanvasControllerBase
	{
		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x060053C6 RID: 21446 RVA: 0x0025D622 File Offset: 0x0025B822
		// (set) Token: 0x060053C7 RID: 21447 RVA: 0x0025D629 File Offset: 0x0025B829
		public static OperationCanvasController Singleton { get; private set; }

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x060053C8 RID: 21448 RVA: 0x0025D631 File Offset: 0x0025B831
		// (set) Token: 0x060053C9 RID: 21449 RVA: 0x0025D639 File Offset: 0x0025B839
		public TIGameState targetBase { get; private set; }

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x060053CA RID: 21450 RVA: 0x0025D642 File Offset: 0x0025B842
		// (set) Token: 0x060053CB RID: 21451 RVA: 0x0025D64A File Offset: 0x0025B84A
		public OperationActorState operationType { get; private set; }

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x060053CC RID: 21452 RVA: 0x0025D653 File Offset: 0x0025B853
		private IOperation currentOperationTemplate
		{
			get
			{
				if (!(this.activeButton != null))
				{
					return this.operationTemplateForced;
				}
				return this.activeButton.operationType;
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x060053CD RID: 21453 RVA: 0x0025D675 File Offset: 0x0025B875
		public IOperation SelectedOperation
		{
			get
			{
				return this.currentOperationTemplate;
			}
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x060053CE RID: 21454 RVA: 0x0025D67D File Offset: 0x0025B87D
		public bool IsVisible
		{
			get
			{
				return this.masterOperationCanvas.enabled;
			}
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x060053CF RID: 21455 RVA: 0x0025D68A File Offset: 0x0025B88A
		public bool IsInTargetSelectionMode
		{
			get
			{
				return this.IsVisible && this.selectingTarget;
			}
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x060053D0 RID: 21456 RVA: 0x0025D69C File Offset: 0x0025B89C
		public TIGameState ProspectiveTarget
		{
			get
			{
				if (!this.IsInTargetSelectionMode)
				{
					return null;
				}
				return this.currentTarget;
			}
		}

		// Token: 0x060053D1 RID: 21457 RVA: 0x0025D6B0 File Offset: 0x0025B8B0
		public override void Initialize()
		{
			OperationCanvasController.Singleton = this;
			this.targetDropdownTemplateHeight = this.targetDropdown.template.sizeDelta.y;
			base.Initialize();
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnStartNewMissionPhase), "CouncilorMissionUpdate", null, false, false);
			GameControl.eventManager.AddListener<DeployArmyToRegionRequested>(new EventManager.EventDelegate<DeployArmyToRegionRequested>(this.OnReverseArmyDestinationTriggered), null, null, true, false);
			GameControl.eventManager.AddListener<StartArmyOperation>(new EventManager.EventDelegate<StartArmyOperation>(this.UpdateCanvas), null, null, true, false);
			GameControl.eventManager.AddListener<StartFleetOperation>(new EventManager.EventDelegate<StartFleetOperation>(this.UpdateCanvas), null, null, true, false);
			GameControl.eventManager.AddListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.UpdateCanvas), null, null, true, false);
			GameControl.eventManager.AddListener<StartFactionOperation>(new EventManager.EventDelegate<StartFactionOperation>(this.UpdateCanvas), null, null, true, false);
			GameControl.eventManager.AddListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.UpdateCanvas), null, null, true, false);
			GameControl.eventManager.AddListener<FleetOperationWithDurationComplete>(new EventManager.EventDelegate<FleetOperationWithDurationComplete>(this.UpdateCanvas), null, null, true, false);
			GameControl.eventManager.AddListener<MapActivationChangedEvent>(new EventManager.EventDelegate<MapActivationChangedEvent>(this.OnMapActivationChanged), null, null, true, false);
			GameControl.eventManager.AddListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelected), null, null, true, false);
			GameControl.eventManager.AddListener<SpaceBodySelectedEvent>(new EventManager.EventDelegate<SpaceBodySelectedEvent>(this.NaturalSpaceObjectSelected), null, null, true, false);
			GameControl.eventManager.AddListener<LagrangePointSelectedEvent>(new EventManager.EventDelegate<LagrangePointSelectedEvent>(this.NaturalSpaceObjectSelected), null, null, true, false);
			GameControl.eventManager.AddListener<ArmyMapItemSelected>(new EventManager.EventDelegate<ArmyMapItemSelected>(this.ArmySelected), null, null, false, false);
			GameControl.eventManager.AddListener<CouncilorSelectedOffMap>(new EventManager.EventDelegate<CouncilorSelectedOffMap>(this.OnCouncilorSelected), null, null, true, false);
			GameControl.eventManager.AddListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.OnCouncilorSelected), null, null, true, false);
			GameControl.eventManager.AddListener<FleetAvailabilityChange>(new EventManager.EventDelegate<FleetAvailabilityChange>(this.OnFleetAvailabilityChange), null, null, true, false);
			GameControl.eventManager.AddListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.OnFleetCoreStatusChange), null, null, true, false);
			GameControl.eventManager.AddListener<ForceTrajectorySelectionUI>(new EventManager.EventDelegate<ForceTrajectorySelectionUI>(this.OnForceTrajectorySelectionUI), null, null, true, false);
			GameControl.eventManager.AddListener<ForceTrajectorySelectionUI_NoCurrentTrajectory>(new EventManager.EventDelegate<ForceTrajectorySelectionUI_NoCurrentTrajectory>(this.OnForceTrajectorySelectionUI_NoCurrentTrajectory), null, null, true, false);
			GameControl.eventManager.AddListener<ForceFleetOperation>(new EventManager.EventDelegate<ForceFleetOperation>(this.OnForceFleetOperation), null, null, true, false);
			this.masterOperationCanvas.enabled = false;
			this.operationMasterPanel.enabled = false;
			this.multiSelectArmyCanvas.enabled = false;
			this.changeTrajectoryCanvas.transform.parent.gameObject.SetActive(true);
			this.maximizeButtonGameObject.SetActive(false);
			this.fleetSplitPanel.SetActive(false);
			this.propellantSharingPanel.SetActive(false);
			this.durationReportObject.SetActive(false);
			base.canvasManager.RegisterAssetPanelDisableOrder(AssetPanel.MyFleet, new Action(this.OnDisableMyFleetPanel));
			base.canvasManager.RegisterAssetPanelDisableOrder(AssetPanel.MyArmy, new Action(this.OnDisableMyArmyPanel));
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.SpaceBodyDetail, new Action(this.OnDisableSpaceOpPanel));
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.LagrangeDetail, new Action(this.OnDisableSpaceOpPanel));
			this.targetNameObject.SetActive(true);
			this.changeTrajectoryPromptHeaderText.SetText(Loc.T("UI.Operations.ChangeTrajectoryPrompt"));
			this.changeTrajectoryPromptConfirmText.SetText(Loc.T("UI.Notifications.Confirm"));
			this.changeTrajectoryPromptCancelText.SetText(Loc.T("UI.Notifications.Cancel"));
			this.changeTrajectoryCanvas.enabled = false;
			TargetSelectionTool targetSelectionTool = this.targetSelectionTool;
			targetSelectionTool.onTargetSelected = (TargetSelectionTool.OnTargetSelected)Delegate.Combine(targetSelectionTool.onTargetSelected, new TargetSelectionTool.OnTargetSelected(this.OnTargetSelectionToolElementClicked));
			TargetSelectionTool targetSelectionTool2 = this.targetSelectionTool;
			targetSelectionTool2.onFilterSelected = (TargetSelectionTool.OnFilterSelected)Delegate.Combine(targetSelectionTool2.onFilterSelected, new TargetSelectionTool.OnFilterSelected(this.OnNavigationButtonClicked));
			this.targetSelectionTool.GetHeaderString = delegate(TargetSelectionTool targetSelectionTool_)
			{
				if (targetSelectionTool_.IsInOrbitSelectionMode)
				{
					return Loc.T("UI.Operations.SelectOrbit", new object[] { targetSelectionTool_.Filter.ref_naturalSpaceObject.displayName });
				}
				if (targetSelectionTool_.IsinHabSiteSelectionMode)
				{
					return Loc.T("UI.Operations.SelectHabSite", new object[] { targetSelectionTool_.Filter.ref_spaceBody.displayName });
				}
				return "Unsupported Selection Mode";
			};
			this.targetSelectionTool.Close();
			ThrustProfileTool thrustProfileTool = this.thrustProfileTool;
			thrustProfileTool.onCandidateTrajectoriesComputed = (ThrustProfileTool.OnCandidateTrajectoriesComputed)Delegate.Combine(thrustProfileTool.onCandidateTrajectoriesComputed, new ThrustProfileTool.OnCandidateTrajectoriesComputed(delegate
			{
				this.confirmButton.interactable = this.thrustProfileTool.CanReachTarget;
			}));
			this.thrustProfileTool.GetHeaderString = delegate(ThrustProfileTool thrustProfileTool_)
			{
				TIGameState target = thrustProfileTool_.Target;
				string text = ((target != null) ? target.GetDisplayName(GameControl.control.activePlayer) : null) ?? string.Empty;
				if (thrustProfileTool_.CanReachTarget)
				{
					return Loc.T("UI.Operations.SelectThrustProfile", new object[] { text });
				}
				return Loc.T("UI.Operations.NoThrustProfile", new object[] { text });
			};
			this.CloseThrustProfileTool();
			this.splitAllDamagedButtonText.SetText(Loc.T("UI.Operations.SetDamaged"));
			this.resetSplitFleetButtonText.SetText(Loc.T("UI.Operations.ResetSplitFleet"));
			this.propellantSharingHeader.SetText(Loc.T("UI.Operations.PropellantSharingHeader"));
			this.selectPropellantHeader.SetText(Loc.T("UI.Operations.PropellantTypeHeader"));
			this.giverColumnHeader.SetText(Loc.T("UI.Operations.GiverColumnHeader"));
			this.selectedTakerColumnHeader.SetText(Loc.T("UI.Operations.SelectedTakerColumnHeader"));
			this.availableTakerColumnHeader.SetText(Loc.T("UI.Operations.AvailableTakerColumnHeader"));
			this.resetTakersButtonText.SetText(Loc.T("UI.Operations.ResetSharePropellantButton"));
			this.equalDistroButtonText.SetText(Loc.T("UI.Operations.EqualizeDV"));
			this.ResetTakersButtonTip.SetText("BodyText", Loc.T("UI.Operations.ResetButtonTip"));
			this.EqualizeDistributionButtonTip.SetText("BodyText", Loc.T("UI.Operations.EqualizeButtonTip"));
			this.sharePropellantInstructions.SetText(Loc.T("UI.Operations.ShareInstructions"));
			this.multiSelectArmyHeaderText.SetText(Loc.T("UI.Operations.ArmyGroupHeader"));
			this.InitializeOfficerTransferCanvas();
		}

		// Token: 0x060053D2 RID: 21458 RVA: 0x0025DC14 File Offset: 0x0025BE14
		public override void Show()
		{
			base.Show();
			this.AddListeners();
			this.masterOperationCanvas.enabled = true;
			if (!this.changingInvalidTrajectory)
			{
				this.operationMasterPanel.enabled = true;
				this.UpdateOperationBar();
				return;
			}
			base.StartCoroutine(this.ForceTargetSelectLayoutRefresh());
		}

		// Token: 0x060053D3 RID: 21459 RVA: 0x0025DC61 File Offset: 0x0025BE61
		public override void Hide()
		{
			base.Hide();
			this.RemoveListeners();
			if (this.masterOperationCanvas != null)
			{
				this.masterOperationCanvas.enabled = false;
				this.operationMasterPanel.enabled = false;
			}
		}

		// Token: 0x060053D4 RID: 21460 RVA: 0x0025DC98 File Offset: 0x0025BE98
		public override void Refresh()
		{
			if ((this.actorState == null || this.actorState.archived) && !this.changingInvalidTrajectory)
			{
				this.Shutdown();
			}
			if (this.currentTargeting != null && Input.GetKeyUp(KeyCode.Tab))
			{
				if (TIInputManager.IsShiftKeyDown)
				{
					this.currentTargeting.CycleTargetBackward();
				}
				else
				{
					this.currentTargeting.CycleTargetForward();
				}
			}
			if ((this.operationControlsDirty || (this.actorState != null && TIFrameCounter.FrameCount % 3607 == 0)) && !this.changingInvalidTrajectory)
			{
				this.UpdateOperationControls();
				this.operationControlsDirty = false;
			}
		}

		// Token: 0x060053D5 RID: 21461 RVA: 0x0025DD36 File Offset: 0x0025BF36
		private IEnumerator ForceTargetSelectLayoutRefresh()
		{
			yield return null;
			LayoutElement component = this.targetSelectionTool.GetComponent<LayoutElement>();
			float num = component.flexibleHeight;
			component.flexibleHeight = num + 1f;
			LayoutElement component2 = this.targetSelectionTool.GetComponent<LayoutElement>();
			num = component2.flexibleHeight;
			component2.flexibleHeight = num - 1f;
			yield break;
		}

		// Token: 0x060053D6 RID: 21462 RVA: 0x0025DD48 File Offset: 0x0025BF48
		private void AddListeners()
		{
			GameControl.eventManager.AddListener<FactionResourcesUpdated>(new EventManager.EventDelegate<FactionResourcesUpdated>(this.OnResourcesUpdated), null, base.activePlayer, true, false);
			GameControl.eventManager.AddListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null, null, true, false);
			GameControl.eventManager.AddListener<TargetShipsForFleetSplit>(new EventManager.EventDelegate<TargetShipsForFleetSplit>(this.OnFleetSplitProposed), null, null, false, false);
			GameControl.eventManager.AddListener<DetargetShipForFleetSplit>(new EventManager.EventDelegate<DetargetShipForFleetSplit>(this.OnFleetSplitConcluded), null, null, false, false);
			GameControl.eventManager.AddListener<InitiateSharePropellant>(new EventManager.EventDelegate<InitiateSharePropellant>(this.OnSharePropellantProposed), null, null, false, false);
			GameControl.eventManager.AddListener<InitiateTransferOfficers>(new EventManager.EventDelegate<InitiateTransferOfficers>(this.OnTransferOfficersProposed), null, null, false, false);
			GameControl.eventManager.AddListener<TargetHabSites>(new EventManager.EventDelegate<TargetHabSites>(this.InitiateTargetHabSites), null, null, false, false);
			GameControl.eventManager.AddListener<DeTargetHabSites>(new EventManager.EventDelegate<DeTargetHabSites>(this.EndTargetHabSites), null, null, false, false);
			GameControl.eventManager.AddListener<TargetOrbits>(new EventManager.EventDelegate<TargetOrbits>(this.InitiateTargetOrbits), null, null, false, false);
			GameControl.eventManager.AddListener<DeTargetOrbits>(new EventManager.EventDelegate<DeTargetOrbits>(this.EndTargetOrbits), null, null, false, false);
			GameControl.eventManager.AddListener<SpaceCombatInitiated>(new EventManager.EventDelegate<SpaceCombatInitiated>(this.OnSpaceCombatInitiated), null, null, false, false);
			GameControl.eventManager.AddListener<MultiSelectArmiesSelected>(new EventManager.EventDelegate<MultiSelectArmiesSelected>(this.OnMultiSelectArmiesSelected), null, null, false, false);
			GameControl.eventManager.AddListener<NarrativeEventPushedToPlayer>(new EventManager.EventDelegate<NarrativeEventPushedToPlayer>(this.OnNarrativeEventFired), null, null, false, false);
			GameControl.eventManager.AddListener<PolicyMenuPushedToPlayer>(new EventManager.EventDelegate<PolicyMenuPushedToPlayer>(this.OnPolicyMenuFired), null, null, false, false);
		}

		// Token: 0x060053D7 RID: 21463 RVA: 0x0025DEC8 File Offset: 0x0025C0C8
		private void RemoveListeners()
		{
			GameControl.eventManager.RemoveListener<FactionResourcesUpdated>(new EventManager.EventDelegate<FactionResourcesUpdated>(this.OnResourcesUpdated), null);
			GameControl.eventManager.RemoveListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null);
			GameControl.eventManager.RemoveListener<TargetShipsForFleetSplit>(new EventManager.EventDelegate<TargetShipsForFleetSplit>(this.OnFleetSplitProposed), null);
			GameControl.eventManager.RemoveListener<DetargetShipForFleetSplit>(new EventManager.EventDelegate<DetargetShipForFleetSplit>(this.OnFleetSplitConcluded), null);
			GameControl.eventManager.RemoveListener<InitiateSharePropellant>(new EventManager.EventDelegate<InitiateSharePropellant>(this.OnSharePropellantProposed), null);
			GameControl.eventManager.RemoveListener<InitiateTransferOfficers>(new EventManager.EventDelegate<InitiateTransferOfficers>(this.OnTransferOfficersProposed), null);
			GameControl.eventManager.RemoveListener<TargetHabSites>(new EventManager.EventDelegate<TargetHabSites>(this.InitiateTargetHabSites), null);
			GameControl.eventManager.RemoveListener<DeTargetHabSites>(new EventManager.EventDelegate<DeTargetHabSites>(this.EndTargetHabSites), null);
			GameControl.eventManager.RemoveListener<TargetOrbits>(new EventManager.EventDelegate<TargetOrbits>(this.InitiateTargetOrbits), null);
			GameControl.eventManager.RemoveListener<DeTargetOrbits>(new EventManager.EventDelegate<DeTargetOrbits>(this.EndTargetOrbits), null);
			GameControl.eventManager.RemoveListener<SpaceCombatInitiated>(new EventManager.EventDelegate<SpaceCombatInitiated>(this.OnSpaceCombatInitiated), null);
			GameControl.eventManager.RemoveListener<MultiSelectArmiesSelected>(new EventManager.EventDelegate<MultiSelectArmiesSelected>(this.OnMultiSelectArmiesSelected), null);
		}

		// Token: 0x060053D8 RID: 21464 RVA: 0x0025DFEC File Offset: 0x0025C1EC
		public override void OnDestroy()
		{
			this.RemoveListeners();
			GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.OnStartNewMissionPhase), "CouncilorMissionUpdate");
			GameControl.eventManager.RemoveListener<DeployArmyToRegionRequested>(new EventManager.EventDelegate<DeployArmyToRegionRequested>(this.OnReverseArmyDestinationTriggered), null);
			GameControl.eventManager.RemoveListener<StartArmyOperation>(new EventManager.EventDelegate<StartArmyOperation>(this.UpdateCanvas), null);
			GameControl.eventManager.RemoveListener<StartFleetOperation>(new EventManager.EventDelegate<StartFleetOperation>(this.UpdateCanvas), null);
			GameControl.eventManager.RemoveListener<FleetArrivesAtDestination>(new EventManager.EventDelegate<FleetArrivesAtDestination>(this.UpdateCanvas), null);
			GameControl.eventManager.RemoveListener<StartFactionOperation>(new EventManager.EventDelegate<StartFactionOperation>(this.UpdateCanvas), null);
			GameControl.eventManager.RemoveListener<OperationExecuted>(new EventManager.EventDelegate<OperationExecuted>(this.UpdateCanvas), null);
			GameControl.eventManager.RemoveListener<MapActivationChangedEvent>(new EventManager.EventDelegate<MapActivationChangedEvent>(this.OnMapActivationChanged), null);
			GameControl.eventManager.RemoveListener<FleetSelectedEvent>(new EventManager.EventDelegate<FleetSelectedEvent>(this.FleetSelected), null);
			GameControl.eventManager.RemoveListener<SpaceBodySelectedEvent>(new EventManager.EventDelegate<SpaceBodySelectedEvent>(this.NaturalSpaceObjectSelected), null);
			GameControl.eventManager.RemoveListener<LagrangePointSelectedEvent>(new EventManager.EventDelegate<LagrangePointSelectedEvent>(this.NaturalSpaceObjectSelected), null);
			GameControl.eventManager.RemoveListener<ArmyMapItemSelected>(new EventManager.EventDelegate<ArmyMapItemSelected>(this.ArmySelected), null);
			GameControl.eventManager.RemoveListener<CouncilorSelectedOffMap>(new EventManager.EventDelegate<CouncilorSelectedOffMap>(this.OnCouncilorSelected), null);
			GameControl.eventManager.RemoveListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.OnCouncilorSelected), null);
			GameControl.eventManager.RemoveListener<FleetOperationWithDurationComplete>(new EventManager.EventDelegate<FleetOperationWithDurationComplete>(this.UpdateCanvas), null);
			GameControl.eventManager.RemoveListener<FleetCoreStatusChange>(new EventManager.EventDelegate<FleetCoreStatusChange>(this.OnFleetCoreStatusChange), null);
			GameControl.eventManager.RemoveListener<NarrativeEventPushedToPlayer>(new EventManager.EventDelegate<NarrativeEventPushedToPlayer>(this.OnNarrativeEventFired), null);
			GameControl.eventManager.RemoveListener<PolicyMenuPushedToPlayer>(new EventManager.EventDelegate<PolicyMenuPushedToPlayer>(this.OnPolicyMenuFired), null);
			base.OnDestroy();
		}

		// Token: 0x060053D9 RID: 21465 RVA: 0x0025E1A7 File Offset: 0x0025C3A7
		public void Shutdown()
		{
			if (this.Visible() && !this.changingInvalidTrajectory)
			{
				this.CloseActionPanel(true);
				this.Hide();
				return;
			}
			if (this.changingInvalidTrajectory)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
			}
		}

		// Token: 0x060053DA RID: 21466 RVA: 0x0025E1DB File Offset: 0x0025C3DB
		private void OnInfoScreenOpened(InfoScreenOpened e)
		{
			if (this.Visible())
			{
				this.Shutdown();
				GameControl.eventManager.AddListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreOperationsControlsCanvas), null, null, true, false);
			}
		}

		// Token: 0x060053DB RID: 21467 RVA: 0x0025E205 File Offset: 0x0025C405
		public override void UpdateUIScaling()
		{
			base.UpdateUIScaling();
			this.targetDropdown.template.sizeDelta = new Vector2(this.targetDropdown.template.sizeDelta.x, this.targetDropdownTemplateHeight / TIUtilities.UIScaleFactor());
		}

		// Token: 0x060053DC RID: 21468 RVA: 0x0025E243 File Offset: 0x0025C443
		public void CloseForReverseSelection()
		{
			this.Shutdown();
		}

		// Token: 0x060053DD RID: 21469 RVA: 0x0025E24B File Offset: 0x0025C44B
		private void RestoreOperationsControlsCanvas(InfoScreenClosed e)
		{
			this.Show();
			GameControl.eventManager.RemoveListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreOperationsControlsCanvas), null);
		}

		// Token: 0x060053DE RID: 21470 RVA: 0x0025E26A File Offset: 0x0025C46A
		private void UpdateCanvas(TIGameState actingState, bool globalForceUpdate = false)
		{
			if (actingState == this.actorState || globalForceUpdate)
			{
				this.UpdateOperationControls();
				return;
			}
			if (this.actorState == null)
			{
				this.CloseActionPanel(true);
			}
		}

		// Token: 0x060053DF RID: 21471 RVA: 0x0025E298 File Offset: 0x0025C498
		private void UpdateCanvas(StartArmyOperation e)
		{
			this.UpdateCanvas(e.actingState, false);
		}

		// Token: 0x060053E0 RID: 21472 RVA: 0x0025E2A7 File Offset: 0x0025C4A7
		private void UpdateCanvas(StartFleetOperation e)
		{
			this.UpdateCanvas(e.actingState, false);
		}

		// Token: 0x060053E1 RID: 21473 RVA: 0x0025E2B6 File Offset: 0x0025C4B6
		private void UpdateCanvas(FleetArrivesAtDestination e)
		{
			this.UpdateCanvas(e.fleet, false);
		}

		// Token: 0x060053E2 RID: 21474 RVA: 0x0025E2C5 File Offset: 0x0025C4C5
		private void UpdateCanvas(StartFactionOperation e)
		{
			this.UpdateCanvas(e.actingState, false);
		}

		// Token: 0x060053E3 RID: 21475 RVA: 0x0025E2D4 File Offset: 0x0025C4D4
		private void UpdateCanvas(OperationExecuted e)
		{
			this.UpdateCanvas(e.actingState, false);
		}

		// Token: 0x060053E4 RID: 21476 RVA: 0x0025E2E3 File Offset: 0x0025C4E3
		private void UpdateCanvas(FleetOperationWithDurationComplete e)
		{
			this.UpdateCanvas(e.fleet, false);
		}

		// Token: 0x060053E5 RID: 21477 RVA: 0x0025E2F2 File Offset: 0x0025C4F2
		private void ArmySelected(ArmyMapItemSelected e)
		{
			this.ArmySelected(e.army);
		}

		// Token: 0x060053E6 RID: 21478 RVA: 0x0025E300 File Offset: 0x0025C500
		private void FleetSelected(FleetSelectedEvent e)
		{
			this.FleetSelected(e.fleet, false);
		}

		// Token: 0x060053E7 RID: 21479 RVA: 0x0025E30F File Offset: 0x0025C50F
		private void NaturalSpaceObjectSelected(SpaceBodySelectedEvent e)
		{
			this.NaturalSpaceObjectSelected(e.spaceBody);
		}

		// Token: 0x060053E8 RID: 21480 RVA: 0x0025E31D File Offset: 0x0025C51D
		private void NaturalSpaceObjectSelected(LagrangePointSelectedEvent e)
		{
			this.NaturalSpaceObjectSelected(e.lagrangePoint);
		}

		// Token: 0x060053E9 RID: 21481 RVA: 0x0025E32B File Offset: 0x0025C52B
		private void OnCouncilorSelected(CouncilorMapItemSelected e)
		{
			this.OnCouncilorSelected(e.councilor);
		}

		// Token: 0x060053EA RID: 21482 RVA: 0x0025E339 File Offset: 0x0025C539
		private void OnCouncilorSelected(CouncilorSelectedOffMap e)
		{
			this.OnCouncilorSelected(e.councilor);
		}

		// Token: 0x060053EB RID: 21483 RVA: 0x0025E347 File Offset: 0x0025C547
		private void OnCouncilorSelected(TICouncilorState councilor)
		{
			if (this.operationType == OperationActorState.SpaceBody && councilor.faction == base.activePlayer && TIMissionPhaseState.InMissionPhase())
			{
				this.DisableCurrentOperation(false);
			}
		}

		// Token: 0x060053EC RID: 21484 RVA: 0x0025E373 File Offset: 0x0025C573
		private void OnResourcesUpdated(FactionResourcesUpdated e)
		{
			if (this.iconsPanel.activeSelf)
			{
				this.operationControlsDirty = true;
			}
		}

		// Token: 0x060053ED RID: 21485 RVA: 0x0025E38C File Offset: 0x0025C58C
		private void OnMapActivationChanged(MapActivationChangedEvent e)
		{
			TIGameState tigameState = this.actorState;
			if (((tigameState != null) ? tigameState.ref_army : null) == this.actorState && GameControl.control.viewMgr.currentView != ViewType.PoliticalMap && !this.changingInvalidTrajectory)
			{
				this.Shutdown();
			}
		}

		// Token: 0x060053EE RID: 21486 RVA: 0x0025E3D8 File Offset: 0x0025C5D8
		private void ArmyUpdated(ArmyStatusUpdate e)
		{
			if (e.army == this.actorState)
			{
				this.operationControlsDirty = true;
			}
		}

		// Token: 0x060053EF RID: 21487 RVA: 0x0025E3F4 File Offset: 0x0025C5F4
		private void OnArmyAssignedToFaction(ArmyAssignedToFaction e)
		{
			if (this.operationType == OperationActorState.Army)
			{
				TIGameState tigameState = this.actorState;
				if (((tigameState != null) ? tigameState.ref_army : null) == e.army && e.faction != base.activePlayer)
				{
					this.DisableCurrentOperation(false);
				}
			}
		}

		// Token: 0x060053F0 RID: 21488 RVA: 0x0025E443 File Offset: 0x0025C643
		private void OnFleetAvailabilityChange(FleetAvailabilityChange e)
		{
			if (e.fleet == this.actorState)
			{
				this.operationControlsDirty = true;
			}
		}

		// Token: 0x060053F1 RID: 21489 RVA: 0x0025E460 File Offset: 0x0025C660
		private void OnFleetCoreStatusChange(FleetCoreStatusChange e)
		{
			if (this.actorState != null && this.targetSelectionTool.gameObject.activeSelf)
			{
				this.targetSelectionTool.UpdateListUI();
				if (this.thrustProfileTool.gameObject.activeSelf && !TIGameState.Valid(this.thrustProfileTool.Target))
				{
					this.InitTargetSelection(null);
				}
			}
			if (this.operationType == OperationActorState.Fleet && this.currentTarget != null && !TIGameState.Valid(this.currentTarget))
			{
				this.CloseActionPanel(false);
			}
		}

		// Token: 0x060053F2 RID: 21490 RVA: 0x0025E4EE File Offset: 0x0025C6EE
		private void OnSpaceCombatInitiated(SpaceCombatInitiated e)
		{
			if (e.combat.IncludesFaction(GameControl.control.activePlayer))
			{
				this.DisableCurrentOperation(true);
			}
		}

		// Token: 0x060053F3 RID: 21491 RVA: 0x0025E50E File Offset: 0x0025C70E
		private void OnNarrativeEventFired(NarrativeEventPushedToPlayer e)
		{
			this.DisableCurrentOperation(true);
		}

		// Token: 0x060053F4 RID: 21492 RVA: 0x0025E517 File Offset: 0x0025C717
		private void OnPolicyMenuFired(PolicyMenuPushedToPlayer e)
		{
			this.DisableCurrentOperation(true);
		}

		// Token: 0x060053F5 RID: 21493 RVA: 0x0025E520 File Offset: 0x0025C720
		private void OnReverseArmyDestinationTriggered(DeployArmyToRegionRequested e)
		{
			if (this.IsInTargetSelectionMode)
			{
				return;
			}
			TIArmyState army = e.army;
			TIRegionState tiregionState = army.currentRegion;
			TIRegionState region = e.region;
			Player playerControl = army.faction.playerControl;
			OperationData operationData = army.CurrentOperations().FirstOrDefault<OperationData>((OperationData x) => x.operation is DeployArmyOperation);
			if (army != this.actorState)
			{
				this.ArmySelected(army);
			}
			this.UpdateOperationControls();
			if (army.CurrentOperations().Count != 0)
			{
				if (!army.CurrentOperations().All<OperationData>((OperationData x) => x.operation is DeployArmyOperation))
				{
					goto IL_041A;
				}
			}
			bool isAltKeyDown = TIInputManager.IsAltKeyDown;
			bool flag = TIInputManager.IsAltKeyDown && operationData != null;
			if (flag)
			{
				if (army.destinationQueue.Count > 0)
				{
					tiregionState = army.destinationQueue.Last<TIRegionState>();
				}
				else
				{
					tiregionState = operationData.target.ref_region;
				}
			}
			List<TIRegionState> list = army.GetJourney_AvoidEnemyRegions(tiregionState, region);
			if (list == null)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				return;
			}
			if (tiregionState == region)
			{
				if (e.deployAll)
				{
					DeployArmiesOperation deployArmiesOperation = new DeployArmiesOperation(false);
					using (List<TIArmyState>.Enumerator enumerator = DeployArmiesOperation.GetEligibleArmies(army).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							TIArmyState tiarmyState = enumerator.Current;
							tiarmyState.ClearOperations();
							playerControl.StartAction(new ClearArmyDestinationQueueAction(tiarmyState));
							deployArmiesOperation.OnOperationConfirm(this.actorState, region, null, null);
						}
						goto IL_01A6;
					}
				}
				TIOperationTemplate tioperationTemplate = new DeployArmyOperation_OpenTarget(false);
				army.ClearOperations();
				playerControl.StartAction(new ClearArmyDestinationQueueAction(army));
				tioperationTemplate.OnOperationConfirm(this.actorState, region, null, null);
				IL_01A6:
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ConfirmArmyOperation", false, false);
				GameControl.eventManager.TriggerEvent(new ForceAllArmyUpdateInRegion(e.region), null, new object[] { e.region });
				return;
			}
			list = list.GetRange(1, list.Count - 1);
			if (isAltKeyDown && tiregionState.ConnectedRegions.Contains(region))
			{
				TIArmyState.IsTraversible(tiregionState, region, army);
			}
			if (false)
			{
				list = new List<TIRegionState> { region };
			}
			if (list.Count == 0)
			{
				return;
			}
			if (e.deployAll)
			{
				DeployArmiesOperation deployArmiesOperation2 = new DeployArmiesOperation(flag || region != army.currentRegion);
				if (deployArmiesOperation2.GetPossibleTargets(this.actorState, null).Contains(region))
				{
					if (!flag)
					{
						foreach (TIArmyState tiarmyState2 in DeployArmiesOperation.GetEligibleArmies(army))
						{
							tiarmyState2.ClearOperations();
							playerControl.StartAction(new ClearArmyDestinationQueueAction(tiarmyState2));
						}
						deployArmiesOperation2.OnOperationConfirm(this.actorState, list.First<TIRegionState>(), null, null);
						list = list.GetRange(1, list.Count - 1);
					}
					foreach (TIArmyState tiarmyState3 in DeployArmiesOperation.GetEligibleArmies(army))
					{
						foreach (TIRegionState tiregionState2 in list)
						{
							playerControl.StartAction(new QueueArmyDestinationAction(tiarmyState3, tiregionState2));
						}
					}
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ConfirmArmyOperation", false, false);
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
			}
			else if (new DeployArmyOperation_OpenTarget(true).GetPossibleTargets(this.actorState, null).Contains(region))
			{
				if (!flag)
				{
					army.ClearOperations();
					playerControl.StartAction(new ClearArmyDestinationQueueAction(army));
					new DeployArmyOperation_OpenTarget(false).OnOperationConfirm(this.actorState, list.First<TIRegionState>(), null, null);
					list = list.GetRange(1, list.Count - 1);
				}
				foreach (TIRegionState tiregionState3 in list)
				{
					playerControl.StartAction(new QueueArmyDestinationAction(army, tiregionState3));
				}
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ConfirmArmyOperation", false, false);
			}
			else
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
			}
			IL_041A:
			GameControl.eventManager.TriggerEvent(new ForceAllArmyUpdateInRegion(e.region), null, new object[] { e.region });
		}

		// Token: 0x060053F6 RID: 21494 RVA: 0x0025E9AC File Offset: 0x0025CBAC
		private void OnForceTrajectorySelectionUI_NoCurrentTrajectory(ForceTrajectorySelectionUI_NoCurrentTrajectory e)
		{
			TIUtilities.GotoGameState(e.fleet, false, true, true, false, true, -1f);
			this.FleetSelected(e.fleet, false);
			this.OnOperationSelected(OperationsManager.operationsLookup[typeof(TransferOperation)] as TIOperationTemplate, e.target);
		}

		// Token: 0x060053F7 RID: 21495 RVA: 0x0025EA00 File Offset: 0x0025CC00
		private void OnForceFleetOperation(ForceFleetOperation e)
		{
			this.FleetSelected(e.fleet, true);
			TIUtilities.GotoGameState(e.fleet, false, true, true, false, true, -1f);
			this.OnOperationSelected(e.operation, e.target);
		}

		// Token: 0x060053F8 RID: 21496 RVA: 0x0025EA36 File Offset: 0x0025CC36
		public void DisableCurrentOperation(bool fullShutdown = false)
		{
			this.CheckAndRemoveArmyListener();
			this.operationType = OperationActorState.None;
			this.actorState = null;
			this.CloseActionPanel(fullShutdown);
		}

		// Token: 0x060053F9 RID: 21497 RVA: 0x0025EA54 File Offset: 0x0025CC54
		private void OnDisableMyFleetPanel()
		{
			if (this.operationType == OperationActorState.Fleet)
			{
				TIGameState tigameState = this.actorState;
				if (tigameState != null && tigameState.isSpaceFleetState)
				{
					this.DisableCurrentOperation(false);
				}
			}
			TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
			if (uiotherSelectedState != null && uiotherSelectedState.isNaturalSpaceObjectState)
			{
				this.NaturalSpaceObjectSelected(GeneralControlsController.UIOtherSelectedState.ref_naturalSpaceObject);
			}
			this.HideTutorials();
		}

		// Token: 0x060053FA RID: 21498 RVA: 0x0025EAB0 File Offset: 0x0025CCB0
		private void OnDisableMyArmyPanel()
		{
			if (this.operationType == OperationActorState.Army)
			{
				TIGameState tigameState = this.actorState;
				if (tigameState != null && tigameState.isArmyState)
				{
					this.DisableCurrentOperation(false);
				}
			}
			TIGameState uiotherSelectedState = GeneralControlsController.UIOtherSelectedState;
			if (uiotherSelectedState != null && uiotherSelectedState.isNaturalSpaceObjectState)
			{
				this.NaturalSpaceObjectSelected(GeneralControlsController.UIOtherSelectedState.ref_naturalSpaceObject);
			}
			this.HideTutorials();
		}

		// Token: 0x060053FB RID: 21499 RVA: 0x0025EB0C File Offset: 0x0025CD0C
		private void OnDisableSpaceOpPanel()
		{
			if (this.operationType == OperationActorState.SpaceBody)
			{
				TIGameState tigameState = this.actorState;
				if (tigameState != null && tigameState.isFactionState)
				{
					if (GeneralControlsController.UIPlayerInTargetingMode && GeneralControlsController.CurrentValidTarget(this.currentTarget))
					{
						return;
					}
					this.DisableCurrentOperation(false);
				}
			}
			if (this.operationType != OperationActorState.Fleet)
			{
				TIGameState uiselectedAssetState = GeneralControlsController.UISelectedAssetState;
				if (uiselectedAssetState != null && uiselectedAssetState.isSpaceFleetState)
				{
					this.FleetSelected(GeneralControlsController.UISelectedAssetState.ref_fleet, false);
					goto IL_00BF;
				}
			}
			if (this.operationType != OperationActorState.Army)
			{
				TIGameState uiselectedAssetState2 = GeneralControlsController.UISelectedAssetState;
				if (uiselectedAssetState2 != null && uiselectedAssetState2.isArmyState)
				{
					this.ArmySelected(GeneralControlsController.UISelectedAssetState.ref_army);
					goto IL_00BF;
				}
			}
			TIGameState uiselectedAssetState3 = GeneralControlsController.UISelectedAssetState;
			if (uiselectedAssetState3 != null && uiselectedAssetState3.isCouncilorState)
			{
				TIUtilities.GotoGameState(GeneralControlsController.UISelectedAssetState, false, true, true, true, false, -1f);
			}
			IL_00BF:
			this.HideTutorials();
		}

		// Token: 0x060053FC RID: 21500 RVA: 0x0025EBDE File Offset: 0x0025CDDE
		private void OnStartNewMissionPhase(TimeEventStart e)
		{
			if (this.currentTargeting != null)
			{
				this.ShutdownTargetSelection();
			}
		}

		// Token: 0x060053FD RID: 21501 RVA: 0x0025EBF0 File Offset: 0x0025CDF0
		private void FleetSelected(TISpaceFleetState fleet, bool forceRefresh = false)
		{
			int num;
			if (GeneralControlsController.UIPlayerInTargetingMode)
			{
				if (!GeneralControlsController.CurrentValidTarget(fleet))
				{
					num = (fleet.ships.Any<TISpaceShipState>((TISpaceShipState x) => GeneralControlsController.CurrentValidTarget(x)) ? 1 : 0);
				}
				else
				{
					num = 1;
				}
			}
			else
			{
				num = 0;
			}
			if (num == 0 || forceRefresh)
			{
				if (fleet.faction == base.activePlayer)
				{
					if (!this.changingInvalidTrajectory && (fleet != this.actorState || !this.masterOperationCanvas.enabled || forceRefresh))
					{
						this.DisableCurrentOperation(false);
						this.ShutdownTargetSelection();
						this.AddCanvasToStack();
						this.actorState = fleet;
						this.targetBase = null;
						if (base.canvasManager.GetActiveInfoPanel() == InfoPanel.None)
						{
							GeneralControlsController.SetUIOtherSelectedState(null);
						}
						this.operationType = OperationActorState.Fleet;
						this.UpdateOperationControls();
						this.HideTutorials();
						this.fleetOperationsUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_OperationScreenCanvas_FleetOperations, false, true);
						return;
					}
				}
				else if (GeneralControlsController.UIPlayerInTargetingMode)
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
			}
		}

		// Token: 0x060053FE RID: 21502 RVA: 0x0025ECF8 File Offset: 0x0025CEF8
		private void OnForceTrajectorySelectionUI(ForceTrajectorySelectionUI e)
		{
			this.changeTrajectoryFaction = e.maneuveringFleetFaction;
			this.changeTrajectoryFleet = e.maneuveringFleet;
			this.changeTrajectoryTargetFleet = e.targetFleet;
			this.masterOperationCanvas.enabled = true;
			this.operationMasterPanel.enabled = false;
			this.changeTrajectoryCanvas.enabled = true;
			this.changeTrajectoryCanvas.GetComponent<GraphicRaycaster>().enabled = true;
			this.thrustProfileTool.isChangeTrajectory = true;
			bool flag = false;
			if (this.changeTrajectoryTargetFleet != null)
			{
				this.changeTrajectoryPromptMEssageText.SetText(Loc.T("UI.Operations.ChangeTrajectoryInfo", new object[]
				{
					this.changeTrajectoryFleet.GetDisplayName(this.changeTrajectoryFaction),
					this.changeTrajectoryTargetFleet.GetDisplayName(this.changeTrajectoryFaction)
				}));
				this.targetSelectionTool.Close();
			}
			else
			{
				this.changeTrajectoryPromptMEssageText.SetText(Loc.T((this.changeTrajectoryFleet.ref_fleet.delayedTransferAbortNotification == null) ? "UI.Operations.ChangeTrajectoryInfoPostCombat" : "UI.Operations.ChangeTrajectoryInfoPostCombatAdHoc", new object[] { this.changeTrajectoryFleet.GetDisplayName(this.changeTrajectoryFaction) }));
				this.targetDropdownObject.SetActive(false);
				IOperation operation = OperationsManager.fleetOperations.First<IOperation>((IOperation x) => x is TransferOperation);
				this.operationTemplateForced = operation;
				this.targetSelectionTool.Operation = operation;
				this.NewOperationTargetBase(this.changeTrajectoryFleet.ref_fleet.barycenter);
				IOperation currentOperationTemplate = this.currentOperationTemplate;
				TIGameState tigameState = this.changeTrajectoryFleet;
				Trajectory trajectory = this.changeTrajectoryFleet.ref_fleet.trajectory;
				IEnumerable<TIGameState> possibleTargets = currentOperationTemplate.GetPossibleTargets(tigameState, (trajectory != null) ? trajectory.destination : null);
				this.targetSelectionTool.Open(possibleTargets, this.targetBase, null);
				this.actorState = this.changeTrajectoryFleet;
				this.operationType = OperationActorState.Fleet;
				this.OpenThrustProfileTool();
				this.targetNameObject.SetActive(false);
				flag = true;
			}
			this.changingInvalidTrajectory = true;
			if (flag)
			{
				this.InitTargetSelection(null);
			}
			if (flag)
			{
				this.targetSelectionTool.transform.localPosition = new Vector3(this.targetSelectionTool.transform.localPosition.x, 390f, this.targetSelectionTool.transform.localPosition.z);
			}
			ThrustProfileTool thrustProfileTool = this.thrustProfileTool;
			IMobileAsset maneuveringFleet = e.maneuveringFleet;
			TIGameState tigameState2;
			if ((tigameState2 = this.changeTrajectoryTargetFleet) == null)
			{
				Trajectory trajectory2 = e.maneuveringFleet.trajectory;
				tigameState2 = ((trajectory2 != null) ? trajectory2.destination : null);
			}
			thrustProfileTool.Open(maneuveringFleet, tigameState2, e.validTrajectories);
			this.changeTrajectoryConfirmButton.interactable = this.EligibleTransferChangeSelected();
			this.Show();
			this.operationMasterPanel.enabled = false;
		}

		// Token: 0x060053FF RID: 21503 RVA: 0x0025EF90 File Offset: 0x0025D190
		public void OnConfirmTrajectoryChange()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.thrustProfileTool.isChangeTrajectory = false;
			TISpaceFleetState tispaceFleetState = this.thrustProfileTool.Actor as TISpaceFleetState;
			if (tispaceFleetState != null)
			{
				if (this.thrustProfileTool.CurrentTrajectory == null)
				{
					this.OnCancelTrajectoryChange();
					return;
				}
				tispaceFleetState.AssignTrajectory(this.thrustProfileTool.CurrentTrajectory);
				tispaceFleetState.destroyProposedTrajectories();
				tispaceFleetState.delayedTransferAbortNotification = null;
			}
			this.CleanupTrajectoryChange();
			TISpaceFleetState tispaceFleetState2 = this.thrustProfileTool.Actor as TISpaceFleetState;
			if (tispaceFleetState2 != null)
			{
				tispaceFleetState2.LaunchFleet(true);
			}
		}

		// Token: 0x06005400 RID: 21504 RVA: 0x0025F020 File Offset: 0x0025D220
		public void OnCancelTrajectoryChange()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			TISpaceFleetState tispaceFleetState = this.thrustProfileTool.Actor as TISpaceFleetState;
			if (tispaceFleetState != null)
			{
				if (tispaceFleetState.trajectory != null)
				{
					Trajectory trajectory = tispaceFleetState.trajectory;
					Trajectory trajectory2 = tispaceFleetState.trajectory;
					Trajectory trajectory3;
					if (trajectory2 == null)
					{
						trajectory3 = null;
					}
					else
					{
						Trajectory destinationFleetTrajectory = trajectory2.destinationFleetTrajectory;
						trajectory3 = ((destinationFleetTrajectory != null) ? destinationFleetTrajectory.ShallowCopy(tispaceFleetState) : null);
					}
					trajectory.nextTrajectory = trajectory3;
				}
				tispaceFleetState.destroyProposedTrajectories();
				tispaceFleetState.VerifyAssignedTransfer(false);
				if (tispaceFleetState.delayedTransferAbortNotification != null)
				{
					TINotificationQueueState.LogTrajectoryAborted(tispaceFleetState, tispaceFleetState.delayedTransferAbortNotification.cause, tispaceFleetState.delayedTransferAbortNotification.outcome, tispaceFleetState.delayedTransferAbortNotification.doomedFleet, tispaceFleetState.delayedTransferAbortNotification.collisionTarget);
					tispaceFleetState.delayedTransferAbortNotification = null;
				}
			}
			this.CleanupTrajectoryChange();
		}

		// Token: 0x06005401 RID: 21505 RVA: 0x0025F0D8 File Offset: 0x0025D2D8
		private void CleanupTrajectoryChange()
		{
			TIPromptQueueState.RemovePromptStatic(this.changeTrajectoryFaction, this.changeTrajectoryFleet, this.changeTrajectoryTargetFleet, "PromptChangeTrajectory", 0);
			this.changeTrajectoryFaction = null;
			this.changeTrajectoryFleet = null;
			this.changeTrajectoryTargetFleet = null;
			this.masterOperationCanvas.enabled = false;
			this.operationMasterPanel.enabled = false;
			this.changeTrajectoryCanvas.enabled = false;
			this.ShutdownTargetSelection();
			this.CloseThrustProfileTool();
			this.targetSelectionTool.Close();
			this.changingInvalidTrajectory = false;
		}

		// Token: 0x06005402 RID: 21506 RVA: 0x0025F159 File Offset: 0x0025D359
		private bool EligibleTransferChangeSelected()
		{
			return this.thrustProfileTool.CanReachTarget;
		}

		// Token: 0x06005403 RID: 21507 RVA: 0x0025F16C File Offset: 0x0025D36C
		private void CheckAndRemoveArmyListener()
		{
			TIGameState tigameState = this.actorState;
			if (tigameState != null && tigameState.isArmyState)
			{
				GameControl.eventManager.RemoveListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.ArmyUpdated), this.actorState.ref_army.armyStatusUpdateEventName);
				GameControl.eventManager.RemoveListener<ArmyAssignedToFaction>(new EventManager.EventDelegate<ArmyAssignedToFaction>(this.OnArmyAssignedToFaction), null);
			}
		}

		// Token: 0x06005404 RID: 21508 RVA: 0x0025F1CC File Offset: 0x0025D3CC
		private void ArmySelected(TIArmyState army)
		{
			if (!TIGameState.Valid(army))
			{
				return;
			}
			bool flag = GeneralControlsController.CurrentValidTarget(army);
			if (!this.changingInvalidTrajectory && army.faction == base.activePlayer && !flag)
			{
				this.DisableCurrentOperation(false);
				this.AddCanvasToStack();
				this.actorState = army;
				if (!this.armyGroup.Contains(army))
				{
					this.CloseMultiArmyPanel();
				}
				GameControl.eventManager.AddListener<ArmyStatusUpdate>(new EventManager.EventDelegate<ArmyStatusUpdate>(this.ArmyUpdated), army.armyStatusUpdateEventName, army, true, false);
				GameControl.eventManager.AddListener<ArmyAssignedToFaction>(new EventManager.EventDelegate<ArmyAssignedToFaction>(this.OnArmyAssignedToFaction), null, army, true, false);
				if (base.canvasManager.GetActiveInfoPanel() == InfoPanel.None)
				{
					GeneralControlsController.SetUIOtherSelectedState(null);
				}
				this.targetBase = army.currentRegion;
				this.operationType = OperationActorState.Army;
				this.UpdateOperationControls();
				this.HideTutorials();
				this.armiesUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_OperationScreenCanvas_ArmyOperations, false, true);
				return;
			}
			if (GeneralControlsController.UIPlayerInTargetingMode && !flag)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
			}
		}

		// Token: 0x06005405 RID: 21509 RVA: 0x0025F2CC File Offset: 0x0025D4CC
		private void NaturalSpaceObjectSelected(TINaturalSpaceObjectState spaceObject)
		{
			if (!this.changingInvalidTrajectory && !this.AttemptSetNewTargetBase(spaceObject) && !GeneralControlsController.CurrentValidTarget(spaceObject))
			{
				this.DisableCurrentOperation(false);
				this.AddCanvasToStack();
				this.actorState = base.activePlayer;
				this.operationType = OperationActorState.SpaceBody;
				this.targetBase = spaceObject;
				this.UpdateOperationControls();
				this.HideTutorials();
			}
			this.HideTutorials();
			this.spacebodyUITutorialController.HoldTutorial(CampaignMilestone.UITutorial_OperationScreenCanvas_SpacebodyOperations, false, true);
			if (spaceObject.isEarth && this.iconsGridManager != null && this.iconsGridManager.size > 0)
			{
				using (IEnumerator<object> enumerator = this.iconsGridManager.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (OperationCanvasController.<>o__134.<>p__0 == null)
						{
							OperationCanvasController.<>o__134.<>p__0 = CallSite<Func<CallSite, object, OperationButtonController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OperationButtonController), typeof(OperationCanvasController)));
						}
						if (OperationCanvasController.<>o__134.<>p__0.Target(OperationCanvasController.<>o__134.<>p__0, enumerator.Current).operationType is LaunchSTOInterceptorsOperation)
						{
							this.launchExofighterTutorialController.HoldTutorial(CampaignMilestone.UITutorial_OperationsScreenCanvas_LaunchExofighters, false, true);
							break;
						}
					}
				}
			}
		}

		// Token: 0x06005406 RID: 21510 RVA: 0x0025F404 File Offset: 0x0025D604
		private void AddCanvasToStack()
		{
			if (!this.Visible())
			{
				GameControl.canvasStack.Show(base.gameObject);
				this.Show();
				this.operationMasterPanel.enabled = false;
				this.iconsPanel.SetActive(false);
				this.operationInfoPanel.SetActive(false);
				this.confirmPanel.SetActive(false);
			}
		}

		// Token: 0x06005407 RID: 21511 RVA: 0x0025F45F File Offset: 0x0025D65F
		private void UpdateOperationControls()
		{
			this.operationMasterPanel.enabled = true;
			this.UpdateOperationBar();
		}

		// Token: 0x06005408 RID: 21512 RVA: 0x0025F474 File Offset: 0x0025D674
		private OperationButtonController FindOperationButton(TIOperationTemplate operation)
		{
			using (IEnumerator<object> enumerator = this.iconsGridManager.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__137.<>p__0 == null)
					{
						OperationCanvasController.<>o__137.<>p__0 = CallSite<Func<CallSite, object, OperationButtonController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OperationButtonController), typeof(OperationCanvasController)));
					}
					OperationButtonController operationButtonController = OperationCanvasController.<>o__137.<>p__0.Target(OperationCanvasController.<>o__137.<>p__0, enumerator.Current);
					if (operationButtonController.operationType.GetTemplate().dataName == operation.dataName)
					{
						return operationButtonController;
					}
				}
			}
			return null;
		}

		// Token: 0x06005409 RID: 21513 RVA: 0x0025F520 File Offset: 0x0025D720
		private void HideTutorials()
		{
			this.armiesUITutorialController.HideTutorial();
			this.fleetOperationsUITutorialController.HideTutorial();
			this.fleetTransferTutorialController.HideTutorial();
			this.spacebodyUITutorialController.HideTutorial();
			this.launchExofighterTutorialController.HideTutorial();
		}

		// Token: 0x0600540A RID: 21514 RVA: 0x0025F55C File Offset: 0x0025D75C
		public void Tutorial_HighlightLaunchExofighterOp()
		{
			GameObject gameObject = null;
			bool flag = false;
			if (this.iconsGridManager != null && this.iconsGridManager.size > 0)
			{
				using (IEnumerator<object> enumerator = this.iconsGridManager.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (OperationCanvasController.<>o__139.<>p__0 == null)
						{
							OperationCanvasController.<>o__139.<>p__0 = CallSite<Func<CallSite, object, OperationButtonController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OperationButtonController), typeof(OperationCanvasController)));
						}
						OperationButtonController operationButtonController = OperationCanvasController.<>o__139.<>p__0.Target(OperationCanvasController.<>o__139.<>p__0, enumerator.Current);
						if (operationButtonController.operationType is LaunchSTOInterceptorsOperation)
						{
							gameObject = operationButtonController.gameObject;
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
				RectTransform rectTransform = this.launchExofighterHighlightDummy.transform as RectTransform;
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

		// Token: 0x0600540B RID: 21515 RVA: 0x0025F680 File Offset: 0x0025D880
		public void OnClickCloseActionPanel(bool fullShutdown)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.CloseActionPanel(fullShutdown);
		}

		// Token: 0x0600540C RID: 21516 RVA: 0x0025F698 File Offset: 0x0025D898
		public void CloseActionPanel(bool fullShutdown)
		{
			if (this.operationMasterPanel != null && this.operationMasterPanel.enabled)
			{
				this.HideTutorials();
				this.ShutdownTargetSelection();
				this.activeButton = null;
				this.operationInfoPanel.SetActive(false);
				if (!TIGameState.Valid(this.actorState) || this.actorState.archived || fullShutdown)
				{
					this.iconsPanel.SetActive(false);
					this.operationMasterPanel.enabled = false;
					return;
				}
				this.UpdateOperationBar();
			}
		}

		// Token: 0x0600540D RID: 21517 RVA: 0x0025F720 File Offset: 0x0025D920
		public void OnOperationSelected(OperationButtonController button, TIGameState forceTarget = null)
		{
			if (button != this.activeButton)
			{
				this.ShutdownTargetSelection();
				this.activeButton = button;
				this.operationInfoPanel.SetActive(true);
				this.SetOperationInfo(this.activeButton.operationType);
				if (this.activeButton.operationType is DeployArmyOperation)
				{
					this.AddArmyToMultiSelectGroup(this.actorState.ref_army);
					if (this.armyGroup.Count > 1)
					{
						this.OpenMultiArmyPanel();
					}
				}
				else
				{
					this.CloseMultiArmyPanel();
				}
				this.InitTargetSelection(forceTarget);
			}
		}

		// Token: 0x0600540E RID: 21518 RVA: 0x0025F7AC File Offset: 0x0025D9AC
		public void OnOperationSelected(TIOperationTemplate operation, TIGameState forceTarget = null)
		{
			OperationButtonController operationButtonController = this.FindOperationButton(operation);
			this.OnOperationSelected(operationButtonController, forceTarget);
		}

		// Token: 0x0600540F RID: 21519 RVA: 0x0025F7CC File Offset: 0x0025D9CC
		private void UpdateOperationBar()
		{
			if (!TIGameState.Valid(this.actorState))
			{
				this.DisableCurrentOperation(false);
				return;
			}
			if (GameStateManager.PromptQueue().HasAnyPromptofType("PromptAddressNarrativeEvent", false, false) || (GameControl.spaceCombat.HasActiveState() && GameControl.spaceCombat.combatState.IncludesFaction(GameControl.control.activePlayer)))
			{
				return;
			}
			List<IOperation> list = new List<IOperation>();
			switch (this.operationType)
			{
			case OperationActorState.Army:
				if (!TIGameState.Valid(this.actorState.ref_army))
				{
					this.DisableCurrentOperation(false);
					return;
				}
				list = this.actorState.ref_army.VisibleOperationList(null);
				break;
			case OperationActorState.SpaceBody:
				if (this.actorState.ref_faction != null)
				{
					TINaturalSpaceObjectState tinaturalSpaceObjectState = this.targetBase as TINaturalSpaceObjectState;
					if (tinaturalSpaceObjectState != null)
					{
						list = this.actorState.ref_faction.VisibleOperationList(tinaturalSpaceObjectState);
						break;
					}
				}
				this.DisableCurrentOperation(false);
				return;
			case OperationActorState.Fleet:
				if (!TIGameState.Valid(this.actorState.ref_fleet))
				{
					this.DisableCurrentOperation(false);
					return;
				}
				list = this.actorState.ref_fleet.VisibleOperationList(null);
				break;
			}
			if (list.Count > 18)
			{
				list = (from o in list
					orderby o.ActorCanPerformOperation(this.actorState, null) descending, o.SortOrder()
					select o).ToList<IOperation>();
			}
			else
			{
				list = list.OrderBy<IOperation, int>((IOperation o) => o.SortOrder()).ToList<IOperation>();
			}
			if (list.Count > 0)
			{
				this.iconsPanel.SetActive(true);
				this.iconsGridManager.SetListSize<OperationButtonController>(list.Count, false, false);
				int num = 0;
				IOperation operation;
				if (this.activeButton != null)
				{
					operation = this.activeButton.operationType;
				}
				else
				{
					operation = null;
				}
				IOperationCapableState operationCapableState = this.actorState as IOperationCapableState;
				TIGameState targetBase = this.targetBase;
				List<IOperation> list2 = operationCapableState.AvailableOperationList((targetBase != null) ? targetBase.ref_naturalSpaceObject : null);
				using (IEnumerator<object> enumerator = this.iconsGridManager.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (OperationCanvasController.<>o__144.<>p__0 == null)
						{
							OperationCanvasController.<>o__144.<>p__0 = CallSite<Func<CallSite, object, OperationButtonController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OperationButtonController), typeof(OperationCanvasController)));
						}
						OperationButtonController operationButtonController = OperationCanvasController.<>o__144.<>p__0.Target(OperationCanvasController.<>o__144.<>p__0, enumerator.Current);
						operationButtonController.Init(this);
						IOperation operation2 = list[num];
						operationButtonController.SetOperationData(list[num], this.actorState, list2.Contains(operation2) && operation2.ActorCanPerformOperation(this.actorState, this.targetBase), this.targetBase);
						if (this.activeButton != null && operation == operation2)
						{
							this.activeButton = operationButtonController;
						}
						num++;
					}
					return;
				}
			}
			this.iconsPanel.SetActive(false);
		}

		// Token: 0x06005410 RID: 21520 RVA: 0x0025FACC File Offset: 0x0025DCCC
		public void OnOperationConfirmHover()
		{
			if (this.confirmButton.interactable)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverButton", false, false);
			}
		}

		// Token: 0x06005411 RID: 21521 RVA: 0x0025FAE8 File Offset: 0x0025DCE8
		private void InitTargetSelection(TIGameState forceTarget = null)
		{
			this.currentTarget = null;
			if ((this.activeButton == null || this.activeButton.operationType == null) && !this.changingInvalidTrajectory)
			{
				this.confirmButton.interactable = false;
				this.UpdateTargetData();
				return;
			}
			IOperation currentOperationTemplate = this.currentOperationTemplate;
			Type targetingMethod = currentOperationTemplate.GetTargetingMethod();
			if (targetingMethod == null)
			{
				return;
			}
			(base.canvasManager.NationInfo as NationInfoController).CloseNuclearWeaponsPanel();
			GameControl.eventManager.AddListener<OperationTargettedEvent>(new EventManager.EventDelegate<OperationTargettedEvent>(this.NewOperationTarget), null, null, true, false);
			this.currentTargeting = Activator.CreateInstance(targetingMethod) as TIOperationTargeting;
			this.currentTargeting.Init(currentOperationTemplate, this.actorState, this.targetBase);
			this.currentTargeting.Activate(forceTarget);
			this.currentTarget = this.currentTargeting.GetTargetted();
			this.selectingTarget = true;
			this.confirmPanel.SetActive(true);
			switch (this.currentTargeting.UIType())
			{
			case OperationTargetingUIType.Standard:
				this.targetDropdownObject.SetActive(false);
				this.targetNameObject.SetActive(true);
				return;
			case OperationTargetingUIType.Dropdown:
			{
				IList<TIGameState> possibleTargets = this.currentOperationTemplate.GetPossibleTargets(this.actorState, this.targetBase);
				if (possibleTargets.Count > 1)
				{
					bool flag = false;
					Dictionary<TIGameState, float> dictionary = new Dictionary<TIGameState, float>();
					IContestedOperation contestedOperation = this.currentOperationTemplate as IContestedOperation;
					if (contestedOperation != null)
					{
						flag = true;
						foreach (TIGameState tigameState in possibleTargets)
						{
							dictionary.Add(tigameState, contestedOperation.GetSuccessChance(this.actorState, tigameState));
						}
					}
					this.FillOutTargetDropdown(possibleTargets, this.currentTarget ?? possibleTargets[0], flag, dictionary);
					this.targetDropdownObject.SetActive(true);
					this.targetNameObject.SetActive(false);
					return;
				}
				this.targetDropdownObject.SetActive(false);
				this.targetNameObject.SetActive(true);
				return;
			}
			case OperationTargetingUIType.TwoStage:
			{
				this.targetDropdownObject.SetActive(false);
				this.targetNameObject.SetActive(true);
				IEnumerable<TIGameState> possibleTargets2 = this.currentOperationTemplate.GetPossibleTargets(this.actorState, this.targetBase);
				this.targetSelectionTool.Open(possibleTargets2, this.targetBase, currentOperationTemplate);
				return;
			}
			case OperationTargetingUIType.Transfer:
			{
				this.targetDropdownObject.SetActive(false);
				this.targetSelectionTool.Operation = currentOperationTemplate;
				this.NewOperationTargetBase(this.actorState.ref_fleet.barycenter);
				IEnumerable<TIGameState> possibleTargets3 = this.currentOperationTemplate.GetPossibleTargets(this.actorState, this.targetBase);
				this.targetSelectionTool.Open(possibleTargets3, this.targetBase, currentOperationTemplate);
				this.OpenThrustProfileTool();
				this.targetNameObject.SetActive(false);
				return;
			}
			case OperationTargetingUIType.ShipList:
			case OperationTargetingUIType.RefuelManager:
			case OperationTargetingUIType.TransferOfficerManager:
			case OperationTargetingUIType.Self:
				this.targetDropdownObject.SetActive(false);
				this.targetNameObject.SetActive(false);
				return;
			default:
				return;
			}
		}

		// Token: 0x06005412 RID: 21522 RVA: 0x0025FDCC File Offset: 0x0025DFCC
		public bool AttemptSetNewTargetBase(TINaturalSpaceObjectState newTargetBase)
		{
			if (this.selectingTarget && this.currentTargeting is TIOperationTargeting_FleetDestination)
			{
				List<TIGameState> possibleTargets = this.currentOperationTemplate.GetPossibleTargets(this.actorState, null);
				List<TIOrbitState> orbits = newTargetBase.orbits;
				List<TISpaceFleetState> list = (from x in GameStateManager.IterateByClass<TISpaceFleetState>(false)
					where x.inTransfer && x.GetSphereOfInfluence(true) == newTargetBase
					select x).ToList<TISpaceFleetState>();
				if (possibleTargets.Intersect<TIGameState>(orbits).Any<TIGameState>() || possibleTargets.Intersect<TIGameState>(list).Any<TIGameState>())
				{
					this.NewOperationTargetBase(newTargetBase);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005413 RID: 21523 RVA: 0x0025FE62 File Offset: 0x0025E062
		private void NewOperationTargetBase(TIGameState newTargetBase)
		{
			this.targetBase = newTargetBase;
			if (newTargetBase != null && newTargetBase.isNaturalSpaceObjectState)
			{
				this.targetSelectionTool.Filter = this.targetBase;
			}
		}

		// Token: 0x06005414 RID: 21524 RVA: 0x0025FE90 File Offset: 0x0025E090
		private void NewOperationTarget(OperationTargettedEvent e)
		{
			if (!(this.ProspectiveTarget != null) || !(this.actorState != null) || !this.actorState.isArmyState || (!Input.GetKey(KeyCode.LeftShift) && !Input.GetKey(KeyCode.RightShift)))
			{
				this.NewOperationTarget(e.target);
				return;
			}
			TIArmyState ref_army = this.actorState.ref_army;
			TIRegionState tiregionState = ref_army.currentRegion;
			if (this.QueuedTargets.Count > 0)
			{
				tiregionState = this.QueuedTargets.Last<TIGameState>().ref_region;
			}
			TIRegionState ref_region = e.target.ref_region;
			if (tiregionState == ref_region)
			{
				return;
			}
			bool flag = tiregionState.ConnectedRegions.Contains(ref_region) && TIArmyState.IsTraversible(tiregionState, ref_region, ref_army);
			List<TIRegionState> list = new List<TIRegionState>();
			if (flag)
			{
				list.Add(ref_region);
			}
			else
			{
				List<TIRegionState> journey = TIArmyState.GetJourney(tiregionState, ref_region, ref_army);
				if (journey == null || journey.Count < 2)
				{
					this.CloseActionPanel(true);
					return;
				}
				list.AddRange(journey.GetRange(1, journey.Count - 1));
			}
			if (this.QueuedTargets.Count == 0)
			{
				this.currentTarget = list.First<TIRegionState>();
			}
			this.QueuedTargets.AddRange(list);
			this.UpdateDurationLabel();
			this.UpdateTargetData();
			GameControl.eventManager.TriggerEvent(new ArmyPathChanged(this.actorState.ref_army), null, new object[] { this.actorState.ref_army.currentRegion });
		}

		// Token: 0x06005415 RID: 21525 RVA: 0x00260008 File Offset: 0x0025E208
		private void NewOperationTarget(TIGameState newTarget)
		{
			this.QueuedTargets.Clear();
			if (this.activeButton == null && !this.changingInvalidTrajectory)
			{
				this.CloseActionPanel(false);
				Log.Warn("New Operation Target got passed null activeButton with " + newTarget.displayName + " as target", Array.Empty<object>());
				return;
			}
			if ((this.currentOperationTemplate is DeployArmyOperation || this.currentOperationTemplate is DeployArmiesOperation) && this.actorState.ref_army.currentRegion != newTarget)
			{
				TIArmyState ref_army = this.actorState.ref_army;
				TIRegionState currentRegion = ref_army.currentRegion;
				TIRegionState ref_region = newTarget.ref_region;
				this.currentTargetArmyMoveFinalDestination = ref_region;
				if (currentRegion.ConnectedRegions.Contains(ref_region))
				{
					TIArmyState.IsTraversible(currentRegion, ref_region, ref_army);
				}
				if (false)
				{
					this.currentTarget = ref_region;
					this.QueuedTargets.Add(this.currentTarget);
				}
				else
				{
					List<TIRegionState> journey_AvoidEnemyRegions = ref_army.GetJourney_AvoidEnemyRegions(currentRegion, ref_region);
					this.QueuedTargets.AddRange(journey_AvoidEnemyRegions.GetRange(1, journey_AvoidEnemyRegions.Count - 1));
					this.currentTarget = this.QueuedTargets.First<TIGameState>();
				}
				List<TIArmyState> selectedArmies = this.GetSelectedArmies();
				if (selectedArmies.Count > 0)
				{
					this.prospectiveQueuedTargetsDictionary.Clear();
					foreach (TIArmyState tiarmyState in selectedArmies)
					{
						if (!(tiarmyState == ref_army) && !(tiarmyState.currentRegion == newTarget))
						{
							TIArmyState ref_army2 = this.actorState.ref_army;
							TIRegionState currentRegion2 = tiarmyState.currentRegion;
							TIRegionState ref_region2 = newTarget.ref_region;
							this.currentTargetArmyMoveFinalDestination = ref_region2;
							if (currentRegion.ConnectedRegions.Contains(ref_region2))
							{
								TIArmyState.IsTraversible(currentRegion2, ref_region2, ref_army2);
							}
							if (false)
							{
								this.currentTarget = ref_region2;
								this.prospectiveQueuedTargetsDictionary.Add(tiarmyState, new List<TIRegionState> { ref_region2 });
							}
							else
							{
								List<TIRegionState> journey_AvoidEnemyRegions2 = ref_army2.GetJourney_AvoidEnemyRegions(currentRegion2, ref_region2);
								if (journey_AvoidEnemyRegions2 != null)
								{
									this.prospectiveQueuedTargetsDictionary.Add(tiarmyState, journey_AvoidEnemyRegions2.GetRange(1, journey_AvoidEnemyRegions2.Count - 1));
								}
							}
						}
					}
				}
				this.UpdateMultiSelectedArmies();
				GameControl.eventManager.TriggerEvent(new ArmyPathChanged(this.actorState.ref_army), null, new object[] { this.actorState.ref_army.currentRegion });
			}
			else
			{
				this.currentTarget = newTarget;
			}
			bool flag = this.currentTarget != null;
			this.confirmButton.interactable = flag;
			if (!this.changingInvalidTrajectory)
			{
				if (flag)
				{
					this.resourceCostOptions = this.activeButton.operationType.ResourceCostOptions(base.activePlayer, this.currentTarget, this.actorState, true);
				}
				if (flag && this.activeButton.operationType.HasResourceCost() && (this.resourceCostOptions == null || this.resourceCostOptions.Count == 0))
				{
					this.currentTarget = null;
					this.confirmButton.interactable = false;
					this.paymentDropdownObject.SetActive(false);
					this.paymentDropdown.enabled = false;
					this.selectedResourceCostOption = null;
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
					this.UpdateTargetData();
					return;
				}
				if (flag && this.resourceCostOptions != null && this.resourceCostOptions.Count > 0)
				{
					this.durationReportObject.SetActive(false);
					this.paymentDropdownObject.SetActive(true);
					this.paymentDropdown.enabled = true;
					this.selectedResourceCostOption = this.resourceCostOptions[0];
				}
				else
				{
					this.paymentDropdownObject.SetActive(false);
					this.paymentDropdown.enabled = false;
					this.selectedResourceCostOption = null;
					if (flag && !this.currentOperationTemplate.RequiresThrustProfile())
					{
						this.UpdateDurationLabel();
					}
					else
					{
						this.durationReportObject.SetActive(false);
					}
				}
				if (!newTarget.isHabSiteState && !newTarget.isOrbitState && !this.currentOperationTemplate.RequiresThrustProfile())
				{
					this.targetSelectionTool.Close();
				}
				if (this.currentOperationTemplate.RequiresThrustProfile())
				{
					this.confirmButton.interactable = this.thrustProfileTool.CanReachTarget;
				}
			}
			if (flag)
			{
				this.UpdateTargetData();
			}
		}

		// Token: 0x06005416 RID: 21526 RVA: 0x0026042C File Offset: 0x0025E62C
		private void UpdateDurationLabel()
		{
			float num = -1f;
			if (this.QueuedTargets.Count > 0)
			{
				if (this.activeButton.operationType is DeployArmyOperation || this.activeButton.operationType is DeployArmiesOperation)
				{
					TIArmyState army = this.actorState.ref_army;
					num = Enumerable.Range(0, this.QueuedTargets.Count).Sum<int>(delegate(int x)
					{
						TIRegionState tiregionState = ((x == 0) ? army.currentRegion : this.QueuedTargets[x - 1].ref_region);
						TIRegionState ref_region = this.QueuedTargets[x].ref_region;
						return TIArmyState.GetDeploymentToAdjacentRegionDuration_Days(tiregionState, ref_region, army);
					});
				}
			}
			else
			{
				num = this.activeButton.operationType.GetDuration_days(this.actorState, this.currentTarget, this.thrustProfileTool.CurrentTrajectory);
			}
			if (num >= 1f)
			{
				this.durationReportObject.SetActive(true);
				this.durationText.SetText(Loc.T("UI.Operations.Duration_days", new object[] { num.ToString(TIUtilities.DecimalPlaces((double)num, 2, 0)) }));
				return;
			}
			if (num >= 0.041666668f)
			{
				this.durationReportObject.SetActive(true);
				this.durationText.SetText(Loc.T("UI.Operations.Duration_hours", new object[] { (num * 24f).ToString(TIUtilities.DecimalPlaces((double)(num * 24f), 2, 0)) }));
				return;
			}
			if (num > 0f)
			{
				this.durationReportObject.SetActive(true);
				this.durationText.SetText(Loc.T("UI.Operations.Duration_minutes", new object[] { (num * 24f * 60f).ToString(TIUtilities.DecimalPlaces((double)(num * 24f * 60f), 2, 0)) }));
				return;
			}
			this.durationReportObject.SetActive(false);
		}

		// Token: 0x06005417 RID: 21527 RVA: 0x002605DC File Offset: 0x0025E7DC
		private void UpdateTargetData()
		{
			if (this.currentTarget == this.actorState)
			{
				this.targetNameObject.SetActive(false);
				this.targetDropdownObject.SetActive(false);
			}
			else
			{
				TIGameState tigameState = this.currentTarget;
				List<TIGameState> queuedTargets = this.QueuedTargets;
				if (queuedTargets != null && queuedTargets.Count > 1)
				{
					tigameState = this.QueuedTargets.Last<TIGameState>();
				}
				if (this.targetNameObject.activeInHierarchy)
				{
					if (tigameState == null)
					{
						this.targetDisplayName.SetText(Loc.T("UI.Operations.NoTarget"));
					}
					else
					{
						string text = tigameState.GetDisplayName(base.activePlayer);
						if (this.currentOperationTemplate.WarnTarget(tigameState))
						{
							text = new StringBuilder(text).Append(TIGlobalConfig.globalConfig.warningInlineSpritePath).ToString();
						}
						IContestedOperation contestedOperation = this.currentOperationTemplate as IContestedOperation;
						if (contestedOperation != null)
						{
							this.targetDisplayName.SetText(Loc.T("UI.Operations.TargetWithChance", new object[]
							{
								text,
								contestedOperation.GetSuccessChance(this.actorState, tigameState).ToPercent("P0")
							}));
						}
						else
						{
							this.targetDisplayName.SetText(Loc.T("UI.Operations.Target", new object[] { text }));
						}
					}
				}
				else if (this.targetDropdownObject.activeInHierarchy && tigameState != null && this.reverseTargetOptionData.ContainsKey(tigameState))
				{
					this.targetDropdown.value = this.reverseTargetOptionData[tigameState];
				}
				if (this.currentOperationTemplate.RequiresThrustProfile())
				{
					if (tigameState != null)
					{
						this.thrustProfileTool.Target = this.currentTarget;
						this.changeTrajectoryConfirmButton.interactable = this.EligibleTransferChangeSelected();
					}
					else
					{
						this.CloseThrustProfileTool();
					}
				}
			}
			if (this.currentTarget != null && this.currentOperationTemplate.HasResourceCost() && this.resourceCostOptions != null && this.resourceCostOptions.Count > 0)
			{
				this.paymentDropdown.ClearOptions();
				foreach (TIResourcesCost tiresourcesCost in this.resourceCostOptions)
				{
					TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData
					{
						text = tiresourcesCost.GetString("N1", false, true, false, 7, false, false, null, false, FactionResource.None)
					};
					this.paymentDropdown.options.Add(optionData);
				}
				if (this.selectedResourceCostOption == null)
				{
					this.selectedResourceCostOption = this.resourceCostOptions[this.paymentDropdown.value];
				}
				this.paymentDropdown.captionText.SetText(this.selectedResourceCostOption.GetString("N1", false, true, false, 7, false, false, null, false, FactionResource.None));
			}
		}

		// Token: 0x06005418 RID: 21528 RVA: 0x0026089C File Offset: 0x0025EA9C
		public void OnCostDropdownChanged()
		{
			this.selectedResourceCostOption = this.resourceCostOptions[this.paymentDropdown.value];
		}

		// Token: 0x06005419 RID: 21529 RVA: 0x002608BC File Offset: 0x0025EABC
		public void OnTargetSelectionToolElementClicked(TIGameState targetState)
		{
			if (this.currentOperationTemplate == null)
			{
				Debug.LogError("Operation Canvas Controller Lost active button / currentOperationTemplate");
				this.ShutdownTargetSelection();
				return;
			}
			TIGameState tigameState = this.currentTarget;
			this.currentTarget = targetState;
			if (this.currentTarget != tigameState)
			{
				if (this.currentTarget.isNaturalSpaceObjectState)
				{
					this.currentTarget = this.targetSelectionTool.GetArbitraryTarget();
				}
				if (this.currentOperationTemplate.RequiresThrustProfile())
				{
					this.UpdateTargetData();
					return;
				}
				this.UpdateTargetData();
				TIGameState tigameState2 = this.currentTarget;
				if (tigameState2 != null && tigameState2.isOrbitState)
				{
					GameControl.eventManager.TriggerEvent(new OrbitSelectedEvent(this.currentTarget.ref_orbit), null, Array.Empty<object>());
					return;
				}
				TIGameState tigameState3 = this.currentTarget;
				if (tigameState3 != null && tigameState3.isHabSiteState)
				{
					GameControl.eventManager.TriggerEvent(new HabSiteSelectedEvent(this.currentTarget.ref_habSite), null, Array.Empty<object>());
				}
			}
		}

		// Token: 0x0600541A RID: 21530 RVA: 0x002609A2 File Offset: 0x0025EBA2
		private void OnNavigationButtonClicked(TIGameState gameState)
		{
			this.NewOperationTargetBase(gameState);
		}

		// Token: 0x0600541B RID: 21531 RVA: 0x002609AC File Offset: 0x0025EBAC
		private void FillOutTargetDropdown(IList<TIGameState> targets, TIGameState initialTarget, bool contested, Dictionary<TIGameState, float> successChances)
		{
			this.targetDropdown.ClearOptions();
			this.targetOptionData = new Dictionary<int, TIGameState>();
			this.reverseTargetOptionData = new Dictionary<TIGameState, int>();
			for (int i = 0; i < targets.Count; i++)
			{
				if (targets[i] != null)
				{
					bool flag = false;
					if (targets[i].isHabState && !contested)
					{
						flag = true;
					}
					string text = targets[i].GetDisplayName(base.activePlayer);
					if (this.currentOperationTemplate.WarnTarget(targets[i]))
					{
						text = new StringBuilder(text).Append(TIGlobalConfig.globalConfig.warningInlineSpritePath).ToString();
					}
					TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData
					{
						text = (contested ? Loc.T("UI.Operations.OperationTabbed", new object[]
						{
							text,
							successChances[targets[i]].ToPercent("P0")
						}) : text),
						image = TIUtilities.GetStateIcon(base.activePlayer, targets[i], flag)
					};
					this.targetDropdown.options.Add(optionData);
					this.targetOptionData.Add(i, targets[i]);
					this.reverseTargetOptionData.Add(targets[i], i);
				}
			}
			if (initialTarget != null && targets.Contains(initialTarget))
			{
				this.targetDropdown.value = this.reverseTargetOptionData[initialTarget];
				this.targetDropdown.captionText.text = (contested ? Loc.T("UI.Operations.OperationTabbed", new object[]
				{
					new StringBuilder(initialTarget.GetDisplayName(base.activePlayer)).Append("      ").ToString(),
					successChances[initialTarget].ToPercent("P0")
				}) : initialTarget.GetDisplayName(base.activePlayer));
				this.targetDropdown.captionText.horizontalAlignment = (contested ? HorizontalAlignmentOptions.Left : HorizontalAlignmentOptions.Center);
			}
		}

		// Token: 0x0600541C RID: 21532 RVA: 0x00260BA0 File Offset: 0x0025EDA0
		public void OnTargetDropDownChanged()
		{
			if (this.currentTarget == this.targetOptionData[this.targetDropdown.value])
			{
				return;
			}
			this.currentTarget = this.targetOptionData[this.targetDropdown.value];
			this.currentTargeting.ForceTarget(this.targetOptionData[this.targetDropdown.value]);
		}

		// Token: 0x0600541D RID: 21533 RVA: 0x00260C10 File Offset: 0x0025EE10
		private void ShutdownTargetSelection()
		{
			if (this.selectingTarget)
			{
				this.selectingTarget = false;
				this.currentTargeting.Shutdown();
				this.confirmPanel.SetActive(false);
				this.hollowNamePanel.SetActive(true);
				GameControl.eventManager.RemoveListener<OperationTargettedEvent>(new EventManager.EventDelegate<OperationTargettedEvent>(this.NewOperationTarget), null);
				this.CloseThrustProfileTool();
				this.CloseSplitFleetPanel();
				this.OnCloseSharePropellant();
				this.CloseOfficerTransferCanvas();
				this.CloseMultiArmyPanel();
				this.maximizeButtonGameObject.SetActive(false);
				this.targetSelectionTool.Close();
				this.UpdateOperationBar();
			}
		}

		// Token: 0x0600541E RID: 21534 RVA: 0x00260CA4 File Offset: 0x0025EEA4
		private void OpenThrustProfileTool()
		{
			this.thrustProfileTool.Open(this.actorState.ref_fleet, TIGameState.Valid(this.currentTarget) ? this.currentTarget : null, null);
			this.HideTutorials();
			this.fleetTransferTutorialController.HoldTutorial(CampaignMilestone.UITutorial_OperationScreenCanvas_FleetTransfer, false, true);
			TIPromptQueueState.AddPromptStatic(GameControl.control.activePlayer, null, null, "PromptSelectTrajectory", 0);
		}

		// Token: 0x0600541F RID: 21535 RVA: 0x00260D0D File Offset: 0x0025EF0D
		private void CloseThrustProfileTool()
		{
			this.thrustProfileTool.Close();
			TIPromptQueueState.RemovePromptStatic(GameControl.control.activePlayer, null, null, "PromptSelectTrajectory", 0);
		}

		// Token: 0x06005420 RID: 21536 RVA: 0x00260D34 File Offset: 0x0025EF34
		public void OnConfirmOperation()
		{
			IOperation operation = this.currentOperationTemplate;
			if (operation == null)
			{
				this.CloseActionPanel(this.actorState == null);
				this.UpdateOperationControls();
				return;
			}
			bool flag = operation is DeployArmyOperation || operation is DeployArmiesOperation;
			List<TIGameState> list = new List<TIGameState> { this.actorState };
			if (operation is DeployArmiesOperation)
			{
				list = (from x in DeployArmiesOperation.GetEligibleArmies(this.actorState.ref_army)
					select (x)).ToList<TIGameState>();
			}
			if (operation is DeployArmyOperation)
			{
				List<TIArmyState> selectedArmies = this.GetSelectedArmies();
				if (selectedArmies != null && selectedArmies.Count > 0)
				{
					list = selectedArmies.Select<TIArmyState, TIGameState>((TIArmyState x) => x).ToList<TIGameState>();
				}
			}
			switch (this.operationType)
			{
			case OperationActorState.Army:
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ConfirmArmyOperation", false, false);
				break;
			case OperationActorState.SpaceBody:
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ConfirmSpaceBodyOperation", false, false);
				break;
			case OperationActorState.Fleet:
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ConfirmFleetOperation", false, false);
				break;
			default:
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
				break;
			}
			Player playerControl = base.activePlayer.playerControl;
			if (operation is SplitFleetOperation)
			{
				playerControl.StartAction(new SplitFleetOperationAction(this.actorState.ref_fleet, this.newFleetShips, null));
				this.CloseSplitFleetPanel();
			}
			else if (operation is ScuttleShipsOperation)
			{
				TIResourcesCost tiresourcesCost = new TIResourcesCost();
				foreach (TISpaceShipState tispaceShipState in this.newFleetShips)
				{
					tiresourcesCost.SumCosts_NoDuration(tispaceShipState.ScuttleCost());
				}
				if (tiresourcesCost.CanAfford(base.activePlayer, 1f, null, float.PositiveInfinity))
				{
					playerControl.StartAction(new ScuttleShipsOperationAction(this.actorState.ref_fleet, this.newFleetShips));
					this.CloseSplitFleetPanel();
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
			}
			else if (operation is InterfleetRefuelOperation)
			{
				playerControl.StartAction(new BeginInterfleetRefuelOperationAction(this.actorState.ref_fleet, this.propellantSharingEvents));
				this.OnCloseSharePropellant();
			}
			else if (operation is TransferOfficersOperation)
			{
				if (this.StartTransferOfficersOperation())
				{
					this.CloseOfficerTransferCanvas();
				}
				else
				{
					AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				}
			}
			else
			{
				if (operation is TransferOperation)
				{
					if (this.actorState.ref_orbit == this.currentTarget)
					{
						(this.actorState as TISpaceFleetState).AbortTransfer(-1, null, false);
						this.CloseActionPanel(false);
						return;
					}
					this.thrustProfileTool.CurrentTrajectory.SetResupplyPlan(this.thrustProfileTool.thrustPanelRepairandResupplyToggle.isOn);
					TIGameState barycenter = this.actorState.ref_fleet.barycenter;
					TISpaceGameState destination = this.thrustProfileTool.CurrentTrajectory.destination;
					if (barycenter != (((destination != null) ? destination.barycenter.GetSunOrbitingRelatedObject : null) ?? this.actorState.ref_fleet.barycenter))
					{
						TIFactionState activePlayer = base.activePlayer;
						if (activePlayer != null)
						{
							activePlayer.UnlockAchievement("firstTransfer");
						}
					}
				}
				else if (operation is BombardOperation)
				{
					TIFactionState activePlayer2 = base.activePlayer;
					if (activePlayer2 != null)
					{
						activePlayer2.UnlockAchievement("bombardment");
					}
				}
				else if (flag)
				{
					foreach (TIArmyState tiarmyState in list.Select<TIGameState, TIArmyState>((TIGameState x) => x.ref_army))
					{
						playerControl.StartAction(new ClearArmyDestinationQueueAction(tiarmyState));
					}
					if (operation is DeployArmyOperation)
					{
						operation = new DeployArmyOperation_OpenTarget(false);
					}
					else
					{
						operation = new DeployArmiesOperation(false);
					}
				}
				TIGameState tigameState = this.currentTarget;
				if (this.QueuedTargets.Count > 0)
				{
					tigameState = this.QueuedTargets[0];
					this.QueuedTargets.RemoveAt(0);
				}
				if (tigameState == null)
				{
					this.CloseActionPanel(this.actorState == null);
					this.UpdateOperationControls();
					return;
				}
				if (operation is DeployArmyOperation)
				{
					foreach (TIGameState tigameState2 in list)
					{
						if (!(this.actorState == tigameState2) && this.prospectiveQueuedTargetsDictionary.ContainsKey(tigameState2.ref_army))
						{
							TIRegionState tiregionState = this.prospectiveQueuedTargetsDictionary[tigameState2.ref_army][0];
							playerControl.StartAction(new ConfirmOperationAction(tigameState2, tiregionState, operation, this.selectedResourceCostOption, this.thrustProfileTool.CurrentTrajectory));
						}
					}
				}
				playerControl.StartAction(new ConfirmOperationAction(this.actorState, tigameState, operation, this.selectedResourceCostOption, this.thrustProfileTool.CurrentTrajectory));
				if (this.QueuedTargets.Count > 0)
				{
					if (flag)
					{
						foreach (TIArmyState tiarmyState2 in list.Select<TIGameState, TIArmyState>((TIGameState x) => x.ref_army))
						{
							if (tiarmyState2 == this.actorState || operation is DeployArmiesOperation)
							{
								using (IEnumerator<TIRegionState> enumerator4 = this.QueuedTargets.Select<TIGameState, TIRegionState>((TIGameState x) => x.ref_region).GetEnumerator())
								{
									while (enumerator4.MoveNext())
									{
										TIRegionState tiregionState2 = enumerator4.Current;
										if (!tiarmyState2.ReachableRegions.Contains(tiregionState2))
										{
											break;
										}
										playerControl.StartAction(new QueueArmyDestinationAction(tiarmyState2, tiregionState2));
									}
									continue;
								}
							}
							if (this.prospectiveQueuedTargetsDictionary.ContainsKey(tiarmyState2) && this.prospectiveQueuedTargetsDictionary[tiarmyState2].Count > 1)
							{
								for (int i = 1; i < this.prospectiveQueuedTargetsDictionary[tiarmyState2].Count; i++)
								{
									TIRegionState tiregionState3 = this.prospectiveQueuedTargetsDictionary[tiarmyState2][i];
									if (!tiarmyState2.ReachableRegions.Contains(tiregionState3))
									{
										break;
									}
									playerControl.StartAction(new QueueArmyDestinationAction(tiarmyState2, tiregionState3));
								}
							}
						}
					}
					this.QueuedTargets.Clear();
				}
			}
			this.CloseActionPanel(operation is LaunchSTOInterceptorsOperation);
		}

		// Token: 0x06005421 RID: 21537 RVA: 0x00261424 File Offset: 0x0025F624
		public void SetOperationInfo(IOperation operationType)
		{
			string displayName = operationType.GetDisplayName();
			this.operationName.SetText(displayName);
			this.operationDescription.SetText(operationType.GetDescription(this.actorState, this.targetBase));
			this.confirmOperationName.SetText(displayName);
		}

		// Token: 0x06005422 RID: 21538 RVA: 0x0026146D File Offset: 0x0025F66D
		private void UpdateOperationInfo()
		{
		}

		// Token: 0x06005423 RID: 21539 RVA: 0x0026146F File Offset: 0x0025F66F
		public void OnOperationPointerEnter(OperationButtonController button)
		{
			if (this.activeButton == null)
			{
				this.operationInfoPanel.SetActive(true);
				this.SetOperationInfo(button.operationType);
			}
		}

		// Token: 0x06005424 RID: 21540 RVA: 0x00261497 File Offset: 0x0025F697
		public void OnOperationPointerExit(OperationButtonController button)
		{
			if (this.activeButton == null)
			{
				this.operationInfoPanel.SetActive(false);
			}
		}

		// Token: 0x06005425 RID: 21541 RVA: 0x002614B3 File Offset: 0x0025F6B3
		public void InitiateTargetOrbits(TargetOrbits e)
		{
			if (e.targetingState.ref_faction == base.activePlayer)
			{
				this.targetSelectionTool.Filter = e.barycenter;
			}
		}

		// Token: 0x06005426 RID: 21542 RVA: 0x002614DE File Offset: 0x0025F6DE
		public void EndTargetOrbits(DeTargetOrbits e)
		{
			if (e.faction == base.activePlayer)
			{
				this.targetSelectionTool.Close();
			}
		}

		// Token: 0x06005427 RID: 21543 RVA: 0x00261500 File Offset: 0x0025F700
		public void InitiateTargetHabSites(TargetHabSites e)
		{
			if ((e.targetingState.isFactionState && e.targetingState.ref_faction == base.activePlayer) || (e.targetingState.isSpaceFleetState && e.targetingState.ref_fleet.faction == base.activePlayer))
			{
				TIGameState tigameState;
				if (e.targetingState.isFactionState)
				{
					tigameState = base.activePlayer;
				}
				else
				{
					tigameState = e.targetingState.ref_fleet;
				}
				this.targetSelectionTool.Open(this.currentOperationTemplate.GetPossibleTargets(tigameState, e.spaceBody), e.spaceBody, this.currentOperationTemplate);
			}
		}

		// Token: 0x06005428 RID: 21544 RVA: 0x002615A7 File Offset: 0x0025F7A7
		public void EndTargetHabSites(DeTargetHabSites e)
		{
			if (e.faction == base.activePlayer)
			{
				this.targetSelectionTool.Close();
			}
		}

		// Token: 0x06005429 RID: 21545 RVA: 0x002615C7 File Offset: 0x0025F7C7
		public void MinimizeTargetPanel()
		{
			this.targetSelectionTool.Close();
			this.maximizeButtonGameObject.SetActive(true);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
		}

		// Token: 0x0600542A RID: 21546 RVA: 0x002615EC File Offset: 0x0025F7EC
		public void MaximizeTargetPanel()
		{
			this.targetSelectionTool.Open();
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_OpenSmall", false, false);
			this.maximizeButtonGameObject.SetActive(false);
		}

		// Token: 0x0600542B RID: 21547 RVA: 0x00261611 File Offset: 0x0025F811
		public void OnFleetSplitProposed(TargetShipsForFleetSplit e)
		{
			this.InitializeSplitFleetPanel();
		}

		// Token: 0x0600542C RID: 21548 RVA: 0x00261619 File Offset: 0x0025F819
		public void OnFleetSplitConcluded(DetargetShipForFleetSplit e)
		{
			this.CloseSplitFleetPanel();
		}

		// Token: 0x0600542D RID: 21549 RVA: 0x00261621 File Offset: 0x0025F821
		public void CloseSplitFleetPanel()
		{
			this.fleetSplitPanel.SetActive(false);
			TIInputManager.blockSelectionRaycasts = false;
		}

		// Token: 0x0600542E RID: 21550 RVA: 0x00261638 File Offset: 0x0025F838
		public void InitializeSplitFleetPanel()
		{
			this.fleetSplitPanel.SetActive(true);
			this.targetNameObject.SetActive(false);
			this.paymentDropdownObject.SetActive(false);
			this.newFleetShips = new List<TISpaceShipState>();
			this.currentFleetName.SetText(this.actorState.displayName);
			if (this.currentOperationTemplate is SplitFleetOperation)
			{
				this.originFleetShips = SplitFleetOperation.EligibleShips(this.actorState.ref_fleet);
				this.fleetSplitPanelHeader.SetText(Loc.T("UI.Operations.SplitFleet"));
				this.newFleetText.SetText(Loc.T("UI.Operations.NewFleet"));
			}
			else if (this.currentOperationTemplate is ScuttleShipsOperation)
			{
				this.originFleetShips = new List<TISpaceShipState>(this.actorState.ref_fleet.ships);
				this.fleetSplitPanelHeader.SetText(Loc.T("UI.Operations.ScuttleShips"));
				this.newFleetText.SetText(Loc.T("UI.Operations.ShipsToScuttle"));
			}
			this.UpdateSplitFleetPanel();
		}

		// Token: 0x0600542F RID: 21551 RVA: 0x00261734 File Offset: 0x0025F934
		public void UpdateSplitFleetPanel()
		{
			this.originFleetShips = (from x in this.originFleetShips
				orderby x.hull.length_m descending, x.wetMass_kg
				select x).ToList<TISpaceShipState>();
			this.newFleetShips = (from x in this.newFleetShips
				orderby x.hull.length_m descending, x.wetMass_kg
				select x).ToList<TISpaceShipState>();
			this.originFleetList.SetListSize<SplitFleetShipListItemController>(this.originFleetShips.Count, false, false);
			bool flag = this.currentOperationTemplate is ScuttleShipsOperation;
			int num = 0;
			using (IEnumerator<object> enumerator = this.originFleetList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__184.<>p__0 == null)
					{
						OperationCanvasController.<>o__184.<>p__0 = CallSite<Func<CallSite, object, SplitFleetShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SplitFleetShipListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__184.<>p__0.Target(OperationCanvasController.<>o__184.<>p__0, enumerator.Current).SetListItem(this, this.originFleetShips[num++], true, flag);
				}
			}
			num = 0;
			this.newFleetList.SetListSize<SplitFleetShipListItemController>(this.newFleetShips.Count, false, false);
			using (IEnumerator<object> enumerator = this.newFleetList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__184.<>p__1 == null)
					{
						OperationCanvasController.<>o__184.<>p__1 = CallSite<Func<CallSite, object, SplitFleetShipListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(SplitFleetShipListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__184.<>p__1.Target(OperationCanvasController.<>o__184.<>p__1, enumerator.Current).SetListItem(this, this.newFleetShips[num++], false, flag);
				}
			}
			if (flag)
			{
				TIResourcesCost tiresourcesCost = new TIResourcesCost();
				foreach (TISpaceShipState tispaceShipState in this.newFleetShips)
				{
					tiresourcesCost.SumCosts_NoDuration(tispaceShipState.ScuttleCost());
				}
				this.confirmButton.interactable = this.newFleetShips.Count > 0 && tiresourcesCost.CanAfford(base.activePlayer, 1f, null, float.PositiveInfinity);
			}
			else
			{
				this.confirmButton.interactable = this.newFleetShips.Count > 0;
			}
			this.resetSplitFleetPanelButton.interactable = this.newFleetShips.Count > 0;
			this.splitAllDamagedButton.interactable = this.originFleetShips.Any<TISpaceShipState>((TISpaceShipState x) => x.damaged);
		}

		// Token: 0x06005430 RID: 21552 RVA: 0x00261A44 File Offset: 0x0025FC44
		public void OnClickMoveAllDamaged()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleForward", false, false);
			foreach (TISpaceShipState tispaceShipState in this.originFleetShips.Where<TISpaceShipState>((TISpaceShipState x) => x.damaged).ToList<TISpaceShipState>())
			{
				this.originFleetShips.Remove(tispaceShipState);
				this.newFleetShips.Add(tispaceShipState);
			}
			this.UpdateSplitFleetPanel();
		}

		// Token: 0x06005431 RID: 21553 RVA: 0x00261AE4 File Offset: 0x0025FCE4
		public void OnClickResetSplitFleet()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CycleBack", false, false);
			foreach (TISpaceShipState tispaceShipState in this.newFleetShips.ToList<TISpaceShipState>())
			{
				this.newFleetShips.Remove(tispaceShipState);
				this.originFleetShips.Add(tispaceShipState);
			}
			this.UpdateSplitFleetPanel();
		}

		// Token: 0x06005432 RID: 21554 RVA: 0x00261B60 File Offset: 0x0025FD60
		public void SwapItem(TISpaceShipState ship, bool fromOriginFleet)
		{
			if (fromOriginFleet)
			{
				this.originFleetShips.Remove(ship);
				this.newFleetShips.Add(ship);
			}
			else
			{
				this.newFleetShips.Remove(ship);
				this.originFleetShips.Add(ship);
			}
			this.UpdateSplitFleetPanel();
		}

		// Token: 0x06005433 RID: 21555 RVA: 0x00261B9F File Offset: 0x0025FD9F
		public void OnClickExitSplitFleetPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.CloseActionPanel(false);
		}

		// Token: 0x06005434 RID: 21556 RVA: 0x00261BB4 File Offset: 0x0025FDB4
		public void OnClickCancelSplitFleet()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			this.CloseActionPanel(false);
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06005435 RID: 21557 RVA: 0x00261BC9 File Offset: 0x0025FDC9
		private PropellantGroup selectedPropellantGroup
		{
			get
			{
				return this.propellantsInFleet[this.selectedPropellantGroupIdx];
			}
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06005436 RID: 21558 RVA: 0x00261BDC File Offset: 0x0025FDDC
		private TISpaceFleetState sharingFleet
		{
			get
			{
				return this.actorState.ref_fleet;
			}
		}

		// Token: 0x06005437 RID: 21559 RVA: 0x00261BE9 File Offset: 0x0025FDE9
		public void OnSharePropellantProposed(InitiateSharePropellant e)
		{
			this.OnBeginPropellantSharing();
		}

		// Token: 0x06005438 RID: 21560 RVA: 0x00261BF1 File Offset: 0x0025FDF1
		private bool ValidGiver(TISpaceShipState ship)
		{
			return this.selectedPropellantGroup.ships.Contains(ship) && ship.propellant_tons > 0f && !this.selectedTakers.Contains(ship);
		}

		// Token: 0x06005439 RID: 21561 RVA: 0x00261C24 File Offset: 0x0025FE24
		private bool ValidTaker(TISpaceShipState ship)
		{
			return (this.selectedPropellantGroup.ships.Contains(ship) || ship.propellant == Propellant.Anything) && ship.NeedsRefuel() && this.ProposedGive(ship) == 0f;
		}

		// Token: 0x0600543A RID: 21562 RVA: 0x00261C5C File Offset: 0x0025FE5C
		public void OnBeginPropellantSharing()
		{
			this.currentTarget = this.sharingFleet;
			this.durationReportObject.SetActive(true);
			this.paymentDropdownObject.SetActive(false);
			this.paymentDropdown.enabled = false;
			this.availableGivers.Clear();
			this.availableTakers.Clear();
			this.selectedTakers.Clear();
			this.lockedTakers.Clear();
			this.propellantSharingEvents.Clear();
			this.propellantsInFleet = this.sharingFleet.BuildPropellantGroups();
			this.selectedPropellantGroupIdx = 0;
			this.propellantSharingPanel.SetActive(true);
			int num = 0;
			this.propellantTypeList.SetListSize<PropellantListItemController>(this.propellantsInFleet.Count, false, false);
			using (IEnumerator<object> enumerator = this.propellantTypeList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__221.<>p__0 == null)
					{
						OperationCanvasController.<>o__221.<>p__0 = CallSite<Func<CallSite, object, PropellantListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PropellantListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__221.<>p__0.Target(OperationCanvasController.<>o__221.<>p__0, enumerator.Current).SetListItem(this.propellantsInFleet[num], this, num);
					num++;
				}
			}
			this.availableGiversList.SetListSize<FuelSharingListItemController>(this.sharingFleet.ships.Count, false, false);
			this.selectedTakersList.SetListSize<FuelSharingListItemController>(this.sharingFleet.ships.Count, false, false);
			this.availableTakersList.SetListSize<FuelSharingListItemController>(this.sharingFleet.ships.Count, false, false);
			num = 0;
			using (IEnumerator<object> enumerator = this.availableGiversList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__221.<>p__1 == null)
					{
						OperationCanvasController.<>o__221.<>p__1 = CallSite<Func<CallSite, object, FuelSharingListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FuelSharingListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__221.<>p__1.Target(OperationCanvasController.<>o__221.<>p__1, enumerator.Current).SetListItem(this.sharingFleet.ships[num++], 0, this);
				}
			}
			num = 0;
			using (IEnumerator<object> enumerator = this.selectedTakersList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__221.<>p__2 == null)
					{
						OperationCanvasController.<>o__221.<>p__2 = CallSite<Func<CallSite, object, FuelSharingListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FuelSharingListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__221.<>p__2.Target(OperationCanvasController.<>o__221.<>p__2, enumerator.Current).SetListItem(this.sharingFleet.ships[num++], 1, this);
				}
			}
			num = 0;
			using (IEnumerator<object> enumerator = this.availableTakersList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__221.<>p__3 == null)
					{
						OperationCanvasController.<>o__221.<>p__3 = CallSite<Func<CallSite, object, FuelSharingListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FuelSharingListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__221.<>p__3.Target(OperationCanvasController.<>o__221.<>p__3, enumerator.Current).SetListItem(this.sharingFleet.ships[num++], 2, this);
				}
			}
			this.OnPropellantSelected(0, true);
		}

		// Token: 0x0600543B RID: 21563 RVA: 0x00261FB4 File Offset: 0x002601B4
		public void OnPropellantSelected(int idx, bool force)
		{
			if (idx != this.selectedPropellantGroupIdx || force)
			{
				this.selectedPropellantGroupIdx = idx;
				using (IEnumerator<object> enumerator = this.propellantTypeList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (OperationCanvasController.<>o__222.<>p__0 == null)
						{
							OperationCanvasController.<>o__222.<>p__0 = CallSite<Func<CallSite, object, PropellantListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(PropellantListItemController), typeof(OperationCanvasController)));
						}
						PropellantListItemController propellantListItemController = OperationCanvasController.<>o__222.<>p__0.Target(OperationCanvasController.<>o__222.<>p__0, enumerator.Current);
						propellantListItemController.SetButtonHighlight(this.selectedPropellantGroupIdx == propellantListItemController.idx);
					}
				}
				this.availableGivers.Clear();
				this.selectedTakers.Clear();
				this.availableTakers.Clear();
				this.selectedTakers = (from x in this.propellantSharingEvents
					where this.selectedPropellantGroup.ships.Contains(x.giver)
					select x.taker).Distinct<TISpaceShipState>().ToList<TISpaceShipState>();
				foreach (TISpaceShipState tispaceShipState in this.sharingFleet.ships.Except<TISpaceShipState>(this.selectedTakers))
				{
					if (this.ValidGiver(tispaceShipState))
					{
						this.availableGivers.Add(tispaceShipState);
					}
					if (this.ValidTaker(tispaceShipState))
					{
						this.availableTakers.Add(tispaceShipState);
					}
				}
				this.UpdateAllSharingLists();
			}
		}

		// Token: 0x0600543C RID: 21564 RVA: 0x0026214C File Offset: 0x0026034C
		public void UpdateAllSharingLists()
		{
			using (IEnumerator<object> enumerator = this.availableGiversList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__223.<>p__0 == null)
					{
						OperationCanvasController.<>o__223.<>p__0 = CallSite<Func<CallSite, object, FuelSharingListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FuelSharingListItemController), typeof(OperationCanvasController)));
					}
					FuelSharingListItemController fuelSharingListItemController = OperationCanvasController.<>o__223.<>p__0.Target(OperationCanvasController.<>o__223.<>p__0, enumerator.Current);
					fuelSharingListItemController.UpdateForProposedTransfers();
					fuelSharingListItemController.gameObject.SetActive(this.availableGivers.Contains(fuelSharingListItemController.ship));
				}
			}
			using (IEnumerator<object> enumerator = this.selectedTakersList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__223.<>p__1 == null)
					{
						OperationCanvasController.<>o__223.<>p__1 = CallSite<Func<CallSite, object, FuelSharingListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FuelSharingListItemController), typeof(OperationCanvasController)));
					}
					FuelSharingListItemController fuelSharingListItemController2 = OperationCanvasController.<>o__223.<>p__1.Target(OperationCanvasController.<>o__223.<>p__1, enumerator.Current);
					fuelSharingListItemController2.UpdateForProposedTransfers();
					fuelSharingListItemController2.gameObject.SetActive(this.selectedTakers.Contains(fuelSharingListItemController2.ship));
				}
			}
			using (IEnumerator<object> enumerator = this.availableTakersList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__223.<>p__2 == null)
					{
						OperationCanvasController.<>o__223.<>p__2 = CallSite<Func<CallSite, object, FuelSharingListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FuelSharingListItemController), typeof(OperationCanvasController)));
					}
					FuelSharingListItemController fuelSharingListItemController3 = OperationCanvasController.<>o__223.<>p__2.Target(OperationCanvasController.<>o__223.<>p__2, enumerator.Current);
					fuelSharingListItemController3.UpdateForProposedTransfers();
					fuelSharingListItemController3.gameObject.SetActive(this.availableTakers.Contains(fuelSharingListItemController3.ship));
				}
			}
			float refuelDuration_days = InterfleetRefuelOperation.GetRefuelDuration_days(this.propellantSharingEvents);
			this.durationText.SetText(Loc.T("UI.Operations.Duration_days", new object[] { refuelDuration_days.ToString(TIUtilities.DecimalPlaces((double)refuelDuration_days, 2, 0)) }));
			this.SetSharingButtions();
		}

		// Token: 0x0600543D RID: 21565 RVA: 0x00262368 File Offset: 0x00260568
		public void SetSharingButtions()
		{
			IEnumerable<TISpaceShipState> enumerable = (from x in this.propellantSharingEvents
				where this.selectedPropellantGroup.ships.Contains(x.giver)
				select x.taker).Distinct<TISpaceShipState>();
			this.ResetTakersButton.interactable = enumerable.Count<TISpaceShipState>() > enumerable.Intersect<TISpaceShipState>(this.lockedTakers).Count<TISpaceShipState>();
			this.EqualizeDistributionButton.interactable = this.availableGivers.Count + enumerable.Count<TISpaceShipState>() > 0 && enumerable.Intersect<TISpaceShipState>(this.lockedTakers).Count<TISpaceShipState>() == 0;
			this.confirmButton.interactable = this.propellantSharingEvents.Any<PropellantSharingEvent>((PropellantSharingEvent x) => x.amount_tons > 0f);
		}

		// Token: 0x0600543E RID: 21566 RVA: 0x00262446 File Offset: 0x00260646
		public void OnTakerAdded(TISpaceShipState ship)
		{
			if (!this.selectedTakers.Contains(ship) && this.availableTakers.Remove(ship))
			{
				this.selectedTakers.Add(ship);
				this.availableGivers.Remove(ship);
				this.UpdateAllSharingLists();
			}
		}

		// Token: 0x0600543F RID: 21567 RVA: 0x00262484 File Offset: 0x00260684
		public void OnTakerRemoved(TISpaceShipState ship)
		{
			if (this.selectedTakers.Remove(ship))
			{
				this.propellantSharingEvents.RemoveAll((PropellantSharingEvent x) => x.taker == ship);
				if (this.ValidTaker(ship))
				{
					this.availableTakers.AddUnique(ship);
				}
				if (this.ValidGiver(ship))
				{
					this.availableGivers.AddUnique(ship);
				}
				this.UpdateAllSharingLists();
			}
		}

		// Token: 0x06005440 RID: 21568 RVA: 0x0026250F File Offset: 0x0026070F
		public void LockTaker(TISpaceShipState taker)
		{
			if (this.selectedTakers.Contains(taker))
			{
				this.lockedTakers.Add(taker);
				this.SetSharingButtions();
			}
		}

		// Token: 0x06005441 RID: 21569 RVA: 0x00262531 File Offset: 0x00260731
		public void UnlockTaker(TISpaceShipState taker)
		{
			if (this.lockedTakers.Contains(taker))
			{
				this.lockedTakers.Remove(taker);
				this.SetSharingButtions();
			}
		}

		// Token: 0x06005442 RID: 21570 RVA: 0x00262554 File Offset: 0x00260754
		public float SetPropellantSharingEvent(TISpaceShipState giver, TISpaceShipState taker, float amount_tons)
		{
			float num = Mathf.Min(amount_tons, this.NeededTake(taker));
			bool flag = false;
			foreach (PropellantSharingEvent propellantSharingEvent in this.propellantSharingEvents.ToList<PropellantSharingEvent>())
			{
				if (propellantSharingEvent.giver == giver && propellantSharingEvent.taker == taker)
				{
					propellantSharingEvent.amount_tons += num;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.propellantSharingEvents.Add(new PropellantSharingEvent
				{
					giver = giver,
					taker = taker,
					amount_tons = num
				});
			}
			if (num > 0f)
			{
				this.availableTakers.Remove(giver);
			}
			this.UpdateAllSharingLists();
			return amount_tons - num;
		}

		// Token: 0x06005443 RID: 21571 RVA: 0x0026262C File Offset: 0x0026082C
		public float ProposedTake(TISpaceShipState ship)
		{
			return this.propellantSharingEvents.Where<PropellantSharingEvent>((PropellantSharingEvent x) => x.taker == ship).Sum<PropellantSharingEvent>((PropellantSharingEvent x) => x.amount_tons);
		}

		// Token: 0x06005444 RID: 21572 RVA: 0x00262684 File Offset: 0x00260884
		public float ProposedGive(TISpaceShipState ship)
		{
			return this.propellantSharingEvents.Where<PropellantSharingEvent>((PropellantSharingEvent x) => x.giver == ship).Sum<PropellantSharingEvent>((PropellantSharingEvent x) => x.amount_tons);
		}

		// Token: 0x06005445 RID: 21573 RVA: 0x002626D9 File Offset: 0x002608D9
		public float NeededTake(TISpaceShipState ship)
		{
			return ship.PropellantShortage_tons - this.ProposedTake(ship);
		}

		// Token: 0x06005446 RID: 21574 RVA: 0x002626E9 File Offset: 0x002608E9
		public float AvailableGive(TISpaceShipState ship)
		{
			return ship.propellant_tons - this.ProposedGive(ship);
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06005447 RID: 21575 RVA: 0x002626F9 File Offset: 0x002608F9
		public List<TISpaceShipState> freeTakers
		{
			get
			{
				return this.selectedTakers.Except<TISpaceShipState>(this.lockedTakers).ToList<TISpaceShipState>();
			}
		}

		// Token: 0x06005448 RID: 21576 RVA: 0x00262714 File Offset: 0x00260914
		public void AttemptGivePropellant(TISpaceShipState giver, float amount_tons)
		{
			amount_tons = Mathf.Min(amount_tons, this.AvailableGive(giver));
			float perTaker_tons = amount_tons / (float)this.freeTakers.Where<TISpaceShipState>((TISpaceShipState x) => this.NeededTake(x) > 0f).Count<TISpaceShipState>();
			if (this.freeTakers.All<TISpaceShipState>((TISpaceShipState x) => this.NeededTake(x) >= perTaker_tons))
			{
				using (IEnumerator<TISpaceShipState> enumerator = this.freeTakers.Except<TISpaceShipState>(this.lockedTakers).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						TISpaceShipState tispaceShipState = enumerator.Current;
						this.SetPropellantSharingEvent(giver, tispaceShipState, perTaker_tons);
					}
					return;
				}
			}
			IEnumerable<TISpaceShipState> freeTakers = this.freeTakers;
			Func<TISpaceShipState, bool> <>9__3;
			Func<TISpaceShipState, bool> func;
			if ((func = <>9__3) == null)
			{
				func = (<>9__3 = (TISpaceShipState x) => this.NeededTake(x) < perTaker_tons);
			}
			foreach (TISpaceShipState tispaceShipState2 in freeTakers.Where<TISpaceShipState>(func))
			{
				float num = this.NeededTake(tispaceShipState2);
				this.SetPropellantSharingEvent(giver, tispaceShipState2, num);
				amount_tons -= num;
			}
			perTaker_tons = amount_tons / (float)this.freeTakers.Where<TISpaceShipState>((TISpaceShipState x) => this.NeededTake(x) > 0f).Count<TISpaceShipState>();
			foreach (TISpaceShipState tispaceShipState3 in this.freeTakers)
			{
				this.SetPropellantSharingEvent(giver, tispaceShipState3, perTaker_tons);
			}
		}

		// Token: 0x06005449 RID: 21577 RVA: 0x002628BC File Offset: 0x00260ABC
		public float ReturnPropellantToGiver(TISpaceShipState giver, TISpaceShipState taker, float amount_tons)
		{
			float num = 0f;
			foreach (PropellantSharingEvent propellantSharingEvent in this.propellantSharingEvents.ToList<PropellantSharingEvent>())
			{
				if (propellantSharingEvent.giver == giver && propellantSharingEvent.taker == taker)
				{
					propellantSharingEvent.amount_tons -= amount_tons;
					if (propellantSharingEvent.amount_tons <= 0f)
					{
						num = -propellantSharingEvent.amount_tons;
						this.propellantSharingEvents.Remove(propellantSharingEvent);
						break;
					}
					break;
				}
			}
			if (this.ValidTaker(giver))
			{
				this.availableTakers.AddUnique(giver);
			}
			this.UpdateAllSharingLists();
			return num;
		}

		// Token: 0x0600544A RID: 21578 RVA: 0x00262980 File Offset: 0x00260B80
		public void ResetPropellantGiver(TISpaceShipState ship)
		{
			foreach (PropellantSharingEvent propellantSharingEvent in this.propellantSharingEvents.ToList<PropellantSharingEvent>())
			{
				if (propellantSharingEvent.giver == ship && !this.lockedTakers.Contains(propellantSharingEvent.taker))
				{
					this.propellantSharingEvents.Remove(propellantSharingEvent);
				}
			}
			if (this.ValidTaker(ship))
			{
				this.availableTakers.AddUnique(ship);
			}
			this.UpdateAllSharingLists();
		}

		// Token: 0x0600544B RID: 21579 RVA: 0x00262A1C File Offset: 0x00260C1C
		public void ResetPropellantTaker(TISpaceShipState ship)
		{
			if (!this.lockedTakers.Contains(ship))
			{
				foreach (PropellantSharingEvent propellantSharingEvent in this.propellantSharingEvents.ToList<PropellantSharingEvent>())
				{
					if (propellantSharingEvent.taker == ship)
					{
						this.propellantSharingEvents.Remove(propellantSharingEvent);
						if (this.ValidTaker(ship))
						{
							this.availableTakers.AddUnique(ship);
						}
					}
				}
				this.UpdateAllSharingLists();
			}
		}

		// Token: 0x0600544C RID: 21580 RVA: 0x00262AB4 File Offset: 0x00260CB4
		public void OnResetReceiversClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			foreach (TISpaceShipState tispaceShipState in this.freeTakers.ToList<TISpaceShipState>())
			{
				this.OnTakerRemoved(tispaceShipState);
			}
		}

		// Token: 0x0600544D RID: 21581 RVA: 0x00262B18 File Offset: 0x00260D18
		public void OnEqualDistroPropellantPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			List<TISpaceShipState> list = this.availableGivers.Union<TISpaceShipState>(this.selectedTakers).Union<TISpaceShipState>(this.availableTakers).Distinct<TISpaceShipState>()
				.ToList<TISpaceShipState>();
			foreach (TISpaceShipState tispaceShipState in list)
			{
				foreach (PropellantSharingEvent propellantSharingEvent in this.propellantSharingEvents.ToList<PropellantSharingEvent>())
				{
					if (propellantSharingEvent.giver == tispaceShipState || propellantSharingEvent.taker == tispaceShipState)
					{
						this.propellantSharingEvents.Remove(propellantSharingEvent);
					}
				}
			}
			List<PropellantSharingEvent> list2 = TISpaceFleetState.CreatePropellantSharingPlan_Equalization(list, false).ToList<PropellantSharingEvent>();
			foreach (PropellantSharingEvent propellantSharingEvent2 in list2)
			{
				this.availableTakers.Remove(propellantSharingEvent2.giver);
				this.OnTakerAdded(propellantSharingEvent2.taker);
			}
			this.propellantSharingEvents.AddRange(list2);
			this.UpdateAllSharingLists();
		}

		// Token: 0x0600544E RID: 21582 RVA: 0x00262C78 File Offset: 0x00260E78
		public void OnCloseSharePropellant()
		{
			this.propellantSharingEvents.Clear();
			this.availableGivers.Clear();
			this.availableTakers.Clear();
			this.selectedTakers.Clear();
			this.lockedTakers.Clear();
			this.propellantTypeList.SetListSize<PropellantListItemController>(0, false, false);
			this.availableGiversList.SetListSize<FuelSharingListItemController>(0, false, false);
			this.selectedTakersList.SetListSize<FuelSharingListItemController>(0, false, false);
			this.availableTakersList.SetListSize<FuelSharingListItemController>(0, false, false);
			this.propellantSharingPanel.SetActive(false);
		}

		// Token: 0x0600544F RID: 21583 RVA: 0x00262D00 File Offset: 0x00260F00
		private string AssetOfficerCapacityString(OfficerCarrierState asset)
		{
			bool? flag;
			if (asset == null)
			{
				flag = null;
			}
			else
			{
				TIGameState state = asset.GetState();
				flag = ((state != null) ? new bool?(state.isSpaceShipState) : null);
			}
			bool? flag2 = flag;
			if (flag2.GetValueOrDefault())
			{
				return Loc.T("UI.Operations.ShipOfficerCapacity", new object[] { asset.GetState().ref_ship.hull.maxOfficers });
			}
			bool? flag3;
			if (asset == null)
			{
				flag3 = null;
			}
			else
			{
				TIGameState state2 = asset.GetState();
				flag3 = ((state2 != null) ? new bool?(state2.isHabState) : null);
			}
			flag2 = flag3;
			if (flag2.GetValueOrDefault())
			{
				return Loc.T("UI.Operations.HabOfficerCapacity", new object[] { asset.GetState().ref_hab.MaxOfficerStorageAllowed() });
			}
			return string.Empty;
		}

		// Token: 0x06005450 RID: 21584 RVA: 0x00262DD7 File Offset: 0x00260FD7
		public void OnTransferOfficersProposed(InitiateTransferOfficers e)
		{
			this.SetupTransferOperation(this.actorState.ref_fleet);
		}

		// Token: 0x06005451 RID: 21585 RVA: 0x00262DEC File Offset: 0x00260FEC
		public void InitializeOfficerTransferCanvas()
		{
			this.transferOfficersCanvas.gameObject.SetActive(false);
			this.transferOfficersCanvas.enabled = false;
			this.transferOfficerCanvasHeader.SetText(Loc.T("UI.Operations.TransferOfficersHeader"));
			this.givingAssetHeader.SetText(Loc.T("UI.Operations.AssetColumnHead"));
			this.receivingAssetHeader.SetText(Loc.T("UI.Operations.AssetColumnHead"));
			this.transferOfficersConfirmButtonText.SetText(Loc.T("UI.Operations.ConfirmOfficerTransfer"));
			this.transferOfficersResetButtonText.SetText(Loc.T("UI.Operations.ResetOfficerTransfer"));
			this.plannedOfficerTransfers = new Dictionary<TIOfficerState, OfficerCarrierState>();
		}

		// Token: 0x06005452 RID: 21586 RVA: 0x00262E8C File Offset: 0x0026108C
		public void ConfirmTransferOfficersPressed()
		{
			if (!this.plannedOfficerTransfers.Any<KeyValuePair<TIOfficerState, OfficerCarrierState>>())
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				return;
			}
			if (this.StartTransferOfficersOperation())
			{
				this.SetupTransferOperation(this.actorState.ref_fleet);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
		}

		// Token: 0x06005453 RID: 21587 RVA: 0x00262EDC File Offset: 0x002610DC
		public bool StartTransferOfficersOperation()
		{
			if (this.plannedOfficerTransfers.Any<KeyValuePair<TIOfficerState, OfficerCarrierState>>() && TransferOfficersOperation.ResourceCostOptions(this.plannedOfficerTransfers).FirstOrDefault<TIResourcesCost>().CanAfford(base.activePlayer, 1f, null, float.PositiveInfinity))
			{
				base.activePlayer.playerControl.StartAction(new BeginOfficerTransferOperationAction(this.actorState.ref_fleet, this.plannedOfficerTransfers));
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ConfirmFleetOperation", false, false);
				return true;
			}
			return false;
		}

		// Token: 0x06005454 RID: 21588 RVA: 0x00262F53 File Offset: 0x00261153
		public void ResetTransferOfficersPressed()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			this.SetupTransferOperation(this.actorState.ref_fleet);
		}

		// Token: 0x06005455 RID: 21589 RVA: 0x00262F74 File Offset: 0x00261174
		public void CloseOfficerTransferCanvas()
		{
			this.transferOfficersCanvas.enabled = false;
			this.transferOfficersCanvas.gameObject.SetActive(false);
			Dictionary<TIOfficerState, OfficerCarrierState> dictionary = this.plannedOfficerTransfers;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			this.selectedOfficerGiver = null;
			this.selectedOfficerReceiver = null;
			this.givingAssetList.SetListSize<TransferOfficerAssetListItemController>(0, false, false);
			this.receivingAssetList.SetListSize<TransferOfficerAssetListItemController>(0, false, false);
			this.selectedAssetOfficerList.SetListSize<TransferOfficerListItemController>(0, false, false);
			this.receivingAssetOfficerList.SetListSize<TransferOfficerListItemController>(0, false, false);
		}

		// Token: 0x06005456 RID: 21590 RVA: 0x00262FF8 File Offset: 0x002611F8
		public void SetupTransferOperation(TISpaceFleetState actingFleet)
		{
			this.selectedOfficerGiver = null;
			this.selectedOfficerReceiver = null;
			this.plannedOfficerTransfers.Clear();
			this.paymentDropdownObject.SetActive(false);
			this.paymentDropdown.enabled = false;
			this.selectedResourceCostOption = null;
			this.paymentDropdown.ClearOptions();
			this.officerTransferAssets = new List<OfficerCarrierState>(actingFleet.ships);
			if (actingFleet.dockedAtHab && actingFleet.ref_hab.faction == actingFleet.faction)
			{
				this.officerTransferAssets.AddRange(from x in actingFleet.ref_hab.dockedFleets.Where<TISpaceFleetState>((TISpaceFleetState x) => x != actingFleet && x.faction == actingFleet.faction).SelectMany<TISpaceFleetState, TISpaceShipState>((TISpaceFleetState x) => x.ships)
					select (x));
				this.officerTransferAssets.Add(actingFleet.ref_hab);
			}
			this.givingAssetList.SetListSize<TransferOfficerAssetListItemController>(this.officerTransferAssets.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.givingAssetList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__270.<>p__0 == null)
					{
						OperationCanvasController.<>o__270.<>p__0 = CallSite<Func<CallSite, object, TransferOfficerAssetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TransferOfficerAssetListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__270.<>p__0.Target(OperationCanvasController.<>o__270.<>p__0, enumerator.Current).SetListItem(this.officerTransferAssets[num++], true, this);
				}
			}
			int num2 = 0;
			this.receivingAssetList.SetListSize<TransferOfficerAssetListItemController>(this.officerTransferAssets.Count, false, false);
			using (IEnumerator<object> enumerator = this.receivingAssetList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__270.<>p__1 == null)
					{
						OperationCanvasController.<>o__270.<>p__1 = CallSite<Func<CallSite, object, TransferOfficerAssetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TransferOfficerAssetListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__270.<>p__1.Target(OperationCanvasController.<>o__270.<>p__1, enumerator.Current).SetListItem(this.officerTransferAssets[num2++], false, this);
				}
			}
			this.selectedAssetOfficerList.SetListSize<TransferOfficerListItemController>(0, false, false);
			this.receivingAssetOfficerList.SetListSize<TransferOfficerListItemController>(0, false, false);
			this.givingSideOfficerListItems = new Dictionary<TIOfficerState, TransferOfficerListItemController>();
			this.receivingSideOfficerListItems = new Dictionary<TIOfficerState, TransferOfficerListItemController>();
			this.givingOfficerHeader.SetText(string.Empty);
			this.receivingOfficerHeader.SetText(string.Empty);
			this.givingAssetOfficerCapacity.SetText(string.Empty);
			this.receivingAssetOfficerCapacity.SetText(string.Empty);
			this.transferOfficersCanvas.enabled = true;
			this.transferOfficersCanvas.gameObject.SetActive(true);
		}

		// Token: 0x06005457 RID: 21591 RVA: 0x00263308 File Offset: 0x00261508
		public void SetOfficerTransferListItemsValid(ListManagerBase officerList, OfficerCarrierState officerListCarrier, OfficerCarrierState otherOfficerCarrier)
		{
			int num = this.plannedOfficerTransfers.Keys.Count<TIOfficerState>((TIOfficerState x) => officerListCarrier.GetOfficers().Contains(x));
			using (IEnumerator<object> enumerator = officerList.GetEnumerator())
			{
				Func<TIOfficerState, bool> <>9__1;
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__271.<>p__0 == null)
					{
						OperationCanvasController.<>o__271.<>p__0 = CallSite<Func<CallSite, object, TransferOfficerListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TransferOfficerListItemController), typeof(OperationCanvasController)));
					}
					TransferOfficerListItemController transferOfficerListItemController = OperationCanvasController.<>o__271.<>p__0.Target(OperationCanvasController.<>o__271.<>p__0, enumerator.Current);
					if (officerListCarrier == null || otherOfficerCarrier == null || officerListCarrier == otherOfficerCarrier)
					{
						transferOfficerListItemController.transferOfficerButton.interactable = false;
					}
					else if (!officerListCarrier.GetOfficers().Contains(transferOfficerListItemController.officer))
					{
						transferOfficerListItemController.transferOfficerButton.interactable = true;
					}
					else
					{
						Selectable transferOfficerButton = transferOfficerListItemController.transferOfficerButton;
						TIOfficerState officer = transferOfficerListItemController.officer;
						OfficerCarrierState officerListCarrier2 = officerListCarrier;
						OfficerCarrierState otherOfficerCarrier2 = otherOfficerCarrier;
						bool flag = false;
						TIOfficerState officer2 = transferOfficerListItemController.officer;
						OfficerCarrierState otherOfficerCarrier3 = otherOfficerCarrier;
						IEnumerable<TIOfficerState> keys = this.plannedOfficerTransfers.Keys;
						Func<TIOfficerState, bool> func;
						if ((func = <>9__1) == null)
						{
							func = (<>9__1 = (TIOfficerState x) => this.plannedOfficerTransfers[x] == otherOfficerCarrier);
						}
						transferOfficerButton.interactable = officer.CanTransferOfficer(officerListCarrier2, otherOfficerCarrier2, flag, officer2.ProposedTransferIsSwap(otherOfficerCarrier3, keys.Where<TIOfficerState>(func).ToList<TIOfficerState>()), num);
					}
				}
			}
		}

		// Token: 0x06005458 RID: 21592 RVA: 0x00263494 File Offset: 0x00261694
		public void SetSelectedGiver(OfficerCarrierState selectedGiver)
		{
			bool flag = selectedGiver != this.selectedOfficerGiver;
			if (flag)
			{
				this.plannedOfficerTransfers.Clear();
				this.selectedOfficerGiver = selectedGiver;
				if (this.selectedOfficerGiver == this.selectedOfficerReceiver)
				{
					this.SetSelectedReciever(null);
				}
				TMP_Text tmp_Text = this.givingOfficerHeader;
				OfficerCarrierState officerCarrierState = this.selectedOfficerGiver;
				tmp_Text.SetText(((officerCarrierState != null) ? officerCarrierState.GetState().displayName : null) ?? string.Empty);
			}
			using (IEnumerator<object> enumerator = this.givingAssetList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__272.<>p__0 == null)
					{
						OperationCanvasController.<>o__272.<>p__0 = CallSite<Func<CallSite, object, TransferOfficerAssetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TransferOfficerAssetListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__272.<>p__0.Target(OperationCanvasController.<>o__272.<>p__0, enumerator.Current).HighlightButtonAfterSelection();
				}
			}
			this.givingSideOfficerListItems.Clear();
			OfficerCarrierState officerCarrierState2 = this.selectedOfficerGiver;
			List<TIOfficerState> list;
			if (officerCarrierState2 == null)
			{
				list = null;
			}
			else
			{
				list = (from x in officerCarrierState2.GetOfficers()
					orderby x.template.sortOrder
					select x).ToList<TIOfficerState>();
			}
			List<TIOfficerState> list2 = list ?? new List<TIOfficerState>();
			List<TIOfficerState> list3 = new List<TIOfficerState>();
			if (this.selectedOfficerReceiver != null && this.selectedOfficerGiver != null)
			{
				list3 = (from x in this.selectedOfficerReceiver.GetOfficers()
					orderby x.template.sortOrder
					select x).ToList<TIOfficerState>();
				list2.AddRange(list3);
			}
			this.selectedAssetOfficerList.SetListSize<TransferOfficerListItemController>(list2.Count, false, false);
			if (list2.Count > 0)
			{
				int num = 0;
				using (IEnumerator<object> enumerator = this.selectedAssetOfficerList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (OperationCanvasController.<>o__272.<>p__1 == null)
						{
							OperationCanvasController.<>o__272.<>p__1 = CallSite<Func<CallSite, object, TransferOfficerListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TransferOfficerListItemController), typeof(OperationCanvasController)));
						}
						TransferOfficerListItemController transferOfficerListItemController = OperationCanvasController.<>o__272.<>p__1.Target(OperationCanvasController.<>o__272.<>p__1, enumerator.Current);
						this.givingSideOfficerListItems.Add(list2[num], transferOfficerListItemController);
						transferOfficerListItemController.SetListItem(list2[num], this, true, list3.Contains(list2[num]), this.selectedOfficerGiver);
						num++;
					}
				}
			}
			this.givingAssetOfficerCapacity.SetText(this.AssetOfficerCapacityString(this.selectedOfficerGiver));
			if (this.selectedOfficerGiver != null)
			{
				this.SetOfficerTransferListItemsValid(this.selectedAssetOfficerList, this.selectedOfficerGiver, this.selectedOfficerReceiver);
			}
			if (flag)
			{
				this.SetSelectedReciever(this.selectedOfficerReceiver);
			}
		}

		// Token: 0x06005459 RID: 21593 RVA: 0x00263748 File Offset: 0x00261948
		public void SetSelectedReciever(OfficerCarrierState selectedReceiver)
		{
			bool flag = selectedReceiver != this.selectedOfficerReceiver;
			if (flag)
			{
				this.plannedOfficerTransfers.Clear();
				this.selectedOfficerReceiver = selectedReceiver;
				if (this.selectedOfficerGiver == this.selectedOfficerReceiver)
				{
					this.SetSelectedGiver(null);
				}
				TMP_Text tmp_Text = this.receivingOfficerHeader;
				OfficerCarrierState officerCarrierState = this.selectedOfficerReceiver;
				tmp_Text.SetText(((officerCarrierState != null) ? officerCarrierState.GetState().displayName : null) ?? string.Empty);
			}
			using (IEnumerator<object> enumerator = this.receivingAssetList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__273.<>p__0 == null)
					{
						OperationCanvasController.<>o__273.<>p__0 = CallSite<Func<CallSite, object, TransferOfficerAssetListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TransferOfficerAssetListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__273.<>p__0.Target(OperationCanvasController.<>o__273.<>p__0, enumerator.Current).HighlightButtonAfterSelection();
				}
			}
			this.receivingSideOfficerListItems.Clear();
			OfficerCarrierState officerCarrierState2 = this.selectedOfficerReceiver;
			List<TIOfficerState> list;
			if (officerCarrierState2 == null)
			{
				list = null;
			}
			else
			{
				list = (from x in officerCarrierState2.GetOfficers()
					orderby x.template.sortOrder
					select x).ToList<TIOfficerState>();
			}
			List<TIOfficerState> list2 = list ?? new List<TIOfficerState>();
			List<TIOfficerState> list3 = new List<TIOfficerState>();
			if (this.selectedOfficerGiver != null && this.selectedOfficerReceiver != null)
			{
				list3 = (from x in this.selectedOfficerGiver.GetOfficers()
					orderby x.template.sortOrder
					select x).ToList<TIOfficerState>();
				list2.AddRange(list3);
			}
			this.receivingAssetOfficerList.SetListSize<TransferOfficerListItemController>(list2.Count, false, false);
			if (list2.Count > 0)
			{
				int num = 0;
				using (IEnumerator<object> enumerator = this.receivingAssetOfficerList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (OperationCanvasController.<>o__273.<>p__1 == null)
						{
							OperationCanvasController.<>o__273.<>p__1 = CallSite<Func<CallSite, object, TransferOfficerListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TransferOfficerListItemController), typeof(OperationCanvasController)));
						}
						TransferOfficerListItemController transferOfficerListItemController = OperationCanvasController.<>o__273.<>p__1.Target(OperationCanvasController.<>o__273.<>p__1, enumerator.Current);
						this.receivingSideOfficerListItems.Add(list2[num], transferOfficerListItemController);
						transferOfficerListItemController.SetListItem(list2[num], this, false, list3.Contains(list2[num]), this.selectedOfficerReceiver);
						num++;
					}
				}
			}
			this.receivingAssetOfficerCapacity.SetText(this.AssetOfficerCapacityString(this.selectedOfficerReceiver));
			if (this.selectedOfficerReceiver != null)
			{
				this.SetOfficerTransferListItemsValid(this.receivingAssetOfficerList, this.selectedOfficerReceiver, this.selectedOfficerGiver);
			}
			if (flag)
			{
				this.SetSelectedGiver(this.selectedOfficerGiver);
			}
		}

		// Token: 0x0600545A RID: 21594 RVA: 0x002639FC File Offset: 0x00261BFC
		public void ProposeOfficerTransfer(TIOfficerState officer, bool fromGivers)
		{
			if (this.selectedOfficerGiver != null && this.selectedOfficerReceiver != null)
			{
				if (this.plannedOfficerTransfers.ContainsKey(officer))
				{
					fromGivers = !fromGivers;
					this.plannedOfficerTransfers.Remove(officer);
					if (fromGivers)
					{
						bool flag = this.selectedOfficerReceiver.GetState().isSpaceShipState && officer.ProposedTransferIsSwap(this.selectedOfficerReceiver.GetState().ref_ship, this.<ProposeOfficerTransfer>g__ProposedOfficerTransfersToReceiver|274_0());
						this.givingSideOfficerListItems[officer].gameObject.SetActive(true);
						this.receivingSideOfficerListItems[officer].gameObject.SetActive(false);
						if (flag)
						{
							TIOfficerState tiofficerState = officer.ProposedOfficerSwap(this.selectedOfficerReceiver.GetState().ref_ship, this.<ProposeOfficerTransfer>g__ProposedOfficerTransfersToReceiver|274_0());
							if (tiofficerState != null && this.plannedOfficerTransfers.ContainsKey(tiofficerState))
							{
								this.givingSideOfficerListItems[tiofficerState].Colorize(Color.white);
								this.givingSideOfficerListItems[tiofficerState].gameObject.SetActive(false);
								this.receivingSideOfficerListItems[tiofficerState].Colorize(Color.white);
								this.receivingSideOfficerListItems[tiofficerState].gameObject.SetActive(true);
								this.plannedOfficerTransfers.Remove(tiofficerState);
							}
						}
					}
					else
					{
						bool flag = this.selectedOfficerGiver.GetState().isSpaceShipState && officer.ProposedTransferIsSwap(this.selectedOfficerGiver.GetState().ref_ship, this.<ProposeOfficerTransfer>g__ProposedOfficerTransfersToGiver|274_1());
						this.givingSideOfficerListItems[officer].gameObject.SetActive(false);
						this.receivingSideOfficerListItems[officer].gameObject.SetActive(true);
						if (flag)
						{
							TIOfficerState tiofficerState2 = officer.ProposedOfficerSwap(this.selectedOfficerGiver.GetState().ref_ship, this.<ProposeOfficerTransfer>g__ProposedOfficerTransfersToGiver|274_1());
							if (tiofficerState2 != null && this.plannedOfficerTransfers.ContainsKey(tiofficerState2))
							{
								this.givingSideOfficerListItems[tiofficerState2].Colorize(Color.white);
								this.givingSideOfficerListItems[tiofficerState2].gameObject.SetActive(true);
								this.receivingSideOfficerListItems[tiofficerState2].Colorize(Color.white);
								this.receivingSideOfficerListItems[tiofficerState2].gameObject.SetActive(false);
								this.plannedOfficerTransfers.Remove(tiofficerState2);
							}
						}
					}
					this.givingSideOfficerListItems[officer].Colorize(Color.white);
					this.receivingSideOfficerListItems[officer].Colorize(Color.white);
				}
				else if (fromGivers)
				{
					bool flag = this.selectedOfficerReceiver.GetState().isSpaceShipState && officer.ProposedTransferIsSwap(this.selectedOfficerReceiver.GetState().ref_ship, this.<ProposeOfficerTransfer>g__ProposedOfficerTransfersToReceiver|274_0());
					int num = this.plannedOfficerTransfers.Keys.Count<TIOfficerState>((TIOfficerState x) => this.selectedOfficerGiver.GetOfficers().Contains(x));
					if (officer.CanTransferOfficer(this.selectedOfficerGiver, this.selectedOfficerReceiver, false, flag, num))
					{
						this.plannedOfficerTransfers.Add(officer, this.selectedOfficerReceiver);
						this.givingSideOfficerListItems[officer].gameObject.SetActive(false);
						this.receivingSideOfficerListItems[officer].gameObject.SetActive(true);
						this.receivingSideOfficerListItems[officer].Colorize(Color.green);
						if (flag)
						{
							TIOfficerState tiofficerState3 = officer.ProposedOfficerSwap(this.selectedOfficerReceiver.GetState().ref_ship, this.<ProposeOfficerTransfer>g__ProposedOfficerTransfersToReceiver|274_0());
							if (tiofficerState3 != null)
							{
								if (this.plannedOfficerTransfers.ContainsKey(tiofficerState3))
								{
									this.plannedOfficerTransfers.Remove(tiofficerState3);
								}
								else
								{
									this.plannedOfficerTransfers.Add(tiofficerState3, this.selectedOfficerGiver);
								}
								this.givingSideOfficerListItems[tiofficerState3].gameObject.SetActive(true);
								this.receivingSideOfficerListItems[tiofficerState3].gameObject.SetActive(false);
								this.givingSideOfficerListItems[tiofficerState3].Colorize(Color.green);
							}
						}
					}
				}
				else
				{
					bool flag = this.selectedOfficerGiver.GetState().isSpaceShipState && officer.ProposedTransferIsSwap(this.selectedOfficerGiver.GetState().ref_ship, this.<ProposeOfficerTransfer>g__ProposedOfficerTransfersToGiver|274_1());
					int num2 = this.plannedOfficerTransfers.Keys.Count<TIOfficerState>((TIOfficerState x) => this.selectedOfficerReceiver.GetOfficers().Contains(x));
					if (officer.CanTransferOfficer(this.selectedOfficerReceiver, this.selectedOfficerGiver, false, flag, num2))
					{
						this.plannedOfficerTransfers.Add(officer, this.selectedOfficerGiver);
						this.givingSideOfficerListItems[officer].gameObject.SetActive(true);
						this.receivingSideOfficerListItems[officer].gameObject.SetActive(false);
						this.givingSideOfficerListItems[officer].Colorize(Color.green);
						if (flag)
						{
							TIOfficerState tiofficerState4 = officer.ProposedOfficerSwap(this.selectedOfficerGiver.GetState().ref_ship, this.<ProposeOfficerTransfer>g__ProposedOfficerTransfersToGiver|274_1());
							if (tiofficerState4 != null)
							{
								if (this.plannedOfficerTransfers.ContainsKey(tiofficerState4))
								{
									this.plannedOfficerTransfers.Remove(tiofficerState4);
								}
								else
								{
									this.plannedOfficerTransfers.Add(tiofficerState4, this.selectedOfficerReceiver);
								}
								this.givingSideOfficerListItems[tiofficerState4].gameObject.SetActive(false);
								this.receivingSideOfficerListItems[tiofficerState4].gameObject.SetActive(true);
								this.receivingSideOfficerListItems[tiofficerState4].Colorize(Color.green);
							}
						}
					}
				}
			}
			this.SetOfficerTransferListItemsValid(this.selectedAssetOfficerList, this.selectedOfficerGiver, this.selectedOfficerReceiver);
			this.SetOfficerTransferListItemsValid(this.receivingAssetOfficerList, this.selectedOfficerReceiver, this.selectedOfficerGiver);
			if (this.plannedOfficerTransfers.Any<KeyValuePair<TIOfficerState, OfficerCarrierState>>())
			{
				this.paymentDropdownObject.SetActive(true);
				this.paymentDropdown.enabled = true;
				this.resourceCostOptions = TransferOfficersOperation.ResourceCostOptions(this.plannedOfficerTransfers);
				this.paymentDropdown.ClearOptions();
				foreach (TIResourcesCost tiresourcesCost in this.resourceCostOptions)
				{
					TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData
					{
						text = tiresourcesCost.GetString("N1", false, true, false, 7, false, false, null, false, FactionResource.None)
					};
					this.paymentDropdown.options.Add(optionData);
				}
				this.selectedResourceCostOption = this.resourceCostOptions.FirstOrDefault<TIResourcesCost>();
				this.paymentDropdown.SetValueWithoutNotify(0);
				this.paymentDropdown.captionText.SetText(this.selectedResourceCostOption.GetString("N0", false, true, false, 7, false, false, null, false, FactionResource.None));
				return;
			}
			this.paymentDropdownObject.SetActive(false);
			this.paymentDropdown.enabled = false;
		}

		// Token: 0x0600545B RID: 21595 RVA: 0x002640B0 File Offset: 0x002622B0
		public void OnMultiSelectArmiesSelected(MultiSelectArmiesSelected e)
		{
			this.OpenMultiArmyPanel();
			this.armyGroup.Clear();
			this.armyGroup.AddRange(e.armies);
			this.UpdateSelectedArmies();
		}

		// Token: 0x0600545C RID: 21596 RVA: 0x002640DC File Offset: 0x002622DC
		public void UpdateSelectedArmies()
		{
			this.armyList.SetListSize<OperationsArmyListItemController>(this.armyGroup.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.armyList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__280.<>p__0 == null)
					{
						OperationCanvasController.<>o__280.<>p__0 = CallSite<Func<CallSite, object, OperationsArmyListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OperationsArmyListItemController), typeof(OperationCanvasController)));
					}
					OperationsArmyListItemController operationsArmyListItemController = OperationCanvasController.<>o__280.<>p__0.Target(OperationCanvasController.<>o__280.<>p__0, enumerator.Current);
					operationsArmyListItemController.Initialize(this.armyGroup[num++]);
					operationsArmyListItemController.UpdateListItem((this.currentTargetArmyMoveFinalDestination != null && this.currentTargetArmyMoveFinalDestination.isRegionState) ? this.currentTargetArmyMoveFinalDestination.ref_region : null);
				}
			}
		}

		// Token: 0x0600545D RID: 21597 RVA: 0x002641C8 File Offset: 0x002623C8
		public List<TIArmyState> GetSelectedArmies()
		{
			List<TIArmyState> list = new List<TIArmyState>();
			using (IEnumerator<object> enumerator = this.armyList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__281.<>p__0 == null)
					{
						OperationCanvasController.<>o__281.<>p__0 = CallSite<Func<CallSite, object, OperationsArmyListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OperationsArmyListItemController), typeof(OperationCanvasController)));
					}
					OperationsArmyListItemController operationsArmyListItemController = OperationCanvasController.<>o__281.<>p__0.Target(OperationCanvasController.<>o__281.<>p__0, enumerator.Current);
					if (operationsArmyListItemController.selectArmyToggle.isOn)
					{
						list.Add(operationsArmyListItemController.army);
					}
				}
			}
			return list;
		}

		// Token: 0x0600545E RID: 21598 RVA: 0x00264270 File Offset: 0x00262470
		public void AddArmyToMultiSelectGroup(TIArmyState armyToAdd)
		{
			if (!this.armyGroup.Contains(armyToAdd))
			{
				this.armyGroup.Add(armyToAdd);
				this.UpdateSelectedArmies();
			}
			else if (this.armyGroup.Contains(armyToAdd))
			{
				this.RemoveArmyFromMultiSelectGroup(armyToAdd);
			}
			if (this.armyGroup.Count > 1 && !this.multiSelectArmyCanvas.enabled && this.activeButton != null && this.activeButton.operationType is DeployArmyOperation)
			{
				this.OpenMultiArmyPanel();
			}
		}

		// Token: 0x0600545F RID: 21599 RVA: 0x002642F5 File Offset: 0x002624F5
		public void RemoveArmyFromMultiSelectGroup(TIArmyState armyToRemove)
		{
			if (this.armyGroup.Contains(armyToRemove))
			{
				this.armyGroup.Remove(armyToRemove);
				this.UpdateSelectedArmies();
			}
		}

		// Token: 0x06005460 RID: 21600 RVA: 0x00264318 File Offset: 0x00262518
		private void UpdateMultiSelectedArmies()
		{
			using (IEnumerator<object> enumerator = this.armyList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (OperationCanvasController.<>o__284.<>p__0 == null)
					{
						OperationCanvasController.<>o__284.<>p__0 = CallSite<Func<CallSite, object, OperationsArmyListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OperationsArmyListItemController), typeof(OperationCanvasController)));
					}
					OperationCanvasController.<>o__284.<>p__0.Target(OperationCanvasController.<>o__284.<>p__0, enumerator.Current).UpdateListItem((this.currentTargetArmyMoveFinalDestination != null && this.currentTargetArmyMoveFinalDestination.isRegionState) ? this.currentTargetArmyMoveFinalDestination.ref_region : null);
				}
			}
		}

		// Token: 0x06005461 RID: 21601 RVA: 0x002643CC File Offset: 0x002625CC
		public void OnClickCloseMultiArmyPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.CloseMultiArmyPanel();
		}

		// Token: 0x06005462 RID: 21602 RVA: 0x002643E0 File Offset: 0x002625E0
		public void CloseMultiArmyPanel()
		{
			this.armyList.SetListSize<OperationsArmyListItemController>(0, false, false);
			this.armyGroup.Clear();
			this.multiSelectArmyCanvas.enabled = false;
		}

		// Token: 0x06005463 RID: 21603 RVA: 0x00264407 File Offset: 0x00262607
		public void OpenMultiArmyPanel()
		{
			this.multiSelectArmyCanvas.enabled = true;
			this.UpdateMultiSelectedArmies();
		}

		// Token: 0x06005464 RID: 21604 RVA: 0x0026441B File Offset: 0x0026261B
		public bool CanSelectArmyGroup()
		{
			return this.activeButton != null && this.activeButton.operationType is DeployArmyOperation;
		}

		// Token: 0x0600546A RID: 21610 RVA: 0x0026450D File Offset: 0x0026270D
		[CompilerGenerated]
		private List<TIOfficerState> <ProposeOfficerTransfer>g__ProposedOfficerTransfersToReceiver|274_0()
		{
			return this.plannedOfficerTransfers.Keys.Where<TIOfficerState>((TIOfficerState x) => this.plannedOfficerTransfers[x] == this.selectedOfficerReceiver).ToList<TIOfficerState>();
		}

		// Token: 0x0600546C RID: 21612 RVA: 0x00264546 File Offset: 0x00262746
		[CompilerGenerated]
		private List<TIOfficerState> <ProposeOfficerTransfer>g__ProposedOfficerTransfersToGiver|274_1()
		{
			return this.plannedOfficerTransfers.Keys.Where<TIOfficerState>((TIOfficerState x) => this.plannedOfficerTransfers[x] == this.selectedOfficerGiver).ToList<TIOfficerState>();
		}

		// Token: 0x040039FD RID: 14845
		private TIGameState actorState;

		// Token: 0x04003A00 RID: 14848
		public Canvas masterOperationCanvas;

		// Token: 0x04003A01 RID: 14849
		[Header("Operation Icons")]
		public GameObject iconsPanel;

		// Token: 0x04003A02 RID: 14850
		public ListManagerBase iconsGridManager;

		// Token: 0x04003A03 RID: 14851
		[Header("OperationData")]
		public GameObject hollowNamePanel;

		// Token: 0x04003A04 RID: 14852
		public TMP_Text operationName;

		// Token: 0x04003A05 RID: 14853
		public TMP_Text operationDescription;

		// Token: 0x04003A06 RID: 14854
		public Canvas operationMasterPanel;

		// Token: 0x04003A07 RID: 14855
		public GameObject operationInfoPanel;

		// Token: 0x04003A08 RID: 14856
		public GameObject confirmPanel;

		// Token: 0x04003A09 RID: 14857
		public TMP_Text confirmOperationName;

		// Token: 0x04003A0A RID: 14858
		public TMP_Text targetDisplayName;

		// Token: 0x04003A0B RID: 14859
		public Button confirmButton;

		// Token: 0x04003A0C RID: 14860
		public GameObject paymentDropdownObject;

		// Token: 0x04003A0D RID: 14861
		public TMP_Dropdown paymentDropdown;

		// Token: 0x04003A0E RID: 14862
		public GameObject targetNameObject;

		// Token: 0x04003A0F RID: 14863
		public GameObject targetDropdownObject;

		// Token: 0x04003A10 RID: 14864
		public TMP_Dropdown targetDropdown;

		// Token: 0x04003A11 RID: 14865
		public GameObject durationReportObject;

		// Token: 0x04003A12 RID: 14866
		public TMP_Text durationText;

		// Token: 0x04003A13 RID: 14867
		private bool selectingTarget;

		// Token: 0x04003A14 RID: 14868
		private TIOperationTargeting currentTargeting;

		// Token: 0x04003A15 RID: 14869
		private TIGameState currentTarget;

		// Token: 0x04003A16 RID: 14870
		private TIGameState currentTargetArmyMoveFinalDestination;

		// Token: 0x04003A17 RID: 14871
		private List<TIResourcesCost> resourceCostOptions;

		// Token: 0x04003A18 RID: 14872
		private TIResourcesCost selectedResourceCostOption;

		// Token: 0x04003A19 RID: 14873
		private OperationButtonController activeButton;

		// Token: 0x04003A1A RID: 14874
		private float targetDropdownTemplateHeight;

		// Token: 0x04003A1B RID: 14875
		[Header("Maximize Selection Panel")]
		public GameObject maximizeButtonGameObject;

		// Token: 0x04003A1C RID: 14876
		[Header("Fleet Split/Scuttle Panel")]
		public TMP_Text currentFleetName;

		// Token: 0x04003A1D RID: 14877
		public TMP_Text newFleetText;

		// Token: 0x04003A1E RID: 14878
		public GameObject fleetSplitPanel;

		// Token: 0x04003A1F RID: 14879
		public TMP_Text fleetSplitPanelHeader;

		// Token: 0x04003A20 RID: 14880
		public ListManagerBase originFleetList;

		// Token: 0x04003A21 RID: 14881
		public ListManagerBase newFleetList;

		// Token: 0x04003A22 RID: 14882
		public GameObject possibleTransitOrbit;

		// Token: 0x04003A23 RID: 14883
		[Header("TrajectoryChangePrompt")]
		public Canvas changeTrajectoryCanvas;

		// Token: 0x04003A24 RID: 14884
		public TMP_Text changeTrajectoryPromptHeaderText;

		// Token: 0x04003A25 RID: 14885
		public TMP_Text changeTrajectoryPromptMEssageText;

		// Token: 0x04003A26 RID: 14886
		public TMP_Text changeTrajectoryPromptConfirmText;

		// Token: 0x04003A27 RID: 14887
		public TMP_Text changeTrajectoryPromptCancelText;

		// Token: 0x04003A28 RID: 14888
		public Button changeTrajectoryConfirmButton;

		// Token: 0x04003A29 RID: 14889
		public Button changeTrajectoryCancelButton;

		// Token: 0x04003A2A RID: 14890
		public bool changingInvalidTrajectory;

		// Token: 0x04003A2B RID: 14891
		private TIFactionState changeTrajectoryFaction;

		// Token: 0x04003A2C RID: 14892
		private TIGameState changeTrajectoryFleet;

		// Token: 0x04003A2D RID: 14893
		private TIGameState changeTrajectoryTargetFleet;

		// Token: 0x04003A2E RID: 14894
		[Header("TutorialStuff")]
		public UITutorialController armiesUITutorialController;

		// Token: 0x04003A2F RID: 14895
		public UITutorialController spacebodyUITutorialController;

		// Token: 0x04003A30 RID: 14896
		public UITutorialController fleetOperationsUITutorialController;

		// Token: 0x04003A31 RID: 14897
		public UITutorialController fleetTransferTutorialController;

		// Token: 0x04003A32 RID: 14898
		public UITutorialController launchExofighterTutorialController;

		// Token: 0x04003A33 RID: 14899
		public GameObject launchExofighterHighlightDummy;

		// Token: 0x04003A34 RID: 14900
		private IOperation operationTemplateForced;

		// Token: 0x04003A35 RID: 14901
		[Header("Prefabs")]
		public TargetSelectionTool targetSelectionTool;

		// Token: 0x04003A36 RID: 14902
		public ThrustProfileTool thrustProfileTool;

		// Token: 0x04003A37 RID: 14903
		public List<TIGameState> QueuedTargets = new List<TIGameState>();

		// Token: 0x04003A38 RID: 14904
		public List<List<TIGameState>> prospectiveQueuedTargets = new List<List<TIGameState>>();

		// Token: 0x04003A39 RID: 14905
		public Dictionary<TIArmyState, List<TIRegionState>> prospectiveQueuedTargetsDictionary = new Dictionary<TIArmyState, List<TIRegionState>>();

		// Token: 0x04003A3A RID: 14906
		private bool operationControlsDirty;

		// Token: 0x04003A3B RID: 14907
		private Dictionary<int, TIGameState> targetOptionData;

		// Token: 0x04003A3C RID: 14908
		private Dictionary<TIGameState, int> reverseTargetOptionData;

		// Token: 0x04003A3D RID: 14909
		private List<TISpaceShipState> originFleetShips;

		// Token: 0x04003A3E RID: 14910
		private List<TISpaceShipState> newFleetShips;

		// Token: 0x04003A3F RID: 14911
		public Button splitAllDamagedButton;

		// Token: 0x04003A40 RID: 14912
		public Button resetSplitFleetPanelButton;

		// Token: 0x04003A41 RID: 14913
		public TMP_Text splitAllDamagedButtonText;

		// Token: 0x04003A42 RID: 14914
		public TMP_Text resetSplitFleetButtonText;

		// Token: 0x04003A43 RID: 14915
		private List<PropellantGroup> propellantsInFleet;

		// Token: 0x04003A44 RID: 14916
		private int selectedPropellantGroupIdx;

		// Token: 0x04003A45 RID: 14917
		[Header("PropellantSharing")]
		public GameObject propellantSharingPanel;

		// Token: 0x04003A46 RID: 14918
		public ListManagerBase propellantTypeList;

		// Token: 0x04003A47 RID: 14919
		public ListManagerBase availableGiversList;

		// Token: 0x04003A48 RID: 14920
		public ListManagerBase selectedTakersList;

		// Token: 0x04003A49 RID: 14921
		public ListManagerBase availableTakersList;

		// Token: 0x04003A4A RID: 14922
		public Button ResetTakersButton;

		// Token: 0x04003A4B RID: 14923
		public Button EqualizeDistributionButton;

		// Token: 0x04003A4C RID: 14924
		public TooltipTrigger ResetTakersButtonTip;

		// Token: 0x04003A4D RID: 14925
		public TooltipTrigger EqualizeDistributionButtonTip;

		// Token: 0x04003A4E RID: 14926
		public TMP_Text propellantSharingHeader;

		// Token: 0x04003A4F RID: 14927
		public TMP_Text selectPropellantHeader;

		// Token: 0x04003A50 RID: 14928
		public TMP_Text giverColumnHeader;

		// Token: 0x04003A51 RID: 14929
		public TMP_Text selectedTakerColumnHeader;

		// Token: 0x04003A52 RID: 14930
		public TMP_Text availableTakerColumnHeader;

		// Token: 0x04003A53 RID: 14931
		public TMP_Text sharePropellantInstructions;

		// Token: 0x04003A54 RID: 14932
		public TMP_Text resetTakersButtonText;

		// Token: 0x04003A55 RID: 14933
		public TMP_Text equalDistroButtonText;

		// Token: 0x04003A56 RID: 14934
		public List<TISpaceShipState> availableGivers = new List<TISpaceShipState>();

		// Token: 0x04003A57 RID: 14935
		public List<TISpaceShipState> selectedTakers = new List<TISpaceShipState>();

		// Token: 0x04003A58 RID: 14936
		public List<TISpaceShipState> lockedTakers = new List<TISpaceShipState>();

		// Token: 0x04003A59 RID: 14937
		public List<TISpaceShipState> availableTakers = new List<TISpaceShipState>();

		// Token: 0x04003A5A RID: 14938
		public List<PropellantSharingEvent> propellantSharingEvents = new List<PropellantSharingEvent>();

		// Token: 0x04003A5B RID: 14939
		[Header("TransferOfficers")]
		public Canvas transferOfficersCanvas;

		// Token: 0x04003A5C RID: 14940
		public ListManagerBase givingAssetList;

		// Token: 0x04003A5D RID: 14941
		public ListManagerBase selectedAssetOfficerList;

		// Token: 0x04003A5E RID: 14942
		public ListManagerBase receivingAssetOfficerList;

		// Token: 0x04003A5F RID: 14943
		public ListManagerBase receivingAssetList;

		// Token: 0x04003A60 RID: 14944
		public TMP_Text transferOfficerCanvasHeader;

		// Token: 0x04003A61 RID: 14945
		public TMP_Text givingAssetHeader;

		// Token: 0x04003A62 RID: 14946
		public TMP_Text givingOfficerHeader;

		// Token: 0x04003A63 RID: 14947
		public TMP_Text receivingOfficerHeader;

		// Token: 0x04003A64 RID: 14948
		public TMP_Text receivingAssetHeader;

		// Token: 0x04003A65 RID: 14949
		public TMP_Text givingAssetOfficerCapacity;

		// Token: 0x04003A66 RID: 14950
		public TMP_Text receivingAssetOfficerCapacity;

		// Token: 0x04003A67 RID: 14951
		public TMP_Text transferOfficersConfirmButtonText;

		// Token: 0x04003A68 RID: 14952
		public TMP_Text transferOfficersResetButtonText;

		// Token: 0x04003A69 RID: 14953
		private Dictionary<TIOfficerState, OfficerCarrierState> plannedOfficerTransfers;

		// Token: 0x04003A6A RID: 14954
		private List<OfficerCarrierState> officerTransferAssets;

		// Token: 0x04003A6B RID: 14955
		public OfficerCarrierState selectedOfficerGiver;

		// Token: 0x04003A6C RID: 14956
		public OfficerCarrierState selectedOfficerReceiver;

		// Token: 0x04003A6D RID: 14957
		private Dictionary<TIOfficerState, TransferOfficerListItemController> givingSideOfficerListItems;

		// Token: 0x04003A6E RID: 14958
		private Dictionary<TIOfficerState, TransferOfficerListItemController> receivingSideOfficerListItems;

		// Token: 0x04003A6F RID: 14959
		[Header("Multi Select Army")]
		public Canvas multiSelectArmyCanvas;

		// Token: 0x04003A70 RID: 14960
		public TMP_Text multiSelectArmyHeaderText;

		// Token: 0x04003A71 RID: 14961
		public ListManagerBase armyList;

		// Token: 0x04003A72 RID: 14962
		public List<TIArmyState> armyGroup = new List<TIArmyState>();
	}
}
