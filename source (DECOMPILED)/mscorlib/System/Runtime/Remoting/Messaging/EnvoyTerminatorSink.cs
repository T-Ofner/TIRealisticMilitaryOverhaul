using System;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000805 RID: 2053
	[Serializable]
	internal class EnvoyTerminatorSink : IMessageSink
	{
		// Token: 0x06005234 RID: 21044 RVA: 0x00122DE5 File Offset: 0x00120FE5
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return Thread.CurrentContext.GetClientContextSinkChain().SyncProcessMessage(msg);
		}

		// Token: 0x06005235 RID: 21045 RVA: 0x00122DF7 File Offset: 0x00120FF7
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return Thread.CurrentContext.GetClientContextSinkChain().AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06005236 RID: 21046 RVA: 0x0000A42E File Offset: 0x0000862E
		public IMessageSink NextSink
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04002B06 RID: 11014
		public static EnvoyTerminatorSink Instance = new EnvoyTerminatorSink();
	}
}
