using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	// Token: 0x0200035D RID: 861
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class GenericTypeParameterBuilder : TypeInfo
	{
		// Token: 0x0600269F RID: 9887 RVA: 0x0008950E File Offset: 0x0008770E
		public void SetBaseTypeConstraint(Type baseTypeConstraint)
		{
			this.base_type = baseTypeConstraint ?? typeof(object);
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x00089525 File Offset: 0x00087725
		[ComVisible(true)]
		public void SetInterfaceConstraints(params Type[] interfaceConstraints)
		{
			this.iface_constraints = interfaceConstraints;
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x0008952E File Offset: 0x0008772E
		public void SetGenericParameterAttributes(GenericParameterAttributes genericParameterAttributes)
		{
			this.attrs = genericParameterAttributes;
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x00089537 File Offset: 0x00087737
		internal GenericTypeParameterBuilder(TypeBuilder tbuilder, MethodBuilder mbuilder, string name, int index)
		{
			this.tbuilder = tbuilder;
			this.mbuilder = mbuilder;
			this.name = name;
			this.index = index;
		}

		// Token: 0x060026A3 RID: 9891 RVA: 0x0008955C File Offset: 0x0008775C
		internal override Type InternalResolve()
		{
			if (this.mbuilder != null)
			{
				return MethodBase.GetMethodFromHandle(this.mbuilder.MethodHandleInternal, this.mbuilder.TypeBuilder.InternalResolve().TypeHandle).GetGenericArguments()[this.index];
			}
			return this.tbuilder.InternalResolve().GetGenericArguments()[this.index];
		}

		// Token: 0x060026A4 RID: 9892 RVA: 0x000895C0 File Offset: 0x000877C0
		internal override Type RuntimeResolve()
		{
			if (this.mbuilder != null)
			{
				return MethodBase.GetMethodFromHandle(this.mbuilder.MethodHandleInternal, this.mbuilder.TypeBuilder.RuntimeResolve().TypeHandle).GetGenericArguments()[this.index];
			}
			return this.tbuilder.RuntimeResolve().GetGenericArguments()[this.index];
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x00089624 File Offset: 0x00087824
		[ComVisible(true)]
		public override bool IsSubclassOf(Type c)
		{
			throw this.not_supported();
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x00003B29 File Offset: 0x00001D29
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return TypeAttributes.Public;
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x00089624 File Offset: 0x00087824
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw this.not_supported();
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x00089624 File Offset: 0x00087824
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x00089624 File Offset: 0x00087824
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x00089624 File Offset: 0x00087824
		public override EventInfo[] GetEvents()
		{
			throw this.not_supported();
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x00089624 File Offset: 0x00087824
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x00089624 File Offset: 0x00087824
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x00089624 File Offset: 0x00087824
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x00089624 File Offset: 0x00087824
		public override Type GetInterface(string name, bool ignoreCase)
		{
			throw this.not_supported();
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x00089624 File Offset: 0x00087824
		public override Type[] GetInterfaces()
		{
			throw this.not_supported();
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x00089624 File Offset: 0x00087824
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x00089624 File Offset: 0x00087824
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x00089624 File Offset: 0x00087824
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x00089624 File Offset: 0x00087824
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw this.not_supported();
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x00089624 File Offset: 0x00087824
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x00089624 File Offset: 0x00087824
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x00089624 File Offset: 0x00087824
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x00089624 File Offset: 0x00087824
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw this.not_supported();
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool HasElementTypeImpl()
		{
			return false;
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x00089624 File Offset: 0x00087824
		public override bool IsAssignableFrom(Type c)
		{
			throw this.not_supported();
		}

		// Token: 0x060026BA RID: 9914 RVA: 0x0004AF8A File Offset: 0x0004918A
		public override bool IsAssignableFrom(TypeInfo typeInfo)
		{
			return !(typeInfo == null) && this.IsAssignableFrom(typeInfo.AsType());
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x00089624 File Offset: 0x00087824
		public override bool IsInstanceOfType(object o)
		{
			throw this.not_supported();
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsCOMObjectImpl()
		{
			return false;
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsPrimitiveImpl()
		{
			return false;
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x0008962C File Offset: 0x0008782C
		protected override bool IsValueTypeImpl()
		{
			return this.base_type != null && this.base_type.IsValueType;
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x00089624 File Offset: 0x00087824
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			throw this.not_supported();
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x00089624 File Offset: 0x00087824
		public override Type GetElementType()
		{
			throw this.not_supported();
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x060026C4 RID: 9924 RVA: 0x00002119 File Offset: 0x00000319
		public override Type UnderlyingSystemType
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x00089649 File Offset: 0x00087849
		public override Assembly Assembly
		{
			get
			{
				return this.tbuilder.Assembly;
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060026C6 RID: 9926 RVA: 0x0000A42E File Offset: 0x0000862E
		public override string AssemblyQualifiedName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060026C7 RID: 9927 RVA: 0x00089656 File Offset: 0x00087856
		public override Type BaseType
		{
			get
			{
				return this.base_type;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x060026C8 RID: 9928 RVA: 0x0000A42E File Offset: 0x0000862E
		public override string FullName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x060026C9 RID: 9929 RVA: 0x00089624 File Offset: 0x00087824
		public override Guid GUID
		{
			get
			{
				throw this.not_supported();
			}
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x00089624 File Offset: 0x00087824
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x00089624 File Offset: 0x00087824
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw this.not_supported();
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x00089624 File Offset: 0x00087824
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x00089624 File Offset: 0x00087824
		[ComVisible(true)]
		public override InterfaceMapping GetInterfaceMap(Type interfaceType)
		{
			throw this.not_supported();
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060026CE RID: 9934 RVA: 0x0008965E File Offset: 0x0008785E
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x060026CF RID: 9935 RVA: 0x0000A42E File Offset: 0x0000862E
		public override string Namespace
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x00089666 File Offset: 0x00087866
		public override Module Module
		{
			get
			{
				return this.tbuilder.Module;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060026D1 RID: 9937 RVA: 0x00089673 File Offset: 0x00087873
		public override Type DeclaringType
		{
			get
			{
				if (!(this.mbuilder != null))
				{
					return this.tbuilder;
				}
				return this.mbuilder.DeclaringType;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060026D2 RID: 9938 RVA: 0x0004BEB9 File Offset: 0x0004A0B9
		public override Type ReflectedType
		{
			get
			{
				return this.DeclaringType;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060026D3 RID: 9939 RVA: 0x00089624 File Offset: 0x00087824
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw this.not_supported();
			}
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x0007ED46 File Offset: 0x0007CF46
		public override Type[] GetGenericArguments()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x0007ED46 File Offset: 0x0007CF46
		public override Type GetGenericTypeDefinition()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x00003B29 File Offset: 0x00001D29
		public override bool ContainsGenericParameters
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060026D7 RID: 9943 RVA: 0x00003B29 File Offset: 0x00001D29
		public override bool IsGenericParameter
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060026D8 RID: 9944 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override bool IsGenericType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060026D9 RID: 9945 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override bool IsGenericTypeDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x00014B5A File Offset: 0x00012D5A
		public override GenericParameterAttributes GenericParameterAttributes
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060026DB RID: 9947 RVA: 0x00089695 File Offset: 0x00087895
		public override int GenericParameterPosition
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x0007ED46 File Offset: 0x0007CF46
		public override Type[] GetGenericParameterConstraints()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x060026DD RID: 9949 RVA: 0x0008969D File Offset: 0x0008789D
		public override MethodBase DeclaringMethod
		{
			get
			{
				return this.mbuilder;
			}
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x000896A8 File Offset: 0x000878A8
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			if (customBuilder == null)
			{
				throw new ArgumentNullException("customBuilder");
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

		// Token: 0x060026DF RID: 9951 RVA: 0x00089710 File Offset: 0x00087910
		[MonoTODO("unverified implementation")]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			this.SetCustomAttribute(new CustomAttributeBuilder(con, binaryAttribute));
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x0008971F File Offset: 0x0008791F
		private Exception not_supported()
		{
			return new NotSupportedException();
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x0008965E File Offset: 0x0008785E
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x00089726 File Offset: 0x00087926
		[MonoTODO]
		public override bool Equals(object o)
		{
			return base.Equals(o);
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x0008972F File Offset: 0x0008792F
		[MonoTODO]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x00084BE1 File Offset: 0x00082DE1
		public override Type MakeArrayType()
		{
			return new ArrayType(this, 0);
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x00084BEA File Offset: 0x00082DEA
		public override Type MakeArrayType(int rank)
		{
			if (rank < 1)
			{
				throw new IndexOutOfRangeException();
			}
			return new ArrayType(this, rank);
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x00084BFD File Offset: 0x00082DFD
		public override Type MakeByRefType()
		{
			return new ByRefType(this);
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x00089737 File Offset: 0x00087937
		public override Type MakeGenericType(params Type[] typeArguments)
		{
			throw new InvalidOperationException(Environment.GetResourceString("{0} is not a GenericTypeDefinition. MakeGenericType may only be called on a type for which Type.IsGenericTypeDefinition is true."));
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x00084C05 File Offset: 0x00082E05
		public override Type MakePointerType()
		{
			return new PointerType(this);
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal override bool IsUserType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060026EA RID: 9962 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal GenericTypeParameterBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001425 RID: 5157
		private TypeBuilder tbuilder;

		// Token: 0x04001426 RID: 5158
		private MethodBuilder mbuilder;

		// Token: 0x04001427 RID: 5159
		private string name;

		// Token: 0x04001428 RID: 5160
		private int index;

		// Token: 0x04001429 RID: 5161
		private Type base_type;

		// Token: 0x0400142A RID: 5162
		private Type[] iface_constraints;

		// Token: 0x0400142B RID: 5163
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x0400142C RID: 5164
		private GenericParameterAttributes attrs;
	}
}
