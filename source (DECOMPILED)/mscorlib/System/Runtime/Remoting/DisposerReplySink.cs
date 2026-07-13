using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting
{
	// Token: 0x02000762 RID: 1890
	internal class DisposerReplySink : IMessageSink
	{
		// Token: 0x06004E25 RID: 20005 RVA: 0x0011A8E1 File Offset: 0x00118AE1
		public DisposerReplySink(IMessageSink next, IDisposable disposable)
		{
			this._next = next;
			this._disposable = disposable;
		}

		// Token: 0x06004E26 RID: 20006 RVA: 0x0011A8F7 File Offset: 0x00118AF7
		public IMessage SyncProcessMessage(IMessage msg)
		{
			this._disposable.Dispose();
			return this._next.SyncProcessMessage(msg);
		}

		// Token: 0x06004E27 RID: 20007 RVA: 0x00014B5A File Offset: 0x00012D5A
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06004E28 RID: 20008 RVA: 0x0011A910 File Offset: 0x00118B10
		public IMessageSink NextSink
		{
			get
			{
				return this._next;
			}
		}

		// Token: 0x040029D8 RID: 10712
		private IMessageSink _next;

		// Token: 0x040029D9 RID: 10713
		private IDisposable _disposable;
	}
}
