using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000304 RID: 772
	[ComVisible(true)]
	[Serializable]
	public class TypeDelegator : TypeInfo
	{
		// Token: 0x06002123 RID: 8483 RVA: 0x0004AF8A File Offset: 0x0004918A
		public override bool IsAssignableFrom(TypeInfo typeInfo)
		{
			return !(typeInfo == null) && this.IsAssignableFrom(typeInfo.AsType());
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0007F44B File Offset: 0x0007D64B
		protected TypeDelegator()
		{
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x0007F453 File Offset: 0x0007D653
		public TypeDelegator(Type delegatingType)
		{
			if (delegatingType == null)
			{
				throw new ArgumentNullException("delegatingType");
			}
			this.typeImpl = delegatingType;
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x0007F476 File Offset: 0x0007D676
		public override Guid GUID
		{
			get
			{
				return this.typeImpl.GUID;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06002127 RID: 8487 RVA: 0x0007F483 File Offset: 0x0007D683
		public override int MetadataToken
		{
			get
			{
				return this.typeImpl.MetadataToken;
			}
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x0007F490 File Offset: 0x0007D690
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			return this.typeImpl.InvokeMember(name, invokeAttr, binder, target, args, modifiers, culture, namedParameters);
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x0007F4B5 File Offset: 0x0007D6B5
		public override Module Module
		{
			get
			{
				return this.typeImpl.Module;
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x0007F4C2 File Offset: 0x0007D6C2
		public override Assembly Assembly
		{
			get
			{
				return this.typeImpl.Assembly;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x0600212B RID: 8491 RVA: 0x0007F4CF File Offset: 0x0007D6CF
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				return this.typeImpl.TypeHandle;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x0007F4DC File Offset: 0x0007D6DC
		public override string Name
		{
			get
			{
				return this.typeImpl.Name;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x0007F4E9 File Offset: 0x0007D6E9
		public override string FullName
		{
			get
			{
				return this.typeImpl.FullName;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x0600212E RID: 8494 RVA: 0x0007F4F6 File Offset: 0x0007D6F6
		public override string Namespace
		{
			get
			{
				return this.typeImpl.Namespace;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x0600212F RID: 8495 RVA: 0x0007F503 File Offset: 0x0007D703
		public override string AssemblyQualifiedName
		{
			get
			{
				return this.typeImpl.AssemblyQualifiedName;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06002130 RID: 8496 RVA: 0x0007F510 File Offset: 0x0007D710
		public override Type BaseType
		{
			get
			{
				return this.typeImpl.BaseType;
			}
		}

		// Token: 0x06002131 RID: 8497 RVA: 0x0007F51D File Offset: 0x0007D71D
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return this.typeImpl.GetConstructor(bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x06002132 RID: 8498 RVA: 0x0007F531 File Offset: 0x0007D731
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetConstructors(bindingAttr);
		}

		// Token: 0x06002133 RID: 8499 RVA: 0x0007F53F File Offset: 0x0007D73F
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			if (types == null)
			{
				return this.typeImpl.GetMethod(name, bindingAttr);
			}
			return this.typeImpl.GetMethod(name, bindingAttr, binder, callConvention, types, modifiers);
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x0007F567 File Offset: 0x0007D767
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetMethods(bindingAttr);
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x0007F575 File Offset: 0x0007D775
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return this.typeImpl.GetField(name, bindingAttr);
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x0007F584 File Offset: 0x0007D784
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetFields(bindingAttr);
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x0007F592 File Offset: 0x0007D792
		public override Type GetInterface(string name, bool ignoreCase)
		{
			return this.typeImpl.GetInterface(name, ignoreCase);
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x0007F5A1 File Offset: 0x0007D7A1
		public override Type[] GetInterfaces()
		{
			return this.typeImpl.GetInterfaces();
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x0007F5AE File Offset: 0x0007D7AE
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return this.typeImpl.GetEvent(name, bindingAttr);
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x0007F5BD File Offset: 0x0007D7BD
		public override EventInfo[] GetEvents()
		{
			return this.typeImpl.GetEvents();
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x0007F5CA File Offset: 0x0007D7CA
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			if (returnType == null && types == null)
			{
				return this.typeImpl.GetProperty(name, bindingAttr);
			}
			return this.typeImpl.GetProperty(name, bindingAttr, binder, returnType, types, modifiers);
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x0007F5FC File Offset: 0x0007D7FC
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetProperties(bindingAttr);
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x0007F60A File Offset: 0x0007D80A
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetEvents(bindingAttr);
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x0007F618 File Offset: 0x0007D818
		public override Type[] GetNestedTypes(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetNestedTypes(bindingAttr);
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x0007F626 File Offset: 0x0007D826
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			return this.typeImpl.GetNestedType(name, bindingAttr);
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x0007F635 File Offset: 0x0007D835
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			return this.typeImpl.GetMember(name, type, bindingAttr);
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x0007F645 File Offset: 0x0007D845
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			return this.typeImpl.GetMembers(bindingAttr);
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x0007F653 File Offset: 0x0007D853
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return this.typeImpl.Attributes;
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x0007F660 File Offset: 0x0007D860
		protected override bool IsArrayImpl()
		{
			return this.typeImpl.IsArray;
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x0007F66D File Offset: 0x0007D86D
		protected override bool IsPrimitiveImpl()
		{
			return this.typeImpl.IsPrimitive;
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x0007F67A File Offset: 0x0007D87A
		protected override bool IsByRefImpl()
		{
			return this.typeImpl.IsByRef;
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x0007F687 File Offset: 0x0007D887
		protected override bool IsPointerImpl()
		{
			return this.typeImpl.IsPointer;
		}

		// Token: 0x06002147 RID: 8519 RVA: 0x0007F694 File Offset: 0x0007D894
		protected override bool IsValueTypeImpl()
		{
			return this.typeImpl.IsValueType;
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x0007F6A1 File Offset: 0x0007D8A1
		protected override bool IsCOMObjectImpl()
		{
			return this.typeImpl.IsCOMObject;
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x0007F6AE File Offset: 0x0007D8AE
		public override bool IsConstructedGenericType
		{
			get
			{
				return this.typeImpl.IsConstructedGenericType;
			}
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x0007F6BB File Offset: 0x0007D8BB
		public override Type GetElementType()
		{
			return this.typeImpl.GetElementType();
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x0007F6C8 File Offset: 0x0007D8C8
		protected override bool HasElementTypeImpl()
		{
			return this.typeImpl.HasElementType;
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x0007F6D5 File Offset: 0x0007D8D5
		public override Type UnderlyingSystemType
		{
			get
			{
				return this.typeImpl.UnderlyingSystemType;
			}
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x0007F6E2 File Offset: 0x0007D8E2
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.typeImpl.GetCustomAttributes(inherit);
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x0007F6F0 File Offset: 0x0007D8F0
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.typeImpl.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x0600214F RID: 8527 RVA: 0x0007F6FF File Offset: 0x0007D8FF
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.typeImpl.IsDefined(attributeType, inherit);
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x0007F70E File Offset: 0x0007D90E
		[ComVisible(true)]
		public override InterfaceMapping GetInterfaceMap(Type interfaceType)
		{
			return this.typeImpl.GetInterfaceMap(interfaceType);
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x0007F71C File Offset: 0x0007D91C
		public override bool IsSZArray
		{
			get
			{
				return this.typeImpl.IsSZArray;
			}
		}

		// Token: 0x040012D2 RID: 4818
		protected Type typeImpl;
	}
}
