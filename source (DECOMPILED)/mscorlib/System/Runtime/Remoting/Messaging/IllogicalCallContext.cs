using System;
using System.Collections;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020007F1 RID: 2033
	internal class IllogicalCallContext
	{
		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x0600519C RID: 20892 RVA: 0x001211F0 File Offset: 0x0011F3F0
		private Hashtable Datastore
		{
			get
			{
				if (this.m_Datastore == null)
				{
					this.m_Datastore = new Hashtable();
				}
				return this.m_Datastore;
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x0600519D RID: 20893 RVA: 0x0012120B File Offset: 0x0011F40B
		// (set) Token: 0x0600519E RID: 20894 RVA: 0x00121213 File Offset: 0x0011F413
		internal object HostContext
		{
			get
			{
				return this.m_HostContext;
			}
			set
			{
				this.m_HostContext = value;
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x0600519F RID: 20895 RVA: 0x0012121C File Offset: 0x0011F41C
		internal bool HasUserData
		{
			get
			{
				return this.m_Datastore != null && this.m_Datastore.Count > 0;
			}
		}

		// Token: 0x060051A0 RID: 20896 RVA: 0x00121236 File Offset: 0x0011F436
		public void FreeNamedDataSlot(string name)
		{
			this.Datastore.Remove(name);
		}

		// Token: 0x060051A1 RID: 20897 RVA: 0x00121244 File Offset: 0x0011F444
		public object GetData(string name)
		{
			return this.Datastore[name];
		}

		// Token: 0x060051A2 RID: 20898 RVA: 0x00121252 File Offset: 0x0011F452
		public void SetData(string name, object data)
		{
			this.Datastore[name] = data;
		}

		// Token: 0x060051A3 RID: 20899 RVA: 0x00121264 File Offset: 0x0011F464
		public IllogicalCallContext CreateCopy()
		{
			IllogicalCallContext illogicalCallContext = new IllogicalCallContext();
			illogicalCallContext.HostContext = this.HostContext;
			if (this.HasUserData)
			{
				IDictionaryEnumerator enumerator = this.m_Datastore.GetEnumerator();
				while (enumerator.MoveNext())
				{
					illogicalCallContext.Datastore[(string)enumerator.Key] = enumerator.Value;
				}
			}
			return illogicalCallContext;
		}

		// Token: 0x04002AC3 RID: 10947
		private Hashtable m_Datastore;

		// Token: 0x04002AC4 RID: 10948
		private object m_HostContext;

		// Token: 0x020007F2 RID: 2034
		internal struct Reader
		{
			// Token: 0x060051A5 RID: 20901 RVA: 0x001212BE File Offset: 0x0011F4BE
			public Reader(IllogicalCallContext ctx)
			{
				this.m_ctx = ctx;
			}

			// Token: 0x17000DDF RID: 3551
			// (get) Token: 0x060051A6 RID: 20902 RVA: 0x001212C7 File Offset: 0x0011F4C7
			public bool IsNull
			{
				get
				{
					return this.m_ctx == null;
				}
			}

			// Token: 0x060051A7 RID: 20903 RVA: 0x001212D2 File Offset: 0x0011F4D2
			[SecurityCritical]
			public object GetData(string name)
			{
				if (!this.IsNull)
				{
					return this.m_ctx.GetData(name);
				}
				return null;
			}

			// Token: 0x17000DE0 RID: 3552
			// (get) Token: 0x060051A8 RID: 20904 RVA: 0x001212EA File Offset: 0x0011F4EA
			public object HostContext
			{
				get
				{
					if (!this.IsNull)
					{
						return this.m_ctx.HostContext;
					}
					return null;
				}
			}

			// Token: 0x04002AC5 RID: 10949
			private IllogicalCallContext m_ctx;
		}
	}
}
