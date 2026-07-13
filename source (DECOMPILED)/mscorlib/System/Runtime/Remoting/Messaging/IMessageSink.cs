using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200080C RID: 2060
	[ComVisible(true)]
	public interface IMessageSink
	{
		// Token: 0x06005259 RID: 21081
		IMessage SyncProcessMessage(IMessage msg);

		// Token: 0x0600525A RID: 21082
		IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink);

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x0600525B RID: 21083
		IMessageSink NextSink { get; }
	}
}
