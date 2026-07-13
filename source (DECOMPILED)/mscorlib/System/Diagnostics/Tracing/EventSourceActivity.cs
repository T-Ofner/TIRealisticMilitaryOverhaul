using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AA7 RID: 2727
	internal sealed class EventSourceActivity : IDisposable
	{
		// Token: 0x06006314 RID: 25364 RVA: 0x00142CEA File Offset: 0x00140EEA
		public EventSourceActivity(EventSource eventSource)
		{
			if (eventSource == null)
			{
				throw new ArgumentNullException("eventSource");
			}
			this.eventSource = eventSource;
		}

		// Token: 0x06006315 RID: 25365 RVA: 0x00142D07 File Offset: 0x00140F07
		public static implicit operator EventSourceActivity(EventSource eventSource)
		{
			return new EventSourceActivity(eventSource);
		}

		// Token: 0x170011CD RID: 4557
		// (get) Token: 0x06006316 RID: 25366 RVA: 0x00142D0F File Offset: 0x00140F0F
		public EventSource EventSource
		{
			get
			{
				return this.eventSource;
			}
		}

		// Token: 0x170011CE RID: 4558
		// (get) Token: 0x06006317 RID: 25367 RVA: 0x00142D17 File Offset: 0x00140F17
		public Guid Id
		{
			get
			{
				return this.activityId;
			}
		}

		// Token: 0x06006318 RID: 25368 RVA: 0x00142D1F File Offset: 0x00140F1F
		public EventSourceActivity Start<T>(string eventName, EventSourceOptions options, T data)
		{
			return this.Start<T>(eventName, ref options, ref data);
		}

		// Token: 0x06006319 RID: 25369 RVA: 0x00142D2C File Offset: 0x00140F2C
		public EventSourceActivity Start(string eventName)
		{
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			EmptyStruct emptyStruct = default(EmptyStruct);
			return this.Start<EmptyStruct>(eventName, ref eventSourceOptions, ref emptyStruct);
		}

		// Token: 0x0600631A RID: 25370 RVA: 0x00142D54 File Offset: 0x00140F54
		public EventSourceActivity Start(string eventName, EventSourceOptions options)
		{
			EmptyStruct emptyStruct = default(EmptyStruct);
			return this.Start<EmptyStruct>(eventName, ref options, ref emptyStruct);
		}

		// Token: 0x0600631B RID: 25371 RVA: 0x00142D74 File Offset: 0x00140F74
		public EventSourceActivity Start<T>(string eventName, T data)
		{
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			return this.Start<T>(eventName, ref eventSourceOptions, ref data);
		}

		// Token: 0x0600631C RID: 25372 RVA: 0x00142D94 File Offset: 0x00140F94
		public void Stop<T>(T data)
		{
			this.Stop<T>(null, ref data);
		}

		// Token: 0x0600631D RID: 25373 RVA: 0x00142DA0 File Offset: 0x00140FA0
		public void Stop<T>(string eventName)
		{
			EmptyStruct emptyStruct = default(EmptyStruct);
			this.Stop<EmptyStruct>(eventName, ref emptyStruct);
		}

		// Token: 0x0600631E RID: 25374 RVA: 0x00142DBE File Offset: 0x00140FBE
		public void Stop<T>(string eventName, T data)
		{
			this.Stop<T>(eventName, ref data);
		}

		// Token: 0x0600631F RID: 25375 RVA: 0x00142DC9 File Offset: 0x00140FC9
		public void Write<T>(string eventName, EventSourceOptions options, T data)
		{
			this.Write<T>(this.eventSource, eventName, ref options, ref data);
		}

		// Token: 0x06006320 RID: 25376 RVA: 0x00142DDC File Offset: 0x00140FDC
		public void Write<T>(string eventName, T data)
		{
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			this.Write<T>(this.eventSource, eventName, ref eventSourceOptions, ref data);
		}

		// Token: 0x06006321 RID: 25377 RVA: 0x00142E04 File Offset: 0x00141004
		public void Write(string eventName, EventSourceOptions options)
		{
			EmptyStruct emptyStruct = default(EmptyStruct);
			this.Write<EmptyStruct>(this.eventSource, eventName, ref options, ref emptyStruct);
		}

		// Token: 0x06006322 RID: 25378 RVA: 0x00142E2C File Offset: 0x0014102C
		public void Write(string eventName)
		{
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			EmptyStruct emptyStruct = default(EmptyStruct);
			this.Write<EmptyStruct>(this.eventSource, eventName, ref eventSourceOptions, ref emptyStruct);
		}

		// Token: 0x06006323 RID: 25379 RVA: 0x00142E5A File Offset: 0x0014105A
		public void Write<T>(EventSource source, string eventName, EventSourceOptions options, T data)
		{
			this.Write<T>(source, eventName, ref options, ref data);
		}

		// Token: 0x06006324 RID: 25380 RVA: 0x00142E68 File Offset: 0x00141068
		public void Dispose()
		{
			if (this.state == EventSourceActivity.State.Started)
			{
				EmptyStruct emptyStruct = default(EmptyStruct);
				this.Stop<EmptyStruct>(null, ref emptyStruct);
			}
		}

		// Token: 0x06006325 RID: 25381 RVA: 0x00142E90 File Offset: 0x00141090
		private EventSourceActivity Start<T>(string eventName, ref EventSourceOptions options, ref T data)
		{
			if (this.state != EventSourceActivity.State.Started)
			{
				throw new InvalidOperationException();
			}
			if (!this.eventSource.IsEnabled())
			{
				return this;
			}
			EventSourceActivity eventSourceActivity = new EventSourceActivity(this.eventSource);
			if (!this.eventSource.IsEnabled(options.Level, options.Keywords))
			{
				Guid id = this.Id;
				eventSourceActivity.activityId = Guid.NewGuid();
				eventSourceActivity.startStopOptions = options;
				eventSourceActivity.eventName = eventName;
				eventSourceActivity.startStopOptions.Opcode = EventOpcode.Start;
				this.eventSource.Write<T>(eventName, ref eventSourceActivity.startStopOptions, ref eventSourceActivity.activityId, ref id, ref data);
			}
			else
			{
				eventSourceActivity.activityId = this.Id;
			}
			return eventSourceActivity;
		}

		// Token: 0x06006326 RID: 25382 RVA: 0x00142F3A File Offset: 0x0014113A
		private void Write<T>(EventSource eventSource, string eventName, ref EventSourceOptions options, ref T data)
		{
			if (this.state != EventSourceActivity.State.Started)
			{
				throw new InvalidOperationException();
			}
			if (eventName == null)
			{
				throw new ArgumentNullException();
			}
			eventSource.Write<T>(eventName, ref options, ref this.activityId, ref EventSourceActivity.s_empty, ref data);
		}

		// Token: 0x06006327 RID: 25383 RVA: 0x00142F68 File Offset: 0x00141168
		private void Stop<T>(string eventName, ref T data)
		{
			if (this.state != EventSourceActivity.State.Started)
			{
				throw new InvalidOperationException();
			}
			if (!this.StartEventWasFired)
			{
				return;
			}
			this.state = EventSourceActivity.State.Stopped;
			if (eventName == null)
			{
				eventName = this.eventName;
				if (eventName.EndsWith("Start"))
				{
					eventName = eventName.Substring(0, eventName.Length - 5);
				}
				eventName += "Stop";
			}
			this.startStopOptions.Opcode = EventOpcode.Stop;
			this.eventSource.Write<T>(eventName, ref this.startStopOptions, ref this.activityId, ref EventSourceActivity.s_empty, ref data);
		}

		// Token: 0x170011CF RID: 4559
		// (get) Token: 0x06006328 RID: 25384 RVA: 0x00142FF3 File Offset: 0x001411F3
		private bool StartEventWasFired
		{
			get
			{
				return this.eventName != null;
			}
		}

		// Token: 0x0400315C RID: 12636
		private readonly EventSource eventSource;

		// Token: 0x0400315D RID: 12637
		private EventSourceOptions startStopOptions;

		// Token: 0x0400315E RID: 12638
		internal Guid activityId;

		// Token: 0x0400315F RID: 12639
		private EventSourceActivity.State state;

		// Token: 0x04003160 RID: 12640
		private string eventName;

		// Token: 0x04003161 RID: 12641
		internal static Guid s_empty;

		// Token: 0x02000AA8 RID: 2728
		private enum State
		{
			// Token: 0x04003163 RID: 12643
			Started,
			// Token: 0x04003164 RID: 12644
			Stopped
		}
	}
}
