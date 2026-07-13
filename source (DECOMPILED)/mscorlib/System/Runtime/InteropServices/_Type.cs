using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000955 RID: 2389
	[Guid("BCA8B44D-AAD6-3A86-8AB7-03349F4F2DA2")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[TypeLibImportClass(typeof(Type))]
	[CLSCompliant(false)]
	[ComVisible(true)]
	public interface _Type
	{
		// Token: 0x060058B6 RID: 22710
		bool Equals(object other);

		// Token: 0x060058B7 RID: 22711
		bool Equals(Type o);

		// Token: 0x060058B8 RID: 22712
		Type[] FindInterfaces(TypeFilter filter, object filterCriteria);

		// Token: 0x060058B9 RID: 22713
		MemberInfo[] FindMembers(MemberTypes memberType, BindingFlags bindingAttr, MemberFilter filter, object filterCriteria);

		// Token: 0x060058BA RID: 22714
		int GetArrayRank();

		// Token: 0x060058BB RID: 22715
		ConstructorInfo GetConstructor(Type[] types);

		// Token: 0x060058BC RID: 22716
		ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x060058BD RID: 22717
		ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x060058BE RID: 22718
		ConstructorInfo[] GetConstructors();

		// Token: 0x060058BF RID: 22719
		ConstructorInfo[] GetConstructors(BindingFlags bindingAttr);

		// Token: 0x060058C0 RID: 22720
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x060058C1 RID: 22721
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x060058C2 RID: 22722
		MemberInfo[] GetDefaultMembers();

		// Token: 0x060058C3 RID: 22723
		Type GetElementType();

		// Token: 0x060058C4 RID: 22724
		EventInfo GetEvent(string name);

		// Token: 0x060058C5 RID: 22725
		EventInfo GetEvent(string name, BindingFlags bindingAttr);

		// Token: 0x060058C6 RID: 22726
		EventInfo[] GetEvents();

		// Token: 0x060058C7 RID: 22727
		EventInfo[] GetEvents(BindingFlags bindingAttr);

		// Token: 0x060058C8 RID: 22728
		FieldInfo GetField(string name);

		// Token: 0x060058C9 RID: 22729
		FieldInfo GetField(string name, BindingFlags bindingAttr);

		// Token: 0x060058CA RID: 22730
		FieldInfo[] GetFields();

		// Token: 0x060058CB RID: 22731
		FieldInfo[] GetFields(BindingFlags bindingAttr);

		// Token: 0x060058CC RID: 22732
		int GetHashCode();

		// Token: 0x060058CD RID: 22733
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x060058CE RID: 22734
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x060058CF RID: 22735
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x060058D0 RID: 22736
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x060058D1 RID: 22737
		Type GetInterface(string name);

		// Token: 0x060058D2 RID: 22738
		Type GetInterface(string name, bool ignoreCase);

		// Token: 0x060058D3 RID: 22739
		InterfaceMapping GetInterfaceMap(Type interfaceType);

		// Token: 0x060058D4 RID: 22740
		Type[] GetInterfaces();

		// Token: 0x060058D5 RID: 22741
		MemberInfo[] GetMember(string name);

		// Token: 0x060058D6 RID: 22742
		MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr);

		// Token: 0x060058D7 RID: 22743
		MemberInfo[] GetMember(string name, BindingFlags bindingAttr);

		// Token: 0x060058D8 RID: 22744
		MemberInfo[] GetMembers();

		// Token: 0x060058D9 RID: 22745
		MemberInfo[] GetMembers(BindingFlags bindingAttr);

		// Token: 0x060058DA RID: 22746
		MethodInfo GetMethod(string name);

		// Token: 0x060058DB RID: 22747
		MethodInfo GetMethod(string name, BindingFlags bindingAttr);

		// Token: 0x060058DC RID: 22748
		MethodInfo GetMethod(string name, Type[] types);

		// Token: 0x060058DD RID: 22749
		MethodInfo GetMethod(string name, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x060058DE RID: 22750
		MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x060058DF RID: 22751
		MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x060058E0 RID: 22752
		MethodInfo[] GetMethods();

		// Token: 0x060058E1 RID: 22753
		MethodInfo[] GetMethods(BindingFlags bindingAttr);

		// Token: 0x060058E2 RID: 22754
		Type GetNestedType(string name);

		// Token: 0x060058E3 RID: 22755
		Type GetNestedType(string name, BindingFlags bindingAttr);

		// Token: 0x060058E4 RID: 22756
		Type[] GetNestedTypes();

		// Token: 0x060058E5 RID: 22757
		Type[] GetNestedTypes(BindingFlags bindingAttr);

		// Token: 0x060058E6 RID: 22758
		PropertyInfo[] GetProperties();

		// Token: 0x060058E7 RID: 22759
		PropertyInfo[] GetProperties(BindingFlags bindingAttr);

		// Token: 0x060058E8 RID: 22760
		PropertyInfo GetProperty(string name);

		// Token: 0x060058E9 RID: 22761
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr);

		// Token: 0x060058EA RID: 22762
		PropertyInfo GetProperty(string name, Type returnType);

		// Token: 0x060058EB RID: 22763
		PropertyInfo GetProperty(string name, Type[] types);

		// Token: 0x060058EC RID: 22764
		PropertyInfo GetProperty(string name, Type returnType, Type[] types);

		// Token: 0x060058ED RID: 22765
		PropertyInfo GetProperty(string name, Type returnType, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x060058EE RID: 22766
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x060058EF RID: 22767
		Type GetType();

		// Token: 0x060058F0 RID: 22768
		object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args);

		// Token: 0x060058F1 RID: 22769
		object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, CultureInfo culture);

		// Token: 0x060058F2 RID: 22770
		object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

		// Token: 0x060058F3 RID: 22771
		bool IsAssignableFrom(Type c);

		// Token: 0x060058F4 RID: 22772
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x060058F5 RID: 22773
		bool IsInstanceOfType(object o);

		// Token: 0x060058F6 RID: 22774
		bool IsSubclassOf(Type c);

		// Token: 0x060058F7 RID: 22775
		string ToString();

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x060058F8 RID: 22776
		Assembly Assembly { get; }

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x060058F9 RID: 22777
		string AssemblyQualifiedName { get; }

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x060058FA RID: 22778
		TypeAttributes Attributes { get; }

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x060058FB RID: 22779
		Type BaseType { get; }

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x060058FC RID: 22780
		Type DeclaringType { get; }

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x060058FD RID: 22781
		string FullName { get; }

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x060058FE RID: 22782
		Guid GUID { get; }

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x060058FF RID: 22783
		bool HasElementType { get; }

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06005900 RID: 22784
		bool IsAbstract { get; }

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06005901 RID: 22785
		bool IsAnsiClass { get; }

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06005902 RID: 22786
		bool IsArray { get; }

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06005903 RID: 22787
		bool IsAutoClass { get; }

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06005904 RID: 22788
		bool IsAutoLayout { get; }

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06005905 RID: 22789
		bool IsByRef { get; }

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06005906 RID: 22790
		bool IsClass { get; }

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06005907 RID: 22791
		bool IsCOMObject { get; }

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06005908 RID: 22792
		bool IsContextful { get; }

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06005909 RID: 22793
		bool IsEnum { get; }

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x0600590A RID: 22794
		bool IsExplicitLayout { get; }

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x0600590B RID: 22795
		bool IsImport { get; }

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x0600590C RID: 22796
		bool IsInterface { get; }

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x0600590D RID: 22797
		bool IsLayoutSequential { get; }

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x0600590E RID: 22798
		bool IsMarshalByRef { get; }

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x0600590F RID: 22799
		bool IsNestedAssembly { get; }

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06005910 RID: 22800
		bool IsNestedFamANDAssem { get; }

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06005911 RID: 22801
		bool IsNestedFamily { get; }

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06005912 RID: 22802
		bool IsNestedFamORAssem { get; }

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06005913 RID: 22803
		bool IsNestedPrivate { get; }

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x06005914 RID: 22804
		bool IsNestedPublic { get; }

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x06005915 RID: 22805
		bool IsNotPublic { get; }

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06005916 RID: 22806
		bool IsPointer { get; }

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06005917 RID: 22807
		bool IsPrimitive { get; }

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06005918 RID: 22808
		bool IsPublic { get; }

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06005919 RID: 22809
		bool IsSealed { get; }

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x0600591A RID: 22810
		bool IsSerializable { get; }

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x0600591B RID: 22811
		bool IsSpecialName { get; }

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x0600591C RID: 22812
		bool IsUnicodeClass { get; }

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x0600591D RID: 22813
		bool IsValueType { get; }

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x0600591E RID: 22814
		MemberTypes MemberType { get; }

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x0600591F RID: 22815
		Module Module { get; }

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06005920 RID: 22816
		string Name { get; }

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06005921 RID: 22817
		string Namespace { get; }

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06005922 RID: 22818
		Type ReflectedType { get; }

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06005923 RID: 22819
		RuntimeTypeHandle TypeHandle { get; }

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06005924 RID: 22820
		ConstructorInfo TypeInitializer { get; }

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06005925 RID: 22821
		Type UnderlyingSystemType { get; }
	}
}
