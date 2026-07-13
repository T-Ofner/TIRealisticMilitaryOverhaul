using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200081A RID: 2074
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Serializable]
	public class MethodResponse : IMethodReturnMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage, ISerializationRootObject
	{
		// Token: 0x060052DD RID: 21213 RVA: 0x00124378 File Offset: 0x00122578
		public MethodResponse(Header[] h1, IMethodCallMessage mcm)
		{
			if (mcm != null)
			{
				this._methodName = mcm.MethodName;
				this._uri = mcm.Uri;
				this._typeName = mcm.TypeName;
				this._methodBase = mcm.MethodBase;
				this._methodSignature = (Type[])mcm.MethodSignature;
				this._args = mcm.Args;
			}
			if (h1 != null)
			{
				foreach (Header header in h1)
				{
					this.InitMethodProperty(header.Name, header.Value);
				}
			}
		}

		// Token: 0x060052DE RID: 21214 RVA: 0x00124404 File Offset: 0x00122604
		internal MethodResponse(Exception e, IMethodCallMessage msg)
		{
			this._callMsg = msg;
			if (msg != null)
			{
				this._uri = msg.Uri;
			}
			else
			{
				this._uri = string.Empty;
			}
			this._exception = e;
			this._returnValue = null;
			this._outArgs = new object[0];
		}

		// Token: 0x060052DF RID: 21215 RVA: 0x00124454 File Offset: 0x00122654
		internal MethodResponse(object returnValue, object[] outArgs, LogicalCallContext callCtx, IMethodCallMessage msg)
		{
			this._callMsg = msg;
			this._uri = msg.Uri;
			this._exception = null;
			this._returnValue = returnValue;
			this._args = outArgs;
		}

		// Token: 0x060052E0 RID: 21216 RVA: 0x00124488 File Offset: 0x00122688
		internal MethodResponse(IMethodCallMessage msg, CADMethodReturnMessage retmsg)
		{
			this._callMsg = msg;
			this._methodBase = msg.MethodBase;
			this._uri = msg.Uri;
			this._methodName = msg.MethodName;
			ArrayList arguments = retmsg.GetArguments();
			this._exception = retmsg.GetException(arguments);
			this._returnValue = retmsg.GetReturnValue(arguments);
			this._args = retmsg.GetArgs(arguments);
			this._callContext = retmsg.GetLogicalCallContext(arguments);
			if (this._callContext == null)
			{
				this._callContext = new LogicalCallContext();
			}
			if (retmsg.PropertiesCount > 0)
			{
				CADMessageBase.UnmarshalProperties(this.Properties, retmsg.PropertiesCount, arguments);
			}
		}

		// Token: 0x060052E1 RID: 21217 RVA: 0x00124530 File Offset: 0x00122730
		internal MethodResponse(IMethodCallMessage msg, object handlerObject, BinaryMethodReturnMessage smuggledMrm)
		{
			if (msg != null)
			{
				this._methodBase = msg.MethodBase;
				this._methodName = msg.MethodName;
				this._uri = msg.Uri;
			}
			this._returnValue = smuggledMrm.ReturnValue;
			this._args = smuggledMrm.Args;
			this._exception = smuggledMrm.Exception;
			this._callContext = smuggledMrm.LogicalCallContext;
			if (smuggledMrm.HasProperties)
			{
				smuggledMrm.PopulateMessageProperties(this.Properties);
			}
		}

		// Token: 0x060052E2 RID: 21218 RVA: 0x001245B0 File Offset: 0x001227B0
		internal MethodResponse(SerializationInfo info, StreamingContext context)
		{
			foreach (SerializationEntry serializationEntry in info)
			{
				this.InitMethodProperty(serializationEntry.Name, serializationEntry.Value);
			}
		}

		// Token: 0x060052E3 RID: 21219 RVA: 0x001245F0 File Offset: 0x001227F0
		internal void InitMethodProperty(string key, object value)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
			if (num <= 1960967436U)
			{
				if (num <= 1201911322U)
				{
					if (num != 990701179U)
					{
						if (num == 1201911322U)
						{
							if (key == "__CallContext")
							{
								this._callContext = (LogicalCallContext)value;
								return;
							}
						}
					}
					else if (key == "__Uri")
					{
						this._uri = (string)value;
						return;
					}
				}
				else if (num != 1637783905U)
				{
					if (num == 1960967436U)
					{
						if (key == "__OutArgs")
						{
							this._args = (object[])value;
							return;
						}
					}
				}
				else if (key == "__Return")
				{
					this._returnValue = value;
					return;
				}
			}
			else if (num <= 3166241401U)
			{
				if (num != 2010141056U)
				{
					if (num == 3166241401U)
					{
						if (key == "__MethodName")
						{
							this._methodName = (string)value;
							return;
						}
					}
				}
				else if (key == "__TypeName")
				{
					this._typeName = (string)value;
					return;
				}
			}
			else if (num != 3626951189U)
			{
				if (num == 3679129400U)
				{
					if (key == "__MethodSignature")
					{
						this._methodSignature = (Type[])value;
						return;
					}
				}
			}
			else if (key == "__fault")
			{
				this._exception = (Exception)value;
				return;
			}
			this.Properties[key] = value;
		}

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x060052E4 RID: 21220 RVA: 0x00124776 File Offset: 0x00122976
		public int ArgCount
		{
			[SecurityCritical]
			get
			{
				if (this._args == null)
				{
					return 0;
				}
				return this._args.Length;
			}
		}

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x060052E5 RID: 21221 RVA: 0x0012478A File Offset: 0x0012298A
		public object[] Args
		{
			[SecurityCritical]
			get
			{
				return this._args;
			}
		}

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x060052E6 RID: 21222 RVA: 0x00124792 File Offset: 0x00122992
		public Exception Exception
		{
			[SecurityCritical]
			get
			{
				return this._exception;
			}
		}

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x060052E7 RID: 21223 RVA: 0x0012479A File Offset: 0x0012299A
		public bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				return (this.MethodBase.CallingConvention | CallingConventions.VarArgs) > (CallingConventions)0;
			}
		}

		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x060052E8 RID: 21224 RVA: 0x001247AC File Offset: 0x001229AC
		public LogicalCallContext LogicalCallContext
		{
			[SecurityCritical]
			get
			{
				if (this._callContext == null)
				{
					this._callContext = new LogicalCallContext();
				}
				return this._callContext;
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x060052E9 RID: 21225 RVA: 0x001247C8 File Offset: 0x001229C8
		public MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				if (null == this._methodBase)
				{
					if (this._callMsg != null)
					{
						this._methodBase = this._callMsg.MethodBase;
					}
					else if (this.MethodName != null && this.TypeName != null)
					{
						this._methodBase = RemotingServices.GetMethodBaseFromMethodMessage(this);
					}
				}
				return this._methodBase;
			}
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x060052EA RID: 21226 RVA: 0x00124820 File Offset: 0x00122A20
		public string MethodName
		{
			[SecurityCritical]
			get
			{
				if (this._methodName == null && this._callMsg != null)
				{
					this._methodName = this._callMsg.MethodName;
				}
				return this._methodName;
			}
		}

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x060052EB RID: 21227 RVA: 0x00124849 File Offset: 0x00122A49
		public object MethodSignature
		{
			[SecurityCritical]
			get
			{
				if (this._methodSignature == null && this._callMsg != null)
				{
					this._methodSignature = (Type[])this._callMsg.MethodSignature;
				}
				return this._methodSignature;
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x060052EC RID: 21228 RVA: 0x00124877 File Offset: 0x00122A77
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

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x060052ED RID: 21229 RVA: 0x001248B4 File Offset: 0x00122AB4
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

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x060052EE RID: 21230 RVA: 0x00124908 File Offset: 0x00122B08
		public virtual IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				if (this.ExternalProperties == null)
				{
					MethodReturnDictionary methodReturnDictionary = new MethodReturnDictionary(this);
					this.ExternalProperties = methodReturnDictionary;
					this.InternalProperties = methodReturnDictionary.GetInternalProperties();
				}
				return this.ExternalProperties;
			}
		}

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x060052EF RID: 21231 RVA: 0x0012493D File Offset: 0x00122B3D
		public object ReturnValue
		{
			[SecurityCritical]
			get
			{
				return this._returnValue;
			}
		}

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x060052F0 RID: 21232 RVA: 0x00124945 File Offset: 0x00122B45
		public string TypeName
		{
			[SecurityCritical]
			get
			{
				if (this._typeName == null && this._callMsg != null)
				{
					this._typeName = this._callMsg.TypeName;
				}
				return this._typeName;
			}
		}

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x060052F1 RID: 21233 RVA: 0x0012496E File Offset: 0x00122B6E
		// (set) Token: 0x060052F2 RID: 21234 RVA: 0x00124997 File Offset: 0x00122B97
		public string Uri
		{
			[SecurityCritical]
			get
			{
				if (this._uri == null && this._callMsg != null)
				{
					this._uri = this._callMsg.Uri;
				}
				return this._uri;
			}
			set
			{
				this._uri = value;
			}
		}

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x060052F3 RID: 21235 RVA: 0x001249A0 File Offset: 0x00122BA0
		// (set) Token: 0x060052F4 RID: 21236 RVA: 0x001249A8 File Offset: 0x00122BA8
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

		// Token: 0x060052F5 RID: 21237 RVA: 0x001249B1 File Offset: 0x00122BB1
		[SecurityCritical]
		public object GetArg(int argNum)
		{
			if (this._args == null)
			{
				return null;
			}
			return this._args[argNum];
		}

		// Token: 0x060052F6 RID: 21238 RVA: 0x001249C5 File Offset: 0x00122BC5
		[SecurityCritical]
		public string GetArgName(int index)
		{
			return this.MethodBase.GetParameters()[index].Name;
		}

		// Token: 0x060052F7 RID: 21239 RVA: 0x001249DC File Offset: 0x00122BDC
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (this._exception == null)
			{
				info.AddValue("__TypeName", this._typeName);
				info.AddValue("__MethodName", this._methodName);
				info.AddValue("__MethodSignature", this._methodSignature);
				info.AddValue("__Uri", this._uri);
				info.AddValue("__Return", this._returnValue);
				info.AddValue("__OutArgs", this._args);
			}
			else
			{
				info.AddValue("__fault", this._exception);
			}
			info.AddValue("__CallContext", this._callContext);
			if (this.InternalProperties != null)
			{
				foreach (object obj in this.InternalProperties)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					info.AddValue((string)dictionaryEntry.Key, dictionaryEntry.Value);
				}
			}
		}

		// Token: 0x060052F8 RID: 21240 RVA: 0x00124AE4 File Offset: 0x00122CE4
		[SecurityCritical]
		public object GetOutArg(int argNum)
		{
			if (this._args == null)
			{
				return null;
			}
			if (this._inArgInfo == null)
			{
				this._inArgInfo = new ArgInfo(this.MethodBase, ArgInfoType.Out);
			}
			return this._args[this._inArgInfo.GetInOutArgIndex(argNum)];
		}

		// Token: 0x060052F9 RID: 21241 RVA: 0x00124B20 File Offset: 0x00122D20
		[SecurityCritical]
		public string GetOutArgName(int index)
		{
			if (null == this._methodBase)
			{
				return "__method_" + index;
			}
			if (this._inArgInfo == null)
			{
				this._inArgInfo = new ArgInfo(this.MethodBase, ArgInfoType.Out);
			}
			return this._inArgInfo.GetInOutArgName(index);
		}

		// Token: 0x060052FA RID: 21242 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public virtual object HeaderHandler(Header[] h)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060052FB RID: 21243 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public void RootSetObjectData(SerializationInfo info, StreamingContext ctx)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x060052FC RID: 21244 RVA: 0x00124B72 File Offset: 0x00122D72
		// (set) Token: 0x060052FD RID: 21245 RVA: 0x00124B7A File Offset: 0x00122D7A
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

		// Token: 0x060052FE RID: 21246 RVA: 0x00124B83 File Offset: 0x00122D83
		bool IInternalMessage.HasProperties()
		{
			return this.ExternalProperties != null || this.InternalProperties != null;
		}

		// Token: 0x04002B26 RID: 11046
		private string _methodName;

		// Token: 0x04002B27 RID: 11047
		private string _uri;

		// Token: 0x04002B28 RID: 11048
		private string _typeName;

		// Token: 0x04002B29 RID: 11049
		private MethodBase _methodBase;

		// Token: 0x04002B2A RID: 11050
		private object _returnValue;

		// Token: 0x04002B2B RID: 11051
		private Exception _exception;

		// Token: 0x04002B2C RID: 11052
		private Type[] _methodSignature;

		// Token: 0x04002B2D RID: 11053
		private ArgInfo _inArgInfo;

		// Token: 0x04002B2E RID: 11054
		private object[] _args;

		// Token: 0x04002B2F RID: 11055
		private object[] _outArgs;

		// Token: 0x04002B30 RID: 11056
		private IMethodCallMessage _callMsg;

		// Token: 0x04002B31 RID: 11057
		private LogicalCallContext _callContext;

		// Token: 0x04002B32 RID: 11058
		private Identity _targetIdentity;

		// Token: 0x04002B33 RID: 11059
		protected IDictionary ExternalProperties;

		// Token: 0x04002B34 RID: 11060
		protected IDictionary InternalProperties;
	}
}
