using System;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000799 RID: 1945
	internal class ChanelSinkStackEntry
	{
		// Token: 0x06004FA3 RID: 20387 RVA: 0x0011EC97 File Offset: 0x0011CE97
		public ChanelSinkStackEntry(IChannelSinkBase sink, object state, ChanelSinkStackEntry next)
		{
			this.Sink = sink;
			this.State = state;
			this.Next = next;
		}

		// Token: 0x04002A51 RID: 10833
		public IChannelSinkBase Sink;

		// Token: 0x04002A52 RID: 10834
		public object State;

		// Token: 0x04002A53 RID: 10835
		public ChanelSinkStackEntry Next;
	}
}
