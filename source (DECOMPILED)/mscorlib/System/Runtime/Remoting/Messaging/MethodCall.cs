using System;
using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000814 RID: 2068
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Serializable]
	public class MethodCall : IMethodCallMessage, IMethodMessage, IMessage, ISerializable, IInternalMessage, ISerializationRootObject
	{
		// Token: 0x06005279 RID: 21113 RVA: 0x00122E8C File Offset: 0x0012108C
		public MethodCall(Header[] h1)
		{
			this.Init();
			if (h1 == null || h1.Length == 0)
			{
				return;
			}
			foreach (Header header in h1)
			{
				this.InitMethodProperty(header.Name, header.Value);
			}
			this.ResolveMethod();
		}

		// Token: 0x0600527A RID: 21114 RVA: 0x00122EDC File Offset: 0x001210DC
		internal MethodCall(SerializationInfo info, StreamingContext context)
		{
			this.Init();
			foreach (SerializationEntry serializationEntry in info)
			{
				this.InitMethodProperty(serializationEntry.Name, serializationEntry.Value);
			}
		}

		// Token: 0x0600527B RID: 21115 RVA: 0x00122F24 File Offset: 0x00121124
		internal MethodCall(CADMethodCallMessage msg)
		{
			this._uri = string.Copy(msg.Uri);
			ArrayList arguments = msg.GetArguments();
			this._args = msg.GetArgs(arguments);
			this._callContext = msg.GetLogicalCallContext(arguments);
			if (this._callContext == null)
			{
				this._callContext = new LogicalCallContext();
			}
			this._methodBase = msg.GetMethod();
			this.Init();
			if (msg.PropertiesCount > 0)
			{
				CADMessageBase.UnmarshalProperties(this.Properties, msg.PropertiesCount, arguments);
			}
		}

		// Token: 0x0600527C RID: 21116 RVA: 0x00122FAC File Offset: 0x001211AC
		public MethodCall(IMessage msg)
		{
			if (msg is IMethodMessage)
			{
				this.CopyFrom((IMethodMessage)msg);
				return;
			}
			foreach (object obj in msg.Properties)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this.InitMethodProperty((string)dictionaryEntry.Key, dictionaryEntry.Value);
			}
			this.Init();
		}

		// Token: 0x0600527D RID: 21117 RVA: 0x00123038 File Offset: 0x00121238
		internal MethodCall(string uri, string typeName, string methodName, object[] args)
		{
			this._uri = uri;
			this._typeName = typeName;
			this._methodName = methodName;
			this._args = args;
			this.Init();
			this.ResolveMethod();
		}

		// Token: 0x0600527E RID: 21118 RVA: 0x0012306C File Offset: 0x0012126C
		internal MethodCall(object handlerObject, BinaryMethodCallMessage smuggledMsg)
		{
			if (handlerObject != null)
			{
				this._uri = handlerObject as string;
				if (this._uri == null && handlerObject is MarshalByRefObject)
				{
					throw new NotImplementedException("MarshalByRefObject.GetIdentity");
				}
			}
			this._typeName = smuggledMsg.TypeName;
			this._methodName = smuggledMsg.MethodName;
			this._methodSignature = (Type[])smuggledMsg.MethodSignature;
			this._args = smuggledMsg.Args;
			this._genericArguments = smuggledMsg.InstantiationArgs;
			this._callContext = smuggledMsg.LogicalCallContext;
			this.ResolveMethod();
			if (smuggledMsg.HasProperties)
			{
				smuggledMsg.PopulateMessageProperties(this.Properties);
			}
		}

		// Token: 0x0600527F RID: 21119 RVA: 0x00002111 File Offset: 0x00000311
		internal MethodCall()
		{
		}

		// Token: 0x06005280 RID: 21120 RVA: 0x00123110 File Offset: 0x00121310
		internal void CopyFrom(IMethodMessage call)
		{
			this._uri = call.Uri;
			this._typeName = call.TypeName;
			this._methodName = call.MethodName;
			this._args = call.Args;
			this._methodSignature = (Type[])call.MethodSignature;
			this._methodBase = call.MethodBase;
			this._callContext = call.LogicalCallContext;
			this.Init();
		}

		// Token: 0x06005281 RID: 21121 RVA: 0x0012317C File Offset: 0x0012137C
		internal virtual void InitMethodProperty(string key, object value)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(key);
			if (num <= 1619225942U)
			{
				if (num != 990701179U)
				{
					if (num != 1201911322U)
					{
						if (num == 1619225942U)
						{
							if (key == "__Args")
							{
								this._args = (object[])value;
								return;
							}
						}
					}
					else if (key == "__CallContext")
					{
						this._callContext = (LogicalCallContext)value;
						return;
					}
				}
				else if (key == "__Uri")
				{
					this._uri = (string)value;
					return;
				}
			}
			else if (num <= 2850677384U)
			{
				if (num != 2010141056U)
				{
					if (num == 2850677384U)
					{
						if (key == "__GenericArguments")
						{
							this._genericArguments = (Type[])value;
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
			else if (num != 3166241401U)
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
			else if (key == "__MethodName")
			{
				this._methodName = (string)value;
				return;
			}
			this.Properties[key] = value;
		}

		// Token: 0x06005282 RID: 21122 RVA: 0x001232D0 File Offset: 0x001214D0
		[SecurityCritical]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("__TypeName", this._typeName);
			info.AddValue("__MethodName", this._methodName);
			info.AddValue("__MethodSignature", this._methodSignature);
			info.AddValue("__Args", this._args);
			info.AddValue("__CallContext", this._callContext);
			info.AddValue("__Uri", this._uri);
			info.AddValue("__GenericArguments", this._genericArguments);
			if (this.InternalProperties != null)
			{
				foreach (object obj in this.InternalProperties)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					info.AddValue((string)dictionaryEntry.Key, dictionaryEntry.Value);
				}
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06005283 RID: 21123 RVA: 0x001233BC File Offset: 0x001215BC
		public int ArgCount
		{
			[SecurityCritical]
			get
			{
				return this._args.Length;
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06005284 RID: 21124 RVA: 0x001233C6 File Offset: 0x001215C6
		public object[] Args
		{
			[SecurityCritical]
			get
			{
				return this._args;
			}
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06005285 RID: 21125 RVA: 0x001233CE File Offset: 0x001215CE
		public bool HasVarArgs
		{
			[SecurityCritical]
			get
			{
				return (this.MethodBase.CallingConvention | CallingConventions.VarArgs) > (CallingConventions)0;
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06005286 RID: 21126 RVA: 0x001233E0 File Offset: 0x001215E0
		public int InArgCount
		{
			[SecurityCritical]
			get
			{
				if (this._inArgInfo == null)
				{
					this._inArgInfo = new ArgInfo(this._methodBase, ArgInfoType.In);
				}
				return this._inArgInfo.GetInOutArgCount();
			}
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06005287 RID: 21127 RVA: 0x00123407 File Offset: 0x00121607
		public object[] InArgs
		{
			[SecurityCritical]
			get
			{
				if (this._inArgInfo == null)
				{
					this._inArgInfo = new ArgInfo(this._methodBase, ArgInfoType.In);
				}
				return this._inArgInfo.GetInOutArgs(this._args);
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06005288 RID: 21128 RVA: 0x00123434 File Offset: 0x00121634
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

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06005289 RID: 21129 RVA: 0x0012344F File Offset: 0x0012164F
		public MethodBase MethodBase
		{
			[SecurityCritical]
			get
			{
				if (this._methodBase == null)
				{
					this.ResolveMethod();
				}
				return this._methodBase;
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x0600528A RID: 21130 RVA: 0x0012346B File Offset: 0x0012166B
		public string MethodName
		{
			[SecurityCritical]
			get
			{
				if (this._methodName == null)
				{
					this._methodName = this._methodBase.Name;
				}
				return this._methodName;
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x0600528B RID: 21131 RVA: 0x0012348C File Offset: 0x0012168C
		public object MethodSignature
		{
			[SecurityCritical]
			get
			{
				if (this._methodSignature == null && this._methodBase != null)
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

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x0600528C RID: 21132 RVA: 0x001234ED File Offset: 0x001216ED
		public virtual IDictionary Properties
		{
			[SecurityCritical]
			get
			{
				if (this.ExternalProperties == null)
				{
					this.InitDictionary();
				}
				return this.ExternalProperties;
			}
		}

		// Token: 0x0600528D RID: 21133 RVA: 0x00123504 File Offset: 0x00121704
		internal virtual void InitDictionary()
		{
			MCMDictionary mcmdictionary = new MCMDictionary(this);
			this.ExternalProperties = mcmdictionary;
			this.InternalProperties = mcmdictionary.GetInternalProperties();
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x0600528E RID: 21134 RVA: 0x0012352B File Offset: 0x0012172B
		public string TypeName
		{
			[SecurityCritical]
			get
			{
				if (this._typeName == null)
				{
					this._typeName = this._methodBase.DeclaringType.AssemblyQualifiedName;
				}
				return this._typeName;
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x0600528F RID: 21135 RVA: 0x00123551 File Offset: 0x00121751
		// (set) Token: 0x06005290 RID: 21136 RVA: 0x00123559 File Offset: 0x00121759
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

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06005291 RID: 21137 RVA: 0x00123562 File Offset: 0x00121762
		// (set) Token: 0x06005292 RID: 21138 RVA: 0x0012356A File Offset: 0x0012176A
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

		// Token: 0x06005293 RID: 21139 RVA: 0x00123573 File Offset: 0x00121773
		[SecurityCritical]
		public object GetArg(int argNum)
		{
			return this._args[argNum];
		}

		// Token: 0x06005294 RID: 21140 RVA: 0x0012357D File Offset: 0x0012177D
		[SecurityCritical]
		public string GetArgName(int index)
		{
			return this._methodBase.GetParameters()[index].Name;
		}

		// Token: 0x06005295 RID: 21141 RVA: 0x00123591 File Offset: 0x00121791
		[SecurityCritical]
		public object GetInArg(int argNum)
		{
			if (this._inArgInfo == null)
			{
				this._inArgInfo = new ArgInfo(this._methodBase, ArgInfoType.In);
			}
			return this._args[this._inArgInfo.GetInOutArgIndex(argNum)];
		}

		// Token: 0x06005296 RID: 21142 RVA: 0x001235C0 File Offset: 0x001217C0
		[SecurityCritical]
		public string GetInArgName(int index)
		{
			if (this._inArgInfo == null)
			{
				this._inArgInfo = new ArgInfo(this._methodBase, ArgInfoType.In);
			}
			return this._inArgInfo.GetInOutArgName(index);
		}

		// Token: 0x06005297 RID: 21143 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public virtual object HeaderHandler(Header[] h)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06005298 RID: 21144 RVA: 0x00002194 File Offset: 0x00000394
		public virtual void Init()
		{
		}

		// Token: 0x06005299 RID: 21145 RVA: 0x001235E8 File Offset: 0x001217E8
		public void ResolveMethod()
		{
			if (this._uri != null)
			{
				Type serverTypeForUri = RemotingServices.GetServerTypeForUri(this._uri);
				if (serverTypeForUri == null)
				{
					string text = ((this._typeName != null) ? (" (" + this._typeName + ")") : "");
					throw new RemotingException("Requested service not found" + text + ". No receiver for uri " + this._uri);
				}
				Type type = this.CastTo(this._typeName, serverTypeForUri);
				if (type == null)
				{
					throw new RemotingException(string.Concat(new string[] { "Cannot cast from client type '", this._typeName, "' to server type '", serverTypeForUri.FullName, "'" }));
				}
				this._methodBase = RemotingServices.GetMethodBaseFromName(type, this._methodName, this._methodSignature);
				if (this._methodBase == null)
				{
					throw new RemotingException(string.Concat(new object[] { "Method ", this._methodName, " not found in ", type }));
				}
				if (type != serverTypeForUri && type.IsInterface && !serverTypeForUri.IsInterface)
				{
					this._methodBase = RemotingServices.GetVirtualMethod(serverTypeForUri, this._methodBase);
					if (this._methodBase == null)
					{
						throw new RemotingException(string.Concat(new object[] { "Method ", this._methodName, " not found in ", serverTypeForUri }));
					}
				}
			}
			else
			{
				this._methodBase = RemotingServices.GetMethodBaseFromMethodMessage(this);
				if (this._methodBase == null)
				{
					throw new RemotingException("Method " + this._methodName + " not found in " + this.TypeName);
				}
			}
			if (this._methodBase.IsGenericMethod && this._methodBase.ContainsGenericParameters)
			{
				if (this.GenericArguments == null)
				{
					throw new RemotingException("The remoting infrastructure does not support open generic methods.");
				}
				this._methodBase = ((MethodInfo)this._methodBase).MakeGenericMethod(this.GenericArguments);
			}
		}

		// Token: 0x0600529A RID: 21146 RVA: 0x001237F0 File Offset: 0x001219F0
		private Type CastTo(string clientType, Type serverType)
		{
			clientType = MethodCall.GetTypeNameFromAssemblyQualifiedName(clientType);
			if (clientType == serverType.FullName)
			{
				return serverType;
			}
			Type type = serverType.BaseType;
			while (type != null)
			{
				if (clientType == type.FullName)
				{
					return type;
				}
				type = type.BaseType;
			}
			foreach (Type type2 in serverType.GetInterfaces())
			{
				if (clientType == type2.FullName)
				{
					return type2;
				}
			}
			return null;
		}

		// Token: 0x0600529B RID: 21147 RVA: 0x00123868 File Offset: 0x00121A68
		private static string GetTypeNameFromAssemblyQualifiedName(string aqname)
		{
			int num = aqname.IndexOf("]]");
			int num2 = aqname.IndexOf(',', (num == -1) ? 0 : (num + 2));
			if (num2 != -1)
			{
				aqname = aqname.Substring(0, num2).Trim();
			}
			return aqname;
		}

		// Token: 0x0600529C RID: 21148 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public void RootSetObjectData(SerializationInfo info, StreamingContext ctx)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x0600529D RID: 21149 RVA: 0x001238A8 File Offset: 0x00121AA8
		// (set) Token: 0x0600529E RID: 21150 RVA: 0x001238B0 File Offset: 0x00121AB0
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

		// Token: 0x0600529F RID: 21151 RVA: 0x001238B9 File Offset: 0x00121AB9
		bool IInternalMessage.HasProperties()
		{
			return this.ExternalProperties != null || this.InternalProperties != null;
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x060052A0 RID: 21152 RVA: 0x001238D0 File Offset: 0x00121AD0
		private Type[] GenericArguments
		{
			get
			{
				if (this._genericArguments != null)
				{
					return this._genericArguments;
				}
				return this._genericArguments = this.MethodBase.GetGenericArguments();
			}
		}

		// Token: 0x04002B0D RID: 11021
		private string _uri;

		// Token: 0x04002B0E RID: 11022
		private string _typeName;

		// Token: 0x04002B0F RID: 11023
		private string _methodName;

		// Token: 0x04002B10 RID: 11024
		private object[] _args;

		// Token: 0x04002B11 RID: 11025
		private Type[] _methodSignature;

		// Token: 0x04002B12 RID: 11026
		private MethodBase _methodBase;

		// Token: 0x04002B13 RID: 11027
		private LogicalCallContext _callContext;

		// Token: 0x04002B14 RID: 11028
		private ArgInfo _inArgInfo;

		// Token: 0x04002B15 RID: 11029
		private Identity _targetIdentity;

		// Token: 0x04002B16 RID: 11030
		private Type[] _genericArguments;

		// Token: 0x04002B17 RID: 11031
		protected IDictionary ExternalProperties;

		// Token: 0x04002B18 RID: 11032
		protected IDictionary InternalProperties;
	}
}
