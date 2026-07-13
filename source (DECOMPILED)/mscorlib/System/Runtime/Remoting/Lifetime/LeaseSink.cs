using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x02000777 RID: 1911
	internal class LeaseSink : IMessageSink
	{
		// Token: 0x06004ED4 RID: 20180 RVA: 0x0011CAB7 File Offset: 0x0011ACB7
		public LeaseSink(IMessageSink nextSink)
		{
			this._nextSink = nextSink;
		}

		// Token: 0x06004ED5 RID: 20181 RVA: 0x0011CAC6 File Offset: 0x0011ACC6
		public IMessage SyncProcessMessage(IMessage msg)
		{
			this.RenewLease(msg);
			return this._nextSink.SyncProcessMessage(msg);
		}

		// Token: 0x06004ED6 RID: 20182 RVA: 0x0011CADB File Offset: 0x0011ACDB
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			this.RenewLease(msg);
			return this._nextSink.AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x06004ED7 RID: 20183 RVA: 0x0011CAF4 File Offset: 0x0011ACF4
		private void RenewLease(IMessage msg)
		{
			ILease lease = ((ServerIdentity)RemotingServices.GetMessageTargetIdentity(msg)).Lease;
			if (lease != null && lease.CurrentLeaseTime < lease.RenewOnCallTime)
			{
				lease.Renew(lease.RenewOnCallTime);
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06004ED8 RID: 20184 RVA: 0x0011CB35 File Offset: 0x0011AD35
		public IMessageSink NextSink
		{
			get
			{
				return this._nextSink;
			}
		}

		// Token: 0x04002A0C RID: 10764
		private IMessageSink _nextSink;
	}
}
