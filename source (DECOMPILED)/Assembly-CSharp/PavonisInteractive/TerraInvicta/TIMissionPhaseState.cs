using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using FullSerializer;
using PavonisInteractive.TerraInvicta.Actions;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using PavonisInteractive.TerraInvicta.Tasks;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000758 RID: 1880
	public class TIMissionPhaseState : TIGameState
	{
		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060034A5 RID: 13477 RVA: 0x0012C507 File Offset: 0x0012A707
		// (set) Token: 0x060034A6 RID: 13478 RVA: 0x0012C50F File Offset: 0x0012A70F
		public bool phaseActive { get; private set; }

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060034A7 RID: 13479 RVA: 0x0012C518 File Offset: 0x0012A718
		// (set) Token: 0x060034A8 RID: 13480 RVA: 0x0012C51F File Offset: 0x0012A71F
		public static float phasesPerMonth { get; private set; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060034A9 RID: 13481 RVA: 0x0012C527 File Offset: 0x0012A727
		// (set) Token: 0x060034AA RID: 13482 RVA: 0x0012C52F File Offset: 0x0012A72F
		[fsIgnore]
		public int resolutionSegmentsPerPhase { get; private set; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060034AB RID: 13483 RVA: 0x0012C538 File Offset: 0x0012A738
		// (set) Token: 0x060034AC RID: 13484 RVA: 0x0012C540 File Offset: 0x0012A740
		[fsIgnore]
		public TIDateTime skipTime { get; private set; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060034AD RID: 13485 RVA: 0x0012C549 File Offset: 0x0012A749
		// (set) Token: 0x060034AE RID: 13486 RVA: 0x0012C550 File Offset: 0x0012A750
		[fsIgnore]
		public static List<TIMissionTemplate> baseHumanMissions { get; private set; }

		// Token: 0x060034AF RID: 13487 RVA: 0x0012C558 File Offset: 0x0012A758
		public override void PostGlobalGameStateCreateInit_2()
		{
			this.resolutionSegmentsPerPhase = (from x in TemplateManager.IterateByClass<TIMissionTemplate>(true)
				select x.resolutionOrder).Distinct<int>().Count<int>();
			GameControl.eventManager.AddListener<TimeEventStart>(new EventManager.EventDelegate<TimeEventStart>(this.StartNewMissionPhase), "CouncilorMissionUpdate", null, false, false);
			GameControl.eventManager.AddListener<MissionPhasePrepComplete>(new EventManager.EventDelegate<MissionPhasePrepComplete>(this.ContinueNewMissionPhase), null, null, false, false);
			this.promptQueue = GameStateManager.PromptQueue();
			TIMissionPhaseState.UpdatePerMonthTurnFrequency();
			if (this.factionsSignallingComplete == null)
			{
				this.factionsSignallingComplete = new List<TIFactionState>();
			}
			this.currentlyResolvingMissions = new List<TIMissionState>();
			TIMissionPhaseState.baseHumanMissions = (from x in TemplateManager.IterateByClass<TIMissionTemplate>(true)
				where x.baseMission
				select x).ToList<TIMissionTemplate>();
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x0012C63C File Offset: 0x0012A83C
		public override void PostVisualizerCreationInit_6()
		{
			if (this.phaseActive)
			{
				GameControl.eventManager.TriggerEvent(new MissionPhaseRestart(), null, Array.Empty<object>());
				IEnumerable<TIFactionState> enumerable = GameStateManager.AllFactions().Except<TIFactionState>(this.factionsSignallingComplete);
				if (enumerable.Any<TIFactionState>((TIFactionState x) => x.player.isAI))
				{
					foreach (TIFactionState tifactionState in enumerable)
					{
						if (tifactionState.player.isAI)
						{
							AICouncilorMissionPlanner.singleton.SetRawNationPayoffsByFaction(tifactionState, true);
						}
					}
				}
				foreach (TIFactionState tifactionState2 in enumerable)
				{
					if (tifactionState2.player.isAI && !this.factionsSignallingComplete.Contains(tifactionState2))
					{
						this.promptQueue.AddPrompt(tifactionState2, this, null, "PromptSelectCouncilorMissions", 0);
					}
				}
				this.skipTime = TITimeState.Now();
			}
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x0012C758 File Offset: 0x0012A958
		private void StartNewMissionPhase(TimeEventStart e)
		{
			this.newCampaignStart = false;
			if (this.skipTime == TITimeState.Now())
			{
				return;
			}
			if (this.phaseActive)
			{
				Log.Error("StartNewMissionPhase fired when mission phase was already active", Array.Empty<object>());
				this.phaseActive = false;
				return;
			}
			foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
			{
				if (tifactionState.player.isAI && !tifactionState.defeated)
				{
					tifactionState.preppingForMissions = true;
				}
			}
			foreach (TIFactionState tifactionState2 in GameStateManager.AllFactions())
			{
				if (tifactionState2.defeated)
				{
					this.factionsSignallingComplete.AddUnique(tifactionState2);
				}
				else
				{
					this.promptQueue.AddPrompt(tifactionState2, this, null, "PromptSelectCouncilorMissions", 0);
					TINotificationQueueState.AddCouncilorMessage((tifactionState2.councilors.Count > 0) ? tifactionState2.councilors.SelectRandomItem<TICouncilorState>() : null, CouncilorChatType.MissionPhaseHint, tifactionState2);
				}
			}
			foreach (TIFactionState tifactionState3 in GameStateManager.AllFactions())
			{
				if (tifactionState3.player.isAI && !tifactionState3.defeated)
				{
					AICouncilorMissionPlanner.singleton.MissionPhasePrepCoroutine(tifactionState3);
				}
			}
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x0012C874 File Offset: 0x0012AA74
		private void ContinueNewMissionPhase(MissionPhasePrepComplete e)
		{
			this.CancelOutstandingMissions();
			this.phaseActive = true;
			this.StartofTurnBookkeeping();
			GameControl.eventManager.TriggerEvent(new MissionPhaseStart(), null, Array.Empty<object>());
			TINotificationQueueState.LogNewCouncilorTurn();
			try
			{
				if (!TIPromptQueueState.ActivePlayerHasSaveBlockingPrompt())
				{
					if (File.Exists(StartMenuController.oldestAutoSaveFilepath) && File.Exists(StartMenuController.oldAutoSaveFilepath))
					{
						File.Delete(StartMenuController.oldestAutoSaveFilepath);
					}
					if (File.Exists(StartMenuController.oldAutoSaveFilepath))
					{
						File.Move(StartMenuController.oldAutoSaveFilepath, StartMenuController.oldestAutoSaveFilepath);
					}
					if (File.Exists(StartMenuController.autoSaveFilepath))
					{
						File.Move(StartMenuController.autoSaveFilepath, StartMenuController.oldAutoSaveFilepath);
					}
					GameStateManager.SaveAllGameStates(StartMenuController.autoSaveFilepath, false);
				}
			}
			catch (Exception ex)
			{
				Log.Error("Failed to save file to path " + StartMenuController.autoSaveFilepath + ex.Message, Array.Empty<object>());
				StringBuilder stringBuilder = new StringBuilder(ex.Message);
				if (ex.Message.Contains("Win32 IO returned 112"))
				{
					stringBuilder.AppendLine(Loc.T("UI.Options.SaveFailLowDiskSpace"));
				}
				SaveMenuController.Singleton.DisplaySavingFailedDialog(stringBuilder.ToString());
			}
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x0012C98C File Offset: 0x0012AB8C
		public void SetMissionPhaseInactive()
		{
			this.phaseActive = false;
			this.factionsSignallingComplete.Clear();
			GameControl.eventManager.TriggerEvent(new TimeEventComplete(null, null), "CouncilorMissionUpdate", Array.Empty<object>());
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x0012C9BB File Offset: 0x0012ABBB
		public static bool InMissionPhase()
		{
			return GameStateManager.MissionPhase().phaseActive;
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x0012C9C8 File Offset: 0x0012ABC8
		private void StartofTurnBookkeeping()
		{
			foreach (TINationState tinationState in GameStateManager.AllExtantNations())
			{
				tinationState.UpdateControlPointStatus();
				tinationState.UpdateNativeControlPointsCount();
				tinationState.UpdateArmiesControllingFactions();
				tinationState.ClearAdvisingCouncilors();
			}
			foreach (TIHabState tihabState in GameStateManager.IterateByClass<TIHabState>(false))
			{
				tihabState.UpdateDefendHabStatus();
				tihabState.ClearAdvisingCouncilors();
			}
			foreach (TIFactionState tifactionState in GameStateManager.AllFactions())
			{
				tifactionState.ActivateCouncilorOrgs();
				foreach (TICouncilorState ticouncilorState in tifactionState.councilors)
				{
					ticouncilorState.RecordLocation();
					ticouncilorState.EndProtectionOfTarget();
				}
			}
			TIFactionState[] array = GameStateManager.AllFactions();
			for (int i = 0; i < array.Length; i++)
			{
				foreach (TICouncilorState ticouncilorState2 in array[i].councilors.OrderByDescending<TICouncilorState, int>((TICouncilorState x) => x.SumMissionRelevantAttributes()))
				{
					if (ticouncilorState2.repeatOrder)
					{
						if (ticouncilorState2.CanRepeatMission(ticouncilorState2.completedMission))
						{
							ticouncilorState2.faction.playerControl.StartAction(new AssignCouncilorToMission(ticouncilorState2, ticouncilorState2.completedMission.missionTemplate, ticouncilorState2.completedMission.target, ticouncilorState2.completedMission.resources, false));
						}
						else
						{
							ticouncilorState2.SetPermanentAssignment(false);
						}
					}
					else if (ticouncilorState2.permanentDefenseMode)
					{
						ticouncilorState2.SelectPermanentDefenseModeMission();
					}
					bool flag = false;
					TIMissionState completedMission = ticouncilorState2.completedMission;
					if (completedMission != null && completedMission.missionTemplate.persistentEffect)
					{
						flag = true;
					}
					ticouncilorState2.ClearCompletedMission();
					ticouncilorState2.SetCompletedMission(null);
					if (flag)
					{
						GameControl.eventManager.TriggerEvent(new CouncilorMissionUpdated(ticouncilorState2, null), null, new object[] { this, ticouncilorState2.faction, ticouncilorState2.location, ticouncilorState2.ref_nation }.Where<object>((object x) => x != null).ToArray<object>());
					}
				}
			}
			foreach (TIMissionState timissionState in GameStateManager.IterateByClass<TIMissionState>(false).ToList<TIMissionState>())
			{
				if (!TIGameState.Valid(timissionState.councilor))
				{
					GameStateManager.RemoveGameState<TIMissionState>(timissionState.ID, false);
				}
			}
			GameStateManager.NotificationQueue().CleanSummaryQueue(false);
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x0012CCF4 File Offset: 0x0012AEF4
		private void CancelOutstandingMissions()
		{
			TIFactionState[] array = GameStateManager.AllFactions();
			for (int i = 0; i < array.Length; i++)
			{
				foreach (TICouncilorState ticouncilorState in array[i].councilors)
				{
					if (ticouncilorState.HasMission)
					{
						string[] array2 = new string[6];
						array2[0] = ticouncilorState.displayName;
						array2[1] = " had unresolved ";
						array2[2] = ticouncilorState.activeMission.displayName;
						array2[3] = ". Resolve time was planned for ";
						int num = 4;
						TIDateTime resolveTime = ticouncilorState.activeMission.resolveTime;
						array2[num] = ((resolveTime != null) ? resolveTime.ToString() : null) ?? "No time assigned";
						array2[5] = ".";
						Log.Error(string.Concat(array2), Array.Empty<object>());
						TITimeQueue gt = World.Active.GetExistingManager<GameTimeManager>().timeQueue;
						TIFactionState.LogAI("# events:" + gt.events.Count.ToString(), false);
						foreach (TITimeEvent titimeEvent in gt.events)
						{
							TIFactionState.LogAI(titimeEvent.eventName + " " + titimeEvent.time.ToCustomDateString(), false);
						}
						if (gt.events.Count != GameStateManager.IterateByClass<TITimeEvent>(false).Count<TITimeEvent>())
						{
							TIFactionState.LogAI("Events in State but not in queue:", false);
							IEnumerable<TITimeEvent> enumerable = GameStateManager.IterateByClass<TITimeEvent>(false);
							Func<TITimeEvent, bool> func;
							Func<TITimeEvent, bool> <>9__0;
							if ((func = <>9__0) == null)
							{
								func = (<>9__0 = (TITimeEvent x) => !gt.events.Contains(x));
							}
							foreach (TITimeEvent titimeEvent2 in enumerable.Where<TITimeEvent>(func))
							{
								TIFactionState.LogAI(titimeEvent2.eventName + " " + titimeEvent2.time.ToCustomDateString(), false);
							}
						}
						ticouncilorState.activeMission.ResolveMission(TIMissionState.AbortReason.BlanketCancel_ProbableError, "");
					}
				}
			}
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x0012CF6C File Offset: 0x0012B16C
		public static TIGameState CouncilorLastKnownLocation(TIFactionState inspectingFaction, TICouncilorState councilorState)
		{
			if (councilorState.faction == inspectingFaction)
			{
				return councilorState.location;
			}
			if (TIMissionPhaseState.InMissionPhase())
			{
				return councilorState.preMissionPhaseLocation;
			}
			return councilorState.location;
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x0012CF98 File Offset: 0x0012B198
		public static List<TICouncilorState> GetVisibleCouncilorsAtLocation(TIFactionState lookingFaction, TIGameState inputLocation, float minimumIntel, float maximumIntel = 1f, bool skipMine = false)
		{
			List<TICouncilorState> list = new List<TICouncilorState>();
			foreach (TICouncilorState ticouncilorState in from x in GameStateManager.IterateByClass<TICouncilorState>(false)
				where x.status == CouncilorStatus.Active && x.faction != null
				select x)
			{
				if (!ticouncilorState.InTransit())
				{
					if (ticouncilorState.faction == lookingFaction && ticouncilorState.location == inputLocation)
					{
						float intel = lookingFaction.GetIntel(ticouncilorState);
						if (!skipMine && intel >= minimumIntel && intel <= maximumIntel)
						{
							list.Add(ticouncilorState);
						}
					}
					else
					{
						float intel2 = lookingFaction.GetIntel(ticouncilorState);
						if (TIMissionPhaseState.CouncilorLastKnownLocation(lookingFaction, ticouncilorState) == inputLocation && intel2 >= minimumIntel && intel2 <= maximumIntel)
						{
							list.Add(ticouncilorState);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x0012D074 File Offset: 0x0012B274
		public bool AllFactionsHaveAssignedMissions()
		{
			return this.factionsSignallingComplete.Count >= GameStateManager.AllFactions().Length;
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x0012D090 File Offset: 0x0012B290
		public static void UpdatePerMonthTurnFrequency()
		{
			TITimeEvent titimeEvent = GameStateManager.FindByTemplate<TITimeEvent>("CouncilorMissionUpdate", false);
			TITimeQueueRepeatType? titimeQueueRepeatType = ((titimeEvent != null) ? new TITimeQueueRepeatType?(titimeEvent.repeatType) : null);
			if (titimeQueueRepeatType != null)
			{
				switch (titimeQueueRepeatType.GetValueOrDefault())
				{
				case TITimeQueueRepeatType.WeekToMonth:
					TIMissionPhaseState.phasesPerMonth = 4f;
					return;
				case TITimeQueueRepeatType.Semimonthly:
					TIMissionPhaseState.phasesPerMonth = 2f;
					return;
				case TITimeQueueRepeatType.EveryThreeWeeksToMonth:
					TIMissionPhaseState.phasesPerMonth = 1.3333334f;
					return;
				case TITimeQueueRepeatType.Month:
					TIMissionPhaseState.phasesPerMonth = 1f;
					return;
				}
			}
			if (!GameControl.control.skirmishMode)
			{
				Log.Error("Bad frequency passed to UpdatePerMonthTurnFrequency()", Array.Empty<object>());
			}
			TIMissionPhaseState.phasesPerMonth = 1f;
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060034BB RID: 13499 RVA: 0x0012D13E File Offset: 0x0012B33E
		public static TIDateTime nextMissionPhase
		{
			get
			{
				if (!TIMissionPhaseState.InMissionPhase())
				{
					return TIControlPoint.FindMissionPhaseAfter(TITimeState.Now());
				}
				return TITimeState.Now();
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060034BC RID: 13500 RVA: 0x0012D157 File Offset: 0x0012B357
		public static double timeToNextMissionPhase_d
		{
			get
			{
				return TIMissionPhaseState.nextMissionPhase.DifferenceInDays(TITimeState.Now());
			}
		}

		// Token: 0x04002343 RID: 9027
		public bool newCampaignStart;

		// Token: 0x04002344 RID: 9028
		private TIPromptQueueState promptQueue;

		// Token: 0x04002346 RID: 9030
		public List<TIFactionState> factionsSignallingComplete;

		// Token: 0x04002347 RID: 9031
		[fsIgnore]
		public List<TIMissionState> currentlyResolvingMissions;
	}
}
