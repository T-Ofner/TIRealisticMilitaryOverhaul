using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000798 RID: 1944
	internal class ExceptionFilterSink : IMessageSink
	{
		// Token: 0x06004F9F RID: 20383 RVA: 0x0011EC60 File Offset: 0x0011CE60
		public ExceptionFilterSink(IMessage call, IMessageSink next)
		{
			this._call = call;
			this._next = next;
		}

		// Token: 0x06004FA0 RID: 20384 RVA: 0x0011EC76 File Offset: 0x0011CE76
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return this._next.SyncProcessMessage(ChannelServices.CheckReturnMessage(this._call, msg));
		}

		// Token: 0x06004FA1 RID: 20385 RVA: 0x0007ED46 File Offset: 0x0007CF46
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06004FA2 RID: 20386 RVA: 0x0011EC8F File Offset: 0x0011CE8F
		public IMessageSink NextSink
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x04002A4F RID: 10831
		private IMessageSink _next;

		// Token: 0x04002A50 RID: 10832
		private IMessage _call;
	}
}
