using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Reflection
{
	// Token: 0x0200031F RID: 799
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_Module))]
	[ClassInterface(ClassInterfaceType.None)]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public abstract class Module : ISerializable, ICustomAttributeProvider, _Module
	{
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060022EF RID: 8943 RVA: 0x0008211E File Offset: 0x0008031E
		public ModuleHandle ModuleHandle
		{
			get
			{
				return new ModuleHandle(this._impl);
			}
		}

		// Token: 0x060022F0 RID: 8944
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int get_MetadataToken(Module module);

		// Token: 0x060022F1 RID: 8945
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int GetMDStreamVersion(IntPtr module_handle);

		// Token: 0x060022F2 RID: 8946 RVA: 0x0008212B File Offset: 0x0008032B
		public FieldInfo GetField(string name)
		{
			return this.GetField(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x00082136 File Offset: 0x00080336
		public FieldInfo[] GetFields()
		{
			return this.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x00082140 File Offset: 0x00080340
		public MethodInfo GetMethod(string name)
		{
			return this.GetMethodImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, null, null);
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x0008214F File Offset: 0x0008034F
		public MethodInfo GetMethod(string name, Type[] types)
		{
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			return this.GetMethodImpl(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, CallingConventions.Any, types, null);
		}

		// Token: 0x060022F6 RID: 8950 RVA: 0x0008216C File Offset: 0x0008036C
		public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			if (types == null)
			{
				throw new ArgumentNullException("types");
			}
			return this.GetMethodImpl(name, bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x0008218C File Offset: 0x0008038C
		public MethodInfo[] GetMethods()
		{
			return this.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityCritical]
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x00082196 File Offset: 0x00080396
		[ComVisible(true)]
		public virtual Type GetType(string className)
		{
			return this.GetType(className, false, false);
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x000821A1 File Offset: 0x000803A1
		[ComVisible(true)]
		public virtual Type GetType(string className, bool ignoreCase)
		{
			return this.GetType(className, false, ignoreCase);
		}

		// Token: 0x060022FB RID: 8955
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern Type[] InternalGetTypes();

		// Token: 0x060022FC RID: 8956 RVA: 0x000821AC File Offset: 0x000803AC
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060022FD RID: 8957 RVA: 0x000821B4 File Offset: 0x000803B4
		internal Guid MvId
		{
			get
			{
				return this.GetModuleVersionId();
			}
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x000821BC File Offset: 0x000803BC
		internal Exception resolve_token_exception(int metadataToken, ResolveTokenError error, string tokenType)
		{
			if (error == ResolveTokenError.OutOfRange)
			{
				return new ArgumentOutOfRangeException("metadataToken", string.Format("Token 0x{0:x} is not valid in the scope of module {1}", metadataToken, this.name));
			}
			return new ArgumentException(string.Format("Token 0x{0:x} is not a valid {1} token in the scope of module {2}", metadataToken, tokenType, this.name), "metadataToken");
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x00082210 File Offset: 0x00080410
		internal IntPtr[] ptrs_from_types(Type[] types)
		{
			if (types == null)
			{
				return null;
			}
			IntPtr[] array = new IntPtr[types.Length];
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == null)
				{
					throw new ArgumentException();
				}
				array[i] = types[i].TypeHandle.Value;
			}
			return array;
		}

		// Token: 0x06002300 RID: 8960 RVA: 0x0008225E File Offset: 0x0008045E
		public FieldInfo ResolveField(int metadataToken)
		{
			return this.ResolveField(metadataToken, null, null);
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x00082269 File Offset: 0x00080469
		public MemberInfo ResolveMember(int metadataToken)
		{
			return this.ResolveMember(metadataToken, null, null);
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x00082274 File Offset: 0x00080474
		public MethodBase ResolveMethod(int metadataToken)
		{
			return this.ResolveMethod(metadataToken, null, null);
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x0008227F File Offset: 0x0008047F
		public Type ResolveType(int metadataToken)
		{
			return this.ResolveType(metadataToken, null, null);
		}

		// Token: 0x06002304 RID: 8964 RVA: 0x0008228C File Offset: 0x0008048C
		internal static Type MonoDebugger_ResolveType(Module module, int token)
		{
			ResolveTokenError resolveTokenError;
			IntPtr intPtr = Module.ResolveTypeToken(module._impl, token, null, null, out resolveTokenError);
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			return Type.GetTypeFromHandle(new RuntimeTypeHandle(intPtr));
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x000821B4 File Offset: 0x000803B4
		internal static Guid Mono_GetGuid(Module module)
		{
			return module.GetModuleVersionId();
		}

		// Token: 0x06002306 RID: 8966 RVA: 0x000822C4 File Offset: 0x000804C4
		internal virtual Guid GetModuleVersionId()
		{
			return new Guid(this.GetGuidInternal());
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x000822D4 File Offset: 0x000804D4
		private static bool filter_by_type_name(Type m, object filterCriteria)
		{
			string text = (string)filterCriteria;
			if (text.Length > 0 && text[text.Length - 1] == '*')
			{
				return m.Name.StartsWithOrdinalUnchecked(text.Substring(0, text.Length - 1));
			}
			return m.Name == text;
		}

		// Token: 0x06002308 RID: 8968 RVA: 0x0008232C File Offset: 0x0008052C
		private static bool filter_by_type_name_ignore_case(Type m, object filterCriteria)
		{
			string text = (string)filterCriteria;
			if (text.Length > 0 && text[text.Length - 1] == '*')
			{
				return m.Name.StartsWith(text.Substring(0, text.Length - 1), StringComparison.OrdinalIgnoreCase);
			}
			return string.Compare(m.Name, text, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06002309 RID: 8969
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern IntPtr GetHINSTANCE();

		// Token: 0x0600230A RID: 8970
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern string GetGuidInternal();

		// Token: 0x0600230B RID: 8971
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern Type GetGlobalType();

		// Token: 0x0600230C RID: 8972
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern IntPtr ResolveTypeToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error);

		// Token: 0x0600230D RID: 8973
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern IntPtr ResolveMethodToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error);

		// Token: 0x0600230E RID: 8974
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern IntPtr ResolveFieldToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error);

		// Token: 0x0600230F RID: 8975
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string ResolveStringToken(IntPtr module, int token, out ResolveTokenError error);

		// Token: 0x06002310 RID: 8976
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern MemberInfo ResolveMemberToken(IntPtr module, int token, IntPtr[] type_args, IntPtr[] method_args, out ResolveTokenError error);

		// Token: 0x06002311 RID: 8977
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern byte[] ResolveSignature(IntPtr module, int metadataToken, out ResolveTokenError error);

		// Token: 0x06002312 RID: 8978
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void GetPEKind(IntPtr module, out PortableExecutableKinds peKind, out ImageFileMachine machine);

		// Token: 0x06002313 RID: 8979 RVA: 0x0002126B File Offset: 0x0001F46B
		void _Module.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x0002126B File Offset: 0x0001F46B
		void _Module.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002315 RID: 8981 RVA: 0x0002126B File Offset: 0x0001F46B
		void _Module.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x0002126B File Offset: 0x0001F46B
		void _Module.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x0004BD58 File Offset: 0x00049F58
		public override bool Equals(object o)
		{
			return o == this;
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x0007E4E5 File Offset: 0x0007C6E5
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002319 RID: 8985 RVA: 0x00080649 File Offset: 0x0007E849
		public static bool operator ==(Module left, Module right)
		{
			return left == right || (!((left == null) ^ (right == null)) && left.Equals(right));
		}

		// Token: 0x0600231A RID: 8986 RVA: 0x00080665 File Offset: 0x0007E865
		public static bool operator !=(Module left, Module right)
		{
			return left != right && (((left == null) ^ (right == null)) || !left.Equals(right));
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x0600231B RID: 8987 RVA: 0x00082387 File Offset: 0x00080587
		public virtual Assembly Assembly
		{
			get
			{
				throw Module.CreateNIE();
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x0600231C RID: 8988 RVA: 0x00082387 File Offset: 0x00080587
		public virtual string Name
		{
			get
			{
				throw Module.CreateNIE();
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600231D RID: 8989 RVA: 0x00082387 File Offset: 0x00080587
		public virtual string ScopeName
		{
			get
			{
				throw Module.CreateNIE();
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600231E RID: 8990 RVA: 0x00082387 File Offset: 0x00080587
		public virtual int MDStreamVersion
		{
			get
			{
				throw Module.CreateNIE();
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600231F RID: 8991 RVA: 0x00082387 File Offset: 0x00080587
		public virtual Guid ModuleVersionId
		{
			get
			{
				throw Module.CreateNIE();
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06002320 RID: 8992 RVA: 0x00082387 File Offset: 0x00080587
		public virtual string FullyQualifiedName
		{
			get
			{
				throw Module.CreateNIE();
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06002321 RID: 8993 RVA: 0x00082387 File Offset: 0x00080587
		public virtual int MetadataToken
		{
			get
			{
				throw Module.CreateNIE();
			}
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x00080635 File Offset: 0x0007E835
		private static Exception CreateNIE()
		{
			return new NotImplementedException("Derived classes must implement it");
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x00082387 File Offset: 0x00080587
		public virtual bool IsResource()
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x00082387 File Offset: 0x00080587
		public virtual Type[] FindTypes(TypeFilter filter, object filterCriteria)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x00082387 File Offset: 0x00080587
		public virtual object[] GetCustomAttributes(bool inherit)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x00082387 File Offset: 0x00080587
		public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x00082387 File Offset: 0x00080587
		public virtual IList<CustomAttributeData> GetCustomAttributesData()
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x00082387 File Offset: 0x00080587
		public virtual FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x00082387 File Offset: 0x00080587
		public virtual FieldInfo[] GetFields(BindingFlags bindingFlags)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x00082387 File Offset: 0x00080587
		protected virtual MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x00082387 File Offset: 0x00080587
		public virtual MethodInfo[] GetMethods(BindingFlags bindingFlags)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x00082387 File Offset: 0x00080587
		public virtual void GetPEKind(out PortableExecutableKinds peKind, out ImageFileMachine machine)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x00082387 File Offset: 0x00080587
		[ComVisible(true)]
		public virtual Type GetType(string className, bool throwOnError, bool ignoreCase)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x00082387 File Offset: 0x00080587
		public virtual bool IsDefined(Type attributeType, bool inherit)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x00082387 File Offset: 0x00080587
		public virtual FieldInfo ResolveField(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x00082387 File Offset: 0x00080587
		public virtual MemberInfo ResolveMember(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x00082387 File Offset: 0x00080587
		public virtual MethodBase ResolveMethod(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x00082387 File Offset: 0x00080587
		public virtual byte[] ResolveSignature(int metadataToken)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x00082387 File Offset: 0x00080587
		public virtual string ResolveString(int metadataToken)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x00082387 File Offset: 0x00080587
		public virtual Type ResolveType(int metadataToken, Type[] genericTypeArguments, Type[] genericMethodArguments)
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x00082387 File Offset: 0x00080587
		public virtual X509Certificate GetSignerCertificate()
		{
			throw Module.CreateNIE();
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x00082387 File Offset: 0x00080587
		public virtual Type[] GetTypes()
		{
			throw Module.CreateNIE();
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06002337 RID: 9015 RVA: 0x0008238E File Offset: 0x0008058E
		public virtual IEnumerable<CustomAttributeData> CustomAttributes
		{
			get
			{
				return this.GetCustomAttributesData();
			}
		}

		// Token: 0x04001331 RID: 4913
		public static readonly TypeFilter FilterTypeName = new TypeFilter(Module.filter_by_type_name);

		// Token: 0x04001332 RID: 4914
		public static readonly TypeFilter FilterTypeNameIgnoreCase = new TypeFilter(Module.filter_by_type_name_ignore_case);

		// Token: 0x04001333 RID: 4915
		internal IntPtr _impl;

		// Token: 0x04001334 RID: 4916
		internal Assembly assembly;

		// Token: 0x04001335 RID: 4917
		internal string fqname;

		// Token: 0x04001336 RID: 4918
		internal string name;

		// Token: 0x04001337 RID: 4919
		internal string scopename;

		// Token: 0x04001338 RID: 4920
		internal bool is_resource;

		// Token: 0x04001339 RID: 4921
		internal int token;

		// Token: 0x0400133A RID: 4922
		private const BindingFlags defaultBindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;
	}
}
