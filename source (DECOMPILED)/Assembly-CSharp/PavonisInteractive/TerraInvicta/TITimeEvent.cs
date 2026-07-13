using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007D0 RID: 2000
	public class TITimeEvent : TIGameState
	{
		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x0600481F RID: 18463 RVA: 0x001D9983 File Offset: 0x001D7B83
		public TITimeEventTemplate template
		{
			get
			{
				return this.GetMyTemplate<TITimeEventTemplate>();
			}
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06004820 RID: 18464 RVA: 0x001D998B File Offset: 0x001D7B8B
		public TIDateTime time
		{
			get
			{
				return this.triggerTime;
			}
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06004821 RID: 18465 RVA: 0x001D9993 File Offset: 0x001D7B93
		public TIGameState eventObject
		{
			get
			{
				return this.eventObjectID.GetState();
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06004822 RID: 18466 RVA: 0x001D99A0 File Offset: 0x001D7BA0
		public TIGameState eventObject2
		{
			get
			{
				return this.eventObject2ID.GetState();
			}
		}

		// Token: 0x06004823 RID: 18467 RVA: 0x001D99B0 File Offset: 0x001D7BB0
		public static TITimeEvent CreateNewTimeEvent(TIDateTime triggerTime, TIGameState eventObject = null, TIGameState eventObject2 = null, TIDataTemplate eventDataTemplate = null, string eventName = "", bool stopClock = true, bool pauseTime = false, TITimeQueueRepeatType repeatType = TITimeQueueRepeatType.None, int timeStep = 1, bool addToQueue = true, bool combat = false)
		{
			TITimeEventTemplate titimeEventTemplate = TemplateManager.Find<TITimeEventTemplate>("GenericTimeEvent", false);
			TITimeEvent titimeEvent = titimeEventTemplate.CreateGameState() as TITimeEvent;
			if (string.IsNullOrEmpty(eventName))
			{
				Log.Error("Time event created with no eventName. It will never trigger.", Array.Empty<object>());
			}
			titimeEvent.InitWithTemplate(titimeEventTemplate);
			titimeEvent.triggerTime = triggerTime;
			titimeEvent.eventObjectID = ((eventObject != null) ? eventObject.ID : default(GameStateID));
			titimeEvent.eventObject2ID = ((eventObject2 != null) ? eventObject2.ID : default(GameStateID));
			titimeEvent._eventDataTemplate = eventDataTemplate;
			titimeEvent.eventDataTemplateName = ((eventDataTemplate != null) ? eventDataTemplate.dataName : null) ?? string.Empty;
			titimeEvent.eventName = eventName;
			titimeEvent.stopClock = stopClock || pauseTime;
			titimeEvent.pauseTime = pauseTime;
			titimeEvent.repeatType = repeatType;
			titimeEvent.timeStep = timeStep;
			titimeEvent.combatEvent = combat;
			if (addToQueue)
			{
				if (!combat)
				{
					titimeEvent.gameTime.AddTimeEvent(titimeEvent);
				}
				else
				{
					titimeEvent.gameTime.AddCombatTimeEvent(titimeEvent);
				}
			}
			return titimeEvent;
		}

		// Token: 0x06004824 RID: 18468 RVA: 0x001D9AA7 File Offset: 0x001D7CA7
		public override bool Initialize()
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			return true;
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06004825 RID: 18469 RVA: 0x001D9ABA File Offset: 0x001D7CBA
		public TIDataTemplate eventDataTemplate
		{
			get
			{
				if (this._eventDataTemplate == null && !string.IsNullOrEmpty(this.eventDataTemplateName))
				{
					this._eventDataTemplate = TemplateManager.Find<TIDataTemplate>(this.eventDataTemplateName, true);
				}
				return this._eventDataTemplate;
			}
		}

		// Token: 0x06004826 RID: 18470 RVA: 0x001D9AEC File Offset: 0x001D7CEC
		public override void InitWithTemplate(TIDataTemplate template)
		{
			base.InitWithTemplate(template);
			TITimeEventTemplate titimeEventTemplate = template as TITimeEventTemplate;
			if (titimeEventTemplate == null)
			{
				return;
			}
			this.templateName = titimeEventTemplate.dataName;
			this.eventName = titimeEventTemplate.eventName;
			this.repeatType = titimeEventTemplate.eventType;
			this.timeStep = titimeEventTemplate.timeStep ?? 1;
			this.pauseTime = titimeEventTemplate.pauseTime;
			this.stopClock = titimeEventTemplate.stopClock || titimeEventTemplate.pauseTime;
			this.isComplete = false;
		}

		// Token: 0x06004827 RID: 18471 RVA: 0x001D9B7C File Offset: 0x001D7D7C
		public override void PostGameStateCreateInit_OnCreationOnly_1()
		{
			if (this.repeatType != TITimeQueueRepeatType.None)
			{
				this.triggerTime = this.GetNextEventTime(TITimeState.Now());
			}
			TITimeEventTemplate template = this.template;
			bool flag;
			if (template == null)
			{
				flag = false;
			}
			else
			{
				List<TITimeEventTemplate.RepeatChange> repeatChanges = template.repeatChanges;
				int? num = ((repeatChanges != null) ? new int?(repeatChanges.Count) : null);
				int num2 = 0;
				flag = (num.GetValueOrDefault() > num2) & (num != null);
			}
			if (flag)
			{
				this.repeatChangeTriggered = new List<bool>();
				for (int i = 0; i < this.template.repeatChanges.Count; i++)
				{
					this.repeatChangeTriggered.Add(false);
				}
			}
		}

		// Token: 0x06004828 RID: 18472 RVA: 0x001D9C18 File Offset: 0x001D7E18
		public override void PostGlobalGameStateCreateInit_2()
		{
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
			if (this.template.dataName == "CouncilorMissionUpdate" && TemplateManager.global.dontStopBimonthlyMissions)
			{
				for (int i = 0; i < this.template.repeatChanges.Count; i++)
				{
					if (this.template.repeatChanges[i].updateEventType == TITimeQueueRepeatType.EveryThreeWeeksToMonth || this.template.repeatChanges[i].updateEventType == TITimeQueueRepeatType.Month)
					{
						this.repeatChangeTriggered[i] = true;
					}
				}
			}
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x001D9CB3 File Offset: 0x001D7EB3
		public void StartEvent()
		{
			if (this.eventName != string.Empty && TIGlobalValuesState.isSpaceCombatEnabled == this.combatEvent)
			{
				GameControl.eventManager.TriggerEvent(new TimeEventStart(this), this.eventName, Array.Empty<object>());
			}
		}

		// Token: 0x0600482A RID: 18474 RVA: 0x001D9CF0 File Offset: 0x001D7EF0
		public void EndEvent()
		{
			if (this.repeatType == TITimeQueueRepeatType.None)
			{
				this.isComplete = true;
				base.ArchiveState(true);
				GameStateManager.RemoveGameState<TITimeEvent>(base.ID, false);
				return;
			}
			this.CheckChangeRepeatTime();
			TIDateTime nextEventTime = this.GetNextEventTime(this.gameTime.currentTime);
			if (nextEventTime <= this.gameTime.currentTime)
			{
				Debug.LogWarning("Attempting to add event " + this.eventName + " before current time. Danger of unbounded loop. Did not add event.");
				return;
			}
			this.triggerTime = nextEventTime;
			this.isComplete = false;
			if (this.combatEvent)
			{
				this.gameTime.AddCombatTimeEvent(this);
				return;
			}
			this.gameTime.AddTimeEvent(this);
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x001D9D98 File Offset: 0x001D7F98
		public void CheckChangeRepeatTime()
		{
			if (this.template != null && this.template.repeatChanges != null)
			{
				for (int i = 0; i < this.template.repeatChanges.Count; i++)
				{
					if (!this.repeatChangeTriggered[i])
					{
						TITimeEventTemplate.RepeatChange repeatChange = this.template.repeatChanges[i];
						if (repeatChange.triggerCondition != null && repeatChange.ConditionMet)
						{
							this.repeatType = repeatChange.updateEventType;
							this.repeatChangeTriggered[i] = true;
							if (this.template.dataName == "CouncilorMissionUpdate")
							{
								this.startMonth = TITimeState.Now().month;
								TINotificationQueueState.LogTimeChangeUpdate(this.repeatType);
								TIMissionPhaseState.UpdatePerMonthTurnFrequency();
							}
						}
					}
				}
			}
		}

		// Token: 0x0600482C RID: 18476 RVA: 0x001D9E64 File Offset: 0x001D8064
		public TIDateTime GetNextEventTime(TIDateTime dt)
		{
			if (this.repeatType == TITimeQueueRepeatType.None)
			{
				return null;
			}
			TITimeQueueRepeatType updateEventType = this.repeatType;
			if (this.template != null && this.template.repeatChanges != null)
			{
				for (int i = 0; i < this.template.repeatChanges.Count; i++)
				{
					TITimeEventTemplate.RepeatChange repeatChange = this.template.repeatChanges[i];
					TIGlobalCondition_fCampaignDuration_years tiglobalCondition_fCampaignDuration_years = repeatChange.triggerCondition as TIGlobalCondition_fCampaignDuration_years;
					if (tiglobalCondition_fCampaignDuration_years != null && (dt.DifferenceInDays(TITimeState.Now()) + (double)TITimeState.CampaignDuration_days()) / 365.2421875 >= (double)TIUtilities.GetFloatValue(tiglobalCondition_fCampaignDuration_years.strValue))
					{
						updateEventType = repeatChange.updateEventType;
					}
				}
			}
			TIDateTime tidateTime = new TIDateTime();
			tidateTime.CopyDateTime(dt);
			switch (updateEventType)
			{
			case TITimeQueueRepeatType.HalfSecond:
				if (dt.millisecond < 500)
				{
					tidateTime.millisecond = 500;
					goto IL_0245;
				}
				tidateTime.millisecond = 0;
				goto IL_0245;
			case TITimeQueueRepeatType.Second:
				goto IL_021B;
			case TITimeQueueRepeatType.Minute:
				goto IL_0214;
			case TITimeQueueRepeatType.Hour:
				goto IL_020D;
			case TITimeQueueRepeatType.Day:
				goto IL_0206;
			case TITimeQueueRepeatType.WeekToMonth:
				if (dt.day <= 7)
				{
					tidateTime.day = 8;
					tidateTime.hour = 6;
					goto IL_0206;
				}
				if (dt.day <= 14)
				{
					tidateTime.day = 15;
					tidateTime.hour = 12;
					goto IL_0206;
				}
				if (dt.day <= 21)
				{
					tidateTime.day = 22;
					tidateTime.hour = 18;
					goto IL_0206;
				}
				tidateTime.day = 1;
				tidateTime.hour = 0;
				goto IL_0206;
			case TITimeQueueRepeatType.Semimonthly:
				if (dt.day >= 1 && dt.day <= 15)
				{
					tidateTime.day = 16;
					tidateTime.hour = 12;
					goto IL_0206;
				}
				tidateTime.day = 1;
				tidateTime.hour = 0;
				goto IL_0206;
			case TITimeQueueRepeatType.EveryThreeWeeksToMonth:
				switch (IntExtensions.EuclidianModulo(tidateTime.month - this.startMonth, 3))
				{
				case 0:
					if (dt.day >= 1 && dt.day <= 21)
					{
						tidateTime.day = 22;
						goto IL_0206;
					}
					tidateTime.AddMonths(1);
					tidateTime.day = 16;
					goto IL_0206;
				case 1:
					tidateTime.AddMonths(1);
					tidateTime.day = 8;
					goto IL_0206;
				case 2:
					tidateTime.AddMonths(1);
					tidateTime.day = 1;
					goto IL_0206;
				default:
					goto IL_0206;
				}
				break;
			case TITimeQueueRepeatType.Month:
				break;
			case TITimeQueueRepeatType.Year:
				tidateTime.month = 1;
				break;
			default:
				goto IL_0245;
			}
			tidateTime.day = 1;
			IL_0206:
			tidateTime.hour = 0;
			IL_020D:
			tidateTime.minute = 0;
			IL_0214:
			tidateTime.second = 0;
			IL_021B:
			tidateTime.millisecond = 0;
			IL_0245:
			switch (updateEventType)
			{
			case TITimeQueueRepeatType.HalfSecond:
				tidateTime.AddSeconds((double)((float)this.timeStep / 2f));
				break;
			case TITimeQueueRepeatType.Second:
				tidateTime.AddSeconds((double)this.timeStep);
				break;
			case TITimeQueueRepeatType.Minute:
				tidateTime.AddSeconds((double)this.timeStep * 60.0);
				break;
			case TITimeQueueRepeatType.Hour:
				tidateTime.AddSeconds((double)this.timeStep * 3600.0);
				break;
			case TITimeQueueRepeatType.Day:
				tidateTime.AddDays((float)this.timeStep);
				break;
			case TITimeQueueRepeatType.WeekToMonth:
			{
				int day = dt.day;
				if (day >= 22)
				{
					tidateTime.AddMonths(1);
				}
				else if (day >= 15)
				{
					tidateTime.AddHours(18.0);
				}
				else if (day >= 8)
				{
					tidateTime.AddHours(12.0);
				}
				else
				{
					tidateTime.AddHours(6.0);
				}
				break;
			}
			case TITimeQueueRepeatType.Semimonthly:
				if (dt.day == 1)
				{
					tidateTime.AddHours(12.0);
				}
				else
				{
					tidateTime.AddMonths(1);
				}
				break;
			case TITimeQueueRepeatType.Month:
				tidateTime.AddMonths(this.timeStep);
				break;
			case TITimeQueueRepeatType.Year:
				tidateTime.AddYears(this.timeStep);
				break;
			}
			return tidateTime;
		}

		// Token: 0x0600482D RID: 18477 RVA: 0x001DA1F6 File Offset: 0x001D83F6
		public override string ToString()
		{
			return base.ToString() + ":" + this.eventName;
		}

		// Token: 0x04002933 RID: 10547
		[SerializeField]
		private TIDateTime triggerTime;

		// Token: 0x04002934 RID: 10548
		public GameStateID eventObjectID;

		// Token: 0x04002935 RID: 10549
		public GameStateID eventObject2ID;

		// Token: 0x04002936 RID: 10550
		public string eventDataTemplateName;

		// Token: 0x04002937 RID: 10551
		private TIDataTemplate _eventDataTemplate;

		// Token: 0x04002938 RID: 10552
		public string eventName;

		// Token: 0x04002939 RID: 10553
		public TITimeQueueRepeatType repeatType;

		// Token: 0x0400293A RID: 10554
		public int timeStep;

		// Token: 0x0400293B RID: 10555
		public bool stopClock;

		// Token: 0x0400293C RID: 10556
		public bool pauseTime;

		// Token: 0x0400293D RID: 10557
		public bool combatEvent;

		// Token: 0x0400293E RID: 10558
		public bool isComplete;

		// Token: 0x0400293F RID: 10559
		public List<bool> repeatChangeTriggered;

		// Token: 0x04002940 RID: 10560
		public int startMonth;

		// Token: 0x04002941 RID: 10561
		private GameTimeManager gameTime;
	}
}
