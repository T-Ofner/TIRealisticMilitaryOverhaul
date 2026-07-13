using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200093E RID: 2366
	[CLSCompliant(false)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("E9A19478-9646-3679-9B10-8411AE1FD57D")]
	[TypeLibImportClass(typeof(ConstructorInfo))]
	[ComVisible(true)]
	public interface _ConstructorInfo
	{
		// Token: 0x06005792 RID: 22418
		bool Equals(object other);

		// Token: 0x06005793 RID: 22419
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x06005794 RID: 22420
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x06005795 RID: 22421
		int GetHashCode();

		// Token: 0x06005796 RID: 22422
		MethodImplAttributes GetMethodImplementationFlags();

		// Token: 0x06005797 RID: 22423
		ParameterInfo[] GetParameters();

		// Token: 0x06005798 RID: 22424
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005799 RID: 22425
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x0600579A RID: 22426
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x0600579B RID: 22427
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x0600579C RID: 22428
		Type GetType();

		// Token: 0x0600579D RID: 22429
		object Invoke_5(object[] parameters);

		// Token: 0x0600579E RID: 22430
		object Invoke_3(object obj, object[] parameters);

		// Token: 0x0600579F RID: 22431
		object Invoke_4(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		// Token: 0x060057A0 RID: 22432
		object Invoke_2(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		// Token: 0x060057A1 RID: 22433
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x060057A2 RID: 22434
		string ToString();

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x060057A3 RID: 22435
		MethodAttributes Attributes { get; }

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x060057A4 RID: 22436
		CallingConventions CallingConvention { get; }

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x060057A5 RID: 22437
		Type DeclaringType { get; }

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x060057A6 RID: 22438
		bool IsAbstract { get; }

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x060057A7 RID: 22439
		bool IsAssembly { get; }

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x060057A8 RID: 22440
		bool IsConstructor { get; }

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x060057A9 RID: 22441
		bool IsFamily { get; }

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x060057AA RID: 22442
		bool IsFamilyAndAssembly { get; }

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x060057AB RID: 22443
		bool IsFamilyOrAssembly { get; }

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x060057AC RID: 22444
		bool IsFinal { get; }

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x060057AD RID: 22445
		bool IsHideBySig { get; }

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x060057AE RID: 22446
		bool IsPrivate { get; }

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x060057AF RID: 22447
		bool IsPublic { get; }

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x060057B0 RID: 22448
		bool IsSpecialName { get; }

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x060057B1 RID: 22449
		bool IsStatic { get; }

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x060057B2 RID: 22450
		bool IsVirtual { get; }

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x060057B3 RID: 22451
		MemberTypes MemberType { get; }

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x060057B4 RID: 22452
		RuntimeMethodHandle MethodHandle { get; }

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x060057B5 RID: 22453
		string Name { get; }

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x060057B6 RID: 22454
		Type ReflectedType { get; }
	}
}
