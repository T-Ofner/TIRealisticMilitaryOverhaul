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
using PavonisInteractive.TerraInvicta.Systems.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200083A RID: 2106
	public class CouncilorMissionCanvasController : CanvasControllerBase, ICanvas
	{
		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06004C01 RID: 19457 RVA: 0x00200798 File Offset: 0x001FE998
		private TIMissionTemplate missionTemplate
		{
			get
			{
				if (!(this.activeButton != null))
				{
					return null;
				}
				return this.activeButton.missionType;
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06004C02 RID: 19458 RVA: 0x002007B5 File Offset: 0x001FE9B5
		// (set) Token: 0x06004C03 RID: 19459 RVA: 0x002007BD File Offset: 0x001FE9BD
		public TICouncilorState enemyCouncilor { get; private set; }

		// Token: 0x06004C04 RID: 19460 RVA: 0x002007C8 File Offset: 0x001FE9C8
		public override void Initialize()
		{
			base.Initialize();
			GameControl.eventManager.AddListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.CouncilorSelected), null, null, false, false);
			GameControl.eventManager.AddListener<MissionPhaseRestart>(new EventManager.EventDelegate<MissionPhaseRestart>(this.ResetOnStart), null, null, true, false);
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.ResetOnStart), "CouncilorMissionUpdate", null, false, false);
			GameControl.eventManager.AddListener<TimeEventComplete>(new EventManager.EventDelegate<TimeEventComplete>(this.ResetOnComplete), "CouncilorMissionUpdate", null, false, false);
			GameControl.eventManager.AddListener<CouncilCompositionChanged>(new EventManager.EventDelegate<CouncilCompositionChanged>(this.OnCouncilCompositionChanged), null, null, false, false);
			GameControl.eventManager.AddListener<CouncilorSelectedOffMap>(new EventManager.EventDelegate<CouncilorSelectedOffMap>(this.CouncilorSelected), null, null, false, false);
			GameControl.eventManager.AddListener<FactionFinalizesMissions>(new EventManager.EventDelegate<FactionFinalizesMissions>(this.OnFactionFinalizesMissions), null, null, false, false);
			this._modifierAnimator = this.successOrFailurePanel.GetComponent<Animator>();
			this.costPanel = this.resourcesSlider.transform.parent;
			this.myCouncilorHeader.SetText(Loc.T("UI.Councilor.Header"));
			this.orgsTabText.SetText(Loc.T("UI.Councilor.Orgs"));
			this.enemyCouncilorTraitsHeader.SetText(Loc.T("UI.Councilor.Traits"));
			this.missionsTabText.SetText(Loc.T("UI.Councilor.Missions"));
			this.confirmAssignmentsText.SetText(Loc.T("UI.MissionPhase.ConfirmAssignments"));
			this.unassignedWarningHeader.SetText(Loc.T("UI.MissionPhase.ConfirmPromptHeader"));
			this.unassignedWarningPrompt.SetText(Loc.T("UI.MissionPhase.ConfirmPrompt"));
			this.unassignedWarningConfirmButton.SetText(Loc.T("UI.MissionPhase.ConfirmYes"));
			this.unassignedWarningDeclineButton.SetText(Loc.T("UI.MissionPhase.ConfirmNo"));
			this.successOrFailureText.SetText(Loc.T("UI.MissionPhase.Success"));
			this.confirmAssignmentsText.SetText(Loc.T("UI.MissionPhase.ConfirmAssignments"));
			this.abortButtonText.SetText(Loc.T("UI.Councilor.AbortButtonText"));
			this.abortWarningHeader.SetText(Loc.T("UI.Councilor.AbortWarningHeader"));
			this.abortWarningBody.SetText(Loc.T("UI.Councilor.AbortWarningBody"));
			this.abortConfirmButtonText.SetText(Loc.T("UI.Councilor.AbortConfirmButtonText"));
			this.abortCancelButtonText.SetText(Loc.T("UI.Councilor.AbortCancelButtonText"));
			this.perTitle.SetText(Loc.T("UI.Global.PersuasionShort"));
			this.invTitle.SetText(Loc.T("UI.Global.InvestigationShort"));
			this.espTitle.SetText(Loc.T("UI.Global.EspionageShort"));
			this.cmdTitle.SetText(Loc.T("UI.Global.CommandShort"));
			this.admTitle.SetText(Loc.T("UI.Global.AdministrationShort"));
			this.sciTitle.SetText(Loc.T("UI.Global.ScienceShort"));
			this.secTitle.SetText(Loc.T("UI.Global.SecurityShort"));
			this.loyTitle.SetText(Loc.T("UI.Global.LoyaltyShort"));
			this.enemyPerTitle.SetText(Loc.T("UI.Global.PersuasionShort"));
			this.enemyInvTitle.SetText(Loc.T("UI.Global.InvestigationShort"));
			this.enemyEspTitle.SetText(Loc.T("UI.Global.EspionageShort"));
			this.enemyCmdTitle.SetText(Loc.T("UI.Global.CommandShort"));
			this.enemyAdmTitle.SetText(Loc.T("UI.Global.AdministrationShort"));
			this.enemySciTitle.SetText(Loc.T("UI.Global.ScienceShort"));
			this.enemySecTitle.SetText(Loc.T("UI.Global.SecurityShort"));
			this.enemyLoyTitle.SetText(Loc.T("UI.Global.LoyaltyShort"));
			this.trackingMeTip.SetDelegate("BodyText", () => Loc.T("UI.Councilor.TrackingMeTip", new object[] { TIFactionState.goToGroundMission.displayName }));
			this.abortConfirmUI.SetActive(false);
			this.unassignedWarningPanel.SetActive(false);
			base.canvasManager.RegisterAssetPanelDisableOrder(AssetPanel.MyCouncilor, new Action(this.CloseMyCouncilorPanel));
			base.canvasManager.RegisterInfoPanelDisableOrder(InfoPanel.CouncilorDetail, new Action(this.CloseEnemyCouncilorPanel));
			this.missionPhaseControlsCanvas.enabled = false;
			this.enemyCouncilorInfoPanel.enabled = false;
			this.enemyCouncilorGraphicRaycaster.enabled = false;
			this.myCouncilorPanel.enabled = false;
			this.myCouncilorPanelGraphicRaycaster.enabled = true;
			this.myCouncilorBackgroundImageInitialPosition = this.councilorBackgroundImage.rectTransform.localPosition;
			this.enemyCouncilorBackgroundImageInitialPosition = this.councilorBackgroundImage.rectTransform.localPosition;
			this.ResetMissionDisplayElements();
			this.automateTooltip.SetDelegate("BodyText", () => this.SetAutomateCouncilorTooltip());
			this.InitializeOrgList();
		}

		// Token: 0x06004C05 RID: 19461 RVA: 0x00200C68 File Offset: 0x001FEE68
		public override void Show()
		{
			GameControl.eventManager.AddListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null, null, true, false);
			GameControl.eventManager.AddListener<SpaceBodySelectedEvent>(new EventManager.EventDelegate<SpaceBodySelectedEvent>(this.OnNaturalSpaceObjectSelected), null, null, true, false);
			GameControl.eventManager.AddListener<LagrangePointSelectedEvent>(new EventManager.EventDelegate<LagrangePointSelectedEvent>(this.OnNaturalSpaceObjectSelected), null, null, true, false);
			GameControl.eventManager.AddListener<DeTargetCouncilors>(new EventManager.EventDelegate<DeTargetCouncilors>(this.OnDeTargetCouncilors), null, null, true, false);
			if (this.showCouncilList)
			{
				GameControl.eventManager.AddListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateCouncilorStatus), null, null, true, false);
			}
			this.missionPhaseControlsCanvas.gameObject.SetActive(true);
			this.myCouncilorPanel.gameObject.SetActive(true);
			this.enemyCouncilorInfoPanel.gameObject.SetActive(true);
			if (this.myCouncilor != null)
			{
				this.myCouncilorDataDirty = true;
			}
			if (this.enemyCouncilor != null)
			{
				this.enemyCouncilorDataDirty = true;
			}
			this.Refresh();
			base.Show();
		}

		// Token: 0x06004C06 RID: 19462 RVA: 0x00200D68 File Offset: 0x001FEF68
		public override void Hide()
		{
			GameControl.eventManager.RemoveListener<InfoScreenOpened>(new EventManager.EventDelegate<InfoScreenOpened>(this.OnInfoScreenOpened), null);
			GameControl.eventManager.RemoveListener<SpaceBodySelectedEvent>(new EventManager.EventDelegate<SpaceBodySelectedEvent>(this.OnNaturalSpaceObjectSelected), null);
			GameControl.eventManager.RemoveListener<LagrangePointSelectedEvent>(new EventManager.EventDelegate<LagrangePointSelectedEvent>(this.OnNaturalSpaceObjectSelected), null);
			GameControl.eventManager.RemoveListener<DeTargetCouncilors>(new EventManager.EventDelegate<DeTargetCouncilors>(this.OnDeTargetCouncilors), null);
			if (this.showCouncilList)
			{
				GameControl.eventManager.RemoveListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateCouncilorStatus), null);
			}
			Canvas canvas = this.myCouncilorPanel;
			if (canvas != null)
			{
				canvas.gameObject.SetActive(false);
			}
			Canvas canvas2 = this.enemyCouncilorInfoPanel;
			if (canvas2 != null)
			{
				canvas2.gameObject.SetActive(false);
			}
			Canvas canvas3 = this.missionPhaseControlsCanvas;
			if (canvas3 != null)
			{
				canvas3.gameObject.SetActive(false);
			}
			this.SelectCouncilorTutorialController.HideTutorial();
			this.CouncilorMissionCanvasUITutorial.HideTutorial();
			base.Hide();
		}

		// Token: 0x06004C07 RID: 19463 RVA: 0x00200E54 File Offset: 0x001FF054
		public override void Refresh()
		{
			if (this.myCouncilorDataDirty)
			{
				if (this.myCouncilorPanel.enabled)
				{
					this.UpdateMyCouncilorPanel();
					this.UpdateCouncilorActionBar();
					this.SelectCouncilorTutorialController.HoldTutorial(CampaignMilestone.UITutorial_SelectCouncilor, false, true);
				}
				this.myCouncilorDataDirty = false;
			}
			if (this.enemyCouncilorDataDirty)
			{
				if (this.enemyCouncilorInfoPanel.enabled)
				{
					this.UpdateEnemyCouncilorPanel();
				}
				this.enemyCouncilorDataDirty = false;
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
			if (this.confirmAssignmentsButton.interactable && !this._isConfirmAssignmentsHovered)
			{
				if (base.activePlayer.activeCouncilors.All<TICouncilorState>((TICouncilorState x) => x.HasMission) && this._confirmAssignmentsNextFlashTime < Time.time)
				{
					if (this._isConfirmAssignmentsFlashOn)
					{
						this._confirmAssignmentsNextFlashTime = Time.time + this.confirmFlashOffTime;
						this.confirmAssignmentsButton.OnDeselect(null);
						this._isConfirmAssignmentsFlashOn = false;
						return;
					}
					this._confirmAssignmentsNextFlashTime = Time.time + this.confirmFlashOnTime;
					this.confirmAssignmentsButton.OnSelect(null);
					this._isConfirmAssignmentsFlashOn = true;
				}
			}
		}

		// Token: 0x06004C08 RID: 19464 RVA: 0x00200F99 File Offset: 0x001FF199
		private void OnInfoScreenOpened(InfoScreenOpened e)
		{
			if (this.Visible())
			{
				this.ShutdownTargetSelection(true);
				this.Hide();
				GameControl.eventManager.AddListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreCouncilorActionCanvas), null, null, true, false);
			}
		}

		// Token: 0x06004C09 RID: 19465 RVA: 0x00200FCA File Offset: 0x001FF1CA
		private void RestoreCouncilorActionCanvas(InfoScreenClosed e)
		{
			this.Show();
			GameControl.eventManager.RemoveListener<InfoScreenClosed>(new EventManager.EventDelegate<InfoScreenClosed>(this.RestoreCouncilorActionCanvas), null);
		}

		// Token: 0x06004C0A RID: 19466 RVA: 0x00200FE9 File Offset: 0x001FF1E9
		private void ResetOnStart(MissionPhaseRestart e)
		{
			this.StartMissionPhase(true);
		}

		// Token: 0x06004C0B RID: 19467 RVA: 0x00200FF2 File Offset: 0x001FF1F2
		private void ResetOnStart(TimeEventStart e)
		{
			if (GameStateManager.MissionPhase().skipTime != TITimeState.Now())
			{
				this.StartMissionPhase(false);
			}
		}

		// Token: 0x06004C0C RID: 19468 RVA: 0x00201011 File Offset: 0x001FF211
		private void ResetOnComplete(TimeEventComplete e)
		{
			this.ResetDisplay();
			this.ShutdownTargetSelection(true);
			this.ShowMissionIcons(false);
		}

		// Token: 0x06004C0D RID: 19469 RVA: 0x00201027 File Offset: 0x001FF227
		private void UpdateCouncilorStatus(CouncilorMissionUpdated e)
		{
			if (e.councilor != null)
			{
				this.UpdateCouncilList();
			}
		}

		// Token: 0x06004C0E RID: 19470 RVA: 0x0020103D File Offset: 0x001FF23D
		public void UpdateMyCouncilorPanel(CouncilorValuesChanged e)
		{
			this.myCouncilorDataDirty = true;
		}

		// Token: 0x06004C0F RID: 19471 RVA: 0x00201046 File Offset: 0x001FF246
		public void UpdateMyCouncilorPanel(CouncilorMissionUpdated e)
		{
			this.myCouncilorDataDirty = true;
		}

		// Token: 0x06004C10 RID: 19472 RVA: 0x0020104F File Offset: 0x001FF24F
		public void UpdateMyCouncilorPanel(CouncilorVisibilityChanged e)
		{
			this.myCouncilorDataDirty = true;
		}

		// Token: 0x06004C11 RID: 19473 RVA: 0x00201058 File Offset: 0x001FF258
		public void UpdateEnemyCouncilorPanel(CouncilorValuesChanged e)
		{
			this.enemyCouncilorDataDirty = true;
		}

		// Token: 0x06004C12 RID: 19474 RVA: 0x00201061 File Offset: 0x001FF261
		public void UpdateEnemyCouncilorPanel(CouncilorMissionUpdated e)
		{
			this.enemyCouncilorDataDirty = true;
		}

		// Token: 0x06004C13 RID: 19475 RVA: 0x0020106A File Offset: 0x001FF26A
		public void UpdateEnemyCouncilorPanel(CouncilorVisibilityChanged e)
		{
			this.enemyCouncilorDataDirty = true;
		}

		// Token: 0x06004C14 RID: 19476 RVA: 0x00201073 File Offset: 0x001FF273
		public void OnNaturalSpaceObjectSelected(SpaceBodySelectedEvent e)
		{
			this.OnNaturalSpaceObjectSelected(e.spaceBody);
		}

		// Token: 0x06004C15 RID: 19477 RVA: 0x00201081 File Offset: 0x001FF281
		public void OnNaturalSpaceObjectSelected(LagrangePointSelectedEvent e)
		{
			this.OnNaturalSpaceObjectSelected(e.lagrangePoint);
		}

		// Token: 0x06004C16 RID: 19478 RVA: 0x0020108F File Offset: 0x001FF28F
		public void OnNaturalSpaceObjectSelected(TINaturalSpaceObjectState spaceObject)
		{
			if (base.activePlayer.VisibleOperationList(spaceObject).Count > 0 && !GeneralControlsController.CurrentValidTarget(spaceObject))
			{
				this.ResetMissionDisplayElements();
				this.ShutdownTargetSelection(true);
			}
		}

		// Token: 0x06004C17 RID: 19479 RVA: 0x002010BA File Offset: 0x001FF2BA
		private void CouncilorSelected(CouncilorMapItemSelected e)
		{
			this.CouncilorSelected(e.councilor);
		}

		// Token: 0x06004C18 RID: 19480 RVA: 0x002010C8 File Offset: 0x001FF2C8
		private void CouncilorSelected(CouncilorSelectedOffMap e)
		{
			this.CouncilorSelected(e.councilor);
		}

		// Token: 0x06004C19 RID: 19481 RVA: 0x002010D6 File Offset: 0x001FF2D6
		public void OnDeTargetCouncilors(DeTargetCouncilors e)
		{
			if (this.enemyCouncilorInfoPanel.enabled && this.enemyCouncilor.faction == base.activePlayer)
			{
				base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
			}
		}

		// Token: 0x06004C1A RID: 19482 RVA: 0x00201110 File Offset: 0x001FF310
		public void OnCouncilCompositionChanged(CouncilCompositionChanged e)
		{
			if (!(e.councilor == this.enemyCouncilor))
			{
				if (e.councilor == this.myCouncilor)
				{
					if (this.myCouncilor.archived || this.myCouncilor.faction != base.activePlayer)
					{
						base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
						return;
					}
					this.UpdateMyCouncilorPanel();
				}
				return;
			}
			if (this.enemyCouncilor.archived || this.enemyCouncilor.faction == null || this.enemyCouncilor.faction == base.activePlayer)
			{
				base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
				return;
			}
			this.UpdateEnemyCouncilorPanel();
		}

		// Token: 0x06004C1B RID: 19483 RVA: 0x002011D1 File Offset: 0x001FF3D1
		public void OnFactionFinalizesMissions(FactionFinalizesMissions e)
		{
			this.CheckReleaseUIToPlayer();
		}

		// Token: 0x06004C1C RID: 19484 RVA: 0x002011DC File Offset: 0x001FF3DC
		public void CheckReleaseUIToPlayer()
		{
			this.confirmAssignmentsButton.interactable = GameStateManager.MissionPhase().factionsSignallingComplete.Intersect<TIFactionState>((from x in GameStateManager.AllFactions()
				where x.player.isAI
				select x).ToList<TIFactionState>()).Count<TIFactionState>() == this.AIPlayerCount;
			if (!this.confirmAssignmentsButton.interactable)
			{
				this.confirmAssignmentsText.SetText(Loc.T("UI.MissionPhase.AIWorking"));
				return;
			}
			this.confirmAssignmentsText.SetText(Loc.T("UI.MissionPhase.ConfirmAssignments"));
		}

		// Token: 0x06004C1D RID: 19485 RVA: 0x00201278 File Offset: 0x001FF478
		private void StartMissionPhase(bool initial = false)
		{
			if (!this.Visible())
			{
				this.Show();
			}
			if (this.myCouncilor == null)
			{
				this.myCouncilor = base.activePlayer.FirstCouncilorAvailableForMissionAssignment;
			}
			this.AIPlayerCount = (from x in GameStateManager.AllFactions()
				where x.player.isAI
				select x).Count<TIFactionState>();
			if (TIPlayerProfileManager.assignmentPhaseCouncilorCameraFocus)
			{
				this.needToForceCouncilorSelection = true;
				if (this.myCouncilor != null)
				{
					base.canvasManager.CloseActiveInfoScreen();
					this.nextCouncilor = this.myCouncilor;
					if (!initial)
					{
						base.Invoke("ForcePlayerNewCouncilor", 1f);
					}
				}
				else
				{
					base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
				}
			}
			this.missionPhaseControlsCanvas.enabled = true;
			if (this.showCouncilList)
			{
				this.councilStatusPanel.SetActive(true);
				this.UpdateCouncilList();
			}
			this.CheckReleaseUIToPlayer();
		}

		// Token: 0x06004C1E RID: 19486 RVA: 0x0020136B File Offset: 0x001FF56B
		public void PlayerConfirmsMissionAssignments()
		{
			this.missionPhaseControlsCanvas.enabled = false;
			base.activePlayer.playerControl.StartAction(new FinalizeCouncilorMissions(base.activePlayer));
		}

		// Token: 0x06004C1F RID: 19487 RVA: 0x00201394 File Offset: 0x001FF594
		private void CheckForCloseCanvas()
		{
			if (this.myCouncilorPanel != null && this.enemyCouncilorInfoPanel != null && this.missionPhaseControlsCanvas != null && !this.myCouncilorPanel.enabled && !this.enemyCouncilorInfoPanel.enabled && !this.missionPhaseControlsCanvas.enabled)
			{
				this.Hide();
			}
		}

		// Token: 0x06004C20 RID: 19488 RVA: 0x002013F8 File Offset: 0x001FF5F8
		public void OnCompleteAssignmentsClick()
		{
			if (base.activePlayer.activeCouncilors.Any<TICouncilorState>((TICouncilorState x) => x.activeMission == null) && !Application.isEditor)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				this.unassignedWarningPanel.SetActive(true);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.assignmentsArrowLeft.SetActive(false);
			this.assignmentsArrowRight.SetActive(false);
			this.PlayerConfirmsMissionAssignments();
			this.SelectCouncilorTutorialController.HideTutorial();
			base.activePlayer.CompleteMilestone(CampaignMilestone.TutorialAssignMission);
		}

		// Token: 0x06004C21 RID: 19489 RVA: 0x00201498 File Offset: 0x001FF698
		public void OnCompleteAssignmentsMouseEnter()
		{
			this._isConfirmAssignmentsHovered = true;
		}

		// Token: 0x06004C22 RID: 19490 RVA: 0x002014A1 File Offset: 0x001FF6A1
		public void OnCompleteAssignmentsMouseExit()
		{
			this._isConfirmAssignmentsHovered = false;
			this._isConfirmAssignmentsFlashOn = false;
			this._confirmAssignmentsNextFlashTime = Time.time + this.confirmFlashOffTime;
			this.confirmAssignmentsButton.OnDeselect(null);
		}

		// Token: 0x06004C23 RID: 19491 RVA: 0x002014CF File Offset: 0x001FF6CF
		public void OnConfirmGoForwardClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.unassignedWarningPanel.SetActive(false);
			this.PlayerConfirmsMissionAssignments();
		}

		// Token: 0x06004C24 RID: 19492 RVA: 0x002014F0 File Offset: 0x001FF6F0
		public void OnDeclineGoForwardClicked()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Decline", false, false);
			this.unassignedWarningPanel.SetActive(false);
			TICouncilorState ticouncilorState = base.activePlayer.activeCouncilors.FirstOrDefault<TICouncilorState>((TICouncilorState x) => x.activeMission == null);
			if (ticouncilorState != null)
			{
				TIUtilities.GotoGameState(ticouncilorState, false, true, true);
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06004C25 RID: 19493 RVA: 0x00201557 File Offset: 0x001FF757
		// (set) Token: 0x06004C26 RID: 19494 RVA: 0x00201569 File Offset: 0x001FF769
		public bool modifierPanesOpen
		{
			get
			{
				return this._modifierAnimator.GetBool("IsOpen");
			}
			set
			{
				if (this._modifierAnimator.gameObject.activeSelf)
				{
					this._modifierAnimator.SetBool("IsOpen", value);
				}
			}
		}

		// Token: 0x06004C27 RID: 19495 RVA: 0x0020158E File Offset: 0x001FF78E
		public void OnGotoMyCouncilorClicked()
		{
			SoundEffectController.PlaySelectSound(this.myCouncilor);
			TIUtilities.GotoGameState(this.myCouncilor, true, true, true);
		}

		// Token: 0x06004C28 RID: 19496 RVA: 0x002015A9 File Offset: 0x001FF7A9
		public void OnGotoEnemyCouncilorClicked()
		{
			SoundEffectController.PlaySelectSound(this.enemyCouncilor);
			TIUtilities.GotoGameState(new CouncilorView(this.enemyCouncilor, base.activePlayer), base.activePlayer.HasIntelOnCouncilorLocation(this.enemyCouncilor), true, true, true);
		}

		// Token: 0x06004C29 RID: 19497 RVA: 0x002015E0 File Offset: 0x001FF7E0
		public void ItemSelected()
		{
			this.myCouncilorPanel.enabled = false;
			this.myCouncilorPanelGraphicRaycaster.enabled = false;
			if (TIPlayerProfileManager.useCouncilorVideo && this.myCouncilorVideo != null)
			{
				this.clearingMyCouncilorVideo = true;
				this.myCouncilorVideo.clip = null;
				this.myCouncilorVideo.Stop();
			}
			TIUtilities.GotoGameState(this.myCouncilor, false, true, true);
			GameControl.eventManager.TriggerEvent(new CouncilorDetailRequested(this.myCouncilor), null, Array.Empty<object>());
		}

		// Token: 0x06004C2A RID: 19498 RVA: 0x00201661 File Offset: 0x001FF861
		public void OnClickCloseMyCouncilorPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.SelectCouncilorTutorialController.HideTutorial();
			base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
		}

		// Token: 0x06004C2B RID: 19499 RVA: 0x0020168B File Offset: 0x001FF88B
		public void OnClickExitEnemyCouncilorPanel()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06004C2C RID: 19500 RVA: 0x002016AA File Offset: 0x001FF8AA
		public void OnClickCloseTargetSelectionButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_CloseSmall", false, false);
			this.ShutdownTargetSelection(true);
		}

		// Token: 0x06004C2D RID: 19501 RVA: 0x002016BF File Offset: 0x001FF8BF
		public void OnClickAbortMissionButtion()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Query", false, false);
			this.abortConfirmUI.SetActive(true);
		}

		// Token: 0x06004C2E RID: 19502 RVA: 0x002016DC File Offset: 0x001FF8DC
		public void OnClickAbortConfirmButtion()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_ConfirmMission", false, false);
			this.abortConfirmUI.SetActive(false);
			this.myCouncilor.faction.playerControl.StartAction(new AbortMission(this.myCouncilor, false, TIMissionState.AbortReason.VoluntaryAbort, null, ""));
		}

		// Token: 0x06004C2F RID: 19503 RVA: 0x0020172A File Offset: 0x001FF92A
		public void OnClickCancelAbortButton()
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
			this.abortConfirmUI.SetActive(false);
		}

		// Token: 0x06004C30 RID: 19504 RVA: 0x00201744 File Offset: 0x001FF944
		private void OnCouncilorAutomationStatusChanged(CouncilorChangesAutoDefenseMode e)
		{
			if (e.councilor == this.myCouncilor)
			{
				this.SetAutomateButtonText();
			}
		}

		// Token: 0x06004C31 RID: 19505 RVA: 0x00201760 File Offset: 0x001FF960
		public void OnClickAutomateButton()
		{
			this.myCouncilor.faction.playerControl.StartAction(new ToggleAutomateCouncilorAction(this.myCouncilor, !this.myCouncilor.permanentDefenseMode));
			if (TIMissionPhaseState.InMissionPhase() && this.myCouncilor.permanentDefenseMode && !this.myCouncilor.HasMission)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_BadUI", false, false);
				return;
			}
			if (this.myCouncilor.permanentDefenseMode)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
				return;
			}
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Cancel", false, false);
		}

		// Token: 0x06004C32 RID: 19506 RVA: 0x002017EF File Offset: 0x001FF9EF
		private void SetAutomateButtonText()
		{
			if (this.myCouncilor.permanentDefenseMode)
			{
				this.automateButtonText.SetText(Loc.T("UI.Councilor.CancelAutomateCouncilor"));
				return;
			}
			this.automateButtonText.SetText(Loc.T("UI.Councilor.AutomateCouncilor"));
		}

		// Token: 0x06004C33 RID: 19507 RVA: 0x0020182C File Offset: 0x001FFA2C
		private string SetAutomateCouncilorTooltip()
		{
			if (this.myCouncilor != null)
			{
				string text = (from x in this.myCouncilor.GetPossibleMissionList(false, false, false, null, false)
					where x.allowedForAutoDefense
					select x.displayName).ToCommaSeparatedString<string>(null);
				return Loc.T("UI.Councilor.AutomateTooltip", new object[] { text });
			}
			return string.Empty;
		}

		// Token: 0x06004C34 RID: 19508 RVA: 0x002018C0 File Offset: 0x001FFAC0
		private void ForcePlayerNewCouncilor()
		{
			if (!this.needToForceCouncilorSelection)
			{
				return;
			}
			TIUtilities.GotoGameState(this.nextCouncilor, false, true, true, true, false, -1f);
		}

		// Token: 0x06004C35 RID: 19509 RVA: 0x002018E0 File Offset: 0x001FFAE0
		private void ForcePlayerNewCouncilorAndFocusCamera()
		{
			TIUtilities.GotoGameState(this.nextCouncilor, true, true, true, true, false, -1f);
		}

		// Token: 0x06004C36 RID: 19510 RVA: 0x002018F8 File Offset: 0x001FFAF8
		public void CouncilorSelected(TICouncilorState councilor)
		{
			if (councilor != null)
			{
				if (!this.Visible())
				{
					this.Show();
				}
				if (councilor.faction == base.activePlayer && !GeneralControlsController.CurrentlyTargetingStateType(typeof(TICouncilorState)))
				{
					if (base.canvasManager.GetActiveInfoPanel() == InfoPanel.None)
					{
						GeneralControlsController.SetUIOtherSelectedState(null);
					}
					this.SetMyCouncilor(councilor);
					base.canvasManager.SetActiveAssetPanel(AssetPanel.MyCouncilor, this.myCouncilorPanel.gameObject.GetComponent<RectTransform>().sizeDelta.y);
					this.SetMyCouncilorPanel();
					return;
				}
				if (councilor.faction != base.activePlayer || GeneralControlsController.CurrentValidTarget(councilor))
				{
					this.SetEnemyCouncilor(councilor);
					base.canvasManager.SetActiveInfoPanel(InfoPanel.CouncilorDetail, 0f);
					this.SetEnemyCouncilorPanel();
				}
			}
		}

		// Token: 0x06004C37 RID: 19511 RVA: 0x002019C4 File Offset: 0x001FFBC4
		public void SetMyCouncilor(TICouncilorState councilor)
		{
			this.needToForceCouncilorSelection = false;
			if (this.myCouncilor != null)
			{
				if (this.myCouncilor != councilor && GeneralControlsController.UIPlayerInTargetingMode)
				{
					this.ShutdownTargetSelection(true);
				}
				if (this.myCouncilor != councilor)
				{
					councilor.PlaySelectionVoice();
				}
				this.RemoveMyCouncilorListeners();
			}
			this.myCouncilor = councilor;
			GeneralControlsController.SetUISelectedAssetState(councilor);
			if (TIMissionPhaseState.InMissionPhase())
			{
				councilor.faction.CompleteMilestone(CampaignMilestone.TutorialSelectCouncilor);
			}
			this.AddMyCouncilorListeners();
		}

		// Token: 0x06004C38 RID: 19512 RVA: 0x00201A44 File Offset: 0x001FFC44
		public void SetEnemyCouncilor(TICouncilorState councilor)
		{
			if (this.enemyCouncilor != null)
			{
				this.RemoveEnemyCouncilorListeners();
			}
			if (this.enemyCouncilor != councilor && councilor.turned && councilor.agentForFaction == base.activePlayer)
			{
				councilor.PlaySelectionVoice();
			}
			this.enemyCouncilor = councilor;
			GeneralControlsController.SetUIOtherSelectedState(councilor);
			this.AddEnemyCouncilorListeners();
		}

		// Token: 0x06004C39 RID: 19513 RVA: 0x00201AA8 File Offset: 0x001FFCA8
		public void ReverseSelectionTriggered(TIMissionTemplate mission, TICouncilorState councilor, TIGameState target)
		{
			this.SetMyCouncilor(councilor);
			if (!this.Visible())
			{
				this.Show();
			}
			this.myCouncilorPanel.enabled = true;
			this.myCouncilorPanelGraphicRaycaster.enabled = true;
			this.UpdateMyCouncilorPanel();
			this.ShowMissionIcons(true);
			this.UpdateCouncilorActionBar();
			this.activeButton = this.FindActionButton(mission);
			this.OnMissionSelected(this.activeButton, target);
			this.currentTargeting.ForceTarget(target);
		}

		// Token: 0x06004C3A RID: 19514 RVA: 0x00201B1C File Offset: 0x001FFD1C
		private void ResetMissionDisplayElements()
		{
			this.activeButton = null;
			this.ShowMissionDetails(false);
			this.ShowMissionIcons(false);
			this.ShowMissionOutome(false);
			if (this.UseResourceSlider || this.UseFixedResourceCost)
			{
				this.SetResourceAmount(0f);
			}
			this.actionOptionsPanel.SetActive(false);
			this.CouncilorMissionCanvasUITutorial.HideTutorial();
		}

		// Token: 0x06004C3B RID: 19515 RVA: 0x00201B78 File Offset: 0x001FFD78
		private void AddMyCouncilorListeners()
		{
			GameControl.eventManager.AddListener<CouncilorValuesChanged>(new EventManager.EventDelegate<CouncilorValuesChanged>(this.UpdateMyCouncilorPanel), null, this.myCouncilor, true, false);
			GameControl.eventManager.AddListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateMyCouncilorPanel), null, this.myCouncilor, true, false);
			GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.UpdateMyCouncilorPanel), null, this.myCouncilor, true, false);
			GameControl.eventManager.AddListener<CouncilorChangesAutoDefenseMode>(new EventManager.EventDelegate<CouncilorChangesAutoDefenseMode>(this.OnCouncilorAutomationStatusChanged), null, this.myCouncilor, true, false);
			GameControl.eventManager.AddListener<FactionResourcesUpdated>(new EventManager.EventDelegate<FactionResourcesUpdated>(this.OnFactionResourcesUpdated), null, base.activePlayer, false, false);
		}

		// Token: 0x06004C3C RID: 19516 RVA: 0x00201C20 File Offset: 0x001FFE20
		private void RemoveMyCouncilorListeners()
		{
			GameControl.eventManager.RemoveListener<CouncilorValuesChanged>(new EventManager.EventDelegate<CouncilorValuesChanged>(this.UpdateMyCouncilorPanel), null);
			GameControl.eventManager.RemoveListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateMyCouncilorPanel), null);
			GameControl.eventManager.RemoveListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.UpdateMyCouncilorPanel), null);
			GameControl.eventManager.RemoveListener<CouncilorChangesAutoDefenseMode>(new EventManager.EventDelegate<CouncilorChangesAutoDefenseMode>(this.OnCouncilorAutomationStatusChanged), null);
			GameControl.eventManager.RemoveListener<FactionResourcesUpdated>(new EventManager.EventDelegate<FactionResourcesUpdated>(this.OnFactionResourcesUpdated), null);
		}

		// Token: 0x06004C3D RID: 19517 RVA: 0x00201CA0 File Offset: 0x001FFEA0
		private void SetMyCouncilorPanel()
		{
			if (this.myCouncilor != null)
			{
				if (!this.myCouncilorPanel.enabled)
				{
					this.myCouncilorPanel.enabled = true;
					this.myCouncilorPanelGraphicRaycaster.enabled = true;
					base.canvasManager.SetActiveAssetPanel(AssetPanel.MyCouncilor, this.myCouncilorPanel.gameObject.GetComponent<RectTransform>().sizeDelta.y);
				}
				this.UpdateMyCouncilorPanel();
				if (TIMissionPhaseState.InMissionPhase())
				{
					this.ShowMissionIcons(true);
					this.UpdateCouncilorActionBar();
					if (this.activeButton != null && this.missionTemplate != null)
					{
						this.UpdateAllMissionData(true);
						return;
					}
				}
			}
			else
			{
				if (TIPlayerProfileManager.useCouncilorVideo && this.myCouncilorVideo != null)
				{
					this.myCouncilorVideo.clip = null;
					this.myCouncilorVideo.Stop();
				}
				base.canvasManager.SetActiveAssetPanel(AssetPanel.None, 0f);
			}
		}

		// Token: 0x06004C3E RID: 19518 RVA: 0x00201D80 File Offset: 0x001FFF80
		private void AddEnemyCouncilorListeners()
		{
			GameControl.eventManager.AddListener<CouncilorValuesChanged>(new EventManager.EventDelegate<CouncilorValuesChanged>(this.UpdateEnemyCouncilorPanel), null, this.enemyCouncilor, true, false);
			GameControl.eventManager.AddListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateEnemyCouncilorPanel), null, this.enemyCouncilor, true, false);
			GameControl.eventManager.AddListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.UpdateEnemyCouncilorPanel), null, this.enemyCouncilor, true, false);
		}

		// Token: 0x06004C3F RID: 19519 RVA: 0x00201DEC File Offset: 0x001FFFEC
		private void RemoveEnemyCouncilorListeners()
		{
			GameControl.eventManager.RemoveListener<CouncilorValuesChanged>(new EventManager.EventDelegate<CouncilorValuesChanged>(this.UpdateEnemyCouncilorPanel), null);
			GameControl.eventManager.RemoveListener<CouncilorMissionUpdated>(new EventManager.EventDelegate<CouncilorMissionUpdated>(this.UpdateEnemyCouncilorPanel), null);
			GameControl.eventManager.RemoveListener<CouncilorVisibilityChanged>(new EventManager.EventDelegate<CouncilorVisibilityChanged>(this.UpdateEnemyCouncilorPanel), null);
		}

		// Token: 0x06004C40 RID: 19520 RVA: 0x00201E40 File Offset: 0x00200040
		private void SetEnemyCouncilorPanel()
		{
			if (this.enemyCouncilor != null && this.enemyCouncilor.faction != null)
			{
				if (!this.enemyCouncilorInfoPanel.enabled)
				{
					this.enemyCouncilorInfoPanel.enabled = true;
					this.enemyCouncilorGraphicRaycaster.enabled = true;
					base.canvasManager.SetActiveInfoPanel(InfoPanel.CouncilorDetail, 0f);
				}
				this.UpdateEnemyCouncilorPanel();
				return;
			}
			if (TIPlayerProfileManager.useCouncilorVideo && this.enemyCouncilorVideo != null)
			{
				this.enemyCouncilorVideo.Stop();
			}
			base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
		}

		// Token: 0x06004C41 RID: 19521 RVA: 0x00201EDC File Offset: 0x002000DC
		private void ResetDisplay()
		{
			this.ResetMissionDisplayElements();
			this.UpdateMyCouncilorPanel();
			this.UpdateEnemyCouncilorPanel();
		}

		// Token: 0x06004C42 RID: 19522 RVA: 0x00201EF0 File Offset: 0x002000F0
		private void UpdateMyCouncilorPanel()
		{
			if (this.myCouncilorPanel.enabled)
			{
				if (TIPlayerProfileManager.useCouncilorVideo && !this.clearingMyCouncilorVideo)
				{
					this.myCouncilorVideo.clip = GameControl.assetLoader.LoadAsset<VideoClip>(this.myCouncilor.videoResource);
					this.myCouncilorVideo.gameObject.SetActive(true);
					this.myCouncilorStillImage.sprite = null;
					this.myCouncilorStillImage.enabled = false;
					if (!this.myCouncilorVideo.isPlaying)
					{
						TIUtilities.TryPrepareVideo(this.myCouncilorVideo);
						base.StartCoroutine(this.PlayVideoWhenPrepared(this.myCouncilorVideo));
					}
				}
				else
				{
					GameControl.assetLoader.LoadAssetForImageAssignment(this.myCouncilor.portraitResource, this.myCouncilorStillImage);
					this.myCouncilorStillImage.enabled = true;
					this.myCouncilorVideo.clip = null;
					this.myCouncilorVideo.Stop();
					this.myCouncilorVideo.gameObject.SetActive(false);
				}
				this.clearingMyCouncilorVideo = false;
				CouncilorView viewofCouncilor = base.activePlayer.GetViewofCouncilor(this.myCouncilor);
				this.councilorName.SetText(this.myCouncilor.displayName);
				this.councilorCurrentMission.text = viewofCouncilor.GetCurrentMissionString(true, false, true);
				this.abortButtonGameObject.SetActive(this.myCouncilor.HasMission && !TIMissionPhaseState.InMissionPhase());
				this.councilorType.text = this.myCouncilor.typeTemplate.displayName;
				this.factionIcon.sprite = this.myCouncilor.faction.factionIcon256;
				this.UpdateMyCouncilorBackground(viewofCouncilor);
				base.StartCoroutine(this.UpdateCouncilorBackgroundNextFrame(viewofCouncilor, false));
				this.factionIcon.enabled = true;
				CouncilGridController.SetCouncilorXPText(this.myCouncilor, this.councilorXPText, true);
				this.per.text = viewofCouncilor.GetAttributeString(CouncilorAttribute.Persuasion);
				this.inv.text = viewofCouncilor.GetAttributeString(CouncilorAttribute.Investigation);
				this.esp.text = viewofCouncilor.GetAttributeString(CouncilorAttribute.Espionage);
				this.cmd.text = viewofCouncilor.GetAttributeString(CouncilorAttribute.Command);
				this.adm.text = viewofCouncilor.GetAttributeString(CouncilorAttribute.Administration);
				this.sci.text = viewofCouncilor.GetAttributeString(CouncilorAttribute.Science);
				this.sec.text = viewofCouncilor.GetAttributeString(CouncilorAttribute.Security);
				this.loy.text = viewofCouncilor.GetAttributeString(CouncilorAttribute.Loyalty);
				this.myLoyaltyTip.SetDelegate("BodyText", () => CouncilorMissionCanvasController.LoyaltyTip(base.activePlayer, this.myCouncilor));
				StringBuilder stringBuilder = new StringBuilder();
				if (this.myCouncilor.detained || viewofCouncilor.turned)
				{
					if (this.myCouncilor.detained)
					{
						if (this.myCouncilor.detainingFaction == this.myCouncilor.faction)
						{
							stringBuilder.Append(Loc.T("UI.Councilor.SelfDetainedTooltip", new object[] { this.myCouncilor.detainedReleaseDate.ToCustomDateString() })).AppendLine().AppendLine()
								.AppendLine(Loc.T("UI.Councilor.AddressSelfDetained"))
								.ToString();
						}
						else
						{
							stringBuilder.Append(Loc.T("UI.Councilor.DetainedTooltip", new object[]
							{
								this.myCouncilor.detainingFaction.displayNameWithColor,
								this.myCouncilor.detainedReleaseDate.ToCustomDateString()
							})).AppendLine().AppendLine()
								.AppendLine(Loc.T("UI.Councilor.AddressDetained"))
								.ToString();
						}
						stringBuilder.AppendLine();
						if (!viewofCouncilor.turned)
						{
							GameControl.assetLoader.LoadAssetForImageAssignment("councilor_missions/ICO_detain_off", this.statusIcon);
							this.statusText.SetText(Loc.T("UI.Councilor.Detained"));
						}
					}
					if (viewofCouncilor.turned)
					{
						GameControl.assetLoader.LoadAssetForImageAssignment("councilor_missions/ICO_turn_off", this.statusIcon);
						this.statusText.SetText(Loc.T("UI.Councilor.Traitor"));
						stringBuilder.Append(Loc.T("UI.Councilor.TurnedTooltip", new object[]
						{
							this.myCouncilor.faction.displayName,
							viewofCouncilor.agentForFaction.displayNameWithColor
						})).Append(" ").AppendLine(Loc.T("UI.Councilor.AddressTraitor"));
					}
					this.statusIconTooltip.SetText("BodyText", stringBuilder.ToString());
					this.statusTextTooltip.SetText("BodyText", stringBuilder.ToString());
					this.statusText.gameObject.SetActive(true);
					this.statusIcon.gameObject.SetActive(true);
				}
				else
				{
					this.statusText.gameObject.SetActive(false);
					this.statusIcon.gameObject.SetActive(false);
				}
				if (this.myCouncilor.knowsIveBeenSeenBy.Count > 0)
				{
					this.trackingMeList.SetListSize<FactionIconGridItemController>(this.myCouncilor.knowsIveBeenSeenBy.Count, false, false);
					int num = 0;
					using (IEnumerator<object> enumerator = this.trackingMeList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (CouncilorMissionCanvasController.<>o__231.<>p__0 == null)
							{
								CouncilorMissionCanvasController.<>o__231.<>p__0 = CallSite<Func<CallSite, object, FactionIconGridItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(FactionIconGridItemController), typeof(CouncilorMissionCanvasController)));
							}
							CouncilorMissionCanvasController.<>o__231.<>p__0.Target(CouncilorMissionCanvasController.<>o__231.<>p__0, enumerator.Current).SetListItem(this.myCouncilor.knowsIveBeenSeenBy[num++]);
						}
					}
					this.trackingMePanel.SetActive(true);
				}
				else
				{
					this.trackingMePanel.SetActive(false);
				}
				this.SetAutomateButtonText();
			}
		}

		// Token: 0x06004C43 RID: 19523 RVA: 0x00202470 File Offset: 0x00200670
		private void UpdateEnemyCouncilorPanel()
		{
			if (this.enemyCouncilorInfoPanel.enabled)
			{
				CouncilorMissionCanvasController.<>c__DisplayClass232_0 CS$<>8__locals1;
				CS$<>8__locals1.enemyCouncilorView = new CouncilorView(this.enemyCouncilor, base.activePlayer);
				CS$<>8__locals1.activateDataPanel = false;
				if (!base.activePlayer.HasIntelOnCouncilorLocation(this.enemyCouncilor))
				{
					base.canvasManager.SetActiveInfoPanel(InfoPanel.None, 0f);
					return;
				}
				if (base.activePlayer.HasIntelOnCouncilorBasicData(this.enemyCouncilor))
				{
					if (this.enemyCouncilor.isAlien)
					{
						this.enemyCouncilorHeader.SetText(Loc.T("UI.Councilor.AlienHeader"));
					}
					else
					{
						this.enemyCouncilorHeader.SetText(Loc.T("UI.Councilor.Header"));
					}
					this.<UpdateEnemyCouncilorPanel>g__SetTraitList|232_1(false, ref CS$<>8__locals1);
					CouncilorIllustrationData missionPhaseIllustrationData = CS$<>8__locals1.enemyCouncilorView.missionPhaseIllustrationData;
					GameControl.assetLoader.LoadAssetForImageAssignment(missionPhaseIllustrationData.illustrationPath, this.enemyCouncilorBackgroundImage);
					this.enemyCouncilorBackgroundImage.transform.localPosition = missionPhaseIllustrationData.GetIllustrationLocalPosition(this.enemyCouncilorBackgroundImage, this.enemyCouncilorBackgroundImageInitialPosition);
					if (TIPlayerProfileManager.useCouncilorVideo)
					{
						this.enemyCouncilorVideo.clip = GameControl.assetLoader.LoadAsset<VideoClip>(this.enemyCouncilor.videoResource);
						this.enemyCouncilorVideo.enabled = true;
						this.enemyCouncilorVideo.gameObject.SetActive(true);
						this.enemyCouncilorStillImage.sprite = null;
						this.enemyCouncilorStillImage.enabled = false;
						if (!this.enemyCouncilorVideo.isPlaying)
						{
							TIUtilities.TryPrepareVideo(this.enemyCouncilorVideo);
							base.StartCoroutine(this.PlayVideoWhenPrepared(this.enemyCouncilorVideo));
						}
					}
					else
					{
						GameControl.assetLoader.LoadAssetForImageAssignment(this.enemyCouncilor.portraitResource, this.enemyCouncilorStillImage);
						this.enemyCouncilorStillImage.enabled = true;
						this.enemyCouncilorVideo.clip = null;
						this.enemyCouncilorVideo.Stop();
						this.enemyCouncilorVideo.enabled = false;
						this.enemyCouncilorVideo.gameObject.SetActive(false);
					}
				}
				else
				{
					this.enemyCouncilorHeader.SetText(Loc.T("UI.Councilor.Header"));
					this.enemyCouncilorStillImage.sprite = null;
					this.enemyCouncilorStillImage.enabled = false;
					this.enemyCouncilorVideo.gameObject.SetActive(false);
				}
				this.enemyCouncilorName.text = CS$<>8__locals1.enemyCouncilorView.displayNameCurrent;
				this.enemyCouncilorCurrentMission.text = CS$<>8__locals1.enemyCouncilorView.GetCurrentMissionString(true, false, true);
				this.enemyCouncilorType.text = CS$<>8__locals1.enemyCouncilorView.councilorJobStringCurrent;
				if (base.activePlayer.HasIntelOnCouncilorBasicData(this.enemyCouncilor))
				{
					this.enemyFactionIcon.sprite = this.enemyCouncilor.faction.factionIcon256;
					this.enemyFactionIcon.enabled = true;
				}
				else
				{
					this.enemyFactionIcon.enabled = false;
				}
				this.enemyPer.text = CS$<>8__locals1.enemyCouncilorView.GetAttributeString(CouncilorAttribute.Persuasion);
				this.enemyInv.text = CS$<>8__locals1.enemyCouncilorView.GetAttributeString(CouncilorAttribute.Investigation);
				this.enemyEsp.text = CS$<>8__locals1.enemyCouncilorView.GetAttributeString(CouncilorAttribute.Espionage);
				this.enemyCmd.text = CS$<>8__locals1.enemyCouncilorView.GetAttributeString(CouncilorAttribute.Command);
				this.enemyAdm.text = CS$<>8__locals1.enemyCouncilorView.GetAttributeString(CouncilorAttribute.Administration);
				this.enemySci.text = CS$<>8__locals1.enemyCouncilorView.GetAttributeString(CouncilorAttribute.Science);
				this.enemySec.text = CS$<>8__locals1.enemyCouncilorView.GetAttributeString(CouncilorAttribute.Security);
				this.enemyLoy.text = CS$<>8__locals1.enemyCouncilorView.GetAttributeString(CouncilorAttribute.Loyalty);
				this.enemyLoyaltyTip.SetDelegate("BodyText", () => CouncilorMissionCanvasController.LoyaltyTip(base.activePlayer, this.enemyCouncilor));
				this.enemyCouncilorOrgsButton.SetActive(false);
				this.enemyCouncilorMissionsButton.SetActive(false);
				StringBuilder sb = new StringBuilder();
				if (CS$<>8__locals1.enemyCouncilorView.detained || CS$<>8__locals1.enemyCouncilorView.turned)
				{
					if (CS$<>8__locals1.enemyCouncilorView.detained)
					{
						sb.Append(Loc.T("UI.Councilor.DetainedTooltip", new object[]
						{
							this.enemyCouncilor.detainingFaction.displayNameWithColor,
							this.enemyCouncilor.detainedReleaseDate.ToCustomDateString()
						}));
						if (!CS$<>8__locals1.enemyCouncilorView.turned)
						{
							GameControl.assetLoader.LoadAssetForImageAssignment("councilor_missions/ICO_detain_off", this.enemyCouncilorStatusIcon);
							this.enemyCouncilorStatusText.SetText(Loc.T("UI.Councilor.Detained"));
						}
					}
					if (CS$<>8__locals1.enemyCouncilorView.turned)
					{
						GameControl.assetLoader.LoadAssetForImageAssignment("councilor_missions/ICO_turn_off", this.enemyCouncilorStatusIcon);
						this.enemyCouncilorStatusText.SetText(Loc.T("UI.Councilor.Turned"));
						sb.AppendLine().AppendLine().Append(Loc.T("UI.Councilor.TurnedTooltip", new object[]
						{
							this.enemyCouncilor.faction.displayName,
							CS$<>8__locals1.enemyCouncilorView.agentForFaction.displayNameWithColor
						}))
							.Append(" ")
							.AppendLine(Loc.T("UI.Councilor.AddressTraitor"))
							.ToString();
						if (CS$<>8__locals1.enemyCouncilorView.playerCouncilAgent)
						{
							this.turnedEnemyCouncilorFailurePanel.SetActive(true);
							this.turnedEnemyCouncilorSlider.value = this.enemyCouncilor.autofailMissionsValue * 100f;
							this.SetAutoFailText();
						}
						else
						{
							this.turnedEnemyCouncilorFailurePanel.SetActive(false);
						}
					}
					else
					{
						this.turnedEnemyCouncilorFailurePanel.SetActive(false);
					}
					this.enemyCouncilorIconStatusTooltip.SetDelegate("BodyText", () => sb.ToString());
					this.enemyCouncilorTextStatusTooltip.SetDelegate("BodyText", () => sb.ToString());
					this.enemyCouncilorStatusText.gameObject.SetActive(true);
					this.enemyCouncilorStatusIcon.gameObject.SetActive(true);
				}
				else
				{
					this.turnedEnemyCouncilorFailurePanel.SetActive(false);
					this.enemyCouncilorStatusIcon.gameObject.SetActive(false);
					this.enemyCouncilorStatusText.gameObject.SetActive(false);
				}
				if (base.activePlayer.HasIntelOnCouncilorDetails(this.enemyCouncilor))
				{
					int num = 0;
					List<TIMissionTemplate> missionsList = CS$<>8__locals1.enemyCouncilorView.GetMissionsList(this.enemyCouncilor);
					this.enemyCouncilorMissionsList.SetListSize<MissionsListItemController>(missionsList.Count, false, false);
					using (IEnumerator<object> enumerator = this.enemyCouncilorMissionsList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (CouncilorMissionCanvasController.<>o__232.<>p__2 == null)
							{
								CouncilorMissionCanvasController.<>o__232.<>p__2 = CallSite<Func<CallSite, object, MissionsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(MissionsListItemController), typeof(CouncilorMissionCanvasController)));
							}
							CouncilorMissionCanvasController.<>o__232.<>p__2.Target(CouncilorMissionCanvasController.<>o__232.<>p__2, enumerator.Current).SetSimpleListItem(missionsList[num++], this.enemyCouncilor);
						}
					}
					this.missionsTabController.SetSize(39f, 0f, 24f, missionsList.Count);
					int num2 = 0;
					List<TIOrgState> orgs = CS$<>8__locals1.enemyCouncilorView.orgs;
					this.enemyCouncilorOrgsList.SetListSize<OrgListItemController>(orgs.Count, false, false);
					using (IEnumerator<object> enumerator = this.enemyCouncilorOrgsList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (CouncilorMissionCanvasController.<>o__232.<>p__3 == null)
							{
								CouncilorMissionCanvasController.<>o__232.<>p__3 = CallSite<Func<CallSite, object, OrgListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(OrgListItemController), typeof(CouncilorMissionCanvasController)));
							}
							CouncilorMissionCanvasController.<>o__232.<>p__3.Target(CouncilorMissionCanvasController.<>o__232.<>p__3, enumerator.Current).UpdateListItem(orgs[num2++]);
						}
					}
					this.orgsTabController.SetSize(39f, 0f, 24f, orgs.Count);
					if (this.enemyCouncilor.isHuman)
					{
						this.enemyCouncilorHometownObject.SetActive(true);
						this.enemyCouncilorAgeObject.SetActive(true);
						this.enemyCouncilorTraitsListHeader.SetActive(true);
						this.enemyCouncilorHometown.SetText(Loc.T("UI.Councilor.VerboseHometown", new object[] { CS$<>8__locals1.enemyCouncilorView.councilorHomeTown }));
						this.enemyCouncilorAge.SetText(Loc.T("UI.Councilor.AgeColon", new object[] { CS$<>8__locals1.enemyCouncilorView.councilorAge }));
						this.<UpdateEnemyCouncilorPanel>g__SetTraitList|232_1(true, ref CS$<>8__locals1);
					}
					else
					{
						this.enemyCouncilorTraitsListHeader.SetActive(false);
						this.<UpdateEnemyCouncilorPanel>g__SetTraitList|232_1(false, ref CS$<>8__locals1);
					}
					CS$<>8__locals1.activateDataPanel = true;
					this.enemyCouncilorOrgsButton.SetActive(orgs.Count > 0);
					this.enemyCouncilorMissionsButton.SetActive(missionsList.Count > 0);
				}
				if (this.enemyCouncilorTabManager.activeTab != null)
				{
					if (!CS$<>8__locals1.activateDataPanel || !this.enemyCouncilorTabManager.activeTab.TabButton.gameObject.activeSelf)
					{
						this.enemyCouncilorTabManager.activeTab.Hide();
						this.enemyCouncilorTabManager.ClearActiveTab();
					}
					else
					{
						this.enemyCouncilorTabManager.activeTab.UpdateSize();
					}
				}
				this.UpdateEnemyCouncilorBackground(CS$<>8__locals1.enemyCouncilorView);
				base.StartCoroutine(this.UpdateCouncilorBackgroundNextFrame(CS$<>8__locals1.enemyCouncilorView, true));
				this.enemyCouncilorDataPanel.SetActive(CS$<>8__locals1.activateDataPanel);
			}
		}

		// Token: 0x06004C44 RID: 19524 RVA: 0x00202D98 File Offset: 0x00200F98
		private void UpdateMyCouncilorBackground(CouncilorView councilorView)
		{
			if (this.myCouncilor == null)
			{
				return;
			}
			CouncilorIllustrationData illustrationData = this.myCouncilor.GetIllustrationData();
			GameControl.assetLoader.LoadAssetForImageAssignment(illustrationData.illustrationPath, this.councilorBackgroundImage);
			this.councilorBackgroundImage.transform.localPosition = illustrationData.GetIllustrationLocalPosition(this.councilorBackgroundImage, this.myCouncilorBackgroundImageInitialPosition);
		}

		// Token: 0x06004C45 RID: 19525 RVA: 0x00202DF9 File Offset: 0x00200FF9
		private IEnumerator UpdateCouncilorBackgroundNextFrame(CouncilorView councilorView, bool isEnemyCouncilor)
		{
			yield return null;
			yield return new WaitForEndOfFrame();
			if (isEnemyCouncilor)
			{
				this.UpdateEnemyCouncilorBackground(councilorView);
			}
			else
			{
				this.UpdateMyCouncilorBackground(councilorView);
			}
			yield break;
		}

		// Token: 0x06004C46 RID: 19526 RVA: 0x00202E18 File Offset: 0x00201018
		private void UpdateEnemyCouncilorBackground(CouncilorView councilorView)
		{
			if (this.enemyCouncilor == null)
			{
				return;
			}
			if (base.activePlayer.HasIntelOnCouncilorBasicData(this.enemyCouncilor))
			{
				CouncilorIllustrationData missionPhaseIllustrationData = councilorView.missionPhaseIllustrationData;
				GameControl.assetLoader.LoadAssetForImageAssignment(missionPhaseIllustrationData.illustrationPath, this.enemyCouncilorBackgroundImage);
				this.enemyCouncilorBackgroundImage.transform.localPosition = missionPhaseIllustrationData.GetIllustrationLocalPosition(this.enemyCouncilorBackgroundImage, this.enemyCouncilorBackgroundImageInitialPosition);
				return;
			}
			CouncilorIllustrationData unknownIllustrationData = TICouncilorState.GetUnknownIllustrationData(this.enemyCouncilor);
			GameControl.assetLoader.LoadAssetForImageAssignment(unknownIllustrationData.illustrationPath, this.enemyCouncilorBackgroundImage);
			this.enemyCouncilorBackgroundImage.transform.localPosition = unknownIllustrationData.GetIllustrationLocalPosition(this.enemyCouncilorBackgroundImage, this.enemyCouncilorBackgroundImageInitialPosition);
		}

		// Token: 0x06004C47 RID: 19527 RVA: 0x00202ECE File Offset: 0x002010CE
		private IEnumerator PlayVideoWhenPrepared(VideoPlayer videoPlayer)
		{
			while (!videoPlayer.isPrepared)
			{
				yield return null;
			}
			if (videoPlayer.gameObject.activeInHierarchy)
			{
				string text = "Attempting to play CouncilorMissionCanvasController Video:";
				VideoClip clip = videoPlayer.clip;
				Debug.Log(text + ((clip != null) ? clip.name : null));
				TIUtilities.TryPlayVideo(videoPlayer);
				string text2 = "Started Playing CouncilorMissionCanvasController Video:";
				VideoClip clip2 = videoPlayer.clip;
				Debug.Log(text2 + ((clip2 != null) ? clip2.name : null));
			}
			yield break;
		}

		// Token: 0x06004C48 RID: 19528 RVA: 0x00202EE0 File Offset: 0x002010E0
		public static string LoyaltyTip(TIFactionState activePlayer, TICouncilorState viewedCouncilor)
		{
			if (activePlayer.HasIntelOnCouncilorSecrets(viewedCouncilor))
			{
				return Loc.T("UI.Councilor.CouncilorLoyaltyTip");
			}
			if (activePlayer.HasIntelOnCouncilorBasicData(viewedCouncilor) && activePlayer.lastRecordedLoyalty.ContainsKey(viewedCouncilor))
			{
				return Loc.T("UI.Councilor.LastKnownLoyaltyTip", new object[] { activePlayer.lastRecordedLoyalty[viewedCouncilor].ToString() });
			}
			return Loc.T("UI.Councilor.LastKnownLoyaltyPreTip");
		}

		// Token: 0x06004C49 RID: 19529 RVA: 0x00202F4C File Offset: 0x0020114C
		public void CloseMyCouncilorPanel()
		{
			if (this.myCouncilorPanel != null)
			{
				this.myCouncilorPanel.enabled = false;
				this.myCouncilorPanelGraphicRaycaster.enabled = false;
			}
			if (this.actionsPanel != null)
			{
				this.actionsPanel.SetActive(false);
			}
			this.ShutdownTargetSelection(true);
			GeneralControlsController.ConditionalCancelSelectedAsset(this.myCouncilor);
			this.myCouncilor = null;
			if (TIPlayerProfileManager.useCouncilorVideo && this.myCouncilorVideo != null)
			{
				this.myCouncilorVideo.clip = null;
				this.myCouncilorVideo.Stop();
			}
			this.CheckForCloseCanvas();
			this.HideTutorials();
		}

		// Token: 0x06004C4A RID: 19530 RVA: 0x00202FEC File Offset: 0x002011EC
		public void CloseEnemyCouncilorPanel()
		{
			if (this.enemyCouncilorInfoPanel != null)
			{
				this.enemyCouncilorInfoPanel.enabled = false;
				this.enemyCouncilorGraphicRaycaster.enabled = false;
			}
			GeneralControlsController.ConditionalCancelSelectedOtherState(this.enemyCouncilor);
			this.enemyCouncilor = null;
			if (TIPlayerProfileManager.useCouncilorVideo && this.enemyCouncilorVideo != null)
			{
				this.enemyCouncilorVideo.clip = null;
				this.enemyCouncilorVideo.Stop();
			}
			this.CheckForCloseCanvas();
		}

		// Token: 0x06004C4B RID: 19531 RVA: 0x00203063 File Offset: 0x00201263
		private void ShowMissionDetails(bool active = true)
		{
			if (this.missionInfoPanel != null)
			{
				this.missionInfoPanel.SetActive(active);
			}
		}

		// Token: 0x06004C4C RID: 19532 RVA: 0x00203080 File Offset: 0x00201280
		private void SetMissionInfo(TIMissionTemplate missionType)
		{
			this.namePanel.SetActive(true);
			this.ShowMissionDetails(true);
			this.missionDisplayName.SetText(missionType.displayName);
			this.missionDescription.SetText(missionType.description);
			for (int i = 0; i < this.clockPips.Length; i++)
			{
				if (i <= missionType.resolutionOrder)
				{
					this.clockPips[i].SetPipStatus(true, false);
				}
				else
				{
					this.clockPips[i].SetPipStatus(false, false);
				}
			}
		}

		// Token: 0x06004C4D RID: 19533 RVA: 0x00203100 File Offset: 0x00201300
		private void ShowMissionIcons(bool active = true)
		{
			bool activeSelf = this.actionsPanel.activeSelf;
			this.actionsPanel.SetActive(active);
			if (active && !activeSelf)
			{
				base.canvasManager.SetActiveAssetPanel(AssetPanel.MyCouncilor, this.myCouncilorPanel.gameObject.GetComponent<RectTransform>().sizeDelta.y);
				this.CouncilorMissionCanvasUITutorial.HideTutorial();
				this.SelectCouncilorTutorialController.HoldTutorial(CampaignMilestone.UITutorial_SelectCouncilor, false, true);
			}
		}

		// Token: 0x06004C4E RID: 19534 RVA: 0x00203170 File Offset: 0x00201370
		private CouncilorMissionButtonController FindActionButton(TIMissionTemplate mission)
		{
			using (IEnumerator<object> enumerator = this.actionList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (CouncilorMissionCanvasController.<>o__243.<>p__0 == null)
					{
						CouncilorMissionCanvasController.<>o__243.<>p__0 = CallSite<Func<CallSite, object, CouncilorMissionButtonController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CouncilorMissionButtonController), typeof(CouncilorMissionCanvasController)));
					}
					CouncilorMissionButtonController councilorMissionButtonController = CouncilorMissionCanvasController.<>o__243.<>p__0.Target(CouncilorMissionCanvasController.<>o__243.<>p__0, enumerator.Current);
					if (councilorMissionButtonController.missionType == mission)
					{
						return councilorMissionButtonController;
					}
				}
			}
			return null;
		}

		// Token: 0x06004C4F RID: 19535 RVA: 0x00203208 File Offset: 0x00201408
		private void UpdateCouncilorActionBar()
		{
			TIMissionTemplate timissionTemplate = null;
			if (this.activeButton != null)
			{
				timissionTemplate = this.activeButton.missionType;
			}
			List<TIMissionTemplate> possibleMissionList = this.myCouncilor.GetPossibleMissionList(true, true, true, null, false);
			this.actionList.SetListSize<CouncilorMissionButtonController>(possibleMissionList.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = this.actionList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (CouncilorMissionCanvasController.<>o__245.<>p__0 == null)
					{
						CouncilorMissionCanvasController.<>o__245.<>p__0 = CallSite<Func<CallSite, object, CouncilorMissionButtonController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CouncilorMissionButtonController), typeof(CouncilorMissionCanvasController)));
					}
					CouncilorMissionButtonController councilorMissionButtonController = CouncilorMissionCanvasController.<>o__245.<>p__0.Target(CouncilorMissionCanvasController.<>o__245.<>p__0, enumerator.Current);
					councilorMissionButtonController.Init(this);
					councilorMissionButtonController.SetMissionData(possibleMissionList[num++], this.myCouncilor);
					councilorMissionButtonController.gameObject.SetActive(true);
				}
			}
			if (possibleMissionList.Count > 22)
			{
				using (IEnumerator<object> enumerator = this.actionList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (CouncilorMissionCanvasController.<>o__245.<>p__1 == null)
						{
							CouncilorMissionCanvasController.<>o__245.<>p__1 = CallSite<Func<CallSite, object, CouncilorMissionButtonController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CouncilorMissionButtonController), typeof(CouncilorMissionCanvasController)));
						}
						CouncilorMissionButtonController councilorMissionButtonController2 = CouncilorMissionCanvasController.<>o__245.<>p__1.Target(CouncilorMissionCanvasController.<>o__245.<>p__1, enumerator.Current);
						if (!councilorMissionButtonController2.interactable)
						{
							councilorMissionButtonController2.transform.SetAsLastSibling();
						}
					}
				}
				if (timissionTemplate != null)
				{
					using (IEnumerator<object> enumerator = this.actionList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (CouncilorMissionCanvasController.<>o__245.<>p__2 == null)
							{
								CouncilorMissionCanvasController.<>o__245.<>p__2 = CallSite<Func<CallSite, object, CouncilorMissionButtonController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(CouncilorMissionButtonController), typeof(CouncilorMissionCanvasController)));
							}
							CouncilorMissionButtonController councilorMissionButtonController3 = CouncilorMissionCanvasController.<>o__245.<>p__2.Target(CouncilorMissionCanvasController.<>o__245.<>p__2, enumerator.Current);
							if (councilorMissionButtonController3.missionType == timissionTemplate)
							{
								this.activeButton = councilorMissionButtonController3;
							}
						}
					}
				}
			}
		}

		// Token: 0x06004C50 RID: 19536 RVA: 0x0020341C File Offset: 0x0020161C
		public void OnMissionSelected(CouncilorMissionButtonController button, TIGameState forcedTarget = null)
		{
			if (button == null)
			{
				return;
			}
			if (this.activeButton != button || this.activeButton.missionType != button.missionType || forcedTarget != null)
			{
				this.ShutdownTargetSelection(false);
				this.actionOptionsPanel.SetActive(true);
				this.activeButton = button;
				this.SetMissionInfo(this.activeButton.missionType);
				this.InitTargetSelection(forcedTarget);
				this.SetResourceAmount(0f);
				this.UpdateAllMissionData(true);
			}
		}

		// Token: 0x06004C51 RID: 19537 RVA: 0x002034A1 File Offset: 0x002016A1
		public void OnMissionPointerEnter(CouncilorMissionButtonController button)
		{
			if (this.activeButton == null && button != null)
			{
				this.SetMissionInfo(button.missionType);
			}
		}

		// Token: 0x06004C52 RID: 19538 RVA: 0x002034C6 File Offset: 0x002016C6
		public void OnMissionPointerExit(CouncilorMissionButtonController button)
		{
			if (this.activeButton == null)
			{
				this.ShowMissionDetails(false);
			}
		}

		// Token: 0x06004C53 RID: 19539 RVA: 0x002034DD File Offset: 0x002016DD
		private void OnFactionResourcesUpdated(FactionResourcesUpdated e)
		{
			if (this.MissionHasCost)
			{
				this.UpdateResourcePanel();
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06004C54 RID: 19540 RVA: 0x002034ED File Offset: 0x002016ED
		private bool MissionHasCost
		{
			get
			{
				return this.activeButton != null && this.activeButton.missionType.cost != null && this.activeButton.missionType.cost.MeetsCondition(this.myCouncilor);
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06004C55 RID: 19541 RVA: 0x0020352C File Offset: 0x0020172C
		private bool UseResourceSlider
		{
			get
			{
				return this.MissionHasCost && this.activeButton.missionType.cost is TIMissionCost_Bonus;
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06004C56 RID: 19542 RVA: 0x00203550 File Offset: 0x00201750
		private bool UseFixedResourceCost
		{
			get
			{
				return this.MissionHasCost && this.activeButton.missionType.cost is TIMissionCost_Flat;
			}
		}

		// Token: 0x06004C57 RID: 19543 RVA: 0x00203574 File Offset: 0x00201774
		private void UpdateResourcePanel()
		{
			if (this.UseResourceSlider)
			{
				this.costPanel.gameObject.SetActive(true);
				this.resourcesSlider.value = 0f;
				this.resourcesSlider.maxValue = (float)Mathf.Clamp(this.myCouncilor.CurrentMaxSliderSteps(this.activeButton.missionType, 1f), 0, this.myCouncilor.MaxSliderSteps());
				this.resourcesSpend = 0f;
				this.resourceValue.text = 0.ToString();
				this.resourcesType.SetText(new StringBuilder(TIUtilities.InlineResourceStr(this.activeButton.missionType.cost.resourceType)).Append(TIUtilities.GetResourceString(this.activeButton.missionType.cost.resourceType)));
				this.fixedResourcesType.enabled = false;
				this.resourcesSliderObject.SetActive(true);
				this.resourcesType.enabled = true;
				this.resourceValue.enabled = true;
				return;
			}
			if (this.UseFixedResourceCost)
			{
				this.costPanel.gameObject.SetActive(true);
				this.fixedResourcesType.SetText(new StringBuilder(TIUtilities.InlineResourceStr(this.activeButton.missionType.cost.resourceType)).Append(TIUtilities.GetResourceString(this.activeButton.missionType.cost.resourceType)));
				this.resourcesSpend = this.activeButton.missionType.cost.GetCost(0f, this.myCouncilor, null);
				this.resourceValue.text = this.resourcesSpend.ToString(TIUtilities.DecimalPlaces((double)this.resourcesSpend, 1, 0));
				this.fixedResourcesType.enabled = true;
				this.resourceValue.enabled = true;
				this.resourcesSliderObject.SetActive(false);
				this.resourcesType.enabled = false;
				return;
			}
			this.costPanel.gameObject.SetActive(false);
			this.resourcesSliderObject.SetActive(false);
			this.resourcesType.enabled = false;
			this.fixedResourcesType.enabled = false;
			this.resourceValue.enabled = false;
			this.resourcesSpend = 0f;
		}

		// Token: 0x06004C58 RID: 19544 RVA: 0x002037AB File Offset: 0x002019AB
		private void SetResourceAmount(float newValue)
		{
			if (this.UseResourceSlider && (newValue != this.resourcesSlider.value || this.resourcesSpend != 0f))
			{
				this.resourcesSlider.value = newValue;
				this.OnResourceSliderChangedValue(newValue);
			}
		}

		// Token: 0x06004C59 RID: 19545 RVA: 0x002037E4 File Offset: 0x002019E4
		public void OnResourceSliderChangedValue(float newValue)
		{
			if (this.UseResourceSlider)
			{
				this.resourcesSpend = this.activeButton.missionType.cost.GetCost(newValue, this.myCouncilor, null);
				this.resourceValue.text = this.resourcesSpend.ToString("N0");
				this.resourcesType.SetText(new StringBuilder(TIUtilities.InlineResourceStr(this.activeButton.missionType.cost.resourceType)).Append(TIUtilities.GetResourceString(this.activeButton.missionType.cost.resourceType)));
				this.fixedResourcesType.enabled = false;
				this.UpdateMissionModifiers();
				GameControl.eventManager.TriggerEvent(new ResourcesSliderUpdated(newValue, this.currentTarget), null, Array.Empty<object>());
				base.activePlayer.CompleteMilestone(CampaignMilestone.TutorialUseMissionSlider);
			}
		}

		// Token: 0x06004C5A RID: 19546 RVA: 0x002038C0 File Offset: 0x00201AC0
		private void InitTargetSelection(TIGameState forcedTarget = null)
		{
			this.currentTarget = null;
			this.confirmButton.enabled = false;
			if (this.activeButton == null || this.activeButton.missionType == null)
			{
				this.namePanel.SetActive(false);
				return;
			}
			(base.canvasManager.NationInfo as NationInfoController).CloseNuclearWeaponsPanel();
			Type targetingMethodType = this.activeButton.missionType.targetingMethodType;
			if (targetingMethodType == null)
			{
				return;
			}
			this.currentTargeting = Activator.CreateInstance(targetingMethodType) as TIMissionTargeting;
			this.currentTargeting.Init(this.activeButton.missionType, this.myCouncilor);
			this.currentTargeting.Activate();
			if (this.currentTargeting == null)
			{
				this.namePanel.SetActive(false);
				return;
			}
			if (forcedTarget != null)
			{
				this.currentTarget = forcedTarget;
			}
			else
			{
				this.currentTarget = this.currentTargeting.GetTargetted();
			}
			if (this.currentTargeting is TIMissionTargeting_Org)
			{
				this.SetOrgTargetPanel(this.activeButton.missionType.GetValidTargets(this.myCouncilor));
				this.OpenOrgTargetingPanel();
			}
			if (this.currentTarget != null)
			{
				TIUtilities.GotoSelectedStateUI(this.currentTarget, true);
			}
			GameControl.eventManager.AddListener<MissionTargettedEvent>(new EventManager.EventDelegate<MissionTargettedEvent>(this.OnNewMissionTarget), null, null, false, false);
			if (this.targetDropdown.enabled)
			{
				this.SetDropdownCaption();
			}
		}

		// Token: 0x06004C5B RID: 19547 RVA: 0x00203A20 File Offset: 0x00201C20
		private void UpdateAllMissionData(bool populateTargets)
		{
			if (this.missionTemplate != null)
			{
				if (populateTargets)
				{
					this.FillOutTargetDropdown(this.currentTargeting.GetPossibleTargets);
				}
				this.missionName.SetText(this.missionTemplate.displayName);
				if (this.currentTarget != null && this.reverseTargetOptionData.ContainsKey(this.currentTarget))
				{
					this.targetDropdown.value = this.reverseTargetOptionData[this.currentTarget];
					this.namePanel.SetActive(false);
					this.confirmButton.enabled = true;
				}
				else
				{
					this.namePanel.SetActive(true);
					this.confirmButton.enabled = false;
					if (this.forceAllowMissions)
					{
						this.namePanel.SetActive(false);
						this.confirmButton.enabled = true;
					}
				}
				if (this.targetDropdown.enabled)
				{
					this.SetDropdownCaption();
				}
				if (!this.missionTemplate.ContestedMission)
				{
					this.ShowMissionOutome(false);
					this.UpdateResourcePanel();
					this.CouncilorMissionCanvasUITutorial.HideTutorial();
					return;
				}
				this.UpdateMissionModifiers();
				this.ShowMissionOutome(this.currentTarget != null);
				this.UpdateResourcePanel();
				this.CouncilorMissionCanvasUITutorial.HoldTutorial(CampaignMilestone.UITutorial_CouncilorMissionControlsCanvas1, false, true);
			}
		}

		// Token: 0x06004C5C RID: 19548 RVA: 0x00203B5C File Offset: 0x00201D5C
		public void ShutdownTargetSelection(bool reset)
		{
			if (this.currentTargeting != null)
			{
				GameControl.eventManager.RemoveListener<MissionTargettedEvent>(new EventManager.EventDelegate<MissionTargettedEvent>(this.OnNewMissionTarget), null);
				this.currentTargeting.Shutdown();
				this.currentTargeting = null;
				this.ShowMissionDetails(false);
				this.successOrFailurePanel.SetActive(false);
				this.actionOptionsPanel.SetActive(false);
				this.CouncilorMissionCanvasUITutorial.HideTutorial();
				if (reset)
				{
					this.SetResourceAmount(0f);
					this.activeButton = null;
				}
				this.CloseOrgTargetingPanel();
			}
		}

		// Token: 0x06004C5D RID: 19549 RVA: 0x00203BDF File Offset: 0x00201DDF
		private void OnNewMissionTarget(MissionTargettedEvent e)
		{
			this.currentTarget = e.target;
			this.UpdateAllMissionData(false);
		}

		// Token: 0x06004C5E RID: 19550 RVA: 0x00203BF4 File Offset: 0x00201DF4
		private void FillOutTargetDropdown(IList<TIGameState> targets)
		{
			this.targetDropdown.ClearOptions();
			this.targetOptionData = new Dictionary<int, TIGameState>();
			this.reverseTargetOptionData = new Dictionary<TIGameState, int>();
			StringBuilder stringBuilder = new StringBuilder();
			Dictionary<TIGameState, string> dictionary = new Dictionary<TIGameState, string>();
			Dictionary<TIGameState, float> contestedMissionValues = new Dictionary<TIGameState, float>();
			if (this.missionTemplate.ContestedMission)
			{
				for (int i = 0; i < targets.Count; i++)
				{
					TIGameState tigameState = targets[i];
					float num;
					string successChanceString = this.missionTemplate.resolutionMethod.GetSuccessChanceString(this.missionTemplate, out num, this.myCouncilor, tigameState, 0f, false, 2);
					contestedMissionValues.Add(tigameState, num);
					dictionary.Add(tigameState, successChanceString);
				}
				targets = targets.OrderBy<TIGameState, float>((TIGameState x) => contestedMissionValues[x]).ToList<TIGameState>();
			}
			Func<TIFactionState, bool> <>9__2;
			Func<TIFactionState, bool> <>9__3;
			for (int j = 0; j < targets.Count; j++)
			{
				TIGameState tigameState2 = targets[j];
				stringBuilder.Clear();
				Sprite sprite = null;
				List<TIFactionState> list;
				if (!tigameState2.isCouncilorState)
				{
					list = tigameState2.ref_factions;
				}
				else
				{
					(list = new List<TIFactionState>()).Add(tigameState2.ref_faction);
				}
				List<TIFactionState> list2 = list;
				bool flag;
				if (!this.missionTemplate.specialPost || !tigameState2.isRegionXenoformingState)
				{
					if (this.missionTemplate.hate.Any<float>((float x) => x > 0f))
					{
						if (list2 != null)
						{
							IEnumerable<TIFactionState> enumerable = list2;
							Func<TIFactionState, bool> func;
							if ((func = <>9__2) == null)
							{
								func = (<>9__2 = (TIFactionState x) => x.HasNAP(this.activePlayer, true));
							}
							if (!enumerable.Any<TIFactionState>(func))
							{
								IEnumerable<TIFactionState> enumerable2 = list2;
								Func<TIFactionState, bool> func2;
								if ((func2 = <>9__3) == null)
								{
									func2 = (<>9__3 = (TIFactionState x) => x.HasTruce(this.activePlayer, true));
								}
								if (!enumerable2.Any<TIFactionState>(func2))
								{
									goto IL_01B2;
								}
							}
							flag = true;
							goto IL_0208;
						}
						IL_01B2:
						flag = tigameState2.ref_faction != null && (tigameState2.ref_faction.HasNAP(base.activePlayer, true) || tigameState2.ref_faction.HasTruce(base.activePlayer, true));
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					flag = TemplateManager.global.factionHateForBurnXenoforming > 0f;
				}
				IL_0208:
				if (flag)
				{
					stringBuilder.Append(TemplateManager.global.friendlyRelationsInlineSpritePath);
				}
				if (tigameState2.isCouncilorState)
				{
					CouncilorView viewofCouncilor = base.activePlayer.GetViewofCouncilor(tigameState2.ref_councilor);
					if (!(tigameState2.ref_faction != base.activePlayer) || tigameState2.ref_councilor.isAlien)
					{
						goto IL_02CA;
					}
					if (!viewofCouncilor.traits.Any<TITraitTemplate>(delegate(TITraitTemplate x)
					{
						if (x.specialTraitRule != SpecialTraitRule.GlobalPropagandaIfKilled)
						{
							return x.tags.Any<string>((string y) => y == "Dangerous");
						}
						return true;
					}))
					{
						if (!viewofCouncilor.orgs.Any<TIOrgState>((TIOrgState x) => x.grantsMarked))
						{
							goto IL_02CA;
						}
					}
					stringBuilder.Append(TemplateManager.global.warningInlineSpritePath);
					IL_030D:
					stringBuilder.Append(viewofCouncilor.displayNameCurrent);
					stringBuilder.Append(Loc.T("UI.MissionPhase.TargetParen", new object[] { TIUtilities.GetLocationString(viewofCouncilor.location, true, false) }));
					sprite = viewofCouncilor.councilorActionIcon64CurrentSprite;
					goto IL_044F;
					IL_02CA:
					if (base.activePlayer.GetIntel(tigameState2) >= TemplateManager.global.intelToSeeCouncilorBasicData && base.activePlayer.GetIntel(tigameState2) < TemplateManager.global.intelToSeeCouncilorDetails)
					{
						stringBuilder.Append(TemplateManager.global.investigationInlineSpritePath);
						goto IL_030D;
					}
					goto IL_030D;
				}
				else if (tigameState2.isRegionState || tigameState2.isRegionAlienEntity || tigameState2.isRegionSpaceFacility)
				{
					stringBuilder.Append(tigameState2.GetDisplayName(base.activePlayer));
					stringBuilder.Append(Loc.T("UI.MissionPhase.TargetSeries", new object[] { tigameState2.ref_nation.displayName }));
				}
				else if (tigameState2.isHabState)
				{
					stringBuilder.Append(TIUtilities.GetLocationString(tigameState2.ref_hab, true, false));
				}
				else if (tigameState2.isSpaceFleetState)
				{
					stringBuilder.Append(TIUtilities.GetLocationString(tigameState2.ref_fleet, true, false));
				}
				else if (tigameState2.isSpaceShipState)
				{
					stringBuilder.Append(TIUtilities.GetLocationString(tigameState2.ref_ship, true, false));
				}
				else if (tigameState2.isControlPointState)
				{
					stringBuilder.Append(tigameState2.GetDisplayName(base.activePlayer));
					sprite = tigameState2.ref_controlPoint.GetIcon(true, false);
				}
				else
				{
					stringBuilder.Append(tigameState2.GetDisplayName(base.activePlayer));
				}
				IL_044F:
				if (sprite == null)
				{
					sprite = TIUtilities.GetStateIcon(base.activePlayer, tigameState2, false);
				}
				if (this.missionTemplate.ContestedMission)
				{
					stringBuilder.Append(Loc.T("UI.MissionPhase.ToHit", new object[] { dictionary[tigameState2] }));
				}
				TMP_Dropdown.OptionData optionData = new TMP_Dropdown.OptionData
				{
					text = stringBuilder.ToString(),
					image = sprite
				};
				this.targetDropdown.options.Add(optionData);
				this.targetOptionData.Add(j, targets[j]);
				this.reverseTargetOptionData.Add(targets[j], j);
			}
			this.SetDropdownCaption();
		}

		// Token: 0x06004C5F RID: 19551 RVA: 0x00204108 File Offset: 0x00202308
		private void SetDropdownCaption()
		{
			if (this.currentTarget != null)
			{
				string text;
				if (this.currentTarget.isCouncilorState)
				{
					text = base.activePlayer.GetViewofCouncilor(this.currentTarget.ref_councilor).displayNameCurrent;
				}
				else
				{
					text = this.currentTarget.GetDisplayName(base.activePlayer);
				}
				if (this.missionTemplate.ContestedMission)
				{
					this.targetDropdown.captionText.horizontalAlignment = HorizontalAlignmentOptions.Left;
					float num;
					text = new StringBuilder(text).Append(Loc.T("UI.MissionPhase.ToHit", new object[] { this.missionTemplate.resolutionMethod.GetSuccessChanceString(this.missionTemplate, out num, this.myCouncilor, this.currentTarget, 0f, false, 2) })).ToString();
				}
				else
				{
					this.targetDropdown.captionText.horizontalAlignment = HorizontalAlignmentOptions.Center;
				}
				this.targetDropdown.captionText.SetText(text);
			}
		}

		// Token: 0x06004C60 RID: 19552 RVA: 0x002041F8 File Offset: 0x002023F8
		public void OnTargetDropDownChanged()
		{
			TIGameState tigameState = this.currentTarget;
			this.currentTargeting.ForceTarget(this.targetOptionData[this.targetDropdown.value]);
			this.SetDropdownCaption();
			if (this.currentTarget.isCouncilorState)
			{
				EventManager eventManager = GameControl.eventManager;
				GameEvent gameEvent = new CouncilorSelectedOffMap(this.currentTarget.ref_councilor);
				string text = null;
				object[] array = new object[2];
				int num = 0;
				TIGameState tigameState2 = TIMissionPhaseState.CouncilorLastKnownLocation(base.activePlayer, this.currentTarget.ref_councilor);
				array[num] = ((tigameState2 != null) ? tigameState2.ref_region : null);
				int num2 = 1;
				object obj;
				if (tigameState == null || !tigameState.isCouncilorState)
				{
					obj = null;
				}
				else
				{
					TIGameState tigameState3 = TIMissionPhaseState.CouncilorLastKnownLocation(base.activePlayer, tigameState.ref_councilor);
					obj = ((tigameState3 != null) ? tigameState3.ref_region : null);
				}
				array[num2] = obj;
				eventManager.TriggerEvent(gameEvent, text, array);
			}
		}

		// Token: 0x06004C61 RID: 19553 RVA: 0x002042B4 File Offset: 0x002024B4
		public void InitializeOrgList()
		{
			this.orgListHeader.SetText(Loc.T("UI.OrgTargeting.OrgListHeader"));
			this.orgTargetingCanvas.enabled = false;
			this.orgTargetingCanvasRaycaster.enabled = false;
			this.orgMaximizeListButton.gameObject.SetActive(false);
			this.orgTargetMaxCount = (GameStateManager.AllFactions().Length - 1) * 6 * TIGlobalConfig.globalConfig.councilorMaxOrgs + (GameStateManager.AllFactions().Length - 1) * TIGlobalConfig.globalConfig.maxFactionOrgPoolSize;
			this.orgNameColumnHeader.SetText(Loc.T("UI.OrgTargeting.OrgNameColumnHeader"));
			this.orgTechColumnHeader.SetText(Loc.T("UI.OrgTargeting.OrgTechColumnHeader"));
			this.orgTargetingToHitTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.ToHit")).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingCouncilorCantGainTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.CouncilorCantGain")).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingCouncilorTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.CouncilorTip")).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingTierTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Tier")).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingOrgNameTip.SetText("BodyText", new StringBuilder().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingPersuasionTip.SetText("BodyText", new StringBuilder(TIUtilities.GetAttributeString(CouncilorAttribute.Persuasion)).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingInvestigationTip.SetText("BodyText", new StringBuilder(TIUtilities.GetAttributeString(CouncilorAttribute.Investigation)).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingEspionageTip.SetText("BodyText", new StringBuilder(TIUtilities.GetAttributeString(CouncilorAttribute.Espionage)).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingCommandTip.SetText("BodyText", new StringBuilder(TIUtilities.GetAttributeString(CouncilorAttribute.Command)).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingAdministrationTip.SetText("BodyText", new StringBuilder(TIUtilities.GetAttributeString(CouncilorAttribute.Administration)).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingScienceTip.SetText("BodyText", new StringBuilder(TIUtilities.GetAttributeString(CouncilorAttribute.Science)).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingSecurityTip.SetText("BodyText", new StringBuilder(TIUtilities.GetAttributeString(CouncilorAttribute.Security)).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingMoneyTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.MonthlyIncome", new object[] { TIUtilities.GetResourceString(FactionResource.Money) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingInfluenceTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.MonthlyIncome", new object[] { TIUtilities.GetResourceString(FactionResource.Influence) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingOperationsTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.MonthlyIncome", new object[] { TIUtilities.GetResourceString(FactionResource.Operations) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingResearchTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.MonthlyIncome", new object[] { TIUtilities.GetResourceString(FactionResource.Research) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingBoostTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.MonthlyIncome", new object[] { TIUtilities.GetResourceString(FactionResource.Boost) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingMissionControlGrantTip.SetText("BodyText", new StringBuilder(TIUtilities.GetResourceString(FactionResource.MissionControl)).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingProjectsTip.SetText("BodyText", new StringBuilder(TIUtilities.GetResourceString(FactionResource.Projects)).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingEconomyTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Economy, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingWelfareTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Welfare, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingEnvironmentTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Environment, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingKnowledgeTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Knowledge, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingGovernmentTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Government, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingUnityTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Unity, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingMilitaryTip.SetDelegate("BodyText", () => new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Military, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Military_FoundMilitary, false) })).AppendLine(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Military_BuildArmy, false) }))
				.AppendLine(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Military_BuildNavy, false) }))
				.AppendLine(TIGlobalValuesState.CanAnyHumanNationUsePriority(PriorityType.Military_BuildSpaceDefenses) ? Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Military_BuildSpaceDefenses, false) }) : string.Empty)
				.AppendLine(Loc.T("UI.OrgTargeting.Sort"))
				.ToString());
			this.orgTargetingOppressionTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Oppression, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingFundingTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Funding, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingSpoilsTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Spoils, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingSpaceflightTip.SetDelegate("BodyText", () => new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Civilian_InitiateSpaceflightProgram, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.LaunchFacilities, false) })).AppendLine(TIGlobalValuesState.CanAnyHumanNationUsePriority(PriorityType.Military_BuildSpaceDefenses) ? Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.Military_BuildSTOSquadron, false) }) : string.Empty)
				.AppendLine(Loc.T("UI.OrgTargeting.Sort"))
				.ToString());
			this.orgTargetingMissionControlPriorityTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Priority", new object[] { TIUtilities.GetPriorityString(PriorityType.MissionControl, false) })).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingSpaceMiningTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.SpaceMiningBonus")).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingTechBonusTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.TechBonus")).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.orgTargetingMissionsTip.SetText("BodyText", new StringBuilder(Loc.T("UI.OrgTargeting.Missions")).AppendLine().AppendLine(Loc.T("UI.OrgTargeting.Sort")).ToString());
			this.CloseOrgTargetingPanel();
		}

		// Token: 0x06004C62 RID: 19554 RVA: 0x00204B77 File Offset: 0x00202D77
		public void OpenOrgTargetingPanel()
		{
			this.orgTargetingCanvas.enabled = true;
			this.orgTargetingCanvasRaycaster.enabled = true;
			this.orgMaximizeListButton.gameObject.SetActive(false);
		}

		// Token: 0x06004C63 RID: 19555 RVA: 0x00204BA2 File Offset: 0x00202DA2
		public void CloseOrgTargetingPanel()
		{
			this.orgTargetingCanvas.enabled = false;
			this.orgTargetingCanvasRaycaster.enabled = false;
			this.orgMaximizeListButton.gameObject.SetActive(false);
			this.orgListManager.gameObject.SetActive(false);
		}

		// Token: 0x06004C64 RID: 19556 RVA: 0x00204BE0 File Offset: 0x00202DE0
		public void SetOrgTargetPanel(IList<TIGameState> targets)
		{
			this.orgListManager.gameObject.SetActive(true);
			this.orgTargetModels.Clear();
			this.orgEntries.Clear();
			int num = 0;
			for (int i = 0; i < this.orgTargetMaxCount; i++)
			{
				OrgTargetingListItemModel orgTargetingListItemModel = new OrgTargetingListItemModel();
				TargetOrgListItem_Data targetOrgListItem_Data = new TargetOrgListItem_Data();
				if (num < targets.Count)
				{
					targetOrgListItem_Data.org = targets[num].ref_org;
					targetOrgListItem_Data.controller = this;
					targetOrgListItem_Data.missionTemplate = this.missionTemplate;
					targetOrgListItem_Data.validTarget = true;
					targetOrgListItem_Data.showInList = true;
					targetOrgListItem_Data.SetTargetOrgData(targets[num].ref_org, this.myCouncilor, this.missionTemplate, true, this);
					orgTargetingListItemModel.targetOrgListItemData = targetOrgListItem_Data;
					this.orgTargetModels.Add(orgTargetingListItemModel);
				}
				num++;
			}
			this.orgTargetingListAdapter.SetItems(this.orgTargetModels);
		}

		// Token: 0x06004C65 RID: 19557 RVA: 0x00204CBD File Offset: 0x00202EBD
		public void OnMinimizeOrgTargetingPanel()
		{
			this.orgTargetingCanvas.enabled = false;
			this.orgTargetingCanvasRaycaster.enabled = false;
			this.orgMaximizeListButton.gameObject.SetActive(true);
		}

		// Token: 0x06004C66 RID: 19558 RVA: 0x00204CE8 File Offset: 0x00202EE8
		public void OnMaximizeOrgTargetingPanel()
		{
			this.orgTargetingCanvas.enabled = true;
			this.orgTargetingCanvasRaycaster.enabled = true;
			this.orgMaximizeListButton.gameObject.SetActive(false);
		}

		// Token: 0x06004C67 RID: 19559 RVA: 0x00204D13 File Offset: 0x00202F13
		public void OnConfirmOrgTarget()
		{
			this.orgTargetingCanvas.enabled = false;
			this.orgMaximizeListButton.gameObject.SetActive(false);
		}

		// Token: 0x06004C68 RID: 19560 RVA: 0x00204D34 File Offset: 0x00202F34
		public void SortOrgTargetTable(int sortTarget)
		{
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_Acknowledge", false, false);
			switch (sortTarget)
			{
			case 0:
				this.orgTargetModels = this.orgTargetModels.OrderByDescending<OrgTargetingListItemModel, float>((OrgTargetingListItemModel x) => x.targetOrgListItemData.toHitValue).ToList<OrgTargetingListItemModel>();
				break;
			case 1:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby this.myCouncilor.CanAddExternalOrgValidatedForFaction(x.targetOrgListItemData.org) descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 2:
				this.orgTargetModels = this.orgTargetModels.OrderByDescending<OrgTargetingListItemModel, string>((OrgTargetingListItemModel x) => x.targetOrgListItemData.org.factionOrbit.displayName).ThenByDescending<OrgTargetingListItemModel, string>(delegate(OrgTargetingListItemModel x)
				{
					TICouncilorState assignedCouncilor = x.targetOrgListItemData.org.assignedCouncilor;
					if (assignedCouncilor == null)
					{
						return null;
					}
					return assignedCouncilor.familyName;
				}).ThenByDescending<OrgTargetingListItemModel, int>((OrgTargetingListItemModel x) => x.targetOrgListItemData.org.tier)
					.ThenByDescending<OrgTargetingListItemModel, float>((OrgTargetingListItemModel x) => x.targetOrgListItemData.toHitValue)
					.ToList<OrgTargetingListItemModel>();
				break;
			case 4:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName
					select x).ThenByDescending<OrgTargetingListItemModel, string>(delegate(OrgTargetingListItemModel x)
				{
					TICouncilorState assignedCouncilor2 = x.targetOrgListItemData.org.assignedCouncilor;
					if (assignedCouncilor2 == null)
					{
						return null;
					}
					return assignedCouncilor2.familyName;
				}).ThenByDescending<OrgTargetingListItemModel, float>((OrgTargetingListItemModel x) => x.targetOrgListItemData.toHitValue).ToList<OrgTargetingListItemModel>();
				break;
			case 5:
				this.orgTargetModels = this.orgTargetModels.OrderBy<OrgTargetingListItemModel, string>((OrgTargetingListItemModel x) => x.targetOrgListItemData.org.displayName).ToList<OrgTargetingListItemModel>();
				break;
			case 6:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.persuasion descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 7:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.investigation descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 8:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.espionage descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 9:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.command descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 10:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.administration descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 11:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.science descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 12:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.security descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 13:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.incomeMoney_month descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 14:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.incomeInfluence_month descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 15:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.incomeOps_month descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 16:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.incomeResearch_month descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 17:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.incomeBoost_month descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 18:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.incomeMissionControl descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 19:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.projectCapacityGranted descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 20:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.economyBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 21:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.welfareBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 22:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.environmentBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 23:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.knowledgeBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 24:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.governmentBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 25:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.unityBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 26:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.militaryBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 27:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.oppressionBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 28:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.spaceDevBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 29:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.spoilsBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 30:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.spaceflightBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 31:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.MCBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 32:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.miningBonus descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			case 33:
				this.orgTargetModels = this.orgTargetModels.OrderByDescending<OrgTargetingListItemModel, int>((OrgTargetingListItemModel x) => x.targetOrgListItemData.org.techBonuses.Length).ThenBy<OrgTargetingListItemModel, TechCategory>(delegate(OrgTargetingListItemModel x)
				{
					if (x.targetOrgListItemData.org.techBonuses.Length == 0)
					{
						return TechCategory.Xenology;
					}
					return x.targetOrgListItemData.org.techBonuses[0].category;
				}).ThenByDescending<OrgTargetingListItemModel, float>(delegate(OrgTargetingListItemModel x)
				{
					if (x.targetOrgListItemData.org.techBonuses.Length == 0)
					{
						return -1f;
					}
					return x.targetOrgListItemData.org.techBonuses[0].bonus;
				})
					.ThenByDescending<OrgTargetingListItemModel, int>((OrgTargetingListItemModel x) => x.targetOrgListItemData.org.tier)
					.ThenBy<OrgTargetingListItemModel, string>((OrgTargetingListItemModel x) => x.targetOrgListItemData.org.factionOrbit.displayName)
					.ThenByDescending<OrgTargetingListItemModel, float>((OrgTargetingListItemModel x) => x.targetOrgListItemData.toHitValue)
					.ToList<OrgTargetingListItemModel>();
				break;
			case 34:
				this.orgTargetModels = (from x in this.orgTargetModels
					orderby x.targetOrgListItemData.org.missionsGranted.Count descending, x.targetOrgListItemData.org.tier descending, x.targetOrgListItemData.org.factionOrbit.displayName, x.targetOrgListItemData.toHitValue descending
					select x).ToList<OrgTargetingListItemModel>();
				break;
			}
			this.orgTargetingListAdapter.SetItems(this.orgTargetModels);
		}

		// Token: 0x06004C69 RID: 19561 RVA: 0x0020635C File Offset: 0x0020455C
		public TICouncilorState GetNextMissionlessCouncilor(TICouncilorState councilor)
		{
			TIFactionState faction = councilor.faction;
			TICouncilorState ticouncilorState = faction.GetNextCouncilor(councilor, true);
			while (ticouncilorState != councilor)
			{
				if (!ticouncilorState.HasMission && !ticouncilorState.detained)
				{
					return ticouncilorState;
				}
				ticouncilorState = faction.GetNextCouncilor(ticouncilorState, true);
			}
			return null;
		}

		// Token: 0x06004C6A RID: 19562 RVA: 0x002063A0 File Offset: 0x002045A0
		public void OnConfirmMissionClick()
		{
			this.ShutdownTargetSelection(false);
			AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_GenericConfirm", false, false);
			this.myCouncilor.PlayMissionVoice(this.missionTemplate, TICouncilorVoiceTemplate.VoiceMissionSituation.Assigned, this.myCouncilor.OnEarth);
			TIFactionState faction = this.myCouncilor.faction;
			faction.playerControl.StartAction(new AssignCouncilorToMission(this.myCouncilor, this.missionTemplate, this.currentTarget, this.resourcesSpend, this.forceAllowMissions));
			faction.playerControl.StartAction(new SetCouncilorPermanentAssignment(this.myCouncilor, false));
			faction.playerControl.StartAction(new SetCouncilorRepeatMission(this.myCouncilor, false));
			this.SetResourceAmount(0f);
			this.activeButton = null;
			this.nextCouncilor = this.GetNextMissionlessCouncilor(this.myCouncilor);
			if (this.nextCouncilor != null && TIPlayerProfileManager.cycleNextCouncilorWhenAssigningMissions)
			{
				this.needToForceCouncilorSelection = true;
				base.Invoke("ForcePlayerNewCouncilor", 1f);
				return;
			}
			this.assignmentsArrowLeft.SetActive(true);
			this.assignmentsArrowRight.SetActive(true);
		}

		// Token: 0x06004C6B RID: 19563 RVA: 0x002064AC File Offset: 0x002046AC
		public void OnMissionConfirmHover()
		{
			if (this.confirmButton.interactable)
			{
				AudioManager.PlayOneShot("event:/SFX/UI_SFX/trig_SFX_HoverButton", false, false);
				this.missionName.SetText(Loc.T("UI.Objectives.CouncilorMissionControlsCanvas.Confirm.Name"));
			}
		}

		// Token: 0x06004C6C RID: 19564 RVA: 0x002064DC File Offset: 0x002046DC
		public void OnMissionConfirmStopHover()
		{
			if (this.confirmButton.interactable)
			{
				this.missionName.SetText(this.missionTemplate.displayName);
			}
		}

		// Token: 0x06004C6D RID: 19565 RVA: 0x00206501 File Offset: 0x00204701
		protected void ShowMissionOutome(bool active = true)
		{
			if (this.successOrFailurePanel != null)
			{
				this.successOrFailurePanel.SetActive(active);
				if (!active)
				{
					this.modifierPanesOpen = false;
					return;
				}
				this.modifierPanesOpen = true;
			}
		}

		// Token: 0x06004C6E RID: 19566 RVA: 0x0020652F File Offset: 0x0020472F
		public void ModifierToggleClicked()
		{
			AudioManager.PlayOneShot((!this.modifierPanesOpen) ? "event:/SFX/UI_SFX/trig_SFX_OpenFinder" : "event:/SFX/UI_SFX/trig_SFX_CloseFinder", false, false);
			this.modifierPanesOpen = !this.modifierPanesOpen;
		}

		// Token: 0x06004C6F RID: 19567 RVA: 0x0020655C File Offset: 0x0020475C
		public void UpdateMissionModifiers()
		{
			if (this.currentTarget == null)
			{
				this.successOrFailureValue.text = "--%";
				return;
			}
			if (!this.missionTemplate.ContestedMission)
			{
				this.successOrFailureValue.SetText("100%");
				return;
			}
			TIMissionResolution_Contested timissionResolution_Contested = this.missionTemplate.resolutionMethod as TIMissionResolution_Contested;
			if (timissionResolution_Contested != null)
			{
				List<TIMissionModifier> attackingNonZeroModifiers = timissionResolution_Contested.GetAttackingNonZeroModifiers(this.missionTemplate, this.myCouncilor, this.currentTarget, this.resourcesSpend);
				this.UpdateModifierList(attackingNonZeroModifiers, this.bonusList, false, 0f);
				this.councilorHeaderText.SetText(Loc.T("UI.MissionPhase.CouncilorScore", new object[] { timissionResolution_Contested.SumAttackingModifiers(this.missionTemplate, this.myCouncilor, this.currentTarget, this.resourcesSpend).ToString("N1") }));
				List<TIMissionModifier> defendingNonZeroModifiers = timissionResolution_Contested.GetDefendingNonZeroModifiers(this.missionTemplate, this.myCouncilor, this.currentTarget, this.resourcesSpend);
				float num = timissionResolution_Contested.SumDefendingModifiers(this.missionTemplate, this.myCouncilor, this.currentTarget, this.resourcesSpend);
				this.UpdateModifierList(defendingNonZeroModifiers, this.penaltyList, this.currentTarget.isCouncilorState && base.activePlayer.GetViewofCouncilor(this.currentTarget.ref_councilor).factionCurrent == null, num);
				if (num < 0f)
				{
					this.targetHeaderText.SetText(Loc.T("UI.MissionPhase.NegativeTargetScore", new object[] { (-1f * num).ToString("N1") }));
				}
				else
				{
					this.targetHeaderText.SetText(Loc.T("UI.MissionPhase.TargetScore", new object[] { num.ToString("N1") }));
				}
				this.successOrFailureValue.text = this.missionTemplate.resolutionMethod.GetSuccessChanceString(this.missionTemplate, this.myCouncilor, this.currentTarget, this.resourcesSpend, false, 2);
			}
		}

		// Token: 0x06004C70 RID: 19568 RVA: 0x00206758 File Offset: 0x00204958
		private void UpdateModifierList(List<TIMissionModifier> modifierList, ListManagerBase uiList, bool hidden, float total = 0f)
		{
			if (hidden)
			{
				uiList.SetListSize<ModifierListItemController>(1, false, false);
				using (IEnumerator<object> enumerator = uiList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (CouncilorMissionCanvasController.<>o__331.<>p__0 == null)
						{
							CouncilorMissionCanvasController.<>o__331.<>p__0 = CallSite<Func<CallSite, object, ModifierListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ModifierListItemController), typeof(CouncilorMissionCanvasController)));
						}
						CouncilorMissionCanvasController.<>o__331.<>p__0.Target(CouncilorMissionCanvasController.<>o__331.<>p__0, enumerator.Current).SetModifiers(Loc.T("UI.MissionPhase.Unknown"), total);
					}
					return;
				}
			}
			uiList.SetListSize<ModifierListItemController>(modifierList.Count, false, false);
			int num = 0;
			using (IEnumerator<object> enumerator = uiList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (CouncilorMissionCanvasController.<>o__331.<>p__1 == null)
					{
						CouncilorMissionCanvasController.<>o__331.<>p__1 = CallSite<Func<CallSite, object, ModifierListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(ModifierListItemController), typeof(CouncilorMissionCanvasController)));
					}
					ModifierListItemController modifierListItemController = CouncilorMissionCanvasController.<>o__331.<>p__1.Target(CouncilorMissionCanvasController.<>o__331.<>p__1, enumerator.Current);
					if (modifierListItemController != null)
					{
						modifierListItemController.Init(this);
						float modifier = modifierList[num].GetModifier(this.myCouncilor, this.currentTarget, this.resourcesSpend, this.activeButton.missionType.cost.resourceType);
						string displayName = modifierList[num++].displayName;
						modifierListItemController.SetModifiers(displayName, modifier);
					}
				}
			}
		}

		// Token: 0x06004C71 RID: 19569 RVA: 0x002068E0 File Offset: 0x00204AE0
		public void SetAutoFailText()
		{
			this.turnedEnemyCouncilorFailureText.SetText(Loc.T("UI.Councilor.TurnedSlider", new object[] { this.enemyCouncilor.autofailMissionsValue.ToPercent("P0") }));
		}

		// Token: 0x06004C72 RID: 19570 RVA: 0x00206918 File Offset: 0x00204B18
		public void OnTurnedSliderChangedValue()
		{
			if (!TIGameState.Valid(this.enemyCouncilor))
			{
				return;
			}
			base.activePlayer.playerControl.StartAction(new SetAutofailValueForTurnedCouncilorAction(this.enemyCouncilor, this.turnedEnemyCouncilorSlider.value / 100f));
			this.SetAutoFailText();
		}

		// Token: 0x06004C73 RID: 19571 RVA: 0x00206965 File Offset: 0x00204B65
		private void HideTutorials()
		{
			this.CouncilorMissionCanvasUITutorial.HideTutorial();
			this.SelectCouncilorTutorialController.HideTutorial();
		}

		// Token: 0x06004C74 RID: 19572 RVA: 0x00206980 File Offset: 0x00204B80
		private void UpdateCouncilList()
		{
			TIFactionState[] allGameStates = GameStateManager.GetAllGameStates<TIFactionState>(true);
			int num = allGameStates.Length;
			this.AdjustListLength(num, this.councilProgressContent, this.councilProgressListItemPrefab);
			for (int i = 0; i < num; i++)
			{
				this.councilProgressContent.GetChild(i).GetComponent<ProgressListItemController>().UpdateData(allGameStates[i]);
			}
		}

		// Token: 0x06004C75 RID: 19573 RVA: 0x002069D0 File Offset: 0x00204BD0
		private void AdjustListLength(int desiredLength, Transform listTransform, GameObject prefab)
		{
			int childCount = listTransform.childCount;
			if (desiredLength > childCount)
			{
				for (int i = childCount; i < desiredLength; i++)
				{
					global::UnityEngine.Object.Instantiate<GameObject>(prefab).transform.SetParent(listTransform, false);
				}
				return;
			}
			if (childCount > desiredLength)
			{
				for (int j = childCount - 1; j >= desiredLength; j--)
				{
					global::UnityEngine.Object.Destroy(listTransform.GetChild(j).gameObject);
				}
			}
		}

		// Token: 0x06004C76 RID: 19574 RVA: 0x00206A2C File Offset: 0x00204C2C
		public override void OnDestroy()
		{
			GameControl.eventManager.RemoveListener<CouncilorMapItemSelected>(new EventManager.EventDelegate<CouncilorMapItemSelected>(this.CouncilorSelected), null);
			GameControl.eventManager.RemoveListener<MissionPhaseRestart>(new EventManager.EventDelegate<MissionPhaseRestart>(this.ResetOnStart), null);
			GameControl.eventManager.RemoveListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.ResetOnStart), "CouncilorMissionUpdate");
			GameControl.eventManager.RemoveListener<TimeEventComplete>(new EventManager.EventDelegate<TimeEventComplete>(this.ResetOnComplete), "CouncilorMissionUpdate");
			GameControl.eventManager.RemoveListener<CouncilCompositionChanged>(new EventManager.EventDelegate<CouncilCompositionChanged>(this.OnCouncilCompositionChanged), null);
			GameControl.eventManager.RemoveListener<CouncilorSelectedOffMap>(new EventManager.EventDelegate<CouncilorSelectedOffMap>(this.CouncilorSelected), null);
			GameControl.eventManager.RemoveListener<FactionFinalizesMissions>(new EventManager.EventDelegate<FactionFinalizesMissions>(this.OnFactionFinalizesMissions), null);
			GameControl.eventManager.RemoveListener<SpaceBodySelectedEvent>(new EventManager.EventDelegate<SpaceBodySelectedEvent>(this.OnNaturalSpaceObjectSelected), null);
			GameControl.eventManager.RemoveListener<LagrangePointSelectedEvent>(new EventManager.EventDelegate<LagrangePointSelectedEvent>(this.OnNaturalSpaceObjectSelected), null);
			GameControl.eventManager.RemoveListener<MissionTargettedEvent>(new EventManager.EventDelegate<MissionTargettedEvent>(this.OnNewMissionTarget), null);
			this.RemoveEnemyCouncilorListeners();
			this.RemoveMyCouncilorListeners();
			base.OnDestroy();
		}

		// Token: 0x06004C7B RID: 19579 RVA: 0x00206B88 File Offset: 0x00204D88
		[CompilerGenerated]
		private void <UpdateEnemyCouncilorPanel>g__SetTraitList|232_1(bool moreDeets, ref CouncilorMissionCanvasController.<>c__DisplayClass232_0 A_2)
		{
			List<TITraitTemplate> traits = A_2.enemyCouncilorView.traits;
			if (traits.Count > 0)
			{
				if (this.enemyCouncilor.isHuman)
				{
					this.traitsTabText.SetText(Loc.T("UI.Councilor.Bio"));
					this.enemyCouncilorTraitsList.SetListSize<TraitsListItemController>(traits.Count, false, false);
					int num = 0;
					using (IEnumerator<object> enumerator = this.enemyCouncilorTraitsList.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (CouncilorMissionCanvasController.<>o__232.<>p__0 == null)
							{
								CouncilorMissionCanvasController.<>o__232.<>p__0 = CallSite<Func<CallSite, object, TraitsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TraitsListItemController), typeof(CouncilorMissionCanvasController)));
							}
							CouncilorMissionCanvasController.<>o__232.<>p__0.Target(CouncilorMissionCanvasController.<>o__232.<>p__0, enumerator.Current).UpdateListItem(traits[num++], 0, this.enemyCouncilorTraitsList.size == 1);
						}
						goto IL_018D;
					}
				}
				this.traitsTabText.SetText(Loc.T("UI.Councilor.Traits"));
				this.enemyCouncilorTraitsList.SetListSize<TraitsListItemController>(traits.Count, false, false);
				int num2 = 0;
				using (IEnumerator<object> enumerator = this.enemyCouncilorTraitsList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (CouncilorMissionCanvasController.<>o__232.<>p__1 == null)
						{
							CouncilorMissionCanvasController.<>o__232.<>p__1 = CallSite<Func<CallSite, object, TraitsListItemController>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(TraitsListItemController), typeof(CouncilorMissionCanvasController)));
						}
						CouncilorMissionCanvasController.<>o__232.<>p__1.Target(CouncilorMissionCanvasController.<>o__232.<>p__1, enumerator.Current).UpdateListItem(traits[num2++], 0, this.enemyCouncilorTraitsList.size == 1);
					}
				}
				IL_018D:
				if (moreDeets)
				{
					this.traitsTabController.SetSize(39f, 75f, 24f, traits.Count);
				}
				else
				{
					this.enemyCouncilorHometownObject.SetActive(false);
					this.enemyCouncilorAgeObject.SetActive(false);
					this.traitsTabController.SetSize(25f, 25f, 24f, traits.Count);
				}
				this.enemyCouncilorTraitsButton.SetActive(true);
				A_2.activateDataPanel = true;
			}
			else
			{
				this.enemyCouncilorTraitsButton.SetActive(false);
			}
			if (traits.Count == 0 && this.enemyCouncilorTabManager.activeTab == this.traitsTabController)
			{
				this.enemyCouncilorTabManager.ClearActiveTab();
			}
		}

		// Token: 0x04002DDF RID: 11743
		[Header("My Councilor Info")]
		public Canvas myCouncilorPanel;

		// Token: 0x04002DE0 RID: 11744
		public GraphicRaycaster myCouncilorPanelGraphicRaycaster;

		// Token: 0x04002DE1 RID: 11745
		public TMP_Text myCouncilorHeader;

		// Token: 0x04002DE2 RID: 11746
		public TMP_Text councilorName;

		// Token: 0x04002DE3 RID: 11747
		public TMP_Text councilorCurrentMission;

		// Token: 0x04002DE4 RID: 11748
		public TMP_Text councilorType;

		// Token: 0x04002DE5 RID: 11749
		public Image councilorBackgroundImage;

		// Token: 0x04002DE6 RID: 11750
		public VideoPlayer myCouncilorVideo;

		// Token: 0x04002DE7 RID: 11751
		public Image myCouncilorStillImage;

		// Token: 0x04002DE8 RID: 11752
		public Image factionIcon;

		// Token: 0x04002DE9 RID: 11753
		public TMP_Text per;

		// Token: 0x04002DEA RID: 11754
		public TMP_Text inv;

		// Token: 0x04002DEB RID: 11755
		public TMP_Text esp;

		// Token: 0x04002DEC RID: 11756
		public TMP_Text cmd;

		// Token: 0x04002DED RID: 11757
		public TMP_Text adm;

		// Token: 0x04002DEE RID: 11758
		public TMP_Text sci;

		// Token: 0x04002DEF RID: 11759
		public TMP_Text sec;

		// Token: 0x04002DF0 RID: 11760
		public TMP_Text loy;

		// Token: 0x04002DF1 RID: 11761
		public TMP_Text perTitle;

		// Token: 0x04002DF2 RID: 11762
		public TMP_Text invTitle;

		// Token: 0x04002DF3 RID: 11763
		public TMP_Text espTitle;

		// Token: 0x04002DF4 RID: 11764
		public TMP_Text cmdTitle;

		// Token: 0x04002DF5 RID: 11765
		public TMP_Text admTitle;

		// Token: 0x04002DF6 RID: 11766
		public TMP_Text sciTitle;

		// Token: 0x04002DF7 RID: 11767
		public TMP_Text secTitle;

		// Token: 0x04002DF8 RID: 11768
		public TMP_Text loyTitle;

		// Token: 0x04002DF9 RID: 11769
		public TooltipTrigger myLoyaltyTip;

		// Token: 0x04002DFA RID: 11770
		public Image statusIcon;

		// Token: 0x04002DFB RID: 11771
		public TMP_Text statusText;

		// Token: 0x04002DFC RID: 11772
		public TooltipTrigger statusIconTooltip;

		// Token: 0x04002DFD RID: 11773
		public TooltipTrigger statusTextTooltip;

		// Token: 0x04002DFE RID: 11774
		private Vector3 myCouncilorBackgroundImageInitialPosition;

		// Token: 0x04002DFF RID: 11775
		private bool myCouncilorDataDirty;

		// Token: 0x04002E00 RID: 11776
		public GameObject trackingMePanel;

		// Token: 0x04002E01 RID: 11777
		public ListManagerBase trackingMeList;

		// Token: 0x04002E02 RID: 11778
		public TooltipTrigger trackingMeTip;

		// Token: 0x04002E03 RID: 11779
		public TMP_Text councilorXPText;

		// Token: 0x04002E04 RID: 11780
		public TMP_Text automateButtonText;

		// Token: 0x04002E05 RID: 11781
		public TooltipTrigger automateTooltip;

		// Token: 0x04002E06 RID: 11782
		[Header("Mission List")]
		public GameObject actionsPanel;

		// Token: 0x04002E07 RID: 11783
		public ListManagerBase actionList;

		// Token: 0x04002E08 RID: 11784
		[Header("Mission Info")]
		public GameObject missionInfoPanel;

		// Token: 0x04002E09 RID: 11785
		public TMP_Text missionDisplayName;

		// Token: 0x04002E0A RID: 11786
		public TMP_Text missionDescription;

		// Token: 0x04002E0B RID: 11787
		public GameObject namePanel;

		// Token: 0x04002E0C RID: 11788
		public PipListItemController[] clockPips;

		// Token: 0x04002E0D RID: 11789
		[Header("Mission Options")]
		public GameObject actionOptionsPanel;

		// Token: 0x04002E0E RID: 11790
		private Color originalTargetingColor;

		// Token: 0x04002E0F RID: 11791
		public Color cancelTargettingColor;

		// Token: 0x04002E10 RID: 11792
		public TMP_Text missionName;

		// Token: 0x04002E11 RID: 11793
		public Button confirmButton;

		// Token: 0x04002E12 RID: 11794
		public GameObject missionArrowLeft;

		// Token: 0x04002E13 RID: 11795
		public GameObject missionArrowRight;

		// Token: 0x04002E14 RID: 11796
		private Transform costPanel;

		// Token: 0x04002E15 RID: 11797
		public TMP_Text resourcesType;

		// Token: 0x04002E16 RID: 11798
		public Slider resourcesSlider;

		// Token: 0x04002E17 RID: 11799
		public TMP_Text resourceValue;

		// Token: 0x04002E18 RID: 11800
		public TMP_Text fixedResourcesType;

		// Token: 0x04002E19 RID: 11801
		public GameObject resourcesSliderObject;

		// Token: 0x04002E1A RID: 11802
		public TMP_Dropdown targetDropdown;

		// Token: 0x04002E1B RID: 11803
		[Header("Mission Chance")]
		public GameObject successOrFailurePanel;

		// Token: 0x04002E1C RID: 11804
		public TMP_Text successOrFailureText;

		// Token: 0x04002E1D RID: 11805
		public TMP_Text successOrFailureValue;

		// Token: 0x04002E1E RID: 11806
		public ListManagerBase bonusList;

		// Token: 0x04002E1F RID: 11807
		public ListManagerBase penaltyList;

		// Token: 0x04002E20 RID: 11808
		public TMP_Text councilorHeaderText;

		// Token: 0x04002E21 RID: 11809
		public TMP_Text targetHeaderText;

		// Token: 0x04002E22 RID: 11810
		private CouncilorMissionButtonController activeButton;

		// Token: 0x04002E23 RID: 11811
		private TICouncilorState myCouncilor;

		// Token: 0x04002E25 RID: 11813
		private TICouncilorState nextCouncilor;

		// Token: 0x04002E26 RID: 11814
		private TIMissionTargeting currentTargeting;

		// Token: 0x04002E27 RID: 11815
		private TIGameState currentTarget;

		// Token: 0x04002E28 RID: 11816
		private float resourcesSpend;

		// Token: 0x04002E29 RID: 11817
		[Header("Enemy Councilor Info")]
		public Canvas enemyCouncilorInfoPanel;

		// Token: 0x04002E2A RID: 11818
		public GraphicRaycaster enemyCouncilorGraphicRaycaster;

		// Token: 0x04002E2B RID: 11819
		public TMP_Text enemyCouncilorHeader;

		// Token: 0x04002E2C RID: 11820
		public TMP_Text enemyCouncilorName;

		// Token: 0x04002E2D RID: 11821
		public TMP_Text enemyCouncilorCurrentMission;

		// Token: 0x04002E2E RID: 11822
		public TMP_Text enemyCouncilorType;

		// Token: 0x04002E2F RID: 11823
		public Image enemyCouncilorBackgroundImage;

		// Token: 0x04002E30 RID: 11824
		public VideoPlayer enemyCouncilorVideo;

		// Token: 0x04002E31 RID: 11825
		public Image enemyCouncilorStillImage;

		// Token: 0x04002E32 RID: 11826
		public Image enemyFactionIcon;

		// Token: 0x04002E33 RID: 11827
		public TMP_Text enemyPer;

		// Token: 0x04002E34 RID: 11828
		public TMP_Text enemyInv;

		// Token: 0x04002E35 RID: 11829
		public TMP_Text enemyEsp;

		// Token: 0x04002E36 RID: 11830
		public TMP_Text enemyCmd;

		// Token: 0x04002E37 RID: 11831
		public TMP_Text enemyAdm;

		// Token: 0x04002E38 RID: 11832
		public TMP_Text enemySci;

		// Token: 0x04002E39 RID: 11833
		public TMP_Text enemySec;

		// Token: 0x04002E3A RID: 11834
		public TMP_Text enemyLoy;

		// Token: 0x04002E3B RID: 11835
		public TMP_Text enemyPerTitle;

		// Token: 0x04002E3C RID: 11836
		public TMP_Text enemyInvTitle;

		// Token: 0x04002E3D RID: 11837
		public TMP_Text enemyEspTitle;

		// Token: 0x04002E3E RID: 11838
		public TMP_Text enemyCmdTitle;

		// Token: 0x04002E3F RID: 11839
		public TMP_Text enemyAdmTitle;

		// Token: 0x04002E40 RID: 11840
		public TMP_Text enemySciTitle;

		// Token: 0x04002E41 RID: 11841
		public TMP_Text enemySecTitle;

		// Token: 0x04002E42 RID: 11842
		public TMP_Text enemyLoyTitle;

		// Token: 0x04002E43 RID: 11843
		public GameObject enemyCouncilorHometownObject;

		// Token: 0x04002E44 RID: 11844
		public TMP_Text enemyCouncilorHometown;

		// Token: 0x04002E45 RID: 11845
		public GameObject enemyCouncilorAgeObject;

		// Token: 0x04002E46 RID: 11846
		public TMP_Text enemyCouncilorAge;

		// Token: 0x04002E47 RID: 11847
		public GameObject enemyCouncilorTraitsListHeader;

		// Token: 0x04002E48 RID: 11848
		public TMP_Text enemyCouncilorTraitsHeader;

		// Token: 0x04002E49 RID: 11849
		public TooltipTrigger enemyLoyaltyTip;

		// Token: 0x04002E4A RID: 11850
		public Image enemyCouncilorStatusIcon;

		// Token: 0x04002E4B RID: 11851
		public TMP_Text enemyCouncilorStatusText;

		// Token: 0x04002E4C RID: 11852
		public TooltipTrigger enemyCouncilorIconStatusTooltip;

		// Token: 0x04002E4D RID: 11853
		public TooltipTrigger enemyCouncilorTextStatusTooltip;

		// Token: 0x04002E4E RID: 11854
		public GameObject turnedEnemyCouncilorFailurePanel;

		// Token: 0x04002E4F RID: 11855
		public TMP_Text turnedEnemyCouncilorFailureText;

		// Token: 0x04002E50 RID: 11856
		public Slider turnedEnemyCouncilorSlider;

		// Token: 0x04002E51 RID: 11857
		private Vector3 enemyCouncilorBackgroundImageInitialPosition;

		// Token: 0x04002E52 RID: 11858
		private bool enemyCouncilorDataDirty;

		// Token: 0x04002E53 RID: 11859
		private Animator _modifierAnimator;

		// Token: 0x04002E54 RID: 11860
		public GameObject enemyCouncilorDataPanel;

		// Token: 0x04002E55 RID: 11861
		public GameObject enemyCouncilorMissionsButton;

		// Token: 0x04002E56 RID: 11862
		public GameObject enemyCouncilorOrgsButton;

		// Token: 0x04002E57 RID: 11863
		public GameObject enemyCouncilorTraitsButton;

		// Token: 0x04002E58 RID: 11864
		public ListManagerBase enemyCouncilorTraitsList;

		// Token: 0x04002E59 RID: 11865
		public ListManagerBase enemyCouncilorOrgsList;

		// Token: 0x04002E5A RID: 11866
		public ListManagerBase enemyCouncilorMissionsList;

		// Token: 0x04002E5B RID: 11867
		public TabbedPaneManager enemyCouncilorTabManager;

		// Token: 0x04002E5C RID: 11868
		public TabbedPaneController traitsTabController;

		// Token: 0x04002E5D RID: 11869
		public TabbedPaneController orgsTabController;

		// Token: 0x04002E5E RID: 11870
		public TabbedPaneController missionsTabController;

		// Token: 0x04002E5F RID: 11871
		public TMP_Text traitsTabText;

		// Token: 0x04002E60 RID: 11872
		public TMP_Text orgsTabText;

		// Token: 0x04002E61 RID: 11873
		public TMP_Text missionsTabText;

		// Token: 0x04002E62 RID: 11874
		[Header("Assignments")]
		public Canvas missionPhaseControlsCanvas;

		// Token: 0x04002E63 RID: 11875
		public Button confirmAssignmentsButton;

		// Token: 0x04002E64 RID: 11876
		public GameObject councilProgressListItemPrefab;

		// Token: 0x04002E65 RID: 11877
		public GameObject councilStatusPanel;

		// Token: 0x04002E66 RID: 11878
		public Transform councilProgressContent;

		// Token: 0x04002E67 RID: 11879
		public TMP_Text confirmAssignmentsText;

		// Token: 0x04002E68 RID: 11880
		public GameObject unassignedWarningPanel;

		// Token: 0x04002E69 RID: 11881
		public TMP_Text unassignedWarningHeader;

		// Token: 0x04002E6A RID: 11882
		public TMP_Text unassignedWarningPrompt;

		// Token: 0x04002E6B RID: 11883
		public TMP_Text unassignedWarningConfirmButton;

		// Token: 0x04002E6C RID: 11884
		public TMP_Text unassignedWarningDeclineButton;

		// Token: 0x04002E6D RID: 11885
		private bool showCouncilList;

		// Token: 0x04002E6E RID: 11886
		private int AIPlayerCount;

		// Token: 0x04002E6F RID: 11887
		public GameObject assignmentsArrowLeft;

		// Token: 0x04002E70 RID: 11888
		public GameObject assignmentsArrowRight;

		// Token: 0x04002E71 RID: 11889
		[Header("Abort Mission UI")]
		public GameObject abortButtonGameObject;

		// Token: 0x04002E72 RID: 11890
		public TMP_Text abortButtonText;

		// Token: 0x04002E73 RID: 11891
		public GameObject abortConfirmUI;

		// Token: 0x04002E74 RID: 11892
		public TMP_Text abortWarningHeader;

		// Token: 0x04002E75 RID: 11893
		public TMP_Text abortWarningBody;

		// Token: 0x04002E76 RID: 11894
		public TMP_Text abortConfirmButtonText;

		// Token: 0x04002E77 RID: 11895
		public TMP_Text abortCancelButtonText;

		// Token: 0x04002E78 RID: 11896
		[Header("Tutorials")]
		public UITutorialController CouncilorMissionCanvasUITutorial;

		// Token: 0x04002E79 RID: 11897
		public UITutorialController SelectCouncilorTutorialController;

		// Token: 0x04002E7A RID: 11898
		public float confirmFlashOnTime;

		// Token: 0x04002E7B RID: 11899
		public float confirmFlashOffTime;

		// Token: 0x04002E7C RID: 11900
		private float _confirmAssignmentsNextFlashTime;

		// Token: 0x04002E7D RID: 11901
		private bool _isConfirmAssignmentsHovered;

		// Token: 0x04002E7E RID: 11902
		private bool _isConfirmAssignmentsFlashOn;

		// Token: 0x04002E7F RID: 11903
		private bool needToForceCouncilorSelection;

		// Token: 0x04002E80 RID: 11904
		[Header("Debug")]
		public bool forceAllowMissions;

		// Token: 0x04002E81 RID: 11905
		private bool clearingMyCouncilorVideo;

		// Token: 0x04002E82 RID: 11906
		private const int maxMissionsWidth = 22;

		// Token: 0x04002E83 RID: 11907
		private Dictionary<int, TIGameState> targetOptionData;

		// Token: 0x04002E84 RID: 11908
		private Dictionary<TIGameState, int> reverseTargetOptionData;

		// Token: 0x04002E85 RID: 11909
		[Header("Org Targeting Panel")]
		public Canvas orgTargetingCanvas;

		// Token: 0x04002E86 RID: 11910
		public GraphicRaycaster orgTargetingCanvasRaycaster;

		// Token: 0x04002E87 RID: 11911
		public Button orgMaximizeListButton;

		// Token: 0x04002E88 RID: 11912
		public ListManagerBase orgListManager;

		// Token: 0x04002E89 RID: 11913
		public List<OrgTargetingListItemModel> orgTargetModels = new List<OrgTargetingListItemModel>();

		// Token: 0x04002E8A RID: 11914
		public OrgTargetingListAdapter orgTargetingListAdapter;

		// Token: 0x04002E8B RID: 11915
		public TMP_Text orgListHeader;

		// Token: 0x04002E8C RID: 11916
		public TMP_Text orgToHitColumnHeader;

		// Token: 0x04002E8D RID: 11917
		public TMP_Text orgNameColumnHeader;

		// Token: 0x04002E8E RID: 11918
		public TMP_Text orgTechColumnHeader;

		// Token: 0x04002E8F RID: 11919
		public TooltipTrigger orgTargetingToHitTip;

		// Token: 0x04002E90 RID: 11920
		public TooltipTrigger orgTargetingCouncilorCantGainTip;

		// Token: 0x04002E91 RID: 11921
		public TooltipTrigger orgTargetingCouncilorTip;

		// Token: 0x04002E92 RID: 11922
		public TooltipTrigger orgTargetingTierTip;

		// Token: 0x04002E93 RID: 11923
		public TooltipTrigger orgTargetingOrgNameTip;

		// Token: 0x04002E94 RID: 11924
		public TooltipTrigger orgTargetingPersuasionTip;

		// Token: 0x04002E95 RID: 11925
		public TooltipTrigger orgTargetingInvestigationTip;

		// Token: 0x04002E96 RID: 11926
		public TooltipTrigger orgTargetingEspionageTip;

		// Token: 0x04002E97 RID: 11927
		public TooltipTrigger orgTargetingCommandTip;

		// Token: 0x04002E98 RID: 11928
		public TooltipTrigger orgTargetingAdministrationTip;

		// Token: 0x04002E99 RID: 11929
		public TooltipTrigger orgTargetingScienceTip;

		// Token: 0x04002E9A RID: 11930
		public TooltipTrigger orgTargetingSecurityTip;

		// Token: 0x04002E9B RID: 11931
		public TooltipTrigger orgTargetingMoneyTip;

		// Token: 0x04002E9C RID: 11932
		public TooltipTrigger orgTargetingInfluenceTip;

		// Token: 0x04002E9D RID: 11933
		public TooltipTrigger orgTargetingOperationsTip;

		// Token: 0x04002E9E RID: 11934
		public TooltipTrigger orgTargetingResearchTip;

		// Token: 0x04002E9F RID: 11935
		public TooltipTrigger orgTargetingBoostTip;

		// Token: 0x04002EA0 RID: 11936
		public TooltipTrigger orgTargetingMissionControlGrantTip;

		// Token: 0x04002EA1 RID: 11937
		public TooltipTrigger orgTargetingProjectsTip;

		// Token: 0x04002EA2 RID: 11938
		public TooltipTrigger orgTargetingEconomyTip;

		// Token: 0x04002EA3 RID: 11939
		public TooltipTrigger orgTargetingWelfareTip;

		// Token: 0x04002EA4 RID: 11940
		public TooltipTrigger orgTargetingEnvironmentTip;

		// Token: 0x04002EA5 RID: 11941
		public TooltipTrigger orgTargetingKnowledgeTip;

		// Token: 0x04002EA6 RID: 11942
		public TooltipTrigger orgTargetingGovernmentTip;

		// Token: 0x04002EA7 RID: 11943
		public TooltipTrigger orgTargetingUnityTip;

		// Token: 0x04002EA8 RID: 11944
		public TooltipTrigger orgTargetingMilitaryTip;

		// Token: 0x04002EA9 RID: 11945
		public TooltipTrigger orgTargetingOppressionTip;

		// Token: 0x04002EAA RID: 11946
		public TooltipTrigger orgTargetingFundingTip;

		// Token: 0x04002EAB RID: 11947
		public TooltipTrigger orgTargetingSpoilsTip;

		// Token: 0x04002EAC RID: 11948
		public TooltipTrigger orgTargetingSpaceflightTip;

		// Token: 0x04002EAD RID: 11949
		public TooltipTrigger orgTargetingMissionControlPriorityTip;

		// Token: 0x04002EAE RID: 11950
		public TooltipTrigger orgTargetingSpaceMiningTip;

		// Token: 0x04002EAF RID: 11951
		public TooltipTrigger orgTargetingTechBonusTip;

		// Token: 0x04002EB0 RID: 11952
		public TooltipTrigger orgTargetingMissionsTip;

		// Token: 0x04002EB1 RID: 11953
		private Dictionary<TIOrgState, TargetOrgListItemController> orgEntries = new Dictionary<TIOrgState, TargetOrgListItemController>();

		// Token: 0x04002EB2 RID: 11954
		private bool orgSortAscending;

		// Token: 0x04002EB3 RID: 11955
		private int orgTargetMaxCount;

		// Token: 0x02001038 RID: 4152
		private enum OrgSortColumn
		{
			// Token: 0x04006142 RID: 24898
			ToHit,
			// Token: 0x04006143 RID: 24899
			CouncilorCantGain,
			// Token: 0x04006144 RID: 24900
			Councilor,
			// Token: 0x04006145 RID: 24901
			Faction,
			// Token: 0x04006146 RID: 24902
			Tier,
			// Token: 0x04006147 RID: 24903
			OrgName,
			// Token: 0x04006148 RID: 24904
			Persuasion,
			// Token: 0x04006149 RID: 24905
			Investigation,
			// Token: 0x0400614A RID: 24906
			Espionage,
			// Token: 0x0400614B RID: 24907
			Command,
			// Token: 0x0400614C RID: 24908
			Administration,
			// Token: 0x0400614D RID: 24909
			Science,
			// Token: 0x0400614E RID: 24910
			Security,
			// Token: 0x0400614F RID: 24911
			Money,
			// Token: 0x04006150 RID: 24912
			Influence,
			// Token: 0x04006151 RID: 24913
			Operations,
			// Token: 0x04006152 RID: 24914
			Research,
			// Token: 0x04006153 RID: 24915
			Boost,
			// Token: 0x04006154 RID: 24916
			MissionControlGrant,
			// Token: 0x04006155 RID: 24917
			Projects,
			// Token: 0x04006156 RID: 24918
			Economy,
			// Token: 0x04006157 RID: 24919
			Welfare,
			// Token: 0x04006158 RID: 24920
			Environment,
			// Token: 0x04006159 RID: 24921
			Knowledge,
			// Token: 0x0400615A RID: 24922
			Government,
			// Token: 0x0400615B RID: 24923
			Unity,
			// Token: 0x0400615C RID: 24924
			Military,
			// Token: 0x0400615D RID: 24925
			Oppression,
			// Token: 0x0400615E RID: 24926
			Funding,
			// Token: 0x0400615F RID: 24927
			Spoils,
			// Token: 0x04006160 RID: 24928
			Spaceflight,
			// Token: 0x04006161 RID: 24929
			MissionControlPriority,
			// Token: 0x04006162 RID: 24930
			SpaceMining,
			// Token: 0x04006163 RID: 24931
			TechBonus,
			// Token: 0x04006164 RID: 24932
			Missions
		}
	}
}
