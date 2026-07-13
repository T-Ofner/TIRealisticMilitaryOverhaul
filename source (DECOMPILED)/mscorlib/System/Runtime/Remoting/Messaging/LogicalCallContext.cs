using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Principal;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020007F3 RID: 2035
	[ComVisible(true)]
	[SecurityCritical]
	[Serializable]
	public sealed class LogicalCallContext : ISerializable, ICloneable
	{
		// Token: 0x060051A9 RID: 20905 RVA: 0x00002111 File Offset: 0x00000311
		internal LogicalCallContext()
		{
		}

		// Token: 0x060051AA RID: 20906 RVA: 0x00121304 File Offset: 0x0011F504
		[SecurityCritical]
		internal LogicalCallContext(SerializationInfo info, StreamingContext context)
		{
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Name.Equals("__RemotingData"))
				{
					this.m_RemotingData = (CallContextRemotingData)enumerator.Value;
				}
				else if (enumerator.Name.Equals("__SecurityData"))
				{
					if (context.State == StreamingContextStates.CrossAppDomain)
					{
						this.m_SecurityData = (CallContextSecurityData)enumerator.Value;
					}
				}
				else if (enumerator.Name.Equals("__HostContext"))
				{
					this.m_HostContext = enumerator.Value;
				}
				else if (enumerator.Name.Equals("__CorrelationMgrSlotPresent"))
				{
					this.m_IsCorrelationMgr = (bool)enumerator.Value;
				}
				else
				{
					this.Datastore[enumerator.Name] = enumerator.Value;
				}
			}
		}

		// Token: 0x060051AB RID: 20907 RVA: 0x001213E8 File Offset: 0x0011F5E8
		[SecurityCritical]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.SetType(LogicalCallContext.s_callContextType);
			if (this.m_RemotingData != null)
			{
				info.AddValue("__RemotingData", this.m_RemotingData);
			}
			if (this.m_SecurityData != null && context.State == StreamingContextStates.CrossAppDomain)
			{
				info.AddValue("__SecurityData", this.m_SecurityData);
			}
			if (this.m_HostContext != null)
			{
				info.AddValue("__HostContext", this.m_HostContext);
			}
			if (this.m_IsCorrelationMgr)
			{
				info.AddValue("__CorrelationMgrSlotPresent", this.m_IsCorrelationMgr);
			}
			if (this.HasUserData)
			{
				IDictionaryEnumerator enumerator = this.m_Datastore.GetEnumerator();
				while (enumerator.MoveNext())
				{
					info.AddValue((string)enumerator.Key, enumerator.Value);
				}
			}
		}

		// Token: 0x060051AC RID: 20908 RVA: 0x001214B8 File Offset: 0x0011F6B8
		[SecuritySafeCritical]
		public object Clone()
		{
			LogicalCallContext logicalCallContext = new LogicalCallContext();
			if (this.m_RemotingData != null)
			{
				logicalCallContext.m_RemotingData = (CallContextRemotingData)this.m_RemotingData.Clone();
			}
			if (this.m_SecurityData != null)
			{
				logicalCallContext.m_SecurityData = (CallContextSecurityData)this.m_SecurityData.Clone();
			}
			if (this.m_HostContext != null)
			{
				logicalCallContext.m_HostContext = this.m_HostContext;
			}
			logicalCallContext.m_IsCorrelationMgr = this.m_IsCorrelationMgr;
			if (this.HasUserData)
			{
				IDictionaryEnumerator enumerator = this.m_Datastore.GetEnumerator();
				if (!this.m_IsCorrelationMgr)
				{
					while (enumerator.MoveNext())
					{
						logicalCallContext.Datastore[(string)enumerator.Key] = enumerator.Value;
					}
				}
				else
				{
					while (enumerator.MoveNext())
					{
						string text = (string)enumerator.Key;
						if (text.Equals("System.Diagnostics.Trace.CorrelationManagerSlot"))
						{
							logicalCallContext.Datastore[text] = ((ICloneable)enumerator.Value).Clone();
						}
						else
						{
							logicalCallContext.Datastore[text] = enumerator.Value;
						}
					}
				}
			}
			return logicalCallContext;
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x001215C0 File Offset: 0x0011F7C0
		[SecurityCritical]
		internal void Merge(LogicalCallContext lc)
		{
			if (lc != null && this != lc && lc.HasUserData)
			{
				IDictionaryEnumerator enumerator = lc.Datastore.GetEnumerator();
				while (enumerator.MoveNext())
				{
					this.Datastore[(string)enumerator.Key] = enumerator.Value;
				}
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060051AE RID: 20910 RVA: 0x00121610 File Offset: 0x0011F810
		public bool HasInfo
		{
			[SecurityCritical]
			get
			{
				bool flag = false;
				if ((this.m_RemotingData != null && this.m_RemotingData.HasInfo) || (this.m_SecurityData != null && this.m_SecurityData.HasInfo) || this.m_HostContext != null || this.HasUserData)
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060051AF RID: 20911 RVA: 0x0012165C File Offset: 0x0011F85C
		private bool HasUserData
		{
			get
			{
				return this.m_Datastore != null && this.m_Datastore.Count > 0;
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x060051B0 RID: 20912 RVA: 0x00121676 File Offset: 0x0011F876
		internal CallContextRemotingData RemotingData
		{
			get
			{
				if (this.m_RemotingData == null)
				{
					this.m_RemotingData = new CallContextRemotingData();
				}
				return this.m_RemotingData;
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060051B1 RID: 20913 RVA: 0x00121691 File Offset: 0x0011F891
		internal CallContextSecurityData SecurityData
		{
			get
			{
				if (this.m_SecurityData == null)
				{
					this.m_SecurityData = new CallContextSecurityData();
				}
				return this.m_SecurityData;
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060051B2 RID: 20914 RVA: 0x001216AC File Offset: 0x0011F8AC
		// (set) Token: 0x060051B3 RID: 20915 RVA: 0x001216B4 File Offset: 0x0011F8B4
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

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x060051B4 RID: 20916 RVA: 0x001216BD File Offset: 0x0011F8BD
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

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x060051B5 RID: 20917 RVA: 0x001216D8 File Offset: 0x0011F8D8
		// (set) Token: 0x060051B6 RID: 20918 RVA: 0x001216EF File Offset: 0x0011F8EF
		internal IPrincipal Principal
		{
			get
			{
				if (this.m_SecurityData != null)
				{
					return this.m_SecurityData.Principal;
				}
				return null;
			}
			[SecurityCritical]
			set
			{
				this.SecurityData.Principal = value;
			}
		}

		// Token: 0x060051B7 RID: 20919 RVA: 0x001216FD File Offset: 0x0011F8FD
		[SecurityCritical]
		public void FreeNamedDataSlot(string name)
		{
			this.Datastore.Remove(name);
		}

		// Token: 0x060051B8 RID: 20920 RVA: 0x0012170B File Offset: 0x0011F90B
		[SecurityCritical]
		public object GetData(string name)
		{
			return this.Datastore[name];
		}

		// Token: 0x060051B9 RID: 20921 RVA: 0x00121719 File Offset: 0x0011F919
		[SecurityCritical]
		public void SetData(string name, object data)
		{
			this.Datastore[name] = data;
			if (name.Equals("System.Diagnostics.Trace.CorrelationManagerSlot"))
			{
				this.m_IsCorrelationMgr = true;
			}
		}

		// Token: 0x060051BA RID: 20922 RVA: 0x0012173C File Offset: 0x0011F93C
		private Header[] InternalGetOutgoingHeaders()
		{
			Header[] sendHeaders = this._sendHeaders;
			this._sendHeaders = null;
			this._recvHeaders = null;
			return sendHeaders;
		}

		// Token: 0x060051BB RID: 20923 RVA: 0x00121752 File Offset: 0x0011F952
		internal void InternalSetHeaders(Header[] headers)
		{
			this._sendHeaders = headers;
			this._recvHeaders = null;
		}

		// Token: 0x060051BC RID: 20924 RVA: 0x00121762 File Offset: 0x0011F962
		internal Header[] InternalGetHeaders()
		{
			if (this._sendHeaders != null)
			{
				return this._sendHeaders;
			}
			return this._recvHeaders;
		}

		// Token: 0x060051BD RID: 20925 RVA: 0x0012177C File Offset: 0x0011F97C
		[SecurityCritical]
		internal IPrincipal RemovePrincipalIfNotSerializable()
		{
			IPrincipal principal = this.Principal;
			if (principal != null && !principal.GetType().IsSerializable)
			{
				this.Principal = null;
			}
			return principal;
		}

		// Token: 0x060051BE RID: 20926 RVA: 0x001217A8 File Offset: 0x0011F9A8
		[SecurityCritical]
		internal void PropagateOutgoingHeadersToMessage(IMessage msg)
		{
			Header[] array = this.InternalGetOutgoingHeaders();
			if (array != null)
			{
				IDictionary properties = msg.Properties;
				foreach (Header header in array)
				{
					if (header != null)
					{
						string propertyKeyForHeader = LogicalCallContext.GetPropertyKeyForHeader(header);
						properties[propertyKeyForHeader] = header;
					}
				}
			}
		}

		// Token: 0x060051BF RID: 20927 RVA: 0x001217F2 File Offset: 0x0011F9F2
		internal static string GetPropertyKeyForHeader(Header header)
		{
			if (header == null)
			{
				return null;
			}
			if (header.HeaderNamespace != null)
			{
				return header.Name + ", " + header.HeaderNamespace;
			}
			return header.Name;
		}

		// Token: 0x060051C0 RID: 20928 RVA: 0x00121820 File Offset: 0x0011FA20
		[SecurityCritical]
		internal void PropagateIncomingHeadersToCallContext(IMessage msg)
		{
			IInternalMessage internalMessage = msg as IInternalMessage;
			if (internalMessage != null && !internalMessage.HasProperties())
			{
				return;
			}
			IDictionaryEnumerator enumerator = msg.Properties.GetEnumerator();
			int num = 0;
			while (enumerator.MoveNext())
			{
				if (!((string)enumerator.Key).StartsWith("__", StringComparison.Ordinal) && enumerator.Value is Header)
				{
					num++;
				}
			}
			Header[] array = null;
			if (num > 0)
			{
				array = new Header[num];
				num = 0;
				enumerator.Reset();
				while (enumerator.MoveNext())
				{
					if (!((string)enumerator.Key).StartsWith("__", StringComparison.Ordinal))
					{
						Header header = enumerator.Value as Header;
						if (header != null)
						{
							array[num++] = header;
						}
					}
				}
			}
			this._recvHeaders = array;
			this._sendHeaders = null;
		}

		// Token: 0x04002AC6 RID: 10950
		private static Type s_callContextType = typeof(LogicalCallContext);

		// Token: 0x04002AC7 RID: 10951
		private const string s_CorrelationMgrSlotName = "System.Diagnostics.Trace.CorrelationManagerSlot";

		// Token: 0x04002AC8 RID: 10952
		private Hashtable m_Datastore;

		// Token: 0x04002AC9 RID: 10953
		private CallContextRemotingData m_RemotingData;

		// Token: 0x04002ACA RID: 10954
		private CallContextSecurityData m_SecurityData;

		// Token: 0x04002ACB RID: 10955
		private object m_HostContext;

		// Token: 0x04002ACC RID: 10956
		private bool m_IsCorrelationMgr;

		// Token: 0x04002ACD RID: 10957
		private Header[] _sendHeaders;

		// Token: 0x04002ACE RID: 10958
		private Header[] _recvHeaders;

		// Token: 0x020007F4 RID: 2036
		internal struct Reader
		{
			// Token: 0x060051C2 RID: 20930 RVA: 0x001218F1 File Offset: 0x0011FAF1
			public Reader(LogicalCallContext ctx)
			{
				this.m_ctx = ctx;
			}

			// Token: 0x17000DE8 RID: 3560
			// (get) Token: 0x060051C3 RID: 20931 RVA: 0x001218FA File Offset: 0x0011FAFA
			public bool IsNull
			{
				get
				{
					return this.m_ctx == null;
				}
			}

			// Token: 0x17000DE9 RID: 3561
			// (get) Token: 0x060051C4 RID: 20932 RVA: 0x00121905 File Offset: 0x0011FB05
			public bool HasInfo
			{
				get
				{
					return !this.IsNull && this.m_ctx.HasInfo;
				}
			}

			// Token: 0x060051C5 RID: 20933 RVA: 0x0012191C File Offset: 0x0011FB1C
			public LogicalCallContext Clone()
			{
				return (LogicalCallContext)this.m_ctx.Clone();
			}

			// Token: 0x17000DEA RID: 3562
			// (get) Token: 0x060051C6 RID: 20934 RVA: 0x0012192E File Offset: 0x0011FB2E
			public IPrincipal Principal
			{
				get
				{
					if (!this.IsNull)
					{
						return this.m_ctx.Principal;
					}
					return null;
				}
			}

			// Token: 0x060051C7 RID: 20935 RVA: 0x00121945 File Offset: 0x0011FB45
			[SecurityCritical]
			public object GetData(string name)
			{
				if (!this.IsNull)
				{
					return this.m_ctx.GetData(name);
				}
				return null;
			}

			// Token: 0x17000DEB RID: 3563
			// (get) Token: 0x060051C8 RID: 20936 RVA: 0x0012195D File Offset: 0x0011FB5D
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

			// Token: 0x04002ACF RID: 10959
			private LogicalCallContext m_ctx;
		}
	}
}
