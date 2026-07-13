using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007A9 RID: 1961
	[ComVisible(true)]
	public interface IClientChannelSinkStack : IClientResponseChannelSinkStack
	{
		// Token: 0x06004FE2 RID: 20450
		object Pop(IClientChannelSink sink);

		// Token: 0x06004FE3 RID: 20451
		void Push(IClientChannelSink sink, object state);
	}
}
