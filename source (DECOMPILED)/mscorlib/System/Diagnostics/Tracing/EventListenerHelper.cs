using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000A96 RID: 2710
	internal class EventListenerHelper : EventListener
	{
		// Token: 0x060062C0 RID: 25280 RVA: 0x001421F8 File Offset: 0x001403F8
		public new static int EventSourceIndex(EventSource eventSource)
		{
			return EventListener.EventSourceIndex(eventSource);
		}

		// Token: 0x060062C1 RID: 25281 RVA: 0x00002194 File Offset: 0x00000394
		protected internal override void OnEventWritten(EventWrittenEventArgs eventData)
		{
		}
	}
}
