using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000816 RID: 2070
	[ComVisible(true)]
	public class MethodCallMessageWrapper : InternalMessageWrapper, IMethodCallMessage, IMethodMessage, IMessage
	{
		// Token: 0x060052A3 RID: 21155 RVA: 0x00123951 File Offset: 0x00121B51
		public MethodCallMessageWrapper(IMethodCallMessage msg)
			: base(msg)
		{
			this._args = ((IMethodCallMessage)this.WrappedMessage).Args;
			this._inArgInfo = new ArgInfo(msg.MethodBase, ArgInfoType.In);
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x060052A4 RID: 21156 RVA: 0x00123982 File Offset: 0x00121B82
		public virtual int ArgCount
		{
			[SecurityCritical]
			get
			{
				return ((IMethodCallMessage)this.WrappedMessage).ArgCount;
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x060052A5 RID: 21157 RVA: 0x00123994 File Offset: 0x00121B94
		// (set) Token: 0x060052A6 RID: 21158 RVA: 0x0012399C File Offset: 0x00121B9C
		public virtual object[] Args
		{
			[SecurityCritical]
			get
			{
				return this._args;
			}
			set
			{
				this._args = value;
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x060052A7 RID: 21159 RVA: 0x001239A5 File Offset: 0x00121BA5
		public virtual bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				return ((IMethodCallMessage)this.WrappedMessage).HasVarArgs;
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x060052A8 RID: 21160 RVA: 0x001239B7 File Offset: 0x00121BB7
		public virtual int InArgCount
		{
			[SecurityCritical]
			get
			{
				return this._inArgInfo.GetInOutArgCount();
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x060052A9 RID: 21161 RVA: 0x001239C4 File Offset: 0x00121BC4
		public virtual object[] InArgs
		{
			[SecurityCritical]
			get
			{
				return this._inArgInfo.GetInOutArgs(this._args);
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x060052AA RID: 21162 RVA: 0x001239D7 File Offset: 0x00121BD7
		public virtual LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				return ((IMethodCallMessage)this.WrappedMessage).LogicalCallContext;
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x060052AB RID: 21163 RVA: 0x001239E9 File Offset: 0x00121BE9
		public virtual MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				return ((IMethodCallMessage)this.WrappedMessage).MethodBase;
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x060052AC RID: 21164 RVA: 0x001239FB File Offset: 0x00121BFB
		public virtual string MethodName
		{
			[SecurityCritical]
			get
			{
				return ((IMethodCallMessage)this.WrappedMessage).MethodName;
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x060052AD RID: 21165 RVA: 0x00123A0D File Offset: 0x00121C0D
		public virtual object MethodSignature
		{
			[SecurityCritical]
			get
			{
				return ((IMethodCallMessage)this.WrappedMessage).MethodSignature;
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x060052AE RID: 21166 RVA: 0x00123A1F File Offset: 0x00121C1F
		public virtual IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				if (this._properties == null)
				{
					this._properties = new MethodCallMessageWrapper.DictionaryWrapper(this, this.WrappedMessage.Properties);
				}
				return this._properties;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x060052AF RID: 21167 RVA: 0x00123A46 File Offset: 0x00121C46
		public virtual string TypeName
		{
			[SecurityCritical]
			get
			{
				return ((IMethodCallMessage)this.WrappedMessage).TypeName;
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x060052B0 RID: 21168 RVA: 0x00123A58 File Offset: 0x00121C58
		// (set) Token: 0x060052B1 RID: 21169 RVA: 0x00123A6C File Offset: 0x00121C6C
		public virtual string Uri
		{
			[SecurityCritical]
			get
			{
				return ((IMethodCallMessage)this.WrappedMessage).Uri;
			}
			set
			{
				IInternalMessage internalMessage = this.WrappedMessage as IInternalMessage;
				if (internalMessage != null)
				{
					internalMessage.Uri = value;
					return;
				}
				this.Properties["__Uri"] = value;
			}
		}

		// Token: 0x060052B2 RID: 21170 RVA: 0x00123AA1 File Offset: 0x00121CA1
		[SecurityCritical]
		public virtual object GetArg(int argNum)
		{
			return this._args[argNum];
		}

		// Token: 0x060052B3 RID: 21171 RVA: 0x00123AAB File Offset: 0x00121CAB
		[SecurityCritical]
		public virtual string GetArgName(int index)
		{
			return ((IMethodCallMessage)this.WrappedMessage).GetArgName(index);
		}

		// Token: 0x060052B4 RID: 21172 RVA: 0x00123ABE File Offset: 0x00121CBE
		[SecurityCritical]
		public virtual object GetInArg(int argNum)
		{
			return this._args[this._inArgInfo.GetInOutArgIndex(argNum)];
		}

		// Token: 0x060052B5 RID: 21173 RVA: 0x00123AD3 File Offset: 0x00121CD3
		[SecurityCritical]
		public virtual string GetInArgName(int index)
		{
			return this._inArgInfo.GetInOutArgName(index);
		}

		// Token: 0x04002B1A RID: 11034
		private object[] _args;

		// Token: 0x04002B1B RID: 11035
		private ArgInfo _inArgInfo;

		// Token: 0x04002B1C RID: 11036
		private MethodCallMessageWrapper.DictionaryWrapper _properties;

		// Token: 0x02000817 RID: 2071
		private class DictionaryWrapper : MCMDictionary
		{
			// Token: 0x060052B6 RID: 21174 RVA: 0x00123AE1 File Offset: 0x00121CE1
			public DictionaryWrapper(IMethodMessage message, IDictionary wrappedDictionary)
				: base(message)
			{
				this._wrappedDictionary = wrappedDictionary;
				base.MethodKeys = MethodCallMessageWrapper.DictionaryWrapper._keys;
			}

			// Token: 0x060052B7 RID: 21175 RVA: 0x00123AFC File Offset: 0x00121CFC
			protected override IDictionary AllocInternalProperties()
			{
				return this._wrappedDictionary;
			}

			// Token: 0x060052B8 RID: 21176 RVA: 0x00123B04 File Offset: 0x00121D04
			protected override void SetMethodProperty(string key, object value)
			{
				if (key == "__Args")
				{
					((MethodCallMessageWrapper)this._message)._args = (object[])value;
					return;
				}
				base.SetMethodProperty(key, value);
			}

			// Token: 0x060052B9 RID: 21177 RVA: 0x00123B32 File Offset: 0x00121D32
			protected override object GetMethodProperty(string key)
			{
				if (key == "__Args")
				{
					return ((MethodCallMessageWrapper)this._message)._args;
				}
				return base.GetMethodProperty(key);
			}

			// Token: 0x04002B1D RID: 11037
			private IDictionary _wrappedDictionary;

			// Token: 0x04002B1E RID: 11038
			private static string[] _keys = new string[] { "__Args" };
		}
	}
}
