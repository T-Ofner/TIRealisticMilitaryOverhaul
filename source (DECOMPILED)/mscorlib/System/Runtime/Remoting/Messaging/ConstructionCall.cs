using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Runtime.Remoting.Proxies;
using System.Runtime.Serialization;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000802 RID: 2050
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Serializable]
	public class ConstructionCall : MethodCall, IConstructionCallMessage, IMessage, IMethodCallMessage, IMethodMessage
	{
		// Token: 0x06005218 RID: 21016 RVA: 0x001229E3 File Offset: 0x00120BE3
		public ConstructionCall(IMessage m)
			: base(m)
		{
			this._activationTypeName = base.TypeName;
			this._isContextOk = true;
		}

		// Token: 0x06005219 RID: 21017 RVA: 0x001229FF File Offset: 0x00120BFF
		internal ConstructionCall(Type type)
		{
			this._activationType = type;
			this._activationTypeName = type.AssemblyQualifiedName;
			this._isContextOk = true;
		}

		// Token: 0x0600521A RID: 21018 RVA: 0x00122A21 File Offset: 0x00120C21
		public ConstructionCall(Header[] headers)
			: base(headers)
		{
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x00122A2A File Offset: 0x00120C2A
		internal ConstructionCall(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0600521C RID: 21020 RVA: 0x00122A34 File Offset: 0x00120C34
		internal override void InitDictionary()
		{
			ConstructionCallDictionary constructionCallDictionary = new ConstructionCallDictionary(this);
			this.ExternalProperties = constructionCallDictionary;
			this.InternalProperties = constructionCallDictionary.GetInternalProperties();
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x0600521D RID: 21021 RVA: 0x00122A5B File Offset: 0x00120C5B
		// (set) Token: 0x0600521E RID: 21022 RVA: 0x00122A63 File Offset: 0x00120C63
		internal bool IsContextOk
		{
			get
			{
				return this._isContextOk;
			}
			set
			{
				this._isContextOk = value;
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x0600521F RID: 21023 RVA: 0x00122A6C File Offset: 0x00120C6C
		public Type ActivationType
		{
			[SecurityCritical]
			get
			{
				if (this._activationType == null)
				{
					this._activationType = Type.GetType(this._activationTypeName);
				}
				return this._activationType;
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06005220 RID: 21024 RVA: 0x00122A93 File Offset: 0x00120C93
		public string ActivationTypeName
		{
			[SecurityCritical]
			get
			{
				return this._activationTypeName;
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06005221 RID: 21025 RVA: 0x00122A9B File Offset: 0x00120C9B
		// (set) Token: 0x06005222 RID: 21026 RVA: 0x00122AA3 File Offset: 0x00120CA3
		public IActivator Activator
		{
			[SecurityCritical]
			get
			{
				return this._activator;
			}
			[SecurityCritical]
			set
			{
				this._activator = value;
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06005223 RID: 21027 RVA: 0x00122AAC File Offset: 0x00120CAC
		public object[] CallSiteActivationAttributes
		{
			[SecurityCritical]
			get
			{
				return this._activationAttributes;
			}
		}

		// Token: 0x06005224 RID: 21028 RVA: 0x00122AB4 File Offset: 0x00120CB4
		internal void SetActivationAttributes(object[] attributes)
		{
			this._activationAttributes = attributes;
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06005225 RID: 21029 RVA: 0x00122ABD File Offset: 0x00120CBD
		public IList ContextProperties
		{
			[SecurityCritical]
			get
			{
				if (this._contextProperties == null)
				{
					this._contextProperties = new ArrayList();
				}
				return this._contextProperties;
			}
		}

		// Token: 0x06005226 RID: 21030 RVA: 0x00122AD8 File Offset: 0x00120CD8
		internal override void InitMethodProperty(string key, object value)
		{
			if (key == "__Activator")
			{
				this._activator = (IActivator)value;
				return;
			}
			if (key == "__CallSiteActivationAttributes")
			{
				this._activationAttributes = (object[])value;
				return;
			}
			if (key == "__ActivationType")
			{
				this._activationType = (Type)value;
				return;
			}
			if (key == "__ContextProperties")
			{
				this._contextProperties = (IList)value;
				return;
			}
			if (!(key == "__ActivationTypeName"))
			{
				base.InitMethodProperty(key, value);
				return;
			}
			this._activationTypeName = (string)value;
		}

		// Token: 0x06005227 RID: 21031 RVA: 0x00122B74 File Offset: 0x00120D74
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			IList list = this._contextProperties;
			if (list != null && list.Count == 0)
			{
				list = null;
			}
			info.AddValue("__Activator", this._activator);
			info.AddValue("__CallSiteActivationAttributes", this._activationAttributes);
			info.AddValue("__ActivationType", null);
			info.AddValue("__ContextProperties", list);
			info.AddValue("__ActivationTypeName", this._activationTypeName);
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06005228 RID: 21032 RVA: 0x00122BE8 File Offset: 0x00120DE8
		public override IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				return base.Properties;
			}
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06005229 RID: 21033 RVA: 0x00122BF0 File Offset: 0x00120DF0
		// (set) Token: 0x0600522A RID: 21034 RVA: 0x00122BF8 File Offset: 0x00120DF8
		internal RemotingProxy SourceProxy
		{
			get
			{
				return this._sourceProxy;
			}
			set
			{
				this._sourceProxy = value;
			}
		}

		// Token: 0x04002AFE RID: 11006
		private IActivator _activator;

		// Token: 0x04002AFF RID: 11007
		private object[] _activationAttributes;

		// Token: 0x04002B00 RID: 11008
		private IList _contextProperties;

		// Token: 0x04002B01 RID: 11009
		private Type _activationType;

		// Token: 0x04002B02 RID: 11010
		private string _activationTypeName;

		// Token: 0x04002B03 RID: 11011
		private bool _isContextOk;

		// Token: 0x04002B04 RID: 11012
		[NonSerialized]
		private RemotingProxy _sourceProxy;
	}
}
