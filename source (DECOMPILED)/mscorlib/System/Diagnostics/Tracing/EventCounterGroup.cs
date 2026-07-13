using System;
using System.Collections.Generic;
using System.Threading;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000A94 RID: 2708
	internal class EventCounterGroup
	{
		// Token: 0x060062B2 RID: 25266 RVA: 0x00141E47 File Offset: 0x00140047
		internal EventCounterGroup(EventSource eventSource)
		{
			this._eventSource = eventSource;
			this._eventCounters = new List<EventCounter>();
			this.RegisterCommandCallback();
		}

		// Token: 0x060062B3 RID: 25267 RVA: 0x00141E68 File Offset: 0x00140068
		internal void Add(EventCounter eventCounter)
		{
			lock (this)
			{
				this._eventCounters.Add(eventCounter);
			}
		}

		// Token: 0x060062B4 RID: 25268 RVA: 0x00141EAC File Offset: 0x001400AC
		internal void Remove(EventCounter eventCounter)
		{
			lock (this)
			{
				this._eventCounters.Remove(eventCounter);
			}
		}

		// Token: 0x060062B5 RID: 25269 RVA: 0x00141EF0 File Offset: 0x001400F0
		private void RegisterCommandCallback()
		{
			this._eventSource.EventCommandExecuted += this.OnEventSourceCommand;
		}

		// Token: 0x060062B6 RID: 25270 RVA: 0x00141F0C File Offset: 0x0014010C
		private void OnEventSourceCommand(object sender, EventCommandEventArgs e)
		{
			string text;
			float num;
			if ((e.Command == EventCommand.Enable || e.Command == EventCommand.Update) && e.Arguments.TryGetValue("EventCounterIntervalSec", out text) && float.TryParse(text, out num))
			{
				lock (this)
				{
					this.EnableTimer(num);
				}
			}
		}

		// Token: 0x060062B7 RID: 25271 RVA: 0x00141F78 File Offset: 0x00140178
		private static void EnsureEventSourceIndexAvailable(int eventSourceIndex)
		{
			if (EventCounterGroup.s_eventCounterGroups == null)
			{
				EventCounterGroup.s_eventCounterGroups = new WeakReference<EventCounterGroup>[eventSourceIndex + 1];
				return;
			}
			if (eventSourceIndex >= EventCounterGroup.s_eventCounterGroups.Length)
			{
				WeakReference<EventCounterGroup>[] array = new WeakReference<EventCounterGroup>[eventSourceIndex + 1];
				Array.Copy(EventCounterGroup.s_eventCounterGroups, 0, array, 0, EventCounterGroup.s_eventCounterGroups.Length);
				EventCounterGroup.s_eventCounterGroups = array;
			}
		}

		// Token: 0x060062B8 RID: 25272 RVA: 0x00141FC8 File Offset: 0x001401C8
		internal static EventCounterGroup GetEventCounterGroup(EventSource eventSource)
		{
			object obj = EventCounterGroup.s_eventCounterGroupsLock;
			EventCounterGroup eventCounterGroup2;
			lock (obj)
			{
				int num = EventListenerHelper.EventSourceIndex(eventSource);
				EventCounterGroup.EnsureEventSourceIndexAvailable(num);
				WeakReference<EventCounterGroup> weakReference = EventCounterGroup.s_eventCounterGroups[num];
				EventCounterGroup eventCounterGroup = null;
				if (weakReference == null || !weakReference.TryGetTarget(out eventCounterGroup))
				{
					eventCounterGroup = new EventCounterGroup(eventSource);
					EventCounterGroup.s_eventCounterGroups[num] = new WeakReference<EventCounterGroup>(eventCounterGroup);
				}
				eventCounterGroup2 = eventCounterGroup;
			}
			return eventCounterGroup2;
		}

		// Token: 0x060062B9 RID: 25273 RVA: 0x00142044 File Offset: 0x00140244
		private void DisposeTimer()
		{
			if (this._pollingTimer != null)
			{
				this._pollingTimer.Dispose();
				this._pollingTimer = null;
			}
		}

		// Token: 0x060062BA RID: 25274 RVA: 0x00142060 File Offset: 0x00140260
		private void EnableTimer(float pollingIntervalInSeconds)
		{
			if (pollingIntervalInSeconds <= 0f)
			{
				this.DisposeTimer();
				this._pollingIntervalInMilliseconds = 0;
			}
			else if (this._pollingIntervalInMilliseconds == 0 || pollingIntervalInSeconds * 1000f < (float)this._pollingIntervalInMilliseconds)
			{
				this._pollingIntervalInMilliseconds = (int)(pollingIntervalInSeconds * 1000f);
				this.DisposeTimer();
				this._timeStampSinceCollectionStarted = DateTime.UtcNow;
				this._pollingTimer = new Timer(new TimerCallback(this.OnTimer), null, this._pollingIntervalInMilliseconds, this._pollingIntervalInMilliseconds);
			}
			this.OnTimer(null);
		}

		// Token: 0x060062BB RID: 25275 RVA: 0x001420E8 File Offset: 0x001402E8
		private void OnTimer(object state)
		{
			lock (this)
			{
				if (this._eventSource.IsEnabled())
				{
					DateTime utcNow = DateTime.UtcNow;
					TimeSpan timeSpan = utcNow - this._timeStampSinceCollectionStarted;
					foreach (EventCounter eventCounter in this._eventCounters)
					{
						EventCounterPayload eventCounterPayload = eventCounter.GetEventCounterPayload();
						eventCounterPayload.IntervalSec = (float)timeSpan.TotalSeconds;
						this._eventSource.Write<EventCounterGroup.PayloadType>("EventCounters", new EventSourceOptions
						{
							Level = EventLevel.LogAlways
						}, new EventCounterGroup.PayloadType(eventCounterPayload));
					}
					this._timeStampSinceCollectionStarted = utcNow;
				}
				else
				{
					this.DisposeTimer();
				}
			}
		}

		// Token: 0x0400312B RID: 12587
		private readonly EventSource _eventSource;

		// Token: 0x0400312C RID: 12588
		private readonly List<EventCounter> _eventCounters;

		// Token: 0x0400312D RID: 12589
		private static WeakReference<EventCounterGroup>[] s_eventCounterGroups;

		// Token: 0x0400312E RID: 12590
		private static readonly object s_eventCounterGroupsLock = new object();

		// Token: 0x0400312F RID: 12591
		private DateTime _timeStampSinceCollectionStarted;

		// Token: 0x04003130 RID: 12592
		private int _pollingIntervalInMilliseconds;

		// Token: 0x04003131 RID: 12593
		private Timer _pollingTimer;

		// Token: 0x02000A95 RID: 2709
		[EventData]
		private class PayloadType
		{
			// Token: 0x060062BD RID: 25277 RVA: 0x001421D8 File Offset: 0x001403D8
			public PayloadType(EventCounterPayload payload)
			{
				this.Payload = payload;
			}

			// Token: 0x170011BD RID: 4541
			// (get) Token: 0x060062BE RID: 25278 RVA: 0x001421E7 File Offset: 0x001403E7
			// (set) Token: 0x060062BF RID: 25279 RVA: 0x001421EF File Offset: 0x001403EF
			public EventCounterPayload Payload { get; set; }
		}
	}
}
