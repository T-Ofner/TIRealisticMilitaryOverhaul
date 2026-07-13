using System;
using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000801 RID: 2049
	internal class ClientContextReplySink : IMessageSink
	{
		// Token: 0x06005214 RID: 21012 RVA: 0x0012299F File Offset: 0x00120B9F
		public ClientContextReplySink(Context ctx, IMessageSink replySink)
		{
			this._replySink = replySink;
			this._context = ctx;
		}

		// Token: 0x06005215 RID: 21013 RVA: 0x001229B5 File Offset: 0x00120BB5
		public IMessage SyncProcessMessage(IMessage msg)
		{
			Context.NotifyGlobalDynamicSinks(false, msg, true, true);
			this._context.NotifyDynamicSinks(false, msg, true, true);
			return this._replySink.SyncProcessMessage(msg);
		}

		// Token: 0x06005216 RID: 21014 RVA: 0x00014B5A File Offset: 0x00012D5A
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06005217 RID: 21015 RVA: 0x001229DB File Offset: 0x00120BDB
		public IMessageSink NextSink
		{
			get
			{
				return this._replySink;
			}
		}

		// Token: 0x04002AFC RID: 11004
		private IMessageSink _replySink;

		// Token: 0x04002AFD RID: 11005
		private Context _context;
	}
}
