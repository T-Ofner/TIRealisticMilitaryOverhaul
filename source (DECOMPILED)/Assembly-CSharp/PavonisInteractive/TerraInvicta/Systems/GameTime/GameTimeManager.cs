using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Systems.SolarSystem;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems.GameTime
{
	// Token: 0x020009A2 RID: 2466
	[UpdateInGroup(typeof(PipelineStages.InputProcessStage))]
	public class GameTimeManager : ManagerSystem
	{
		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06005CB9 RID: 23737 RVA: 0x002BC415 File Offset: 0x002BA615
		// (set) Token: 0x06005CBA RID: 23738 RVA: 0x002BC41C File Offset: 0x002BA61C
		public static GameTimeManager Singleton { get; private set; }

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06005CBB RID: 23739 RVA: 0x002BC424 File Offset: 0x002BA624
		// (remove) Token: 0x06005CBC RID: 23740 RVA: 0x002BC45C File Offset: 0x002BA65C
		public event GameTimeManager.SpeedChangeCallback SpeedChanged;

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06005CBD RID: 23741 RVA: 0x002BC491 File Offset: 0x002BA691
		// (set) Token: 0x06005CBE RID: 23742 RVA: 0x002BC499 File Offset: 0x002BA699
		public DateTime Now { get; private set; }

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x06005CBF RID: 23743 RVA: 0x002BC4A2 File Offset: 0x002BA6A2
		public TIDateTime currentTime
		{
			get
			{
				return this.timeState.Time_Now();
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x06005CC0 RID: 23744 RVA: 0x002BC4AF File Offset: 0x002BA6AF
		public bool IsTimeFlowing
		{
			get
			{
				return this.currentSpeed > 0f;
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x06005CC1 RID: 23745 RVA: 0x002BC4BE File Offset: 0x002BA6BE
		public string SpaceCombatPausedText
		{
			get
			{
				return this.combatSpeeds[0].description;
			}
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06005CC2 RID: 23746 RVA: 0x002BC4D1 File Offset: 0x002BA6D1
		public bool IsBlocked
		{
			get
			{
				return this.blocked || this.promptQueue.anyBlocking;
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06005CC3 RID: 23747 RVA: 0x002BC4E8 File Offset: 0x002BA6E8
		public bool isBlockedByPrompt
		{
			get
			{
				return this.promptQueue.anyBlocking;
			}
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06005CC4 RID: 23748 RVA: 0x002BC4F5 File Offset: 0x002BA6F5
		// (set) Token: 0x06005CC5 RID: 23749 RVA: 0x002BC4FD File Offset: 0x002BA6FD
		public TITimeQueue timeQueue { get; private set; }

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06005CC6 RID: 23750 RVA: 0x002BC506 File Offset: 0x002BA706
		// (set) Token: 0x06005CC7 RID: 23751 RVA: 0x002BC50E File Offset: 0x002BA70E
		public List<SpeedSetting> currentSpeeds { get; private set; }

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06005CC8 RID: 23752 RVA: 0x002BC517 File Offset: 0x002BA717
		// (set) Token: 0x06005CC9 RID: 23753 RVA: 0x002BC51F File Offset: 0x002BA71F
		public int currentSpeedIndex { get; private set; }

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06005CCA RID: 23754 RVA: 0x002BC528 File Offset: 0x002BA728
		// (set) Token: 0x06005CCB RID: 23755 RVA: 0x002BC530 File Offset: 0x002BA730
		public float currentSpeed { get; private set; }

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06005CCC RID: 23756 RVA: 0x002BC539 File Offset: 0x002BA739
		public float lastSpeed
		{
			get
			{
				return this.currentSpeeds[this.lastSpeedIndex].multiplier;
			}
		}

		// Token: 0x06005CCD RID: 23757 RVA: 0x002BC551 File Offset: 0x002BA751
		private void OnSpeedChanged(SpeedSetting speed)
		{
			GameTimeManager.SpeedChangeCallback speedChanged = this.SpeedChanged;
			if (speedChanged != null)
			{
				speedChanged(speed);
			}
			GameControl.eventManager.TriggerEvent(new GameTimeSpeedChanged(), null, Array.Empty<object>());
		}

		// Token: 0x06005CCE RID: 23758 RVA: 0x002BC57A File Offset: 0x002BA77A
		internal float GetDeltaTime(float deltaTime)
		{
			return this.timeQueue.GetDeltaTime(deltaTime, this.Now);
		}

		// Token: 0x06005CCF RID: 23759 RVA: 0x002BC58E File Offset: 0x002BA78E
		internal void UpdateTime(float deltaTime)
		{
			this.timeState.UpdateCurrentDateTime((double)deltaTime);
			this.Now = this.timeState.Time_SystemNow();
		}

		// Token: 0x06005CD0 RID: 23760 RVA: 0x002BC5B0 File Offset: 0x002BA7B0
		internal void SetTime(TIDateTime time)
		{
			this.timeState.SetCurrentDateTime(time.year, time.month, time.day, time.hour, time.minute, time.second, time.millisecond);
			this.Now = this.timeState.Time_SystemNow();
		}

		// Token: 0x06005CD1 RID: 23761 RVA: 0x002BC603 File Offset: 0x002BA803
		internal void UpdateEvents()
		{
			this.timeQueue.UpdateToTime(this.Now);
		}

		// Token: 0x06005CD2 RID: 23762 RVA: 0x002BC616 File Offset: 0x002BA816
		internal void UpdateCombatEvents()
		{
			this.combatTimeQueue.UpdateToTime(this.Now);
		}

		// Token: 0x06005CD3 RID: 23763 RVA: 0x002BC629 File Offset: 0x002BA829
		public void Initialize()
		{
			Log.Time("<color=#00cc00>LoadTime:</color> Initialize GameTime", delegate
			{
				GameTimeManager.Singleton = this;
				this.timeState = GameStateManager.Time();
				this.Now = this.timeState.Time_SystemNow();
				this.timeQueue = new TITimeQueue();
				this.timeQueue.Initialize();
				this.combatTimeQueue = new TITimeQueue();
				this.combatTimeQueue.Initialize();
				this.promptQueue = GameStateManager.FindGameState<TIPromptQueueState>();
				TITimeEvent[] allGameStates = GameStateManager.GetAllGameStates<TITimeEvent>(true);
				List<TITimeEvent> list = new List<TITimeEvent>();
				foreach (TITimeEvent titimeEvent in allGameStates)
				{
					if (!titimeEvent.isComplete)
					{
						this.timeQueue.AddEvent(titimeEvent);
					}
					else
					{
						list.Add(titimeEvent);
					}
					if (titimeEvent.eventName == "NarrativeEvent" && titimeEvent.eventDataTemplate == null && !list.Contains(titimeEvent))
					{
						list.Add(titimeEvent);
					}
				}
				foreach (TITimeEvent titimeEvent2 in list)
				{
					this.timeQueue.CancelEvent(titimeEvent2.eventName, titimeEvent2.eventObject, titimeEvent2.eventObject2, titimeEvent2.eventDataTemplateName, titimeEvent2.time);
					if (!titimeEvent2.deleted)
					{
						GameStateManager.RemoveGameState<TITimeEvent>(titimeEvent2.ID, false);
					}
				}
				List<int> strategyLayerSpeedSettings = TemplateManager.global.strategyLayerSpeedSettings;
				List<int> combatLayerSpeedSettings = TemplateManager.global.combatLayerSpeedSettings;
				this.spaceObjectSelection = World.Active.GetExistingManager<SpaceObjectSelection>();
				this.strategySpeeds.Clear();
				for (int j = 0; j < strategyLayerSpeedSettings.Count; j++)
				{
					SpeedSetting speedSetting = default(SpeedSetting);
					speedSetting.multiplier = (float)strategyLayerSpeedSettings[j];
					speedSetting.description = Loc.T("UI.GeneralControls.StrategySpeed" + j.ToString());
					this.strategySpeeds.Add(speedSetting);
				}
				this.combatSpeeds.Clear();
				for (int k = 0; k < combatLayerSpeedSettings.Count; k++)
				{
					SpeedSetting speedSetting2 = default(SpeedSetting);
					speedSetting2.multiplier = (float)combatLayerSpeedSettings[k];
					speedSetting2.description = Loc.T("UI.SpaceCombat.CombatSpeed" + k.ToString());
					this.combatSpeeds.Add(speedSetting2);
				}
				this.UpdateCurrentSpeedState(SpeedSettingState.Strategy);
			}, true, true);
		}

		// Token: 0x06005CD4 RID: 23764 RVA: 0x002BC643 File Offset: 0x002BA843
		public void AddTimeEvent(TITimeEvent timeEvent)
		{
			this.timeQueue.AddEvent(timeEvent);
		}

		// Token: 0x06005CD5 RID: 23765 RVA: 0x002BC651 File Offset: 0x002BA851
		public TIDateTime GetTimeForPendingEvent(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventTemplate)
		{
			TITimeEvent titimeEvent = this.timeQueue.FindEvent(eventName, eventObject, eventObject2, eventTemplate);
			return ((titimeEvent != null) ? titimeEvent.time : null) ?? null;
		}

		// Token: 0x06005CD6 RID: 23766 RVA: 0x002BC674 File Offset: 0x002BA874
		public TIDateTime ExtendTimeEvent(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventTemplate, int value, TITimeQueueRepeatType unit)
		{
			return this.timeQueue.ExtendEvent(eventName, eventObject, eventObject2, eventTemplate, value, unit);
		}

		// Token: 0x06005CD7 RID: 23767 RVA: 0x002BC68A File Offset: 0x002BA88A
		public void CancelTimeEvent(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventTemplate, TIDateTime eventDateTime)
		{
			this.timeQueue.CancelEvent(eventName, eventObject, eventObject2, eventTemplate, eventDateTime);
		}

		// Token: 0x06005CD8 RID: 23768 RVA: 0x002BC69E File Offset: 0x002BA89E
		public void CancelTimeEvents(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventTemplate)
		{
			this.timeQueue.CancelEvents(eventName, eventObject, eventObject2, eventTemplate);
		}

		// Token: 0x06005CD9 RID: 23769 RVA: 0x002BC6B0 File Offset: 0x002BA8B0
		public void AddCombatTimeEvent(TITimeEvent timeEvent)
		{
			this.combatTimeQueue.AddEvent(timeEvent);
		}

		// Token: 0x06005CDA RID: 23770 RVA: 0x002BC6BE File Offset: 0x002BA8BE
		public TIDateTime ExtendCombatTimeEvent(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventTemplate, int value, TITimeQueueRepeatType unit)
		{
			return this.combatTimeQueue.ExtendEvent(eventName, eventObject, eventObject2, eventTemplate, value, unit);
		}

		// Token: 0x06005CDB RID: 23771 RVA: 0x002BC6D4 File Offset: 0x002BA8D4
		public void CancelCombatTimeEvent(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventTemplate, TIDateTime eventDateTime)
		{
			this.combatTimeQueue.CancelEvent(eventName, eventObject, eventObject2, eventTemplate, eventDateTime);
		}

		// Token: 0x06005CDC RID: 23772 RVA: 0x002BC6E8 File Offset: 0x002BA8E8
		public void ClearCombatTimeEvents()
		{
			this.combatTimeQueue.ClearQueue();
		}

		// Token: 0x06005CDD RID: 23773 RVA: 0x002BC6F5 File Offset: 0x002BA8F5
		public void SubstituteStatesInTimeQueue(TIGameState oldState, TIGameState newState)
		{
			this.timeQueue.SubstituteStateInEvents(oldState, newState);
		}

		// Token: 0x06005CDE RID: 23774 RVA: 0x002BC704 File Offset: 0x002BA904
		public void CancelAllTimeEventsForObject(TIGameState eventObject)
		{
			this.timeQueue.CancelAllTimeEventsForObject(eventObject);
		}

		// Token: 0x06005CDF RID: 23775 RVA: 0x002BC712 File Offset: 0x002BA912
		public void CancelAllTimeEventsByName(string eventName)
		{
			this.timeQueue.CancelAllTimeEventsByName(eventName);
		}

		// Token: 0x06005CE0 RID: 23776 RVA: 0x002BC720 File Offset: 0x002BA920
		public void UpdateCurrentSpeedState(SpeedSettingState state)
		{
			if (state != SpeedSettingState.Strategy)
			{
				if (state != SpeedSettingState.SpaceCombat)
				{
					Error.Log(string.Format("Unknown speed setting: {0}", state), Array.Empty<object>());
					return;
				}
				this.currentSpeeds = this.combatSpeeds;
				this.lastSpeedIndex = this.combatStartingSpeedIndex;
			}
			else
			{
				this.currentSpeeds = this.strategySpeeds;
				this.lastSpeedIndex = this.strategyStartingSpeedIndex;
			}
			this.currentSpeedIndex = 0;
			this.currentSpeed = 0f;
			this.OnSpeedChanged(this.CurrentSpeedSetting);
		}

		// Token: 0x06005CE1 RID: 23777 RVA: 0x002BC7A4 File Offset: 0x002BA9A4
		public void Play()
		{
			if (this.currentSpeeds == null)
			{
				return;
			}
			if (this.lastSpeedIndex == 0 && this.currentSpeedIndex == 0)
			{
				this.currentSpeedIndex = (this.lastSpeedIndex = 1);
				this.currentSpeed = this.currentSpeeds[this.currentSpeedIndex].multiplier;
				this.OnSpeedChanged(this.CurrentSpeedSetting);
				return;
			}
			if (this.lastSpeedIndex != this.currentSpeedIndex)
			{
				if (this.lastSpeedIndex > this.MaxSpeedIdx())
				{
					this.SetSpeed(this.lastSpeedIndex, true);
					return;
				}
				this.currentSpeedIndex = this.lastSpeedIndex;
				this.currentSpeed = this.currentSpeeds[this.currentSpeedIndex].multiplier;
				this.OnSpeedChanged(this.CurrentSpeedSetting);
			}
		}

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06005CE2 RID: 23778 RVA: 0x002BC861 File Offset: 0x002BAA61
		public bool Paused
		{
			get
			{
				return this.currentSpeedIndex == 0;
			}
		}

		// Token: 0x06005CE3 RID: 23779 RVA: 0x002BC86C File Offset: 0x002BAA6C
		public void Pause()
		{
			if (this.currentSpeeds == null)
			{
				return;
			}
			if (this.currentSpeeds.Count > 0 && this.currentSpeedIndex != 0)
			{
				this.lastSpeedIndex = this.currentSpeedIndex;
				this.currentSpeedIndex = 0;
				this.currentSpeed = this.currentSpeeds[this.currentSpeedIndex].multiplier;
				this.OnSpeedChanged(this.CurrentSpeedSetting);
			}
			this.pausedFrame = TIFrameCounter.FrameCount;
		}

		// Token: 0x06005CE4 RID: 23780 RVA: 0x002BC8DE File Offset: 0x002BAADE
		public void PauseAndBlock()
		{
			this.Pause();
			this.blocked = true;
		}

		// Token: 0x06005CE5 RID: 23781 RVA: 0x002BC8ED File Offset: 0x002BAAED
		public void UnPauseAndUnBlock()
		{
			this.blocked = false;
			this.Play();
		}

		// Token: 0x06005CE6 RID: 23782 RVA: 0x002BC8FC File Offset: 0x002BAAFC
		public void UnBlock()
		{
			this.blocked = false;
			GameControl.eventManager.TriggerEvent(new GameTimeSpeedChanged(), null, Array.Empty<object>());
		}

		// Token: 0x06005CE7 RID: 23783 RVA: 0x002BC91C File Offset: 0x002BAB1C
		public bool TogglePause()
		{
			int currentSpeedIndex = this.currentSpeedIndex;
			if (this.currentSpeedIndex != 0)
			{
				this.Pause();
			}
			else if (!this.IsBlocked)
			{
				this.Play();
			}
			return this.currentSpeedIndex != currentSpeedIndex;
		}

		// Token: 0x06005CE8 RID: 23784 RVA: 0x002BC95A File Offset: 0x002BAB5A
		public bool PausedThisFrame()
		{
			return this.pausedFrame == TIFrameCounter.FrameCount;
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06005CE9 RID: 23785 RVA: 0x002BC96C File Offset: 0x002BAB6C
		public bool DontCapSpeed
		{
			get
			{
				return TIGlobalValuesState.isSpaceCombatEnabled || !this.spaceObjectSelection.HasSelection || this.spaceObjectSelection.spaceObjectStateSelected == null || this.spaceObjectSelection.spaceObjectStateSelected.semiMajorAxis_m == 0.0 || this.spaceObjectSelection.spaceObjectStateSelected.barycenter.isSun || (this.spaceObjectSelection.spaceObjectStateSelected.isSpaceFleetState && this.spaceObjectSelection.spaceObjectStateSelected.ref_fleet.landed);
			}
		}

		// Token: 0x06005CEA RID: 23786 RVA: 0x002BCA00 File Offset: 0x002BAC00
		public int MaxSpeedIdx()
		{
			if (this.DontCapSpeed)
			{
				return this.currentSpeeds.Count;
			}
			TISpaceObjectState spaceObjectStateSelected = this.spaceObjectSelection.spaceObjectStateSelected;
			if (spaceObjectStateSelected != null)
			{
				double num;
				if (spaceObjectStateSelected.isSpaceFleetState && spaceObjectStateSelected.ref_fleet.inTransfer && spaceObjectStateSelected.ref_fleet.trajectory.launched)
				{
					TINaturalSpaceObjectState tinaturalSpaceObjectState;
					num = spaceObjectStateSelected.ref_fleet.trajectory.getDistFromBarycenterAtTime_m(TITimeState.Now(), out tinaturalSpaceObjectState) / 1000.0;
				}
				else
				{
					num = spaceObjectStateSelected.semiMajorAxis_km;
				}
				return Mathf.Clamp((int)(1L + (long)(num / 11500.0)), 2, this.currentSpeeds.Count);
			}
			return this.currentSpeeds.Count;
		}

		// Token: 0x06005CEB RID: 23787 RVA: 0x002BCAB8 File Offset: 0x002BACB8
		public bool ResetSpeed(bool barycenterFallback = false)
		{
			if (this.DontCapSpeed)
			{
				return false;
			}
			TISpaceObjectState spaceObjectStateSelected = this.spaceObjectSelection.spaceObjectStateSelected;
			if (((spaceObjectStateSelected != null) ? spaceObjectStateSelected.barycenter : null) != null && barycenterFallback)
			{
				this.spaceObjectSelection.SelectObject(this.spaceObjectSelection.spaceObjectStateSelected.barycenter.gameObjectLink, false, false);
				return false;
			}
			int currentSpeedIndex = this.currentSpeedIndex;
			this.SetSpeed(Math.Min(this.currentSpeedIndex, this.MaxSpeedIdx()), false);
			return this.currentSpeedIndex != currentSpeedIndex;
		}

		// Token: 0x06005CEC RID: 23788 RVA: 0x002BCB40 File Offset: 0x002BAD40
		public bool IncreaseSpeed()
		{
			int currentSpeedIndex = this.currentSpeedIndex;
			if (this.currentSpeedIndex == 0)
			{
				int num = this.lastSpeedIndex;
				this.lastSpeedIndex = Math.Min(this.lastSpeedIndex + 1, this.currentSpeeds.Count - 1);
				if (num != this.lastSpeedIndex)
				{
					return true;
				}
			}
			else
			{
				this.SetSpeed(this.currentSpeedIndex + 1, true);
			}
			return this.currentSpeedIndex != currentSpeedIndex;
		}

		// Token: 0x06005CED RID: 23789 RVA: 0x002BCBA8 File Offset: 0x002BADA8
		public bool DecreaseSpeed()
		{
			int currentSpeedIndex = this.currentSpeedIndex;
			if (this.currentSpeedIndex >= 2)
			{
				this.SetSpeed(this.currentSpeedIndex - 1, false);
			}
			if (this.currentSpeedIndex == 0)
			{
				int num = this.lastSpeedIndex;
				this.lastSpeedIndex = Math.Max(this.lastSpeedIndex - 1, 1);
				if (num != this.lastSpeedIndex)
				{
					return true;
				}
			}
			return this.currentSpeedIndex != currentSpeedIndex;
		}

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06005CEE RID: 23790 RVA: 0x002BCC0C File Offset: 0x002BAE0C
		public SpeedSetting CurrentSpeedSetting
		{
			get
			{
				return this.currentSpeeds[this.currentSpeedIndex];
			}
		}

		// Token: 0x06005CEF RID: 23791 RVA: 0x002BCC20 File Offset: 0x002BAE20
		public void SetSpeed(int idx, bool pushBeyondCap)
		{
			int num = this.MaxSpeedIdx();
			if (pushBeyondCap && idx > num && num < this.currentSpeeds.Count)
			{
				TISpaceObjectState spaceObjectStateSelected = this.spaceObjectSelection.spaceObjectStateSelected;
				if (((spaceObjectStateSelected != null) ? spaceObjectStateSelected.barycenter : null) != null)
				{
					this.spaceObjectSelection.SelectObject(this.spaceObjectSelection.spaceObjectStateSelected.barycenter.gameObjectLink, false, false);
					int num2 = num;
					num = this.MaxSpeedIdx();
					if (num > num2)
					{
						idx = Math.Min(idx, num);
					}
					else
					{
						TISpaceObjectState spaceObjectStateSelected2 = this.spaceObjectSelection.spaceObjectStateSelected;
						if (((spaceObjectStateSelected2 != null) ? spaceObjectStateSelected2.barycenter : null) != null)
						{
							this.spaceObjectSelection.SelectObject(this.spaceObjectSelection.spaceObjectStateSelected.barycenter.gameObjectLink, false, false);
							num = this.MaxSpeedIdx();
							idx = Math.Min(idx, num);
						}
					}
				}
			}
			else
			{
				idx = Math.Min(idx, num);
			}
			if (idx > 0 && idx < this.currentSpeeds.Count)
			{
				this.lastSpeedIndex = this.currentSpeedIndex;
				this.currentSpeedIndex = idx;
				this.currentSpeed = this.currentSpeeds[this.currentSpeedIndex].multiplier;
				this.OnSpeedChanged(this.CurrentSpeedSetting);
			}
		}

		// Token: 0x06005CF0 RID: 23792 RVA: 0x002BCD57 File Offset: 0x002BAF57
		public void PreserveStrategySpeed()
		{
			this.strategyStartingSpeedIndex = this.currentSpeedIndex;
		}

		// Token: 0x06005CF1 RID: 23793 RVA: 0x002BCD65 File Offset: 0x002BAF65
		public void Reset()
		{
			this.currentSpeeds = null;
			this.currentSpeedIndex = 0;
			this.currentSpeed = 0f;
		}

		// Token: 0x04004228 RID: 16936
		private TIPromptQueueState promptQueue;

		// Token: 0x0400422A RID: 16938
		private TITimeQueue combatTimeQueue;

		// Token: 0x0400422B RID: 16939
		private TITimeState timeState;

		// Token: 0x0400422F RID: 16943
		public int lastSpeedIndex;

		// Token: 0x04004230 RID: 16944
		public bool blocked;

		// Token: 0x04004231 RID: 16945
		private SpaceObjectSelection spaceObjectSelection;

		// Token: 0x04004232 RID: 16946
		private List<SpeedSetting> strategySpeeds = new List<SpeedSetting>();

		// Token: 0x04004233 RID: 16947
		private List<SpeedSetting> combatSpeeds = new List<SpeedSetting>();

		// Token: 0x04004234 RID: 16948
		private int strategyStartingSpeedIndex = 1;

		// Token: 0x04004235 RID: 16949
		private int combatStartingSpeedIndex = 3;

		// Token: 0x04004236 RID: 16950
		private int pausedFrame;

		// Token: 0x04004237 RID: 16951
		private const float antiSeizureControl_km = 11500f;

		// Token: 0x0200132E RID: 4910
		// (Invoke) Token: 0x06008F66 RID: 36710
		public delegate void SpeedChangeCallback(SpeedSetting speed);
	}
}
