using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B11 RID: 2833
	internal class EventDispatcher
	{
		// Token: 0x060065D3 RID: 26067 RVA: 0x0014E4C3 File Offset: 0x0014C6C3
		internal EventDispatcher(EventDispatcher next, bool[] eventEnabled, EventListener listener)
		{
			this.m_Next = next;
			this.m_EventEnabled = eventEnabled;
			this.m_Listener = listener;
		}

		// Token: 0x040032B4 RID: 12980
		internal readonly EventListener m_Listener;

		// Token: 0x040032B5 RID: 12981
		internal bool[] m_EventEnabled;

		// Token: 0x040032B6 RID: 12982
		internal bool m_activityFilteringEnabled;

		// Token: 0x040032B7 RID: 12983
		internal EventDispatcher m_Next;
	}
}
