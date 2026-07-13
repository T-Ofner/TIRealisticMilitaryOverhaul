using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	// Token: 0x02000355 RID: 853
	[ComVisible(true)]
	[ComDefaultInterface(typeof(_EnumBuilder))]
	[ClassInterface(ClassInterfaceType.None)]
	public sealed class EnumBuilder : TypeInfo, _EnumBuilder
	{
		// Token: 0x06002601 RID: 9729 RVA: 0x000888F8 File Offset: 0x00086AF8
		internal EnumBuilder(ModuleBuilder mb, string name, TypeAttributes visibility, Type underlyingType)
		{
			this._tb = new TypeBuilder(mb, name, visibility | TypeAttributes.Sealed, typeof(Enum), null, PackingSize.Unspecified, 0, null);
			this._underlyingType = underlyingType;
			this._underlyingField = this._tb.DefineField("value__", underlyingType, FieldAttributes.Private | FieldAttributes.SpecialName | FieldAttributes.RTSpecialName);
			this.setup_enum_type(this._tb);
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x0008895E File Offset: 0x00086B5E
		internal TypeBuilder GetTypeBuilder()
		{
			return this._tb;
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x00088966 File Offset: 0x00086B66
		internal override Type InternalResolve()
		{
			return this._tb.InternalResolve();
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x00088973 File Offset: 0x00086B73
		internal override Type RuntimeResolve()
		{
			return this._tb.RuntimeResolve();
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06002605 RID: 9733 RVA: 0x00088980 File Offset: 0x00086B80
		public override Assembly Assembly
		{
			get
			{
				return this._tb.Assembly;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x0008898D File Offset: 0x00086B8D
		public override string AssemblyQualifiedName
		{
			get
			{
				return this._tb.AssemblyQualifiedName;
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06002607 RID: 9735 RVA: 0x0008899A File Offset: 0x00086B9A
		public override Type BaseType
		{
			get
			{
				return this._tb.BaseType;
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x000889A7 File Offset: 0x00086BA7
		public override Type DeclaringType
		{
			get
			{
				return this._tb.DeclaringType;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06002609 RID: 9737 RVA: 0x000889B4 File Offset: 0x00086BB4
		public override string FullName
		{
			get
			{
				return this._tb.FullName;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x000889C1 File Offset: 0x00086BC1
		public override Guid GUID
		{
			get
			{
				return this._tb.GUID;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x0600260B RID: 9739 RVA: 0x000889CE File Offset: 0x00086BCE
		public override Module Module
		{
			get
			{
				return this._tb.Module;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x0600260C RID: 9740 RVA: 0x000889DB File Offset: 0x00086BDB
		public override string Name
		{
			get
			{
				return this._tb.Name;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x0600260D RID: 9741 RVA: 0x000889E8 File Offset: 0x00086BE8
		public override string Namespace
		{
			get
			{
				return this._tb.Namespace;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x0600260E RID: 9742 RVA: 0x000889F5 File Offset: 0x00086BF5
		public override Type ReflectedType
		{
			get
			{
				return this._tb.ReflectedType;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x0600260F RID: 9743 RVA: 0x00088A02 File Offset: 0x00086C02
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				return this._tb.TypeHandle;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06002610 RID: 9744 RVA: 0x00088A0F File Offset: 0x00086C0F
		public TypeToken TypeToken
		{
			get
			{
				return this._tb.TypeToken;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06002611 RID: 9745 RVA: 0x00088A1C File Offset: 0x00086C1C
		public FieldBuilder UnderlyingField
		{
			get
			{
				return this._underlyingField;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06002612 RID: 9746 RVA: 0x00088A24 File Offset: 0x00086C24
		public override Type UnderlyingSystemType
		{
			get
			{
				return this._underlyingType;
			}
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x00088A2C File Offset: 0x00086C2C
		public Type CreateType()
		{
			return this._tb.CreateType();
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x00088A39 File Offset: 0x00086C39
		public TypeInfo CreateTypeInfo()
		{
			return this._tb.CreateTypeInfo();
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x00088A24 File Offset: 0x00086C24
		public override Type GetEnumUnderlyingType()
		{
			return this._underlyingType;
		}

		// Token: 0x06002616 RID: 9750
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern void setup_enum_type(Type t);

		// Token: 0x06002617 RID: 9751 RVA: 0x00088A48 File Offset: 0x00086C48
		public FieldBuilder DefineLiteral(string literalName, object literalValue)
		{
			FieldBuilder fieldBuilder = this._tb.DefineField(literalName, this, FieldAttributes.FamANDAssem | FieldAttributes.Family | FieldAttributes.Static | FieldAttributes.Literal);
			fieldBuilder.SetConstant(literalValue);
			return fieldBuilder;
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x00088A6D File Offset: 0x00086C6D
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return this._tb.attrs;
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x00088A7A File Offset: 0x00086C7A
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return this._tb.GetConstructor(bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x00088A8E File Offset: 0x00086C8E
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return this._tb.GetConstructors(bindingAttr);
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x00088A9C File Offset: 0x00086C9C
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this._tb.GetCustomAttributes(inherit);
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x00088AAA File Offset: 0x00086CAA
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this._tb.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x00088AB9 File Offset: 0x00086CB9
		public override Type GetElementType()
		{
			return this._tb.GetElementType();
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x00088AC6 File Offset: 0x00086CC6
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return this._tb.GetEvent(name, bindingAttr);
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x00088AD5 File Offset: 0x00086CD5
		public override EventInfo[] GetEvents()
		{
			return this._tb.GetEvents();
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x00088AE2 File Offset: 0x00086CE2
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			return this._tb.GetEvents(bindingAttr);
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x00088AF0 File Offset: 0x00086CF0
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return this._tb.GetField(name, bindingAttr);
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x00088AFF File Offset: 0x00086CFF
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return this._tb.GetFields(bindingAttr);
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x00088B0D File Offset: 0x00086D0D
		public override Type GetInterface(string name, bool ignoreCase)
		{
			return this._tb.GetInterface(name, ignoreCase);
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x00088B1C File Offset: 0x00086D1C
		[ComVisible(true)]
		public override InterfaceMapping GetInterfaceMap(Type interfaceType)
		{
			return this._tb.GetInterfaceMap(interfaceType);
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x00088B2A File Offset: 0x00086D2A
		public override Type[] GetInterfaces()
		{
			return this._tb.GetInterfaces();
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x00088B37 File Offset: 0x00086D37
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			return this._tb.GetMember(name, type, bindingAttr);
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x00088B47 File Offset: 0x00086D47
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			return this._tb.GetMembers(bindingAttr);
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x00088B55 File Offset: 0x00086D55
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			if (types == null)
			{
				return this._tb.GetMethod(name, bindingAttr);
			}
			return this._tb.GetMethod(name, bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x06002629 RID: 9769 RVA: 0x00088B7D File Offset: 0x00086D7D
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return this._tb.GetMethods(bindingAttr);
		}

		// Token: 0x0600262A RID: 9770 RVA: 0x00088B8B File Offset: 0x00086D8B
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			return this._tb.GetNestedType(name, bindingAttr);
		}

		// Token: 0x0600262B RID: 9771 RVA: 0x00088B9A File Offset: 0x00086D9A
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			return this._tb.GetNestedTypes(bindingAttr);
		}

		// Token: 0x0600262C RID: 9772 RVA: 0x00088BA8 File Offset: 0x00086DA8
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return this._tb.GetProperties(bindingAttr);
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x00088BB6 File Offset: 0x00086DB6
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw this.CreateNotSupportedException();
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x00088BBE File Offset: 0x00086DBE
		protected override bool HasElementTypeImpl()
		{
			return this._tb.HasElementType;
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x00088BCC File Offset: 0x00086DCC
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			return this._tb.InvokeMember(name, invokeAttr, binder, target, args, modifiers, culture, namedParameters);
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsCOMObjectImpl()
		{
			return false;
		}

		// Token: 0x06002633 RID: 9779 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x00015ED5 File Offset: 0x000140D5
		protected override bool IsPrimitiveImpl()
		{
			return false;
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x00003B29 File Offset: 0x00001D29
		protected override bool IsValueTypeImpl()
		{
			return true;
		}

		// Token: 0x06002636 RID: 9782 RVA: 0x00088BF1 File Offset: 0x00086DF1
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this._tb.IsDefined(attributeType, inherit);
		}

		// Token: 0x06002637 RID: 9783 RVA: 0x00084BE1 File Offset: 0x00082DE1
		public override Type MakeArrayType()
		{
			return new ArrayType(this, 0);
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x00084BEA File Offset: 0x00082DEA
		public override Type MakeArrayType(int rank)
		{
			if (rank < 1)
			{
				throw new IndexOutOfRangeException();
			}
			return new ArrayType(this, rank);
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x00084BFD File Offset: 0x00082DFD
		public override Type MakeByRefType()
		{
			return new ByRefType(this);
		}

		// Token: 0x0600263A RID: 9786 RVA: 0x00084C05 File Offset: 0x00082E05
		public override Type MakePointerType()
		{
			return new PointerType(this);
		}

		// Token: 0x0600263B RID: 9787 RVA: 0x00088C00 File Offset: 0x00086E00
		public void SetCustomAttribute(CustomAttributeBuilder customBuilder)
		{
			this._tb.SetCustomAttribute(customBuilder);
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x00088C0E File Offset: 0x00086E0E
		[ComVisible(true)]
		public void SetCustomAttribute(ConstructorInfo con, byte[] binaryAttribute)
		{
			this.SetCustomAttribute(new CustomAttributeBuilder(con, binaryAttribute));
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x00086082 File Offset: 0x00084282
		private Exception CreateNotSupportedException()
		{
			return new NotSupportedException("The invoked member is not supported in a dynamic module.");
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EnumBuilder.GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EnumBuilder.GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EnumBuilder.GetTypeInfoCount(out uint pcTInfo)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x0002126B File Offset: 0x0001F46B
		void _EnumBuilder.Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06002642 RID: 9794 RVA: 0x00015ED5 File Offset: 0x000140D5
		internal override bool IsUserType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06002643 RID: 9795 RVA: 0x00015ED5 File Offset: 0x000140D5
		public override bool IsConstructedGenericType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x00088C1D File Offset: 0x00086E1D
		public override bool IsAssignableFrom(TypeInfo typeInfo)
		{
			return base.IsAssignableFrom(typeInfo);
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal EnumBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040013F8 RID: 5112
		private TypeBuilder _tb;

		// Token: 0x040013F9 RID: 5113
		private FieldBuilder _underlyingField;

		// Token: 0x040013FA RID: 5114
		private Type _underlyingType;
	}
}
