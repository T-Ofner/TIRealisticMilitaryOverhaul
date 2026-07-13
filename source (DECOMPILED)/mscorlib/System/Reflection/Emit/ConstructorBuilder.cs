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
	// Token: 0x0200034A RID: 842
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_ConstructorBuilder))]
	[ClassInterface(ClassInterfaceType.None)]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class ConstructorBuilder : ConstructorInfo, _ConstructorBuilder
	{
		// Token: 0x06002548 RID: 9544 RVA: 0x0008657C File Offset: 0x0008477C
		internal ConstructorBuilder(TypeBuilder tb, MethodAttributes attributes, CallingConventions callingConvention, Type[] parameterTypes, Type[][] paramModReq, Type[][] paramModOpt)
		{
			this.init_locals = true;
			base..ctor();
			this.attrs = attributes | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName;
			this.call_conv = callingConvention;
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
			this.paramModReq = paramModReq;
			this.paramModOpt = paramModOpt;
			this.table_idx = this.get_next_table_index(this, 6, true);
			((ModuleBuilder)tb.Module).RegisterToken(this, this.GetToken().Token);
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x00086644 File Offset: 0x00084844
		[MonoTODO]
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.call_conv;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x0600254A RID: 9546 RVA: 0x0008664C File Offset: 0x0008484C
		// (set) Token: 0x0600254B RID: 9547 RVA: 0x00086654 File Offset: 0x00084854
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

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x0008665D File Offset: 0x0008485D
		internal TypeBuilder TypeBuilder
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x00086665 File Offset: 0x00084865
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return this.iattrs;
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x0008666D File Offset: 0x0008486D
		public override ParameterInfo[] GetParameters()
		{
			if (!this.type.is_created)
			{
				throw this.not_created();
			}
			return this.GetParametersInternal();
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x0008668C File Offset: 0x0008488C
		internal override ParameterInfo[] GetParametersInternal()
		{
			if (this.parameters == null)
			{
				return EmptyArray<ParameterInfo>.Value;
			}
			ParameterInfo[] array = new ParameterInfo[this.parameters.Length];
			for (int i = 0; i < this.parameters.Length; i++)
			{
				array[i] = ParameterInfo.New((this.pinfo == null) ? null : this.pinfo[i + 1], this.parameters[i], this, i + 1);
			}
			return array;
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x000866F2 File Offset: 0x000848F2
		internal override int GetParametersCount()
		{
			if (this.parameters == null)
			{
				return 0;
			}
			return this.parameters.Length;
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x00086706 File Offset: 0x00084906
		internal override Type GetParameterType(int pos)
		{
			return this.parameters[pos];
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x00086710 File Offset: 0x00084910
		internal MethodBase RuntimeResolve()
		{
			return this.type.RuntimeResolve().GetConstructor(this);
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x00086723 File Offset: 0x00084923
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw this.not_supported();
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x00086723 File Offset: 0x00084923
		public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw this.not_supported();
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06002555 RID: 9557 RVA: 0x00086723 File Offset: 0x00084923
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				throw this.not_supported();
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06002556 RID: 9558 RVA: 0x0008672B File Offset: 0x0008492B
		public override MethodAttributes Attributes
		{
			get
			{
				return this.attrs;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06002557 RID: 9559 RVA: 0x0008665D File Offset: 0x0008485D
		public override Type ReflectedType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x0008665D File Offset: 0x0008485D
		public override Type DeclaringType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06002559 RID: 9561 RVA: 0x0000A42E File Offset: 0x0000862E
		[Obsolete]
		public Type ReturnType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x00086733 File Offset: 0x00084933
		public override string Name
		{
			get
			{
				if ((this.attrs & MethodAttributes.Static) == MethodAttributes.PrivateScope)
				{
					return ConstructorInfo.ConstructorName;
				}
				return ConstructorInfo.TypeConstructorName;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x0600255B RID: 9563 RVA: 0x0008674B File Offset: 0x0008494B
		public string Signature
		{
			get
			{
				return "constructor signature";
			}
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x00086754 File Offset: 0x00084954
		public void AddDeclarativeSecurity(SecurityAction action, PermissionSet pset)
		{
			if (pset == null)
			{
				throw new ArgumentNullException("pset");
			}
			if (action == SecurityAction.RequestMinimum || action == SecurityAction.RequestOptional || action == SecurityAction.RequestRefuse)
			{
				throw new ArgumentOutOfRangeException("action", "Request* values are not permitted");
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

		// Token: 0x0600255D RID: 9565 RVA: 0x00086834 File Offset: 0x00084A34
		public ParameterBuilder DefineParameter(int iSequence, ParameterAttributes attributes, string strParamName)
		{
			if (iSequence < 0 || iSequence > this.GetParametersCount())
			{
				throw new ArgumentOutOfRangeException("iSequence");
			}
			if (this.type.is_created)
			{
				throw this.not_after_created();
			}
			ParameterBuilder parameterBuilder = new ParameterBuilder(this, iSequence, attributes, strParamName);
			if (this.pinfo == null)
			{
				this.pinfo = new ParameterBuilder[this.parameters.Length + 1];
			}
			this.pinfo[iSequence] = parameterBuilder;
			return parameterBuilder;
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x00086723 File Offset: 0x00084923
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x00086723 File Offset: 0x00084923
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw this.not_supported();
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x00086723 File Offset: 0x00084923
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x0008689E File Offset: 0x00084A9E
		public ILGenerator GetILGenerator()
		{
			return this.GetILGenerator(64);
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x000868A8 File Offset: 0x00084AA8
		public ILGenerator GetILGenerator(int streamSize)
		{
			if (this.ilgen != null)
			{
				return this.ilgen;
			}
			this.ilgen = new ILGenerator(this.type.Module, ((ModuleBuilder)this.type.Module).GetTokenGenerator(), streamSize);
			return this.ilgen;
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000868F6 File Offset: 0x00084AF6
		public void SetMethodBody(byte[] il, int maxStack, byte[] localSignature, IEnumerable<ExceptionHandler> exceptionHandlers, IEnumerable<int> tokenFixups)
		{
			this.GetILGenerator().Init(il, maxStack, localSignature, exceptionHandlers, tokenFixups);
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x0008690C File Offset: 0x00084B0C
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			if (customBuilder == null)
			{
				throw new ArgumentNullException("customBuilder");
			}
			if (customBuilder.Ctor.ReflectedType.FullName == "System.Runtime.CompilerServices.MethodImplAttribute")
			{
				byte[] data = customBuilder.Data;
				int num = (int)data[2];
				num |= (int)data[3] << 8;
				this.SetImplementationFlags((MethodImplAttributes)num);
				return;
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
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x000869AB File Offset: 0x00084BAB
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

		// Token: 0x06002566 RID: 9574 RVA: 0x000869DC File Offset: 0x00084BDC
		public void SetImplementationFlags(MethodImplAttributes attributes)
		{
			if (this.type.is_created)
			{
				throw this.not_after_created();
			}
			this.iattrs = attributes;
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x000869F9 File Offset: 0x00084BF9
		public Module GetModule()
		{
			return this.type.Module;
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x00086A06 File Offset: 0x00084C06
		public MethodToken GetToken()
		{
			return new MethodToken(100663296 | this.table_idx);
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x00086A19 File Offset: 0x00084C19
		[MonoTODO]
		public void SetSymCustomAttribute(string name, byte[] data)
		{
			if (this.type.is_created)
			{
				throw this.not_after_created();
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x0600256A RID: 9578 RVA: 0x00086A2F File Offset: 0x00084C2F
		public override Module Module
		{
			get
			{
				return this.GetModule();
			}
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x00086A37 File Offset: 0x00084C37
		public override string ToString()
		{
			return "ConstructorBuilder ['" + this.type.Name + "']";
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x00086A54 File Offset: 0x00084C54
		internal void fixup()
		{
			if ((this.attrs & (MethodAttributes.Abstract | MethodAttributes.PinvokeImpl)) == MethodAttributes.PrivateScope && (this.iattrs & (MethodImplAttributes)4099) == MethodImplAttributes.IL && (this.ilgen == null || this.ilgen.ILOffset == 0))
			{
				throw new InvalidOperationException("Method '" + this.Name + "' does not have a method body.");
			}
			if (this.ilgen != null)
			{
				this.ilgen.label_fixup(this);
			}
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x00086AC4 File Offset: 0x00084CC4
		internal void ResolveUserTypes()
		{
			TypeBuilder.ResolveUserTypes(this.parameters);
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

		// Token: 0x0600256E RID: 9582 RVA: 0x00086B26 File Offset: 0x00084D26
		internal void FixupTokens(Dictionary<int, int> token_map, Dictionary<int, MemberInfo> member_map)
		{
			if (this.ilgen != null)
			{
				this.ilgen.FixupTokens(token_map, member_map);
			}
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x00086B40 File Offset: 0x00084D40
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

		// Token: 0x06002570 RID: 9584 RVA: 0x00086BAC File Offset: 0x00084DAC
		internal override int get_next_table_index(object obj, int table, bool inc)
		{
			return this.type.get_next_table_index(obj, table, inc);
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x00086BBC File Offset: 0x00084DBC
		private void RejectIfCreated()
		{
			if (this.type.is_created)
			{
				throw new InvalidOperationException("Type definition of the method is complete.");
			}
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x00086082 File Offset: 0x00084282
		private Exception not_supported()
		{
			return new NotSupportedException("The invoked member is not supported in a dynamic module.");
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x00086BD6 File Offset: 0x00084DD6
		private Exception not_after_created()
		{
			return new InvalidOperationException("Unable to change after type has been created.");
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x00086BE2 File Offset: 0x00084DE2
		private Exception not_created()
		{
			return new NotSupportedException("The type is not yet created.");
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ConstructorBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ConstructorBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ConstructorBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x0002126B File Offset: 0x0001F46B
		void _ConstructorBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal ConstructorBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040013C6 RID: 5062
		private RuntimeMethodHandle mhandle;

		// Token: 0x040013C7 RID: 5063
		private ILGenerator ilgen;

		// Token: 0x040013C8 RID: 5064
		internal Type[] parameters;

		// Token: 0x040013C9 RID: 5065
		private MethodAttributes attrs;

		// Token: 0x040013CA RID: 5066
		private MethodImplAttributes iattrs;

		// Token: 0x040013CB RID: 5067
		private int table_idx;

		// Token: 0x040013CC RID: 5068
		private CallingConventions call_conv;

		// Token: 0x040013CD RID: 5069
		private TypeBuilder type;

		// Token: 0x040013CE RID: 5070
		internal ParameterBuilder[] pinfo;

		// Token: 0x040013CF RID: 5071
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x040013D0 RID: 5072
		private bool init_locals;

		// Token: 0x040013D1 RID: 5073
		private Type[][] paramModReq;

		// Token: 0x040013D2 RID: 5074
		private Type[][] paramModOpt;

		// Token: 0x040013D3 RID: 5075
		private RefEmitPermissionSet[] permissions;
	}
}
