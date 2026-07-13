using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000824 RID: 2084
	[ComVisible(true)]
	public class ReturnMessage : IMethodReturnMessage, IMethodMessage, IMessage, IInternalMessage
	{
		// Token: 0x06005353 RID: 21331 RVA: 0x001255CC File Offset: 0x001237CC
		public ReturnMessage(object ret, object[] outArgs, int outArgsCount, LogicalCallContext callCtx, IMethodCallMessage mcm)
		{
			this._returnValue = ret;
			this._args = outArgs;
			this._callCtx = callCtx;
			if (mcm != null)
			{
				this._uri = mcm.Uri;
				this._methodBase = mcm.MethodBase;
			}
			if (this._args == null)
			{
				this._args = new object[outArgsCount];
			}
		}

		// Token: 0x06005354 RID: 21332 RVA: 0x00125627 File Offset: 0x00123827
		public ReturnMessage(Exception e, IMethodCallMessage mcm)
		{
			this._exception = e;
			if (mcm != null)
			{
				this._methodBase = mcm.MethodBase;
				this._callCtx = mcm.LogicalCallContext;
			}
			this._args = new object[0];
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06005355 RID: 21333 RVA: 0x0012565D File Offset: 0x0012385D
		public int ArgCount
		{
			[SecurityCritical]
			get
			{
				return this._args.Length;
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06005356 RID: 21334 RVA: 0x00125667 File Offset: 0x00123867
		public object[] Args
		{
			[SecurityCritical]
			get
			{
				return this._args;
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06005357 RID: 21335 RVA: 0x0012566F File Offset: 0x0012386F
		public bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				return !(this._methodBase == null) && (this._methodBase.CallingConvention | CallingConventions.VarArgs) > (CallingConventions)0;
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06005358 RID: 21336 RVA: 0x00125691 File Offset: 0x00123891
		public LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				if (this._callCtx == null)
				{
					this._callCtx = new LogicalCallContext();
				}
				return this._callCtx;
			}
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06005359 RID: 21337 RVA: 0x001256AC File Offset: 0x001238AC
		public MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				return this._methodBase;
			}
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x0600535A RID: 21338 RVA: 0x001256B4 File Offset: 0x001238B4
		public string MethodName
		{
			[SecurityCritical]
			get
			{
				if (this._methodBase != null && this._methodName == null)
				{
					this._methodName = this._methodBase.Name;
				}
				return this._methodName;
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x0600535B RID: 21339 RVA: 0x001256E4 File Offset: 0x001238E4
		public object MethodSignature
		{
			[SecurityCritical]
			get
			{
				if (this._methodBase != null && this._methodSignature == null)
				{
					ParameterInfo[] parameters = this._methodBase.GetParameters();
					this._methodSignature = new Type[parameters.Length];
					for (int i = 0; i < parameters.Length; i++)
					{
						this._methodSignature[i] = parameters[i].ParameterType;
					}
				}
				return this._methodSignature;
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x0600535C RID: 21340 RVA: 0x00125745 File Offset: 0x00123945
		public virtual IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				if (this._properties == null)
				{
					this._properties = new MethodReturnDictionary(this);
				}
				return this._properties;
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x0600535D RID: 21341 RVA: 0x00125761 File Offset: 0x00123961
		public string TypeName
		{
			[SecurityCritical]
			get
			{
				if (this._methodBase != null && this._typeName == null)
				{
					this._typeName = this._methodBase.DeclaringType.AssemblyQualifiedName;
				}
				return this._typeName;
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x0600535E RID: 21342 RVA: 0x00125795 File Offset: 0x00123995
		// (set) Token: 0x0600535F RID: 21343 RVA: 0x0012579D File Offset: 0x0012399D
		public string Uri
		{
			[SecurityCritical]
			get
			{
				return this._uri;
			}
			set
			{
				this._uri = value;
			}
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06005360 RID: 21344 RVA: 0x001257A6 File Offset: 0x001239A6
		// (set) Token: 0x06005361 RID: 21345 RVA: 0x001257AE File Offset: 0x001239AE
		string IInternalMessage.Uri
		{
			get
			{
				return this.Uri;
			}
			set
			{
				this.Uri = value;
			}
		}

		// Token: 0x06005362 RID: 21346 RVA: 0x001257B7 File Offset: 0x001239B7
		[SecurityCritical]
		public object GetArg(int argNum)
		{
			return this._args[argNum];
		}

		// Token: 0x06005363 RID: 21347 RVA: 0x001257C1 File Offset: 0x001239C1
		[SecurityCritical]
		public string GetArgName(int index)
		{
			return this._methodBase.GetParameters()[index].Name;
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06005364 RID: 21348 RVA: 0x001257D5 File Offset: 0x001239D5
		public Exception Exception
		{
			[SecurityCritical]
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06005365 RID: 21349 RVA: 0x001257DD File Offset: 0x001239DD
		public int OutArgCount
		{
			[SecurityCritical]
			get
			{
				if (this._args == null || this._args.Length == 0)
				{
					return 0;
				}
				if (this._inArgInfo == null)
				{
					this._inArgInfo = new ArgInfo(this.MethodBase, ArgInfoType.Out);
				}
				return this._inArgInfo.GetInOutArgCount();
			}
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06005366 RID: 21350 RVA: 0x00125818 File Offset: 0x00123A18
		public object[] OutArgs
		{
			[SecurityCritical]
			get
			{
				if (this._outArgs == null && this._args != null)
				{
					if (this._inArgInfo == null)
					{
						this._inArgInfo = new ArgInfo(this.MethodBase, ArgInfoType.Out);
					}
					this._outArgs = this._inArgInfo.GetInOutArgs(this._args);
				}
				return this._outArgs;
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06005367 RID: 21351 RVA: 0x0012586C File Offset: 0x00123A6C
		public virtual object ReturnValue
		{
			[SecurityCritical]
			get
			{
				return this._returnValue;
			}
		}

		// Token: 0x06005368 RID: 21352 RVA: 0x00125874 File Offset: 0x00123A74
		[SecurityCritical]
		public object GetOutArg(int argNum)
		{
			if (this._inArgInfo == null)
			{
				this._inArgInfo = new ArgInfo(this.MethodBase, ArgInfoType.Out);
			}
			return this._args[this._inArgInfo.GetInOutArgIndex(argNum)];
		}

		// Token: 0x06005369 RID: 21353 RVA: 0x001258A3 File Offset: 0x00123AA3
		[SecurityCritical]
		public string GetOutArgName(int index)
		{
			if (this._inArgInfo == null)
			{
				this._inArgInfo = new ArgInfo(this.MethodBase, ArgInfoType.Out);
			}
			return this._inArgInfo.GetInOutArgName(index);
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x0600536A RID: 21354 RVA: 0x001258CB File Offset: 0x00123ACB
		// (set) Token: 0x0600536B RID: 21355 RVA: 0x001258D3 File Offset: 0x00123AD3
		Identity IInternalMessage.TargetIdentity
		{
			get
			{
				return this._targetIdentity;
			}
			set
			{
				this._targetIdentity = value;
			}
		}

		// Token: 0x0600536C RID: 21356 RVA: 0x001258DC File Offset: 0x00123ADC
		bool IInternalMessage.HasProperties()
		{
			return this._properties != null;
		}

		// Token: 0x0600536D RID: 21357 RVA: 0x001258DC File Offset: 0x00123ADC
		internal bool HasProperties()
		{
			return this._properties != null;
		}

		// Token: 0x04002B58 RID: 11096
		private object[] _outArgs;

		// Token: 0x04002B59 RID: 11097
		private object[] _args;

		// Token: 0x04002B5A RID: 11098
		private LogicalCallContext _callCtx;

		// Token: 0x04002B5B RID: 11099
		private object _returnValue;

		// Token: 0x04002B5C RID: 11100
		private string _uri;

		// Token: 0x04002B5D RID: 11101
		private Exception _exception;

		// Token: 0x04002B5E RID: 11102
		private MethodBase _methodBase;

		// Token: 0x04002B5F RID: 11103
		private string _methodName;

		// Token: 0x04002B60 RID: 11104
		private Type[] _methodSignature;

		// Token: 0x04002B61 RID: 11105
		private string _typeName;

		// Token: 0x04002B62 RID: 11106
		private MethodReturnDictionary _properties;

		// Token: 0x04002B63 RID: 11107
		private Identity _targetIdentity;

		// Token: 0x04002B64 RID: 11108
		private ArgInfo _inArgInfo;
	}
}
