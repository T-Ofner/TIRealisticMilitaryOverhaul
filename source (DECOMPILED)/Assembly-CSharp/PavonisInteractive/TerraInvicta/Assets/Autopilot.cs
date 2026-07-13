using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.SpaceCombat.UI;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Systems.UI;
using Unity.Entities;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.Assets
{
	// Token: 0x020009B8 RID: 2488
	public class Autopilot : MonoBehaviour
	{
		// Token: 0x06005D97 RID: 23959 RVA: 0x002C0196 File Offset: 0x002BE396
		public static void Pause()
		{
			if (!(Autopilot.Singleton == null))
			{
				Autopilot.Singleton.Activated = false;
				return;
			}
			GameTimeManager existingManager = World.Active.GetExistingManager<GameTimeManager>();
			if (existingManager == null)
			{
				return;
			}
			existingManager.Pause();
		}

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x06005D98 RID: 23960 RVA: 0x002C01C5 File Offset: 0x002BE3C5
		// (set) Token: 0x06005D99 RID: 23961 RVA: 0x002C01D0 File Offset: 0x002BE3D0
		public bool Activated
		{
			get
			{
				return this.activated;
			}
			set
			{
				if (this.activated == value)
				{
					return;
				}
				this.activated = value;
				if (this.activated)
				{
					TIFactionState activePlayer = GameControl.control.activePlayer;
					for (int i = 0; i < 3; i++)
					{
						activePlayer.SetResearchPriority(i, 1);
						activePlayer.SetResearchPriority(i + 3, 0);
					}
					return;
				}
				GameTimeManager gameTimeManager = this.gameTimeManager;
				if (gameTimeManager == null)
				{
					return;
				}
				gameTimeManager.Pause();
			}
		}

		// Token: 0x06005D9A RID: 23962 RVA: 0x002C0230 File Offset: 0x002BE430
		private void Start()
		{
			Autopilot.Singleton = this;
			this.gameTimeManager = World.Active.GetExistingManager<GameTimeManager>();
			this.CanvasManager = World.Active.GetExistingManager<CanvasManager>();
			this.notificationScreenController = this.CanvasManager.Notifications.GameObject.GetComponent<NotificationScreenController>();
			this.councilorMissionCanvasController = GameControl.control._canvasStack.CouncilorMissionController.GameObject.GetComponent<CouncilorMissionCanvasController>();
			this.researchScreenController = this.CanvasManager.GetInfoScreen<ResearchScreenController>();
			this.precombatController = this.CanvasManager.PrecombatControllerCanvas as PrecombatController;
			GameControl.eventManager.AddListener<MissionPhaseStart>(new EventManager.EventDelegate<MissionPhaseStart>(this.OnStartMissionPhase), null, null, false, false);
			Application.logMessageReceived += this.LogCallback;
		}

		// Token: 0x06005D9B RID: 23963 RVA: 0x002C02F0 File Offset: 0x002BE4F0
		private void Update()
		{
			if (!this.Activated || TIFrameCounter.FrameCount % 30 != 0 || this.CanvasManager.OptionsScreen.Visible())
			{
				return;
			}
			TIFactionState activePlayer = GameControl.control.activePlayer;
			if (this.notificationScreenController.singleAlertBox.activeInHierarchy)
			{
				while (this.IsOkayButtonClickable || this.IsCloseButtonClickable || this.IsGotoButtonClickable)
				{
					if (this.IsOkayButtonClickable)
					{
						this.notificationScreenController.OkayButtonPressed();
					}
					else if (this.IsCloseButtonClickable)
					{
						this.notificationScreenController.CloseButtonPressed();
					}
					else if (this.IsGotoButtonClickable)
					{
						this.notificationScreenController.GotoButtonPressed();
					}
				}
				Button button = this.notificationScreenController.optionButtons.FirstOrDefault<Button>(new Func<Button, bool>(this.IsButtonClickable));
				if (button != null)
				{
					int num = this.notificationScreenController.optionButtons.IndexOf(button);
					this.notificationScreenController.OnOptionButtonPressed(num);
				}
			}
			if (this.notificationScreenController.masterPolicyPanelObject.activeInHierarchy)
			{
				this.notificationScreenController.PolicySelected(new CancelOption());
				this.notificationScreenController.OnConfirmPolicy();
			}
			if (this.notificationScreenController.responsePanelObject.activeInHierarchy)
			{
				this.notificationScreenController.OnResponseDecline();
			}
			if (this.notificationScreenController.callAllyResponseObject.activeInHierarchy)
			{
				this.notificationScreenController.DeclineWarButton();
			}
			if (this.notificationScreenController.factionDiplomacyGreetingContinueButton.gameObject.activeInHierarchy)
			{
				this.notificationScreenController.OnDiplomacyGreetingContinueButton();
			}
			if (this.notificationScreenController.diplomacyController.gameObject.activeInHierarchy)
			{
				this.notificationScreenController.DiplomacyClose();
			}
			if (this.notificationScreenController.removeArmiesPromptObject.activeInHierarchy)
			{
				this.notificationScreenController.removeArmies_GoHomePressed();
			}
			if (this.IsButtonClickable(this.councilorMissionCanvasController.confirmAssignmentsButton))
			{
				this.councilorMissionCanvasController.PlayerConfirmsMissionAssignments();
			}
			for (int i = 0; i < 3; i++)
			{
				if (TIPromptQueueState.HasPromptStatic(activePlayer, GameStateManager.GlobalResearch(), null, "PromptSelectTech", i))
				{
					TITechTemplate titechTemplate = TemplateManager.Find<TITechTemplate>(TIGlobalResearchState.AvailableTechs().SelectRandomItem<TITechTemplate>().dataName, false);
					activePlayer.playerControl.StartAction(new SelectTechAction(activePlayer, i, titechTemplate));
				}
			}
			if (this.researchScreenController.Canvas.enabled)
			{
				this.researchScreenController.CloseInfoScreen(false);
			}
			if (this.precombatController.Canvas.enabled)
			{
				if (this.IsButtonClickable(this.precombatController.closeButton.GetComponentInChildren<Button>()))
				{
					this.precombatController.CloseResolveSelected();
				}
				else if (this.IsButtonClickable(this.precombatController.rejectAutoresolveButton.GetComponentInChildren<Button>()))
				{
					this.precombatController.OnAcceptAutoresolveSelected();
				}
				else if (this.IsButtonClickable(this.precombatController.postCombatCloseButton.GetComponentInChildren<Button>()))
				{
					this.precombatController.OnClosePostCombatButtonSelected();
				}
				else if (this.precombatController.combat != null)
				{
					Dictionary<TIFactionState, CombatStance> stances = this.precombatController.combat.stances;
					if (!stances.ContainsKey(activePlayer) || stances[activePlayer] == CombatStance.NotYetSet)
					{
						this.precombatController.StanceSubmit(2);
					}
					else if (this.IsButtonClickable(this.precombatController.autoResolveButton.GetComponentInChildren<Button>()))
					{
						this.precombatController.AutoresolveSelected();
					}
				}
			}
			if (this.IsButtonClickable(OperationCanvasController.Singleton.changeTrajectoryCancelButton))
			{
				OperationCanvasController.Singleton.OnCancelTrajectoryChange();
			}
			if (TIPromptQueueState.HasPromptStatic(activePlayer, activePlayer, null, "PromptDropOrgs", 0))
			{
				TIOrgState tiorgState = activePlayer.unassignedOrgs.First<TIOrgState>((TIOrgState x) => x.template.allowedOnMarket);
				activePlayer.playerControl.StartAction(new SellOrgAction(tiorgState, activePlayer, null));
			}
			if (!this.gameTimeManager.DontCapSpeed)
			{
				TIUtilities.GotoGameState(GameStateManager.Earth(), true, true, true, true, false, -1f);
			}
			if (!this.gameTimeManager.IsTimeFlowing)
			{
				this.gameTimeManager.IncreaseSpeed();
				this.gameTimeManager.DecreaseSpeed();
				this.gameTimeManager.TogglePause();
			}
			this.gameTimeManager.SetSpeed(6, false);
		}

		// Token: 0x06005D9C RID: 23964 RVA: 0x002C06EB File Offset: 0x002BE8EB
		private void LogCallback(string condition, string stackTrace, LogType type)
		{
			if (!this.Activated || type != LogType.Exception || this.IgnoreExeptions)
			{
				return;
			}
			Debug.Log("An Exception occurred. Stopping autopilot.");
			this.activated = false;
			this.gameTimeManager.Pause();
		}

		// Token: 0x06005D9D RID: 23965 RVA: 0x002C071E File Offset: 0x002BE91E
		private bool IsButtonClickable(Button button)
		{
			return button.gameObject.activeInHierarchy && button.enabled && button.interactable && button.GetComponentInParent<Canvas>().enabled;
		}

		// Token: 0x06005D9E RID: 23966 RVA: 0x002C074C File Offset: 0x002BE94C
		private void OnStartMissionPhase(MissionPhaseStart e)
		{
			if (!this.Activated)
			{
				return;
			}
			if (this.CycleIndex % this.SaveRate == 0)
			{
				string text = string.Concat(new string[]
				{
					"AP ",
					this.CycleIndex.ToString(),
					" - ",
					TITimeState.Now().ToCustomDateString(),
					" - v",
					Application.version
				});
				GameStateManager.SaveAllGameStates(TIUtilities.GetSaveFilePath(text), false);
				string text2 = "Created autopilot save named " + text;
				Log.Debug(text2, Array.Empty<object>());
				TIFactionState.LogAI(text2, false);
			}
			this.CycleIndex++;
		}

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x06005D9F RID: 23967 RVA: 0x002C07EF File Offset: 0x002BE9EF
		private bool IsOkayButtonClickable
		{
			get
			{
				return this.IsButtonClickable(this.notificationScreenController.okayButton);
			}
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x06005DA0 RID: 23968 RVA: 0x002C0802 File Offset: 0x002BEA02
		private bool IsCloseButtonClickable
		{
			get
			{
				return this.IsButtonClickable(this.notificationScreenController.closeButton);
			}
		}

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06005DA1 RID: 23969 RVA: 0x002C0815 File Offset: 0x002BEA15
		private bool IsGotoButtonClickable
		{
			get
			{
				return this.IsButtonClickable(this.notificationScreenController.gotoButton);
			}
		}

		// Token: 0x0400429D RID: 17053
		public static Autopilot Singleton;

		// Token: 0x0400429E RID: 17054
		private GameTimeManager gameTimeManager;

		// Token: 0x0400429F RID: 17055
		private CanvasManager CanvasManager;

		// Token: 0x040042A0 RID: 17056
		private NotificationScreenController notificationScreenController;

		// Token: 0x040042A1 RID: 17057
		private CouncilorMissionCanvasController councilorMissionCanvasController;

		// Token: 0x040042A2 RID: 17058
		private ResearchScreenController researchScreenController;

		// Token: 0x040042A3 RID: 17059
		private PrecombatController precombatController;

		// Token: 0x040042A4 RID: 17060
		private bool activated;

		// Token: 0x040042A5 RID: 17061
		public int CycleIndex;

		// Token: 0x040042A6 RID: 17062
		public int SaveRate = 4;

		// Token: 0x040042A7 RID: 17063
		public bool IgnoreExeptions;
	}
}
