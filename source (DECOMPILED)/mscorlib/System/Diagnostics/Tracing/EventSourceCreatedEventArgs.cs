using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B03 RID: 2819
	public class EventSourceCreatedEventArgs : EventArgs
	{
		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x06006567 RID: 25959 RVA: 0x0014D5B4 File Offset: 0x0014B7B4
		// (set) Token: 0x06006568 RID: 25960 RVA: 0x0014D5BC File Offset: 0x0014B7BC
		public EventSource EventSource { get; internal set; }
	}
}
