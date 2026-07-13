using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Security;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x020007B4 RID: 1972
	[ComVisible(true)]
	public class ServerChannelSinkStack : IServerChannelSinkStack, IServerResponseChannelSinkStack
	{
		// Token: 0x06004FFC RID: 20476 RVA: 0x0011F235 File Offset: 0x0011D435
		[SecurityCritical]
		public Stream GetResponseStream(IMessage msg, ITransportHeaders headers)
		{
			if (this._sinkStack == null)
			{
				throw new RemotingException("The sink stack is empty");
			}
			return ((IServerChannelSink)this._sinkStack.Sink).GetResponseStream(this, this._sinkStack.State, msg, headers);
		}

		// Token: 0x06004FFD RID: 20477 RVA: 0x0011F270 File Offset: 0x0011D470
		[SecurityCritical]
		public object Pop(IServerChannelSink sink)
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

		// Token: 0x06004FFE RID: 20478 RVA: 0x0011F2B9 File Offset: 0x0011D4B9
		[SecurityCritical]
		public void Push(IServerChannelSink sink, object state)
		{
			this._sinkStack = new ChanelSinkStackEntry(sink, state, this._sinkStack);
		}

		// Token: 0x06004FFF RID: 20479 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[SecurityCritical]
		public void ServerCallback(IAsyncResult ar)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005000 RID: 20480 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityCritical]
		[MonoTODO]
		public void Store(IServerChannelSink sink, object state)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005001 RID: 20481 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityCritical]
		[MonoTODO]
		public void StoreAndDispatch(IServerChannelSink sink, object state)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005002 RID: 20482 RVA: 0x0011F2D0 File Offset: 0x0011D4D0
		[SecurityCritical]
		public void AsyncProcessResponse(IMessage msg, ITransportHeaders headers, Stream stream)
		{
			if (this._sinkStack == null)
			{
				throw new RemotingException("The current sink stack is empty");
			}
			ChanelSinkStackEntry sinkStack = this._sinkStack;
			this._sinkStack = this._sinkStack.Next;
			((IServerChannelSink)sinkStack.Sink).AsyncProcessResponse(this, sinkStack.State, msg, headers, stream);
		}

		// Token: 0x04002A62 RID: 10850
		private ChanelSinkStackEntry _sinkStack;
	}
}
