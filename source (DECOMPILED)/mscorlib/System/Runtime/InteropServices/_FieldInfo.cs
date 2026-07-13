using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000945 RID: 2373
	[TypeLibImportClass(typeof(FieldInfo))]
	[ComVisible(true)]
	[Guid("8A7C1442-A9FB-366B-80D8-4939FFA6DBE0")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[CLSCompliant(false)]
	public interface _FieldInfo
	{
		// Token: 0x060057F0 RID: 22512
		bool Equals(object other);

		// Token: 0x060057F1 RID: 22513
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x060057F2 RID: 22514
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x060057F3 RID: 22515
		int GetHashCode();

		// Token: 0x060057F4 RID: 22516
		Type GetType();

		// Token: 0x060057F5 RID: 22517
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x060057F6 RID: 22518
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x060057F7 RID: 22519
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x060057F8 RID: 22520
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x060057F9 RID: 22521
		object GetValue(object obj);

		// Token: 0x060057FA RID: 22522
		object GetValueDirect(TypedReference obj);

		// Token: 0x060057FB RID: 22523
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x060057FC RID: 22524
		void SetValue(object obj, object value);

		// Token: 0x060057FD RID: 22525
		void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

		// Token: 0x060057FE RID: 22526
		void SetValueDirect(TypedReference obj, object value);

		// Token: 0x060057FF RID: 22527
		string ToString();

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06005800 RID: 22528
		FieldAttributes Attributes { get; }

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06005801 RID: 22529
		Type DeclaringType { get; }

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06005802 RID: 22530
		RuntimeFieldHandle FieldHandle { get; }

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06005803 RID: 22531
		Type FieldType { get; }

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x06005804 RID: 22532
		bool IsAssembly { get; }

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06005805 RID: 22533
		bool IsFamily { get; }

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06005806 RID: 22534
		bool IsFamilyAndAssembly { get; }

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06005807 RID: 22535
		bool IsFamilyOrAssembly { get; }

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06005808 RID: 22536
		bool IsInitOnly { get; }

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06005809 RID: 22537
		bool IsLiteral { get; }

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x0600580A RID: 22538
		bool IsNotSerialized { get; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x0600580B RID: 22539
		bool IsPinvokeImpl { get; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x0600580C RID: 22540
		bool IsPrivate { get; }

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x0600580D RID: 22541
		bool IsPublic { get; }

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x0600580E RID: 22542
		bool IsSpecialName { get; }

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x0600580F RID: 22543
		bool IsStatic { get; }

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06005810 RID: 22544
		MemberTypes MemberType { get; }

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06005811 RID: 22545
		string Name { get; }

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06005812 RID: 22546
		Type ReflectedType { get; }
	}
}
