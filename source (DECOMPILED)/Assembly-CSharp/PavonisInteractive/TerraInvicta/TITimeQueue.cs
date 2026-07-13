using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.Systems.GameTime;
using Unity.Entities;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007E5 RID: 2021
	public class TITimeQueue
	{
		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x0600486B RID: 18539 RVA: 0x001DB5EE File Offset: 0x001D97EE
		// (set) Token: 0x0600486C RID: 18540 RVA: 0x001DB5F6 File Offset: 0x001D97F6
		public List<TITimeEvent> events { get; private set; }

		// Token: 0x0600486D RID: 18541 RVA: 0x001DB5FF File Offset: 0x001D97FF
		public TITimeQueue()
		{
			this.events = new List<TITimeEvent>();
			this.stopClockEvents = new List<TITimeEvent>();
			this.gameTime = World.Active.GetExistingManager<GameTimeManager>();
		}

		// Token: 0x0600486E RID: 18542 RVA: 0x001DB630 File Offset: 0x001D9830
		public void Initialize()
		{
			if (this.events == null)
			{
				this.events = new List<TITimeEvent>();
			}
			if (this.stopClockEvents == null)
			{
				this.stopClockEvents = new List<TITimeEvent>();
			}
		}

		// Token: 0x0600486F RID: 18543 RVA: 0x001DB668 File Offset: 0x001D9868
		public float GetDeltaTime(float deltaTime, DateTime now)
		{
			DateTime dateTime = now.AddSeconds((double)deltaTime);
			TITimeEvent nextStopClockEvent = this.GetNextStopClockEvent();
			if (nextStopClockEvent != null && nextStopClockEvent.time.ExportTime() <= dateTime && nextStopClockEvent.stopClock)
			{
				TimeSpan timeSpan = nextStopClockEvent.time.ExportTime() - now;
				if (timeSpan < TimeSpan.Zero)
				{
					timeSpan = TimeSpan.Zero;
					Log.Error("Unprocessed event had trigger time before earlier time: " + nextStopClockEvent.eventName, Array.Empty<object>());
				}
				return (float)timeSpan.TotalSeconds;
			}
			return deltaTime;
		}

		// Token: 0x06004870 RID: 18544 RVA: 0x001DB6F4 File Offset: 0x001D98F4
		public void UpdateToTime(DateTime dateTime)
		{
			int num = 0;
			TITimeEvent titimeEvent = this.GetNextEvent();
			while (titimeEvent != null && titimeEvent.time.ExportTime() <= dateTime)
			{
				titimeEvent.StartEvent();
				if (!titimeEvent.isComplete && titimeEvent.pauseTime)
				{
					this.gameTime.Pause();
				}
				this.RemoveEvent(titimeEvent);
				titimeEvent.EndEvent();
				titimeEvent = this.GetNextEvent();
				if (++num > 10000)
				{
					if (!this.gameTime.Paused)
					{
						Log.Warn("Event counter overload, pausing to catch up.", Array.Empty<object>());
					}
					this.gameTime.Pause();
					return;
				}
			}
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x001DB794 File Offset: 0x001D9994
		public void AddEvent(TITimeEvent newEvent)
		{
			this.AddSorted(newEvent);
		}

		// Token: 0x06004872 RID: 18546 RVA: 0x001DB79D File Offset: 0x001D999D
		public void RemoveEvent(TITimeEvent timeEvent)
		{
			this.events.Remove(timeEvent);
			if (timeEvent.stopClock)
			{
				this.stopClockEvents.Remove(timeEvent);
			}
		}

		// Token: 0x06004873 RID: 18547 RVA: 0x001DB7C4 File Offset: 0x001D99C4
		public TITimeEvent FindEvent(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventDataTemplate)
		{
			foreach (TITimeEvent titimeEvent in this.events)
			{
				if (eventDataTemplate == null)
				{
					if (titimeEvent.eventDataTemplate != null)
					{
						continue;
					}
				}
				else if (titimeEvent.eventDataTemplateName != eventDataTemplate.dataName)
				{
					continue;
				}
				if (titimeEvent.eventName == eventName && titimeEvent.eventObject == eventObject && titimeEvent.eventObject2 == eventObject2)
				{
					return titimeEvent;
				}
			}
			return null;
		}

		// Token: 0x06004874 RID: 18548 RVA: 0x001DB864 File Offset: 0x001D9A64
		public TIDateTime ExtendEvent(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventTemplate, int value, TITimeQueueRepeatType unit)
		{
			TITimeEvent titimeEvent = this.FindEvent(eventName, eventObject, eventObject2, eventTemplate);
			if (titimeEvent != null)
			{
				TIDateTime tidateTime = new TIDateTime(titimeEvent.time);
				switch (unit)
				{
				case TITimeQueueRepeatType.Second:
					tidateTime.AddSeconds((double)value);
					goto IL_00A5;
				case TITimeQueueRepeatType.Minute:
					tidateTime.AddSeconds((double)(value * 60));
					goto IL_00A5;
				case TITimeQueueRepeatType.Hour:
					tidateTime.AddHours((double)value);
					goto IL_00A5;
				case TITimeQueueRepeatType.Day:
					tidateTime.AddDays((float)value);
					goto IL_00A5;
				case TITimeQueueRepeatType.Month:
					tidateTime.AddMonths(value);
					goto IL_00A5;
				case TITimeQueueRepeatType.Year:
					tidateTime.AddYears(value);
					goto IL_00A5;
				}
				Error.Log("Bad unit passed to TITimeQueue.ExtendEvent", Array.Empty<object>());
				IL_00A5:
				this.RemoveEvent(titimeEvent);
				TITimeEvent.CreateNewTimeEvent(tidateTime, eventObject, eventObject2, titimeEvent.eventDataTemplate, eventName, titimeEvent.stopClock, titimeEvent.pauseTime, titimeEvent.repeatType, titimeEvent.timeStep, true, titimeEvent.combatEvent);
				GameStateManager.RemoveGameState<TITimeEvent>(titimeEvent.ID, false);
				return tidateTime;
			}
			return null;
		}

		// Token: 0x06004875 RID: 18549 RVA: 0x001DB95C File Offset: 0x001D9B5C
		public void SubstituteStateInEvents(TIGameState oldState, TIGameState newState)
		{
			foreach (TITimeEvent titimeEvent in this.events)
			{
				if (titimeEvent.eventObject == oldState)
				{
					titimeEvent.eventObjectID = newState.ID;
				}
				if (titimeEvent.eventObject2 == oldState)
				{
					titimeEvent.eventObject2ID = newState.ID;
				}
			}
		}

		// Token: 0x06004876 RID: 18550 RVA: 0x001DB9DC File Offset: 0x001D9BDC
		public void CancelEvent(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventTemplate, TIDateTime eventTime)
		{
			List<TITimeEvent> list = new List<TITimeEvent>();
			foreach (TITimeEvent titimeEvent in this.events)
			{
				if (titimeEvent.eventName == eventName && titimeEvent.eventObject == eventObject && titimeEvent.eventObject2 == eventObject2 && titimeEvent.eventDataTemplate == eventTemplate && titimeEvent.time == eventTime)
				{
					list.Add(titimeEvent);
				}
			}
			foreach (TITimeEvent titimeEvent2 in list)
			{
				this.RemoveEvent(titimeEvent2);
				GameStateManager.RemoveGameState<TITimeEvent>(titimeEvent2.ID, false);
			}
		}

		// Token: 0x06004877 RID: 18551 RVA: 0x001DBAC4 File Offset: 0x001D9CC4
		public void CancelEvent(string eventName, TIGameState eventObject, TIGameState eventObject2, string eventTemplateName, TIDateTime eventTime)
		{
			List<TITimeEvent> list = new List<TITimeEvent>();
			foreach (TITimeEvent titimeEvent in this.events)
			{
				if (titimeEvent.eventName == eventName && titimeEvent.eventObject == eventObject && titimeEvent.eventObject2 == eventObject2 && titimeEvent.eventDataTemplateName == eventTemplateName && titimeEvent.time == eventTime)
				{
					list.Add(titimeEvent);
				}
			}
			foreach (TITimeEvent titimeEvent2 in list)
			{
				this.RemoveEvent(titimeEvent2);
				GameStateManager.RemoveGameState<TITimeEvent>(titimeEvent2.ID, false);
			}
		}

		// Token: 0x06004878 RID: 18552 RVA: 0x001DBBB0 File Offset: 0x001D9DB0
		public void CancelEvents(string eventName, TIGameState eventObject, TIGameState eventObject2, TIDataTemplate eventTemplate)
		{
			List<TITimeEvent> list = new List<TITimeEvent>();
			foreach (TITimeEvent titimeEvent in this.events)
			{
				if (titimeEvent.eventName == eventName && titimeEvent.eventObject == eventObject && titimeEvent.eventObject2 == eventObject2 && titimeEvent.eventDataTemplate == eventTemplate)
				{
					list.Add(titimeEvent);
				}
			}
			foreach (TITimeEvent titimeEvent2 in list)
			{
				this.RemoveEvent(titimeEvent2);
				GameStateManager.RemoveGameState<TITimeEvent>(titimeEvent2.ID, false);
			}
		}

		// Token: 0x06004879 RID: 18553 RVA: 0x001DBC88 File Offset: 0x001D9E88
		public void CancelAllTimeEventsForObject(TIGameState eventObject)
		{
			if (eventObject != null)
			{
				List<TITimeEvent> list = new List<TITimeEvent>();
				foreach (TITimeEvent titimeEvent in this.events)
				{
					if (titimeEvent.eventObjectID == eventObject.ID || titimeEvent.eventObject2ID == eventObject.ID)
					{
						list.Add(titimeEvent);
					}
				}
				foreach (TITimeEvent titimeEvent2 in list)
				{
					this.RemoveEvent(titimeEvent2);
					GameStateManager.RemoveGameState<TITimeEvent>(titimeEvent2.ID, false);
				}
			}
		}

		// Token: 0x0600487A RID: 18554 RVA: 0x001DBD60 File Offset: 0x001D9F60
		public void CancelAllTimeEventsByName(string eventName)
		{
			List<TITimeEvent> list = new List<TITimeEvent>();
			foreach (TITimeEvent titimeEvent in this.events)
			{
				if (titimeEvent.eventName == eventName)
				{
					list.Add(titimeEvent);
				}
			}
			foreach (TITimeEvent titimeEvent2 in list)
			{
				this.RemoveEvent(titimeEvent2);
				GameStateManager.RemoveGameState<TITimeEvent>(titimeEvent2.ID, false);
			}
		}

		// Token: 0x0600487B RID: 18555 RVA: 0x001DBE14 File Offset: 0x001DA014
		public void ClearQueue()
		{
			foreach (TITimeEvent titimeEvent in this.events)
			{
				GameStateManager.RemoveGameState<TITimeEvent>(titimeEvent.ID, false);
			}
			this.events.Clear();
			this.stopClockEvents.Clear();
		}

		// Token: 0x0600487C RID: 18556 RVA: 0x001DBE84 File Offset: 0x001DA084
		private void AddSorted(TITimeEvent evt)
		{
			if (this.events.Count == 0)
			{
				this.events.Add(evt);
				if (evt.stopClock)
				{
					this.stopClockEvents.Add(evt);
					return;
				}
			}
			else
			{
				TITimeQueue.TITimeEventComparer titimeEventComparer = new TITimeQueue.TITimeEventComparer();
				int num = this.events.BinarySearch(evt, titimeEventComparer);
				if (num < 0)
				{
					this.events.Insert(-num - 1, evt);
				}
				else
				{
					this.events.Insert(num, evt);
				}
				if (evt.stopClock)
				{
					int num2 = this.stopClockEvents.BinarySearch(evt, titimeEventComparer);
					if (num2 < 0)
					{
						this.stopClockEvents.Insert(-num2 - 1, evt);
						return;
					}
					this.stopClockEvents.Insert(num2, evt);
				}
			}
		}

		// Token: 0x0600487D RID: 18557 RVA: 0x001DBF2E File Offset: 0x001DA12E
		private TITimeEvent GetNextEvent()
		{
			if (this.events.Count <= 0)
			{
				return null;
			}
			return this.events[0];
		}

		// Token: 0x0600487E RID: 18558 RVA: 0x001DBF4C File Offset: 0x001DA14C
		private TITimeEvent GetNextStopClockEvent()
		{
			if (this.stopClockEvents.Count <= 0)
			{
				return null;
			}
			return this.stopClockEvents[0];
		}

		// Token: 0x04002A45 RID: 10821
		private GameTimeManager gameTime;

		// Token: 0x04002A46 RID: 10822
		private List<TITimeEvent> stopClockEvents;

		// Token: 0x02000F83 RID: 3971
		private class TITimeEventComparer : IComparer<TITimeEvent>
		{
			// Token: 0x06007E7B RID: 32379 RVA: 0x0031BAAC File Offset: 0x00319CAC
			public int Compare(TITimeEvent evt1, TITimeEvent evt2)
			{
				int num = evt1.time.ExportTime().CompareTo(evt2.time.ExportTime());
				if (num == 0)
				{
					return evt1.eventName.CompareTo(evt2.eventName);
				}
				return num;
			}
		}
	}
}
