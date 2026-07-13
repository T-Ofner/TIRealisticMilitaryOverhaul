using System;
using System.Globalization;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200094B RID: 2379
	[ComVisible(true)]
	[TypeLibImportClass(typeof(MethodInfo))]
	[Guid("FFCC1B5D-ECB8-38DD-9B01-3DC8ABC2AA5F")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[CLSCompliant(false)]
	public interface _MethodInfo
	{
		// Token: 0x06005851 RID: 22609
		bool Equals(object other);

		// Token: 0x06005852 RID: 22610
		MethodInfo GetBaseDefinition();

		// Token: 0x06005853 RID: 22611
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x06005854 RID: 22612
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x06005855 RID: 22613
		int GetHashCode();

		// Token: 0x06005856 RID: 22614
		MethodImplAttributes GetMethodImplementationFlags();

		// Token: 0x06005857 RID: 22615
		ParameterInfo[] GetParameters();

		// Token: 0x06005858 RID: 22616
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005859 RID: 22617
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x0600585A RID: 22618
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x0600585B RID: 22619
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);

		// Token: 0x0600585C RID: 22620
		Type GetType();

		// Token: 0x0600585D RID: 22621
		object Invoke(object obj, object[] parameters);

		// Token: 0x0600585E RID: 22622
		object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

		// Token: 0x0600585F RID: 22623
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x06005860 RID: 22624
		string ToString();

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06005861 RID: 22625
		MethodAttributes Attributes { get; }

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06005862 RID: 22626
		CallingConventions CallingConvention { get; }

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06005863 RID: 22627
		Type DeclaringType { get; }

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06005864 RID: 22628
		bool IsAbstract { get; }

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06005865 RID: 22629
		bool IsAssembly { get; }

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06005866 RID: 22630
		bool IsConstructor { get; }

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06005867 RID: 22631
		bool IsFamily { get; }

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06005868 RID: 22632
		bool IsFamilyAndAssembly { get; }

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06005869 RID: 22633
		bool IsFamilyOrAssembly { get; }

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x0600586A RID: 22634
		bool IsFinal { get; }

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x0600586B RID: 22635
		bool IsHideBySig { get; }

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x0600586C RID: 22636
		bool IsPrivate { get; }

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x0600586D RID: 22637
		bool IsPublic { get; }

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x0600586E RID: 22638
		bool IsSpecialName { get; }

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x0600586F RID: 22639
		bool IsStatic { get; }

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06005870 RID: 22640
		bool IsVirtual { get; }

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06005871 RID: 22641
		MemberTypes MemberType { get; }

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06005872 RID: 22642
		RuntimeMethodHandle MethodHandle { get; }

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06005873 RID: 22643
		string Name { get; }

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06005874 RID: 22644
		Type ReflectedType { get; }

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06005875 RID: 22645
		Type ReturnType { get; }

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06005876 RID: 22646
		ICustomAttributeProvider ReturnTypeCustomAttributes { get; }
	}
}
