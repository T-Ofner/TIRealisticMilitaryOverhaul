using System;

namespace System.Runtime.Remoting
{
	// Token: 0x02000750 RID: 1872
	internal class ClientIdentity : Identity
	{
		// Token: 0x06004D54 RID: 19796 RVA: 0x001170B7 File Offset: 0x001152B7
		public ClientIdentity(string objectUri, ObjRef objRef)
			: base(objectUri)
		{
			this._objRef = objRef;
			this._envoySink = ((this._objRef.EnvoyInfo != null) ? this._objRef.EnvoyInfo.EnvoySinks : null);
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06004D55 RID: 19797 RVA: 0x001170ED File Offset: 0x001152ED
		// (set) Token: 0x06004D56 RID: 19798 RVA: 0x001170FF File Offset: 0x001152FF
		public MarshalByRefObject ClientProxy
		{
			get
			{
				return (MarshalByRefObject)this._proxyReference.Target;
			}
			set
			{
				this._proxyReference = new WeakReference(value);
			}
		}

		// Token: 0x06004D57 RID: 19799 RVA: 0x0011710D File Offset: 0x0011530D
		public override ObjRef CreateObjRef(Type requestedType)
		{
			return this._objRef;
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06004D58 RID: 19800 RVA: 0x00117115 File Offset: 0x00115315
		public string TargetUri
		{
			get
			{
				return this._objRef.URI;
			}
		}

		// Token: 0x0400299B RID: 10651
		private WeakReference _proxyReference;
	}
}
