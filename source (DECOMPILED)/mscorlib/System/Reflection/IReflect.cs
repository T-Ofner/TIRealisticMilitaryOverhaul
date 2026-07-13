using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002E3 RID: 739
	[ComVisible(true)]
	[Guid("AFBF15E5-C37C-11d2-B88E-00A0C9B471B8")]
	public interface IReflect
	{
		// Token: 0x06002062 RID: 8290
		MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x06002063 RID: 8291
		MethodInfo GetMethod(string name, BindingFlags bindingAttr);

		// Token: 0x06002064 RID: 8292
		MethodInfo[] GetMethods(BindingFlags bindingAttr);

		// Token: 0x06002065 RID: 8293
		FieldInfo GetField(string name, BindingFlags bindingAttr);

		// Token: 0x06002066 RID: 8294
		FieldInfo[] GetFields(BindingFlags bindingAttr);

		// Token: 0x06002067 RID: 8295
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr);

		// Token: 0x06002068 RID: 8296
		PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

		// Token: 0x06002069 RID: 8297
		PropertyInfo[] GetProperties(BindingFlags bindingAttr);

		// Token: 0x0600206A RID: 8298
		MemberInfo[] GetMember(string name, BindingFlags bindingAttr);

		// Token: 0x0600206B RID: 8299
		MemberInfo[] GetMembers(BindingFlags bindingAttr);

		// Token: 0x0600206C RID: 8300
		object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600206D RID: 8301
		Type UnderlyingSystemType { get; }
	}
}
