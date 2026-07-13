using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x0200079A RID: 1946
	[ComVisible(true)]
	public class ClientChannelSinkStack : IClientChannelSinkStack, IClientResponseChannelSinkStack
	{
		// Token: 0x06004FA4 RID: 20388 RVA: 0x00002111 File Offset: 0x00000311
		public ClientChannelSinkStack()
		{
		}

		// Token: 0x06004FA5 RID: 20389 RVA: 0x0011ECB4 File Offset: 0x0011CEB4
		public ClientChannelSinkStack(IMessageSink replySink)
		{
			this._replySink = replySink;
		}

		// Token: 0x06004FA6 RID: 20390 RVA: 0x0011ECC4 File Offset: 0x0011CEC4
		[SecurityCritical]
		public void AsyncProcessResponse(ITransportHeaders headers, Stream stream)
		{
			if (this._sinkStack == null)
			{
				throw new RemotingException("The current sink stack is empty");
			}
			ChanelSinkStackEntry sinkStack = this._sinkStack;
			this._sinkStack = this._sinkStack.Next;
			((IClientChannelSink)sinkStack.Sink).AsyncProcessResponse(this, sinkStack.State, headers, stream);
		}

		// Token: 0x06004FA7 RID: 20391 RVA: 0x0011ED15 File Offset: 0x0011CF15
		[SecurityCritical]
		public void DispatchException(Exception e)
		{
			this.DispatchReplyMessage(new ReturnMessage(e, null));
		}

		// Token: 0x06004FA8 RID: 20392 RVA: 0x0011ED24 File Offset: 0x0011CF24
		[SecurityCritical]
		public void DispatchReplyMessage(IMessage msg)
		{
			if (this._replySink != null)
			{
				this._replySink.SyncProcessMessage(msg);
			}
		}

		// Token: 0x06004FA9 RID: 20393 RVA: 0x0011ED3C File Offset: 0x0011CF3C
		[SecurityCritical]
		public object Pop(IClientChannelSink sink)
		{
			while (this._sinkStack != null)
			{
				ChanelSinkStackEntry sinkStack = this._sinkStack;
				this._sinkStack = this._sinkStack.Next;
				if (sinkStack.Sink == sink)
				{
					return sinkStack.State;
				}
			}
			throw new RemotingException("The current sink stack is empty, or the specified sink was never pushed onto the current stack");
		}

		// Token: 0x06004FAA RID: 20394 RVA: 0x0011ED85 File Offset: 0x0011CF85
		[SecurityCritical]
		public void Push(IClientChannelSink sink, object state)
		{
			this._sinkStack = new ChanelSinkStackEntry(sink, state, this._sinkStack);
		}

		// Token: 0x04002A54 RID: 10836
		private IMessageSink _replySink;

		// Token: 0x04002A55 RID: 10837
		private ChanelSinkStackEntry _sinkStack;
	}
}
