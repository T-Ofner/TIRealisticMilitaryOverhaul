using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000952 RID: 2386
	[CLSCompliant(false)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("F59ED4E4-E68F-3218-BD77-061AA82824BF")]
	[TypeLibImportClass(typeof(PropertyInfo))]
	[ComVisible(true)]
	public interface _PropertyInfo
	{
		// Token: 0x0600588F RID: 22671
		bool Equals(object other);

		// Token: 0x06005890 RID: 22672
		MethodInfo[] GetAccessors();

		// Token: 0x06005891 RID: 22673
		MethodInfo[] GetAccessors(bool nonPublic);

		// Token: 0x06005892 RID: 22674
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x06005893 RID: 22675
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x06005894 RID: 22676
		MethodInfo GetGetMethod();

		// Token: 0x06005895 RID: 22677
		MethodInfo GetGetMethod(bool nonPublic);

		// Token: 0x06005896 RID: 22678
		int GetHashCode();

		// Token: 0x06005897 RID: 22679
		ParameterInfo[] GetIndexParameters();

		// Token: 0x06005898 RID: 22680
		MethodInfo GetSetMethod();

		// Token: 0x06005899 RID: 22681
		MethodInfo GetSetMethod(bool nonPublic);

		// Token: 0x0600589A RID: 22682
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x0600589B RID: 22683
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x0600589C RID: 22684
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x0600589D RID: 22685
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x0600589E RID: 22686
		Type GetType();

		// Token: 0x0600589F RID: 22687
		object GetValue(object obj, object[] index);

		// Token: 0x060058A0 RID: 22688
		object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

		// Token: 0x060058A1 RID: 22689
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x060058A2 RID: 22690
		void SetValue(object obj, object value, object[] index);

		// Token: 0x060058A3 RID: 22691
		void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

		// Token: 0x060058A4 RID: 22692
		string ToString();

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x060058A5 RID: 22693
		PropertyAttributes Attributes { get; }

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x060058A6 RID: 22694
		bool CanRead { get; }

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x060058A7 RID: 22695
		bool CanWrite { get; }

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x060058A8 RID: 22696
		Type DeclaringType { get; }

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x060058A9 RID: 22697
		bool IsSpecialName { get; }

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x060058AA RID: 22698
		MemberTypes MemberType { get; }

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x060058AB RID: 22699
		string Name { get; }

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x060058AC RID: 22700
		Type PropertyType { get; }

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x060058AD RID: 22701
		Type ReflectedType { get; }
	}
}
