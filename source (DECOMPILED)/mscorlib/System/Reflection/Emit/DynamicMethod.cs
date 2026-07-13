using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Reflection.Emit
{
	// Token: 0x02000352 RID: 850
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class DynamicMethod : MethodInfo
	{
		// Token: 0x060025CF RID: 9679 RVA: 0x000881B3 File Offset: 0x000863B3
		public DynamicMethod(string name, Type returnType, Type[] parameterTypes, Module m)
			: this(name, returnType, parameterTypes, m, false)
		{
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x000881C1 File Offset: 0x000863C1
		public DynamicMethod(string name, Type returnType, Type[] parameterTypes, Type owner)
			: this(name, returnType, parameterTypes, owner, false)
		{
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x000881CF File Offset: 0x000863CF
		public DynamicMethod(string name, Type returnType, Type[] parameterTypes, Module m, bool skipVisibility)
			: this(name, MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Static, CallingConventions.Standard, returnType, parameterTypes, m, skipVisibility)
		{
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x000881E1 File Offset: 0x000863E1
		public DynamicMethod(string name, Type returnType, Type[] parameterTypes, Type owner, bool skipVisibility)
			: this(name, MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Static, CallingConventions.Standard, returnType, parameterTypes, owner, skipVisibility)
		{
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x000881F4 File Offset: 0x000863F4
		public DynamicMethod(string name, MethodAttributes attributes, CallingConventions callingConvention, Type returnType, Type[] parameterTypes, Type owner, bool skipVisibility)
			: this(name, attributes, callingConvention, returnType, parameterTypes, owner, owner.Module, skipVisibility, false)
		{
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x0008821C File Offset: 0x0008641C
		public DynamicMethod(string name, MethodAttributes attributes, CallingConventions callingConvention, Type returnType, Type[] parameterTypes, Module m, bool skipVisibility)
			: this(name, attributes, callingConvention, returnType, parameterTypes, null, m, skipVisibility, false)
		{
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x0008823C File Offset: 0x0008643C
		public DynamicMethod(string name, Type returnType, Type[] parameterTypes)
			: this(name, returnType, parameterTypes, false)
		{
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x00088248 File Offset: 0x00086448
		[MonoTODO("Visibility is not restricted")]
		public DynamicMethod(string name, Type returnType, Type[] parameterTypes, bool restrictedSkipVisibility)
			: this(name, MethodAttributes.FamANDAssem | MethodAttributes.Family | MethodAttributes.Static, CallingConventions.Standard, returnType, parameterTypes, null, null, restrictedSkipVisibility, true)
		{
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x00088268 File Offset: 0x00086468
		private DynamicMethod(string name, MethodAttributes attributes, CallingConventions callingConvention, Type returnType, Type[] parameterTypes, Type owner, Module m, bool skipVisibility, bool anonHosted)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (returnType == null)
			{
				returnType = typeof(void);
			}
			if (m == null && !anonHosted)
			{
				throw new ArgumentNullException("m");
			}
			if (returnType.IsByRef)
			{
				throw new ArgumentException("Return type can't be a byref type", "returnType");
			}
			if (parameterTypes != null)
			{
				for (int i = 0; i < parameterTypes.Length; i++)
				{
					if (parameterTypes[i] == null)
					{
						throw new ArgumentException("Parameter " + i + " is null", "parameterTypes");
					}
				}
			}
			if (owner != null && (owner.IsArray || owner.IsInterface))
			{
				throw new ArgumentException("Owner can't be an array or an interface.");
			}
			if (m == null)
			{
				m = DynamicMethod.AnonHostModuleHolder.AnonHostModule;
			}
			this.name = name;
			this.attributes = attributes | MethodAttributes.Static;
			this.callingConvention = callingConvention;
			this.returnType = returnType;
			this.parameters = parameterTypes;
			this.owner = owner;
			this.module = m;
			this.skipVisibility = skipVisibility;
		}

		// Token: 0x060025D8 RID: 9688
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void create_dynamic_method(DynamicMethod m);

		// Token: 0x060025D9 RID: 9689 RVA: 0x00088390 File Offset: 0x00086590
		private void CreateDynMethod()
		{
			if (this.mhandle.Value == IntPtr.Zero)
			{
				if (this.ilgen == null || this.ilgen.ILOffset == 0)
				{
					throw new InvalidOperationException("Method '" + this.name + "' does not have a method body.");
				}
				this.ilgen.label_fixup(this);
				try
				{
					this.creating = true;
					if (this.refs != null)
					{
						for (int i = 0; i < this.refs.Length; i++)
						{
							if (this.refs[i] is DynamicMethod)
							{
								DynamicMethod dynamicMethod = (DynamicMethod)this.refs[i];
								if (!dynamicMethod.creating)
								{
									dynamicMethod.CreateDynMethod();
								}
							}
						}
					}
				}
				finally
				{
					this.creating = false;
				}
				DynamicMethod.create_dynamic_method(this);
			}
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x00088460 File Offset: 0x00086660
		[ComVisible(true)]
		public sealed override Delegate CreateDelegate(Type delegateType)
		{
			if (delegateType == null)
			{
				throw new ArgumentNullException("delegateType");
			}
			if (this.deleg != null)
			{
				return this.deleg;
			}
			this.CreateDynMethod();
			this.deleg = Delegate.CreateDelegate(delegateType, null, this);
			return this.deleg;
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x0008849F File Offset: 0x0008669F
		[ComVisible(true)]
		public sealed override Delegate CreateDelegate(Type delegateType, object target)
		{
			if (delegateType == null)
			{
				throw new ArgumentNullException("delegateType");
			}
			this.CreateDynMethod();
			return Delegate.CreateDelegate(delegateType, target, this);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x000884C4 File Offset: 0x000866C4
		public ParameterBuilder DefineParameter(int position, ParameterAttributes attributes, string parameterName)
		{
			if (position < 0 || position > this.parameters.Length)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			this.RejectIfCreated();
			ParameterBuilder parameterBuilder = new ParameterBuilder(this, position, attributes, parameterName);
			if (this.pinfo == null)
			{
				this.pinfo = new ParameterBuilder[this.parameters.Length + 1];
			}
			this.pinfo[position] = parameterBuilder;
			return parameterBuilder;
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x00002119 File Offset: 0x00000319
		public override MethodInfo GetBaseDefinition()
		{
			return this;
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x00088522 File Offset: 0x00086722
		public override object[] GetCustomAttributes(bool inherit)
		{
			return new object[]
			{
				new MethodImplAttribute(this.GetMethodImplementationFlags())
			};
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x00088538 File Offset: 0x00086738
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			if (attributeType.IsAssignableFrom(typeof(MethodImplAttribute)))
			{
				return new object[]
				{
					new MethodImplAttribute(this.GetMethodImplementationFlags())
				};
			}
			return EmptyArray<object>.Value;
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x00088585 File Offset: 0x00086785
		public DynamicILInfo GetDynamicILInfo()
		{
			if (this.il_info == null)
			{
				this.il_info = new DynamicILInfo(this);
			}
			return this.il_info;
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x000885A1 File Offset: 0x000867A1
		public ILGenerator GetILGenerator()
		{
			return this.GetILGenerator(64);
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x000885AC File Offset: 0x000867AC
		public ILGenerator GetILGenerator(int streamSize)
		{
			if ((this.GetMethodImplementationFlags() & MethodImplAttributes.CodeTypeMask) != MethodImplAttributes.IL || (this.GetMethodImplementationFlags() & MethodImplAttributes.ManagedMask) != MethodImplAttributes.IL)
			{
				throw new InvalidOperationException("Method body should not exist.");
			}
			if (this.ilgen != null)
			{
				return this.ilgen;
			}
			this.ilgen = new ILGenerator(this.Module, new DynamicMethodTokenGenerator(this), streamSize);
			return this.ilgen;
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x00058EC1 File Offset: 0x000570C1
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return MethodImplAttributes.NoInlining;
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x0007FAD2 File Offset: 0x0007DCD2
		public override ParameterInfo[] GetParameters()
		{
			return this.GetParametersInternal();
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x00088608 File Offset: 0x00086808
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

		// Token: 0x060025E6 RID: 9702 RVA: 0x0008866E File Offset: 0x0008686E
		internal override int GetParametersCount()
		{
			if (this.parameters != null)
			{
				return this.parameters.Length;
			}
			return 0;
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x00088682 File Offset: 0x00086882
		internal override Type GetParameterType(int pos)
		{
			return this.parameters[pos];
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x0008868C File Offset: 0x0008688C
		[SecuritySafeCritical]
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			object obj2;
			try
			{
				this.CreateDynMethod();
				if (this.method == null)
				{
					this.method = new MonoMethod(this.mhandle);
				}
				obj2 = this.method.Invoke(obj, parameters);
			}
			catch (MethodAccessException ex)
			{
				throw new TargetInvocationException("Method cannot be invoked.", ex);
			}
			return obj2;
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x000886F0 File Offset: 0x000868F0
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			return attributeType.IsAssignableFrom(typeof(MethodImplAttribute));
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x0008871C File Offset: 0x0008691C
		public override string ToString()
		{
			string text = string.Empty;
			ParameterInfo[] parametersInternal = this.GetParametersInternal();
			for (int i = 0; i < parametersInternal.Length; i++)
			{
				if (i > 0)
				{
					text += ", ";
				}
				text += parametersInternal[i].ParameterType.Name;
			}
			return string.Concat(new string[]
			{
				this.ReturnType.Name,
				" ",
				this.Name,
				"(",
				text,
				")"
			});
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060025EB RID: 9707 RVA: 0x000887A6 File Offset: 0x000869A6
		public override MethodAttributes Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060025EC RID: 9708 RVA: 0x000887AE File Offset: 0x000869AE
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.callingConvention;
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x060025ED RID: 9709 RVA: 0x0000A42E File Offset: 0x0000862E
		public override Type DeclaringType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x060025EE RID: 9710 RVA: 0x000887B6 File Offset: 0x000869B6
		// (set) Token: 0x060025EF RID: 9711 RVA: 0x000887BE File Offset: 0x000869BE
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

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060025F0 RID: 9712 RVA: 0x000887C7 File Offset: 0x000869C7
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				return this.mhandle;
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060025F1 RID: 9713 RVA: 0x000887CF File Offset: 0x000869CF
		public override Module Module
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x000887D7 File Offset: 0x000869D7
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x060025F3 RID: 9715 RVA: 0x0000A42E File Offset: 0x0000862E
		public override Type ReflectedType
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x060025F4 RID: 9716 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("Not implemented")]
		public override ParameterInfo ReturnParameter
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060025F5 RID: 9717 RVA: 0x000887DF File Offset: 0x000869DF
		public override Type ReturnType
		{
			get
			{
				return this.returnType;
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060025F6 RID: 9718 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("Not implemented")]
		public override ICustomAttributeProvider ReturnTypeCustomAttributes
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x000887E7 File Offset: 0x000869E7
		private void RejectIfCreated()
		{
			if (this.mhandle.Value != IntPtr.Zero)
			{
				throw new InvalidOperationException("Type definition of the method is complete.");
			}
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x0008880C File Offset: 0x00086A0C
		internal int AddRef(object reference)
		{
			if (this.refs == null)
			{
				this.refs = new object[4];
			}
			if (this.nrefs >= this.refs.Length - 1)
			{
				object[] array = new object[this.refs.Length * 2];
				Array.Copy(this.refs, array, this.refs.Length);
				this.refs = array;
			}
			this.refs[this.nrefs] = reference;
			this.refs[this.nrefs + 1] = null;
			this.nrefs += 2;
			return this.nrefs - 1;
		}

		// Token: 0x040013E3 RID: 5091
		private RuntimeMethodHandle mhandle;

		// Token: 0x040013E4 RID: 5092
		private string name;

		// Token: 0x040013E5 RID: 5093
		private Type returnType;

		// Token: 0x040013E6 RID: 5094
		private Type[] parameters;

		// Token: 0x040013E7 RID: 5095
		private MethodAttributes attributes;

		// Token: 0x040013E8 RID: 5096
		private CallingConventions callingConvention;

		// Token: 0x040013E9 RID: 5097
		private Module module;

		// Token: 0x040013EA RID: 5098
		private bool skipVisibility;

		// Token: 0x040013EB RID: 5099
		private bool init_locals = true;

		// Token: 0x040013EC RID: 5100
		private ILGenerator ilgen;

		// Token: 0x040013ED RID: 5101
		private int nrefs;

		// Token: 0x040013EE RID: 5102
		private object[] refs;

		// Token: 0x040013EF RID: 5103
		private IntPtr referenced_by;

		// Token: 0x040013F0 RID: 5104
		private Type owner;

		// Token: 0x040013F1 RID: 5105
		private Delegate deleg;

		// Token: 0x040013F2 RID: 5106
		private MonoMethod method;

		// Token: 0x040013F3 RID: 5107
		private ParameterBuilder[] pinfo;

		// Token: 0x040013F4 RID: 5108
		internal bool creating;

		// Token: 0x040013F5 RID: 5109
		private DynamicILInfo il_info;

		// Token: 0x02000353 RID: 851
		private class AnonHostModuleHolder
		{
			// Token: 0x060025F9 RID: 9721 RVA: 0x000888A0 File Offset: 0x00086AA0
			static AnonHostModuleHolder()
			{
				AssemblyName assemblyName = new AssemblyName();
				assemblyName.Name = "Anonymously Hosted DynamicMethods Assembly";
				DynamicMethod.AnonHostModuleHolder.anon_host_module = AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run).GetManifestModule();
			}

			// Token: 0x170005EC RID: 1516
			// (get) Token: 0x060025FA RID: 9722 RVA: 0x000888D4 File Offset: 0x00086AD4
			public static Module AnonHostModule
			{
				get
				{
					return DynamicMethod.AnonHostModuleHolder.anon_host_module;
				}
			}

			// Token: 0x040013F6 RID: 5110
			public static Module anon_host_module;
		}
	}
}
