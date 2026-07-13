using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting
{
	// Token: 0x0200075F RID: 1887
	internal class ClientActivatedIdentity : ServerIdentity
	{
		// Token: 0x06004E17 RID: 19991 RVA: 0x0011A66A File Offset: 0x0011886A
		public ClientActivatedIdentity(string objectUri, Type objectType)
			: base(objectUri, null, objectType)
		{
		}

		// Token: 0x06004E18 RID: 19992 RVA: 0x0011A675 File Offset: 0x00118875
		public MarshalByRefObject GetServerObject()
		{
			return this._serverObject;
		}

		// Token: 0x06004E19 RID: 19993 RVA: 0x0011A67D File Offset: 0x0011887D
		public MarshalByRefObject GetClientProxy()
		{
			return this._targetThis;
		}

		// Token: 0x06004E1A RID: 19994 RVA: 0x0011A685 File Offset: 0x00118885
		public void SetClientProxy(MarshalByRefObject obj)
		{
			this._targetThis = obj;
		}

		// Token: 0x06004E1B RID: 19995 RVA: 0x0011A68E File Offset: 0x0011888E
		public override void OnLifetimeExpired()
		{
			base.OnLifetimeExpired();
			RemotingServices.DisposeIdentity(this);
		}

		// Token: 0x06004E1C RID: 19996 RVA: 0x0011A69C File Offset: 0x0011889C
		public override IMessage SyncObjectProcessMessage(IMessage msg)
		{
			if (this._serverSink == null)
			{
				bool flag = this._targetThis != null;
				this._serverSink = this._context.CreateServerObjectSinkChain(flag ? this._targetThis : this._serverObject, flag);
			}
			return this._serverSink.SyncProcessMessage(msg);
		}

		// Token: 0x06004E1D RID: 19997 RVA: 0x0011A6EC File Offset: 0x001188EC
		public override IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink)
		{
			if (this._serverSink == null)
			{
				bool flag = this._targetThis != null;
				this._serverSink = this._context.CreateServerObjectSinkChain(flag ? this._targetThis : this._serverObject, flag);
			}
			return this._serverSink.AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x040029D7 RID: 10711
		private MarshalByRefObject _targetThis;
	}
}
