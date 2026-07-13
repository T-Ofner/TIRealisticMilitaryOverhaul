using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;

namespace System.Reflection
{
	// Token: 0x020002F2 RID: 754
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_MethodBase))]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public abstract class MethodBase : MemberInfo, _MethodBase
	{
		// Token: 0x06002092 RID: 8338 RVA: 0x0007EAD8 File Offset: 0x0007CCD8
		public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle)
		{
			if (handle.IsNullHandle())
			{
				throw new ArgumentException(Environment.GetResourceString("The handle is invalid."));
			}
			MethodBase methodFromHandleInternalType = MethodBase.GetMethodFromHandleInternalType(handle.Value, IntPtr.Zero);
			if (methodFromHandleInternalType == null)
			{
				throw new ArgumentException("The handle is invalid.");
			}
			Type declaringType = methodFromHandleInternalType.DeclaringType;
			if (declaringType != null && declaringType.IsGenericType)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Cannot resolve method {0} because the declaring type of the method handle {1} is generic. Explicitly provide the declaring type to GetMethodFromHandle."), methodFromHandleInternalType, declaringType.GetGenericTypeDefinition()));
			}
			return methodFromHandleInternalType;
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x0007EB60 File Offset: 0x0007CD60
		[ComVisible(false)]
		public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle, RuntimeTypeHandle declaringType)
		{
			if (handle.IsNullHandle())
			{
				throw new ArgumentException(Environment.GetResourceString("The handle is invalid."));
			}
			MethodBase methodFromHandleInternalType = MethodBase.GetMethodFromHandleInternalType(handle.Value, declaringType.Value);
			if (methodFromHandleInternalType == null)
			{
				throw new ArgumentException("The handle is invalid.");
			}
			return methodFromHandleInternalType;
		}

		// Token: 0x06002094 RID: 8340
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern MethodBase GetCurrentMethod();

		// Token: 0x06002096 RID: 8342 RVA: 0x0007EBB0 File Offset: 0x0007CDB0
		public static bool operator ==(MethodBase left, MethodBase right)
		{
			if (left == right)
			{
				return true;
			}
			if (left == null || right == null)
			{
				return false;
			}
			MethodInfo methodInfo;
			MethodInfo methodInfo2;
			if ((methodInfo = left as MethodInfo) != null && (methodInfo2 = right as MethodInfo) != null)
			{
				return methodInfo == methodInfo2;
			}
			ConstructorInfo constructorInfo;
			ConstructorInfo constructorInfo2;
			return (constructorInfo = left as ConstructorInfo) != null && (constructorInfo2 = right as ConstructorInfo) != null && constructorInfo == constructorInfo2;
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x0007EC1C File Offset: 0x0007CE1C
		public static bool operator !=(MethodBase left, MethodBase right)
		{
			return !(left == right);
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x0007EC28 File Offset: 0x0007CE28
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x0007EC31 File Offset: 0x0007CE31
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x0007EC3C File Offset: 0x0007CE3C
		[SecurityCritical]
		private IntPtr GetMethodDesc()
		{
			return this.MethodHandle.Value;
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x0007EC57 File Offset: 0x0007CE57
		internal virtual ParameterInfo[] GetParametersNoCopy()
		{
			return this.GetParameters();
		}

		// Token: 0x0600209C RID: 8348
		public abstract ParameterInfo[] GetParameters();

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x0007EC5F File Offset: 0x0007CE5F
		public virtual MethodImplAttributes MethodImplementationFlags
		{
			get
			{
				return this.GetMethodImplementationFlags();
			}
		}

		// Token: 0x0600209E RID: 8350
		public abstract MethodImplAttributes GetMethodImplementationFlags();

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x0600209F RID: 8351
		public abstract RuntimeMethodHandle MethodHandle { get; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x060020A0 RID: 8352
		public abstract MethodAttributes Attributes { get; }

		// Token: 0x060020A1 RID: 8353
		public abstract object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x00003B29 File Offset: 0x00001D29
		public virtual CallingConventions CallingConvention
		{
			get
			{
				return CallingConventions.Standard;
			}
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x0005740B File Offset: 0x0005560B
		[ComVisible(true)]
		public virtual Type[] GetGenericArguments()
		{
			throw new NotSupportedException(Environment.GetResourceString("Derived classes must provide an implementation."));
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsGenericMethodDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060020A5 RID: 8357 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool ContainsGenericParameters
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool IsGenericMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060020A7 RID: 8359 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual bool IsSecurityCritical
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual bool IsSecuritySafeCritical
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x060020A9 RID: 8361 RVA: 0x0002126B File Offset: 0x0001F46B
		public virtual bool IsSecurityTransparent
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x0007EC67 File Offset: 0x0007CE67
		[DebuggerHidden]
		[DebuggerStepThrough]
		public object Invoke(object obj, object[] parameters)
		{
			return this.Invoke(obj, BindingFlags.Default, null, parameters, null);
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x060020AB RID: 8363 RVA: 0x0007EC74 File Offset: 0x0007CE74
		public bool IsPublic
		{
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x0007EC81 File Offset: 0x0007CE81
		public bool IsPrivate
		{
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Private;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x0007EC8E File Offset: 0x0007CE8E
		public bool IsFamily
		{
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Family;
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060020AE RID: 8366 RVA: 0x0007EC9B File Offset: 0x0007CE9B
		public bool IsAssembly
		{
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Assembly;
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060020AF RID: 8367 RVA: 0x0007ECA8 File Offset: 0x0007CEA8
		public bool IsFamilyAndAssembly
		{
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.FamANDAssem;
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x060020B0 RID: 8368 RVA: 0x0007ECB5 File Offset: 0x0007CEB5
		public bool IsFamilyOrAssembly
		{
			get
			{
				return (this.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.FamORAssem;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060020B1 RID: 8369 RVA: 0x0007ECC2 File Offset: 0x0007CEC2
		public bool IsStatic
		{
			get
			{
				return (this.Attributes & MethodAttributes.Static) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060020B2 RID: 8370 RVA: 0x0007ECD0 File Offset: 0x0007CED0
		public bool IsFinal
		{
			get
			{
				return (this.Attributes & MethodAttributes.Final) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060020B3 RID: 8371 RVA: 0x0007ECDE File Offset: 0x0007CEDE
		public bool IsVirtual
		{
			get
			{
				return (this.Attributes & MethodAttributes.Virtual) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x0007ECEC File Offset: 0x0007CEEC
		public bool IsHideBySig
		{
			get
			{
				return (this.Attributes & MethodAttributes.HideBySig) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x0007ECFD File Offset: 0x0007CEFD
		public bool IsAbstract
		{
			get
			{
				return (this.Attributes & MethodAttributes.Abstract) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x0007ED0E File Offset: 0x0007CF0E
		public bool IsSpecialName
		{
			get
			{
				return (this.Attributes & MethodAttributes.SpecialName) > MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060020B7 RID: 8375 RVA: 0x0007ED1F File Offset: 0x0007CF1F
		[ComVisible(true)]
		public bool IsConstructor
		{
			get
			{
				return this is ConstructorInfo && !this.IsStatic && (this.Attributes & MethodAttributes.RTSpecialName) == MethodAttributes.RTSpecialName;
			}
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x0007ED46 File Offset: 0x0007CF46
		[SecuritySafeCritical]
		[ReflectionPermission(SecurityAction.Demand, Flags = ReflectionPermissionFlag.MemberAccess)]
		public virtual MethodBody GetMethodBody()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x0007ED50 File Offset: 0x0007CF50
		internal static string ConstructParameters(Type[] parameterTypes, CallingConventions callingConvention, bool serialization)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "";
			foreach (Type type in parameterTypes)
			{
				stringBuilder.Append(text);
				string text2 = type.FormatTypeName(serialization);
				if (type.IsByRef && !serialization)
				{
					stringBuilder.Append(text2.TrimEnd(new char[] { '&' }));
					stringBuilder.Append(" ByRef");
				}
				else
				{
					stringBuilder.Append(text2);
				}
				text = ", ";
			}
			if ((callingConvention & CallingConventions.VarArgs) == CallingConventions.VarArgs)
			{
				stringBuilder.Append(text);
				stringBuilder.Append("...");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060020BA RID: 8378 RVA: 0x0007EDE8 File Offset: 0x0007CFE8
		internal string FullName
		{
			get
			{
				return string.Format("{0}.{1}", this.DeclaringType.FullName, this.FormatNameAndSig());
			}
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x0007EE05 File Offset: 0x0007D005
		internal string FormatNameAndSig()
		{
			return this.FormatNameAndSig(false);
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x0007EE10 File Offset: 0x0007D010
		internal virtual string FormatNameAndSig(bool serialization)
		{
			StringBuilder stringBuilder = new StringBuilder(this.Name);
			stringBuilder.Append("(");
			stringBuilder.Append(MethodBase.ConstructParameters(this.GetParameterTypes(), this.CallingConvention, serialization));
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x0007EE60 File Offset: 0x0007D060
		internal virtual Type[] GetParameterTypes()
		{
			ParameterInfo[] parametersNoCopy = this.GetParametersNoCopy();
			Type[] array = new Type[parametersNoCopy.Length];
			for (int i = 0; i < parametersNoCopy.Length; i++)
			{
				array[i] = parametersNoCopy[i].ParameterType;
			}
			return array;
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x00033A19 File Offset: 0x00031C19
		Type _MethodBase.GetType()
		{
			return base.GetType();
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060020BF RID: 8383 RVA: 0x0007EE97 File Offset: 0x0007D097
		bool _MethodBase.IsPublic
		{
			get
			{
				return this.IsPublic;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x0007EE9F File Offset: 0x0007D09F
		bool _MethodBase.IsPrivate
		{
			get
			{
				return this.IsPrivate;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x0007EEA7 File Offset: 0x0007D0A7
		bool _MethodBase.IsFamily
		{
			get
			{
				return this.IsFamily;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060020C2 RID: 8386 RVA: 0x0007EEAF File Offset: 0x0007D0AF
		bool _MethodBase.IsAssembly
		{
			get
			{
				return this.IsAssembly;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x0007EEB7 File Offset: 0x0007D0B7
		bool _MethodBase.IsFamilyAndAssembly
		{
			get
			{
				return this.IsFamilyAndAssembly;
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x0007EEBF File Offset: 0x0007D0BF
		bool _MethodBase.IsFamilyOrAssembly
		{
			get
			{
				return this.IsFamilyOrAssembly;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x0007EEC7 File Offset: 0x0007D0C7
		bool _MethodBase.IsStatic
		{
			get
			{
				return this.IsStatic;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x0007EECF File Offset: 0x0007D0CF
		bool _MethodBase.IsFinal
		{
			get
			{
				return this.IsFinal;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060020C7 RID: 8391 RVA: 0x0007EED7 File Offset: 0x0007D0D7
		bool _MethodBase.IsVirtual
		{
			get
			{
				return this.IsVirtual;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x060020C8 RID: 8392 RVA: 0x0007EEDF File Offset: 0x0007D0DF
		bool _MethodBase.IsHideBySig
		{
			get
			{
				return this.IsHideBySig;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060020C9 RID: 8393 RVA: 0x0007EEE7 File Offset: 0x0007D0E7
		bool _MethodBase.IsAbstract
		{
			get
			{
				return this.IsAbstract;
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x0007EEEF File Offset: 0x0007D0EF
		bool _MethodBase.IsSpecialName
		{
			get
			{
				return this.IsSpecialName;
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060020CB RID: 8395 RVA: 0x0007EEF7 File Offset: 0x0007D0F7
		bool _MethodBase.IsConstructor
		{
			get
			{
				return this.IsConstructor;
			}
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodBase.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodBase.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodBase.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodBase.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x0007EC57 File Offset: 0x0007CE57
		internal virtual ParameterInfo[] GetParametersInternal()
		{
			return this.GetParameters();
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x0007EEFF File Offset: 0x0007D0FF
		internal virtual int GetParametersCount()
		{
			return this.GetParametersInternal().Length;
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x0002126B File Offset: 0x0001F46B
		internal virtual Type GetParameterType(int pos)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x0007EF09 File Offset: 0x0007D109
		internal virtual int get_next_table_index(object obj, int table, bool inc)
		{
			if (this is MethodBuilder)
			{
				return ((MethodBuilder)this).get_next_table_index(obj, table, inc);
			}
			if (this is ConstructorBuilder)
			{
				return ((ConstructorBuilder)this).get_next_table_index(obj, table, inc);
			}
			throw new Exception("Method is not a builder method");
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x0007EF43 File Offset: 0x0007D143
		internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle)
		{
			return MethodBase.GetMethodFromHandleInternalType_native(handle.Value, IntPtr.Zero, false);
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x0007EF57 File Offset: 0x0007D157
		internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle, RuntimeTypeHandle reflectedType)
		{
			return MethodBase.GetMethodFromHandleInternalType_native(handle.Value, reflectedType.Value, false);
		}

		// Token: 0x060020D6 RID: 8406
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern MethodBody GetMethodBodyInternal(IntPtr handle);

		// Token: 0x060020D7 RID: 8407 RVA: 0x0007EF6D File Offset: 0x0007D16D
		internal static MethodBody GetMethodBody(IntPtr handle)
		{
			return MethodBase.GetMethodBodyInternal(handle);
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x0007EF75 File Offset: 0x0007D175
		private static MethodBase GetMethodFromHandleInternalType(IntPtr method_handle, IntPtr type_handle)
		{
			return MethodBase.GetMethodFromHandleInternalType_native(method_handle, type_handle, true);
		}

		// Token: 0x060020D9 RID: 8409
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern MethodBase GetMethodFromHandleInternalType_native(IntPtr method_handle, IntPtr type_handle, bool genericCheck);
	}
}
