using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000949 RID: 2377
	[ComVisible(true)]
	[CLSCompliant(false)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("6240837A-707F-3181-8E98-A36AE086766B")]
	[TypeLibImportClass(typeof(MethodBase))]
	public interface _MethodBase
	{
		// Token: 0x0600582A RID: 22570
		bool Equals(object other);

		// Token: 0x0600582B RID: 22571
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x0600582C RID: 22572
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x0600582D RID: 22573
		int GetHashCode();

		// Token: 0x0600582E RID: 22574
		MethodImplAttributes GetMethodImplementationFlags();

		// Token: 0x0600582F RID: 22575
		ParameterInfo[] GetParameters();

		// Token: 0x06005830 RID: 22576
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005831 RID: 22577
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005832 RID: 22578
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005833 RID: 22579
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x06005834 RID: 22580
		Type GetType();

		// Token: 0x06005835 RID: 22581
		object Invoke(object obj, object[] parameters);

		// Token: 0x06005836 RID: 22582
		object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		// Token: 0x06005837 RID: 22583
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x06005838 RID: 22584
		string ToString();

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06005839 RID: 22585
		MethodAttributes Attributes { get; }

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x0600583A RID: 22586
		CallingConventions CallingConvention { get; }

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x0600583B RID: 22587
		Type DeclaringType { get; }

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x0600583C RID: 22588
		bool IsAbstract { get; }

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x0600583D RID: 22589
		bool IsAssembly { get; }

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x0600583E RID: 22590
		bool IsConstructor { get; }

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x0600583F RID: 22591
		bool IsFamily { get; }

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06005840 RID: 22592
		bool IsFamilyAndAssembly { get; }

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06005841 RID: 22593
		bool IsFamilyOrAssembly { get; }

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06005842 RID: 22594
		bool IsFinal { get; }

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06005843 RID: 22595
		bool IsHideBySig { get; }

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06005844 RID: 22596
		bool IsPrivate { get; }

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06005845 RID: 22597
		bool IsPublic { get; }

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06005846 RID: 22598
		bool IsSpecialName { get; }

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06005847 RID: 22599
		bool IsStatic { get; }

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06005848 RID: 22600
		bool IsVirtual { get; }

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06005849 RID: 22601
		MemberTypes MemberType { get; }

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x0600584A RID: 22602
		RuntimeMethodHandle MethodHandle { get; }

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x0600584B RID: 22603
		string Name { get; }

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x0600584C RID: 22604
		Type ReflectedType { get; }
	}
}
