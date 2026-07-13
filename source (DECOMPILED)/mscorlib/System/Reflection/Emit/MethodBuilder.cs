using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Unity;

namespace System.Reflection.Emit
{
	// Token: 0x02000369 RID: 873
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_MethodBuilder))]
	[ClassInterface(ClassInterfaceType.None)]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class MethodBuilder : MethodInfo, _MethodBuilder
	{
		// Token: 0x0600275A RID: 10074 RVA: 0x0008BE1C File Offset: 0x0008A01C
		internal MethodBuilder(TypeBuilder tb, string name, MethodAttributes attributes, CallingConventions callingConvention, Type returnType, Type[] returnModReq, Type[] returnModOpt, Type[] parameterTypes, Type[][] paramModReq, Type[][] paramModOpt)
		{
			this.init_locals = true;
			base..ctor();
			this.name = name;
			this.attrs = attributes;
			this.call_conv = callingConvention;
			this.rtype = returnType;
			this.returnModReq = returnModReq;
			this.returnModOpt = returnModOpt;
			this.paramModReq = paramModReq;
			this.paramModOpt = paramModOpt;
			if ((attributes & MethodAttributes.Static) == MethodAttributes.PrivateScope)
			{
				this.call_conv |= CallingConventions.HasThis;
			}
			if (parameterTypes != null)
			{
				for (int i = 0; i < parameterTypes.Length; i++)
				{
					if (parameterTypes[i] == null)
					{
						throw new ArgumentException("Elements of the parameterTypes array cannot be null", "parameterTypes");
					}
				}
				this.parameters = new Type[parameterTypes.Length];
				Array.Copy(parameterTypes, this.parameters, parameterTypes.Length);
			}
			this.type = tb;
			this.table_idx = this.get_next_table_index(this, 6, true);
			((ModuleBuilder)tb.Module).RegisterToken(this, this.GetToken().Token);
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x0008BF10 File Offset: 0x0008A110
		internal MethodBuilder(TypeBuilder tb, string name, MethodAttributes attributes, CallingConventions callingConvention, Type returnType, Type[] returnModReq, Type[] returnModOpt, Type[] parameterTypes, Type[][] paramModReq, Type[][] paramModOpt, string dllName, string entryName, CallingConvention nativeCConv, CharSet nativeCharset)
			: this(tb, name, attributes, callingConvention, returnType, returnModReq, returnModOpt, parameterTypes, paramModReq, paramModOpt)
		{
			this.pi_dll = dllName;
			this.pi_entry = entryName;
			this.native_cc = nativeCConv;
			this.charset = nativeCharset;
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x0600275C RID: 10076 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override bool ContainsGenericParameters
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x0600275D RID: 10077 RVA: 0x0008BF54 File Offset: 0x0008A154
		// (set) Token: 0x0600275E RID: 10078 RVA: 0x0008BF5C File Offset: 0x0008A15C
		public bool InitLocals
		{
			get
			{
				return this.init_locals;
			}
			set
			{
				this.init_locals = value;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x0600275F RID: 10079 RVA: 0x0008BF65 File Offset: 0x0008A165
		internal TypeBuilder TypeBuilder
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06002760 RID: 10080 RVA: 0x0008BF6D File Offset: 0x0008A16D
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				throw this.NotSupported();
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06002761 RID: 10081 RVA: 0x0008BF75 File Offset: 0x0008A175
		internal RuntimeMethodHandle MethodHandleInternal
		{
			get
			{
				return this.mhandle;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06002762 RID: 10082 RVA: 0x0008BF7D File Offset: 0x0008A17D
		public override Type ReturnType
		{
			get
			{
				return this.rtype;
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06002763 RID: 10083 RVA: 0x0008BF65 File Offset: 0x0008A165
		public override Type ReflectedType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06002764 RID: 10084 RVA: 0x0008BF65 File Offset: 0x0008A165
		public override Type DeclaringType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06002765 RID: 10085 RVA: 0x0008BF85 File Offset: 0x0008A185
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06002766 RID: 10086 RVA: 0x0008BF8D File Offset: 0x0008A18D
		public override MethodAttributes Attributes
		{
			get
			{
				return this.attrs;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06002767 RID: 10087 RVA: 0x0000A42E File Offset: 0x0000862E
		public override ICustomAttributeProvider ReturnTypeCustomAttributes
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06002768 RID: 10088 RVA: 0x0008BF95 File Offset: 0x0008A195
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.call_conv;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06002769 RID: 10089 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("Not implemented")]
		public string Signature
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000640 RID: 1600
		// (set) Token: 0x0600276A RID: 10090 RVA: 0x0008BF9D File Offset: 0x0008A19D
		internal bool BestFitMapping
		{
			set
			{
				this.extra_flags = (uint)(((ulong)this.extra_flags & 18446744073709551567UL) | (value ? 16UL : 32UL));
			}
		}

		// Token: 0x17000641 RID: 1601
		// (set) Token: 0x0600276B RID: 10091 RVA: 0x0008BFBC File Offset: 0x0008A1BC
		internal bool ThrowOnUnmappableChar
		{
			set
			{
				this.extra_flags = (uint)(((ulong)this.extra_flags & 18446744073709539327UL) | (value ? 4096UL : 8192UL));
			}
		}

		// Token: 0x17000642 RID: 1602
		// (set) Token: 0x0600276C RID: 10092 RVA: 0x0008BFE4 File Offset: 0x0008A1E4
		internal bool ExactSpelling
		{
			set
			{
				this.extra_flags = (uint)(((ulong)this.extra_flags & 18446744073709551614UL) | (value ? 1UL : 0UL));
			}
		}

		// Token: 0x17000643 RID: 1603
		// (set) Token: 0x0600276D RID: 10093 RVA: 0x0008C001 File Offset: 0x0008A201
		internal bool SetLastError
		{
			set
			{
				this.extra_flags = (uint)(((ulong)this.extra_flags & 18446744073709551551UL) | (value ? 64UL : 0UL));
			}
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x0008C01F File Offset: 0x0008A21F
		public MethodToken GetToken()
		{
			return new MethodToken(100663296 | this.table_idx);
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x00002119 File Offset: 0x00000319
		public override MethodInfo GetBaseDefinition()
		{
			return this;
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x0008C032 File Offset: 0x0008A232
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return this.iattrs;
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x0008C03A File Offset: 0x0008A23A
		public override ParameterInfo[] GetParameters()
		{
			if (!this.type.is_created)
			{
				throw this.NotSupported();
			}
			return this.GetParametersInternal();
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x0008C058 File Offset: 0x0008A258
		internal override ParameterInfo[] GetParametersInternal()
		{
			if (this.parameters == null)
			{
				return null;
			}
			ParameterInfo[] array = new ParameterInfo[this.parameters.Length];
			for (int i = 0; i < this.parameters.Length; i++)
			{
				array[i] = ParameterInfo.New((this.pinfo == null) ? null : this.pinfo[i + 1], this.parameters[i], this, i + 1);
			}
			return array;
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x0008C0BA File Offset: 0x0008A2BA
		internal override int GetParametersCount()
		{
			if (this.parameters == null)
			{
				return 0;
			}
			return this.parameters.Length;
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x0008C0CE File Offset: 0x0008A2CE
		internal override Type GetParameterType(int pos)
		{
			return this.parameters[pos];
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x0008C0D8 File Offset: 0x0008A2D8
		internal MethodBase RuntimeResolve()
		{
			return this.type.RuntimeResolve().GetMethod(this);
		}

		// Token: 0x06002776 RID: 10102 RVA: 0x0008C0EB File Offset: 0x0008A2EB
		public Module GetModule()
		{
			return this.type.Module;
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x0008C0F8 File Offset: 0x0008A2F8
		public void CreateMethodBody(byte[] il, int count)
		{
			if (il != null && (count < 0 || count > il.Length))
			{
				throw new ArgumentOutOfRangeException("Index was out of range.  Must be non-negative and less than the size of the collection.");
			}
			if (this.code != null || this.type.is_created)
			{
				throw new InvalidOperationException("Type definition of the method is complete.");
			}
			if (il == null)
			{
				this.code = null;
				return;
			}
			this.code = new byte[count];
			Array.Copy(il, this.code, count);
		}

		// Token: 0x06002778 RID: 10104 RVA: 0x0008C161 File Offset: 0x0008A361
		public void SetMethodBody(byte[] il, int maxStack, byte[] localSignature, IEnumerable<ExceptionHandler> exceptionHandlers, IEnumerable<int> tokenFixups)
		{
			this.GetILGenerator().Init(il, maxStack, localSignature, exceptionHandlers, tokenFixups);
		}

		// Token: 0x06002779 RID: 10105 RVA: 0x0008BF6D File Offset: 0x0008A16D
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw this.NotSupported();
		}

		// Token: 0x0600277A RID: 10106 RVA: 0x0008BF6D File Offset: 0x0008A16D
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw this.NotSupported();
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x0008C175 File Offset: 0x0008A375
		public override object[] GetCustomAttributes(bool inherit)
		{
			if (this.type.is_created)
			{
				return MonoCustomAttrs.GetCustomAttributes(this, inherit);
			}
			throw this.NotSupported();
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x0008C192 File Offset: 0x0008A392
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			if (this.type.is_created)
			{
				return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
			}
			throw this.NotSupported();
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x0008C1B0 File Offset: 0x0008A3B0
		public ILGenerator GetILGenerator()
		{
			return this.GetILGenerator(64);
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x0008C1BC File Offset: 0x0008A3BC
		public ILGenerator GetILGenerator(int size)
		{
			if ((this.iattrs & MethodImplAttributes.CodeTypeMask) != MethodImplAttributes.IL || (this.iattrs & MethodImplAttributes.ManagedMask) != MethodImplAttributes.IL)
			{
				throw new InvalidOperationException("Method body should not exist.");
			}
			if (this.ilgen != null)
			{
				return this.ilgen;
			}
			this.ilgen = new ILGenerator(this.type.Module, ((ModuleBuilder)this.type.Module).GetTokenGenerator(), size);
			return this.ilgen;
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x0008C22C File Offset: 0x0008A42C
		public ParameterBuilder DefineParameter(int position, ParameterAttributes attributes, string strParamName)
		{
			this.RejectIfCreated();
			if (position < 0 || this.parameters == null || position > this.parameters.Length)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			ParameterBuilder parameterBuilder = new ParameterBuilder(this, position, attributes, strParamName);
			if (this.pinfo == null)
			{
				this.pinfo = new ParameterBuilder[this.parameters.Length + 1];
			}
			this.pinfo[position] = parameterBuilder;
			return parameterBuilder;
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x0008C294 File Offset: 0x0008A494
		internal void check_override()
		{
			if (this.override_methods != null)
			{
				foreach (MethodInfo methodInfo in this.override_methods)
				{
					if (methodInfo.IsVirtual && !base.IsVirtual)
					{
						throw new TypeLoadException(string.Format("Method '{0}' override '{1}' but it is not virtual", this.name, methodInfo));
					}
				}
			}
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x0008C2EC File Offset: 0x0008A4EC
		internal void fixup()
		{
			if ((this.attrs & (MethodAttributes.Abstract | MethodAttributes.PinvokeImpl)) == MethodAttributes.PrivateScope && (this.iattrs & (MethodImplAttributes)4099) == MethodImplAttributes.IL && (this.ilgen == null || this.ilgen.ILOffset == 0) && (this.code == null || this.code.Length == 0))
			{
				throw new InvalidOperationException(string.Format("Method '{0}.{1}' does not have a method body.", this.DeclaringType.FullName, this.Name));
			}
			if (this.ilgen != null)
			{
				this.ilgen.label_fixup(this);
			}
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x0008C370 File Offset: 0x0008A570
		internal void ResolveUserTypes()
		{
			this.rtype = TypeBuilder.ResolveUserType(this.rtype);
			TypeBuilder.ResolveUserTypes(this.parameters);
			TypeBuilder.ResolveUserTypes(this.returnModReq);
			TypeBuilder.ResolveUserTypes(this.returnModOpt);
			if (this.paramModReq != null)
			{
				Type[][] array = this.paramModReq;
				for (int i = 0; i < array.Length; i++)
				{
					TypeBuilder.ResolveUserTypes(array[i]);
				}
			}
			if (this.paramModOpt != null)
			{
				Type[][] array = this.paramModOpt;
				for (int i = 0; i < array.Length; i++)
				{
					TypeBuilder.ResolveUserTypes(array[i]);
				}
			}
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x0008C3F9 File Offset: 0x0008A5F9
		internal void FixupTokens(Dictionary<int, int> token_map, Dictionary<int, MemberInfo> member_map)
		{
			if (this.ilgen != null)
			{
				this.ilgen.FixupTokens(token_map, member_map);
			}
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x0008C410 File Offset: 0x0008A610
		internal void GenerateDebugInfo(ISymbolWriter symbolWriter)
		{
			if (this.ilgen != null && this.ilgen.HasDebugInfo)
			{
				SymbolToken symbolToken = new SymbolToken(this.GetToken().Token);
				symbolWriter.OpenMethod(symbolToken);
				symbolWriter.SetSymAttribute(symbolToken, "__name", Encoding.UTF8.GetBytes(this.Name));
				this.ilgen.GenerateDebugInfo(symbolWriter);
				symbolWriter.CloseMethod();
			}
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x0008C47C File Offset: 0x0008A67C
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			if (customBuilder == null)
			{
				throw new ArgumentNullException("customBuilder");
			}
			string fullName = customBuilder.Ctor.ReflectedType.FullName;
			if (fullName == "System.Runtime.CompilerServices.MethodImplAttribute")
			{
				byte[] data = customBuilder.Data;
				int num = (int)data[2];
				num |= (int)data[3] << 8;
				this.iattrs |= (MethodImplAttributes)num;
				return;
			}
			if (!(fullName == "System.Runtime.InteropServices.DllImportAttribute"))
			{
				if (fullName == "System.Runtime.InteropServices.PreserveSigAttribute")
				{
					this.iattrs |= MethodImplAttributes.PreserveSig;
					return;
				}
				if (fullName == "System.Runtime.CompilerServices.SpecialNameAttribute")
				{
					this.attrs |= MethodAttributes.SpecialName;
					return;
				}
				if (fullName == "System.Security.SuppressUnmanagedCodeSecurityAttribute")
				{
					this.attrs |= MethodAttributes.HasSecurity;
				}
				if (this.cattrs != null)
				{
					CustomAttributeBuilder[] array = new CustomAttributeBuilder[this.cattrs.Length + 1];
					this.cattrs.CopyTo(array, 0);
					array[this.cattrs.Length] = customBuilder;
					this.cattrs = array;
					return;
				}
				this.cattrs = new CustomAttributeBuilder[1];
				this.cattrs[0] = customBuilder;
				return;
			}
			else
			{
				CustomAttributeBuilder.CustomAttributeInfo customAttributeInfo = CustomAttributeBuilder.decode_cattr(customBuilder);
				bool flag = true;
				this.pi_dll = (string)customAttributeInfo.ctorArgs[0];
				if (this.pi_dll == null || this.pi_dll.Length == 0)
				{
					throw new ArgumentException("DllName cannot be empty");
				}
				this.native_cc = global::System.Runtime.InteropServices.CallingConvention.Winapi;
				for (int i = 0; i < customAttributeInfo.namedParamNames.Length; i++)
				{
					string text = customAttributeInfo.namedParamNames[i];
					object obj = customAttributeInfo.namedParamValues[i];
					if (text == "CallingConvention")
					{
						this.native_cc = (CallingConvention)obj;
					}
					else if (text == "CharSet")
					{
						this.charset = (CharSet)obj;
					}
					else if (text == "EntryPoint")
					{
						this.pi_entry = (string)obj;
					}
					else if (text == "ExactSpelling")
					{
						this.ExactSpelling = (bool)obj;
					}
					else if (text == "SetLastError")
					{
						this.SetLastError = (bool)obj;
					}
					else if (text == "PreserveSig")
					{
						flag = (bool)obj;
					}
					else if (text == "BestFitMapping")
					{
						this.BestFitMapping = (bool)obj;
					}
					else if (text == "ThrowOnUnmappableChar")
					{
						this.ThrowOnUnmappableChar = (bool)obj;
					}
				}
				this.attrs |= MethodAttributes.PinvokeImpl;
				if (flag)
				{
					this.iattrs |= MethodImplAttributes.PreserveSig;
				}
				return;
			}
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x0008C72D File Offset: 0x0008A92D
		[ComVisible(true)]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			if (con == null)
			{
				throw new ArgumentNullException("con");
			}
			if (binaryAttribute == null)
			{
				throw new ArgumentNullException("binaryAttribute");
			}
			this.SetCustomAttribute(new CustomAttributeBuilder(con, binaryAttribute));
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x0008C75E File Offset: 0x0008A95E
		public void SetImplementationFlags(MethodImplAttributes attributes)
		{
			this.RejectIfCreated();
			this.iattrs = attributes;
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x0008C770 File Offset: 0x0008A970
		public void AddDeclarativeSecurity(SecurityAction action, PermissionSet pset)
		{
			if (pset == null)
			{
				throw new ArgumentNullException("pset");
			}
			if (action == SecurityAction.RequestMinimum || action == SecurityAction.RequestOptional || action == SecurityAction.RequestRefuse)
			{
				throw new ArgumentOutOfRangeException("Request* values are not permitted", "action");
			}
			this.RejectIfCreated();
			if (this.permissions != null)
			{
				RefEmitPermissionSet[] array = this.permissions;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].action == action)
					{
						throw new InvalidOperationException("Multiple permission sets specified with the same SecurityAction.");
					}
				}
				RefEmitPermissionSet[] array2 = new RefEmitPermissionSet[this.permissions.Length + 1];
				this.permissions.CopyTo(array2, 0);
				this.permissions = array2;
			}
			else
			{
				this.permissions = new RefEmitPermissionSet[1];
			}
			this.permissions[this.permissions.Length - 1] = new RefEmitPermissionSet(action, pset.ToXml().ToString());
			this.attrs |= MethodAttributes.HasSecurity;
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x0008C850 File Offset: 0x0008AA50
		[Obsolete("An alternate API is available: Emit the MarshalAs custom attribute instead.")]
		public void SetMarshal(UnmanagedMarshal unmanagedMarshal)
		{
			this.RejectIfCreated();
			throw new NotImplementedException();
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x0008C850 File Offset: 0x0008AA50
		[MonoTODO]
		public void SetSymCustomAttribute(string name, byte[] data)
		{
			this.RejectIfCreated();
			throw new NotImplementedException();
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x0008C85D File Offset: 0x0008AA5D
		[SecuritySafeCritical]
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"MethodBuilder [",
				this.type.Name,
				"::",
				this.name,
				"]"
			});
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x0008C899 File Offset: 0x0008AA99
		[MonoTODO]
		[SecuritySafeCritical]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x0008C8A2 File Offset: 0x0008AAA2
		public override int GetHashCode()
		{
			return this.name.GetHashCode();
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x0008C8AF File Offset: 0x0008AAAF
		internal override int get_next_table_index(object obj, int table, bool inc)
		{
			return this.type.get_next_table_index(obj, table, inc);
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x0008C8C0 File Offset: 0x0008AAC0
		private void ExtendArray<T>(ref T[] array, T elem)
		{
			if (array == null)
			{
				array = new T[1];
			}
			else
			{
				T[] array2 = new T[array.Length + 1];
				Array.Copy(array, array2, array.Length);
				array = array2;
			}
			array[array.Length - 1] = elem;
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x0008C904 File Offset: 0x0008AB04
		internal void set_override(MethodInfo mdecl)
		{
			this.ExtendArray<MethodInfo>(ref this.override_methods, mdecl);
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x0008C913 File Offset: 0x0008AB13
		private void RejectIfCreated()
		{
			if (this.type.is_created)
			{
				throw new InvalidOperationException("Type definition of the method is complete.");
			}
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x00086082 File Offset: 0x00084282
		private Exception NotSupported()
		{
			return new NotSupportedException("The invoked member is not supported in a dynamic module.");
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x0008C930 File Offset: 0x0008AB30
		public override MethodInfo MakeGenericMethod(params Type[] typeArguments)
		{
			if (!this.IsGenericMethodDefinition)
			{
				throw new InvalidOperationException("Method is not a generic method definition");
			}
			if (typeArguments == null)
			{
				throw new ArgumentNullException("typeArguments");
			}
			if (this.generic_params.Length != typeArguments.Length)
			{
				throw new ArgumentException("Incorrect length", "typeArguments");
			}
			for (int i = 0; i < typeArguments.Length; i++)
			{
				if (typeArguments[i] == null)
				{
					throw new ArgumentNullException("typeArguments");
				}
			}
			return new MethodOnTypeBuilderInst(this, typeArguments);
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06002794 RID: 10132 RVA: 0x0008C9A8 File Offset: 0x0008ABA8
		public override bool IsGenericMethodDefinition
		{
			get
			{
				return this.generic_params != null;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06002795 RID: 10133 RVA: 0x0008C9A8 File Offset: 0x0008ABA8
		public override bool IsGenericMethod
		{
			get
			{
				return this.generic_params != null;
			}
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x0008C9B3 File Offset: 0x0008ABB3
		public override MethodInfo GetGenericMethodDefinition()
		{
			if (!this.IsGenericMethodDefinition)
			{
				throw new InvalidOperationException();
			}
			return this;
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x0008C9C4 File Offset: 0x0008ABC4
		public override Type[] GetGenericArguments()
		{
			if (this.generic_params == null)
			{
				return null;
			}
			Type[] array = new Type[this.generic_params.Length];
			for (int i = 0; i < this.generic_params.Length; i++)
			{
				array[i] = this.generic_params[i];
			}
			return array;
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x0008CA08 File Offset: 0x0008AC08
		public GenericTypeParameterBuilder[] DefineGenericParameters(params string[] names)
		{
			if (names == null)
			{
				throw new ArgumentNullException("names");
			}
			if (names.Length == 0)
			{
				throw new ArgumentException("names");
			}
			this.generic_params = new GenericTypeParameterBuilder[names.Length];
			for (int i = 0; i < names.Length; i++)
			{
				string text = names[i];
				if (text == null)
				{
					throw new ArgumentNullException("names");
				}
				this.generic_params[i] = new GenericTypeParameterBuilder(this.type, this, text, i);
			}
			return this.generic_params;
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x0008CA7C File Offset: 0x0008AC7C
		public void SetReturnType(Type returnType)
		{
			this.rtype = returnType;
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x0008CA88 File Offset: 0x0008AC88
		public void SetParameters(params Type[] parameterTypes)
		{
			if (parameterTypes != null)
			{
				for (int i = 0; i < parameterTypes.Length; i++)
				{
					if (parameterTypes[i] == null)
					{
						throw new ArgumentException("Elements of the parameterTypes array cannot be null", "parameterTypes");
					}
				}
				this.parameters = new Type[parameterTypes.Length];
				Array.Copy(parameterTypes, this.parameters, parameterTypes.Length);
			}
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x0008CADE File Offset: 0x0008ACDE
		public void SetSignature(Type returnType, Type[] returnTypeRequiredCustomModifiers, Type[] returnTypeOptionalCustomModifiers, Type[] parameterTypes, Type[][] parameterTypeRequiredCustomModifiers, Type[][] parameterTypeOptionalCustomModifiers)
		{
			this.SetReturnType(returnType);
			this.SetParameters(parameterTypes);
			this.returnModReq = returnTypeRequiredCustomModifiers;
			this.returnModOpt = returnTypeOptionalCustomModifiers;
			this.paramModReq = parameterTypeRequiredCustomModifiers;
			this.paramModOpt = parameterTypeOptionalCustomModifiers;
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x0600279C RID: 10140 RVA: 0x0008CB0D File Offset: 0x0008AD0D
		public override Module Module
		{
			get
			{
				return this.GetModule();
			}
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x0002126B File Offset: 0x0001F46B
		void _MethodBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060027A1 RID: 10145 RVA: 0x0008CB15 File Offset: 0x0008AD15
		public override ParameterInfo ReturnParameter
		{
			get
			{
				return base.ReturnParameter;
			}
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal MethodBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001465 RID: 5221
		private RuntimeMethodHandle mhandle;

		// Token: 0x04001466 RID: 5222
		private Type rtype;

		// Token: 0x04001467 RID: 5223
		internal Type[] parameters;

		// Token: 0x04001468 RID: 5224
		private MethodAttributes attrs;

		// Token: 0x04001469 RID: 5225
		private MethodImplAttributes iattrs;

		// Token: 0x0400146A RID: 5226
		private string name;

		// Token: 0x0400146B RID: 5227
		private int table_idx;

		// Token: 0x0400146C RID: 5228
		private byte[] code;

		// Token: 0x0400146D RID: 5229
		private ILGenerator ilgen;

		// Token: 0x0400146E RID: 5230
		private TypeBuilder type;

		// Token: 0x0400146F RID: 5231
		internal ParameterBuilder[] pinfo;

		// Token: 0x04001470 RID: 5232
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x04001471 RID: 5233
		private MethodInfo[] override_methods;

		// Token: 0x04001472 RID: 5234
		private string pi_dll;

		// Token: 0x04001473 RID: 5235
		private string pi_entry;

		// Token: 0x04001474 RID: 5236
		private CharSet charset;

		// Token: 0x04001475 RID: 5237
		private uint extra_flags;

		// Token: 0x04001476 RID: 5238
		private CallingConvention native_cc;

		// Token: 0x04001477 RID: 5239
		private CallingConventions call_conv;

		// Token: 0x04001478 RID: 5240
		private bool init_locals;

		// Token: 0x04001479 RID: 5241
		private IntPtr generic_container;

		// Token: 0x0400147A RID: 5242
		internal GenericTypeParameterBuilder[] generic_params;

		// Token: 0x0400147B RID: 5243
		private Type[] returnModReq;

		// Token: 0x0400147C RID: 5244
		private Type[] returnModOpt;

		// Token: 0x0400147D RID: 5245
		private Type[][] paramModReq;

		// Token: 0x0400147E RID: 5246
		private Type[][] paramModOpt;

		// Token: 0x0400147F RID: 5247
		private RefEmitPermissionSet[] permissions;
	}
}
