using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000982 RID: 2434
	[Guid("AFBF15E5-C37C-11d2-B88E-00A0C9B471B8")]
	internal interface IReflect
	{
		// Token: 0x060059EB RID: 23019
		MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x060059EC RID: 23020
		MethodInfo GetMethod(string name, BindingFlags bindingAttr);

		// Token: 0x060059ED RID: 23021
		MethodInfo[] GetMethods(BindingFlags bindingAttr);

		// Token: 0x060059EE RID: 23022
		FieldInfo GetField(string name, BindingFlags bindingAttr);

		// Token: 0x060059EF RID: 23023
		FieldInfo[] GetFields(BindingFlags bindingAttr);

		// Token: 0x060059F0 RID: 23024
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr);

		// Token: 0x060059F1 RID: 23025
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x060059F2 RID: 23026
		PropertyInfo[] GetProperties(BindingFlags bindingAttr);

		// Token: 0x060059F3 RID: 23027
		MemberInfo[] GetMember(string name, BindingFlags bindingAttr);

		// Token: 0x060059F4 RID: 23028
		MemberInfo[] GetMembers(BindingFlags bindingAttr);

		// Token: 0x060059F5 RID: 23029
		object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x060059F6 RID: 23030
		Type UnderlyingSystemType { get; }
	}
}
