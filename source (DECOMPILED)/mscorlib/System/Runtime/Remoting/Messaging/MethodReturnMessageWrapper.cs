using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200081C RID: 2076
	[ComVisible(true)]
	public class MethodReturnMessageWrapper : InternalMessageWrapper, IMethodReturnMessage, IMethodMessage, IMessage
	{
		// Token: 0x06005301 RID: 21249 RVA: 0x00124C24 File Offset: 0x00122E24
		public MethodReturnMessageWrapper(IMethodReturnMessage msg)
			: base(msg)
		{
			if (msg.Exception != null)
			{
				this._exception = msg.Exception;
				this._args = new object[0];
				return;
			}
			this._args = msg.Args;
			this._return = msg.ReturnValue;
			if (msg.MethodBase != null)
			{
				this._outArgInfo = new ArgInfo(msg.MethodBase, ArgInfoType.Out);
			}
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06005302 RID: 21250 RVA: 0x00124C91 File Offset: 0x00122E91
		public virtual int ArgCount
		{
			[SecurityCritical]
			get
			{
				return this._args.Length;
			}
		}

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06005303 RID: 21251 RVA: 0x00124C9B File Offset: 0x00122E9B
		// (set) Token: 0x06005304 RID: 21252 RVA: 0x00124CA3 File Offset: 0x00122EA3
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

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06005305 RID: 21253 RVA: 0x00124CAC File Offset: 0x00122EAC
		// (set) Token: 0x06005306 RID: 21254 RVA: 0x00124CB4 File Offset: 0x00122EB4
		public virtual Exception Exception
		{
			[SecurityCritical]
			get
			{
				return this._exception;
			}
			set
			{
				this._exception = value;
			}
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06005307 RID: 21255 RVA: 0x00124CBD File Offset: 0x00122EBD
		public virtual bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				return ((IMethodReturnMessage)this.WrappedMessage).HasVarArgs;
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06005308 RID: 21256 RVA: 0x00124CCF File Offset: 0x00122ECF
		public virtual LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				return ((IMethodReturnMessage)this.WrappedMessage).LogicalCallContext;
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06005309 RID: 21257 RVA: 0x00124CE1 File Offset: 0x00122EE1
		public virtual MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				return ((IMethodReturnMessage)this.WrappedMessage).MethodBase;
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x0600530A RID: 21258 RVA: 0x00124CF3 File Offset: 0x00122EF3
		public virtual string MethodName
		{
			[SecurityCritical]
			get
			{
				return ((IMethodReturnMessage)this.WrappedMessage).MethodName;
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x0600530B RID: 21259 RVA: 0x00124D05 File Offset: 0x00122F05
		public virtual object MethodSignature
		{
			[SecurityCritical]
			get
			{
				return ((IMethodReturnMessage)this.WrappedMessage).MethodSignature;
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x0600530C RID: 21260 RVA: 0x00124D17 File Offset: 0x00122F17
		public virtual int OutArgCount
		{
			[SecurityCritical]
			get
			{
				if (this._outArgInfo == null)
				{
					return 0;
				}
				return this._outArgInfo.GetInOutArgCount();
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x0600530D RID: 21261 RVA: 0x00124D2E File Offset: 0x00122F2E
		public virtual object[] OutArgs
		{
			[SecurityCritical]
			get
			{
				if (this._outArgInfo == null)
				{
					return this._args;
				}
				return this._outArgInfo.GetInOutArgs(this._args);
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x0600530E RID: 21262 RVA: 0x00124D50 File Offset: 0x00122F50
		public virtual IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				if (this._properties == null)
				{
					this._properties = new MethodReturnMessageWrapper.DictionaryWrapper(this, this.WrappedMessage.Properties);
				}
				return this._properties;
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x0600530F RID: 21263 RVA: 0x00124D77 File Offset: 0x00122F77
		// (set) Token: 0x06005310 RID: 21264 RVA: 0x00124D7F File Offset: 0x00122F7F
		public virtual object ReturnValue
		{
			[SecurityCritical]
			get
			{
				return this._return;
			}
			set
			{
				this._return = value;
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06005311 RID: 21265 RVA: 0x00124D88 File Offset: 0x00122F88
		public virtual string TypeName
		{
			[SecurityCritical]
			get
			{
				return ((IMethodReturnMessage)this.WrappedMessage).TypeName;
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06005312 RID: 21266 RVA: 0x00124D9A File Offset: 0x00122F9A
		// (set) Token: 0x06005313 RID: 21267 RVA: 0x00124DAC File Offset: 0x00122FAC
		public string Uri
		{
			[SecurityCritical]
			get
			{
				return ((IMethodReturnMessage)this.WrappedMessage).Uri;
			}
			set
			{
				this.Properties["__Uri"] = value;
			}
		}

		// Token: 0x06005314 RID: 21268 RVA: 0x00124DBF File Offset: 0x00122FBF
		[SecurityCritical]
		public virtual object GetArg(int argNum)
		{
			return this._args[argNum];
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x00124DC9 File Offset: 0x00122FC9
		[SecurityCritical]
		public virtual string GetArgName(int index)
		{
			return ((IMethodReturnMessage)this.WrappedMessage).GetArgName(index);
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x00124DDC File Offset: 0x00122FDC
		[SecurityCritical]
		public virtual object GetOutArg(int argNum)
		{
			return this._args[this._outArgInfo.GetInOutArgIndex(argNum)];
		}

		// Token: 0x06005317 RID: 21271 RVA: 0x00124DF1 File Offset: 0x00122FF1
		[SecurityCritical]
		public virtual string GetOutArgName(int index)
		{
			return this._outArgInfo.GetInOutArgName(index);
		}

		// Token: 0x04002B37 RID: 11063
		private object[] _args;

		// Token: 0x04002B38 RID: 11064
		private ArgInfo _outArgInfo;

		// Token: 0x04002B39 RID: 11065
		private MethodReturnMessageWrapper.DictionaryWrapper _properties;

		// Token: 0x04002B3A RID: 11066
		private Exception _exception;

		// Token: 0x04002B3B RID: 11067
		private object _return;

		// Token: 0x0200081D RID: 2077
		private class DictionaryWrapper : MethodReturnDictionary
		{
			// Token: 0x06005318 RID: 21272 RVA: 0x00124DFF File Offset: 0x00122FFF
			public DictionaryWrapper(IMethodReturnMessage message, IDictionary wrappedDictionary)
				: base(message)
			{
				this._wrappedDictionary = wrappedDictionary;
				base.MethodKeys = MethodReturnMessageWrapper.DictionaryWrapper._keys;
			}

			// Token: 0x06005319 RID: 21273 RVA: 0x00124E1A File Offset: 0x0012301A
			protected override IDictionary AllocInternalProperties()
			{
				return this._wrappedDictionary;
			}

			// Token: 0x0600531A RID: 21274 RVA: 0x00124E24 File Offset: 0x00123024
			protected override void SetMethodProperty(string key, object value)
			{
				if (key == "__Args")
				{
					((MethodReturnMessageWrapper)this._message)._args = (object[])value;
					return;
				}
				if (key == "__Return")
				{
					((MethodReturnMessageWrapper)this._message)._return = value;
					return;
				}
				base.SetMethodProperty(key, value);
			}

			// Token: 0x0600531B RID: 21275 RVA: 0x00124E7C File Offset: 0x0012307C
			protected override object GetMethodProperty(string key)
			{
				if (key == "__Args")
				{
					return ((MethodReturnMessageWrapper)this._message)._args;
				}
				if (key == "__Return")
				{
					return ((MethodReturnMessageWrapper)this._message)._return;
				}
				return base.GetMethodProperty(key);
			}

			// Token: 0x04002B3C RID: 11068
			private IDictionary _wrappedDictionary;

			// Token: 0x04002B3D RID: 11069
			private static string[] _keys = new string[] { "__Args", "__Return" };
		}
	}
}
