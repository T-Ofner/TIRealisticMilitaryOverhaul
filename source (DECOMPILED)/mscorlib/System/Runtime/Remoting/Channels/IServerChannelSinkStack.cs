using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007B0 RID: 1968
	[ComVisible(true)]
	public interface IServerChannelSinkStack : IServerResponseChannelSinkStack
	{
		// Token: 0x06004FF1 RID: 20465
		object Pop(IServerChannelSink sink);

		// Token: 0x06004FF2 RID: 20466
		void Push(IServerChannelSink sink, object state);

		// Token: 0x06004FF3 RID: 20467
		void ServerCallback(IAsyncResult ar);

		// Token: 0x06004FF4 RID: 20468
		void Store(IServerChannelSink sink, object state);

		// Token: 0x06004FF5 RID: 20469
		void StoreAndDispatch(IServerChannelSink sink, object state);
	}
}
