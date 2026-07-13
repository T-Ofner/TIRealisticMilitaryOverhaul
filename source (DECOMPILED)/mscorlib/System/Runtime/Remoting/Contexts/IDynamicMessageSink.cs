using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x0200078B RID: 1931
	[ComVisible(true)]
	public interface IDynamicMessageSink
	{
		// Token: 0x06004F39 RID: 20281
		void ProcessMessageFinish(IMessage replyMsg, bool bCliSide, bool bAsync);

		// Token: 0x06004F3A RID: 20282
		void ProcessMessageStart(IMessage reqMsg, bool bCliSide, bool bAsync);
	}
}
