using System;
using System.Collections.Generic;
using Unity;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B02 RID: 2818
	public class EventCommandEventArgs : EventArgs
	{
		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x0600655F RID: 25951 RVA: 0x0014D4DA File Offset: 0x0014B6DA
		// (set) Token: 0x06006560 RID: 25952 RVA: 0x0014D4E2 File Offset: 0x0014B6E2
		public EventCommand Command { get; internal set; }

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x06006561 RID: 25953 RVA: 0x0014D4EB File Offset: 0x0014B6EB
		// (set) Token: 0x06006562 RID: 25954 RVA: 0x0014D4F3 File Offset: 0x0014B6F3
		public IDictionary<string, string> Arguments { get; internal set; }

		// Token: 0x06006563 RID: 25955 RVA: 0x0014D4FC File Offset: 0x0014B6FC
		public bool EnableEvent(int eventId)
		{
			if (this.Command != EventCommand.Enable && this.Command != EventCommand.Disable)
			{
				throw new InvalidOperationException();
			}
			return this.eventSource.EnableEventForDispatcher(this.dispatcher, eventId, true);
		}

		// Token: 0x06006564 RID: 25956 RVA: 0x0014D52B File Offset: 0x0014B72B
		public bool DisableEvent(int eventId)
		{
			if (this.Command != EventCommand.Enable && this.Command != EventCommand.Disable)
			{
				throw new InvalidOperationException();
			}
			return this.eventSource.EnableEventForDispatcher(this.dispatcher, eventId, false);
		}

		// Token: 0x06006565 RID: 25957 RVA: 0x0014D55C File Offset: 0x0014B75C
		internal EventCommandEventArgs(EventCommand command, IDictionary<string, string> arguments, EventSource eventSource, EventListener listener, int perEventSourceSessionId, int etwSessionId, bool enable, EventLevel level, EventKeywords matchAnyKeyword)
		{
			this.Command = command;
			this.Arguments = arguments;
			this.eventSource = eventSource;
			this.listener = listener;
			this.perEventSourceSessionId = perEventSourceSessionId;
			this.etwSessionId = etwSessionId;
			this.enable = enable;
			this.level = level;
			this.matchAnyKeyword = matchAnyKeyword;
		}

		// Token: 0x06006566 RID: 25958 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal EventCommandEventArgs()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x0400326F RID: 12911
		internal EventSource eventSource;

		// Token: 0x04003270 RID: 12912
		internal EventDispatcher dispatcher;

		// Token: 0x04003271 RID: 12913
		internal EventListener listener;

		// Token: 0x04003272 RID: 12914
		internal int perEventSourceSessionId;

		// Token: 0x04003273 RID: 12915
		internal int etwSessionId;

		// Token: 0x04003274 RID: 12916
		internal bool enable;

		// Token: 0x04003275 RID: 12917
		internal EventLevel level;

		// Token: 0x04003276 RID: 12918
		internal EventKeywords matchAnyKeyword;

		// Token: 0x04003277 RID: 12919
		internal EventCommandEventArgs nextCommand;
	}
}
