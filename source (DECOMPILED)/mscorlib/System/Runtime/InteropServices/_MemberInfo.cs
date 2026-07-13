using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000948 RID: 2376
	[TypeLibImportClass(typeof(MemberInfo))]
	[Guid("f7102fa9-cabb-3a74-a6da-b4567ef1b079")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[CLSCompliant(false)]
	[ComVisible(true)]
	public interface _MemberInfo
	{
		// Token: 0x0600581B RID: 22555
		bool Equals(object other);

		// Token: 0x0600581C RID: 22556
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x0600581D RID: 22557
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x0600581E RID: 22558
		int GetHashCode();

		// Token: 0x0600581F RID: 22559
		Type GetType();

		// Token: 0x06005820 RID: 22560
		bool IsDefined(Type attributeType, bool inherit);

		// Token: 0x06005821 RID: 22561
		string ToString();

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06005822 RID: 22562
		Type DeclaringType { get; }

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06005823 RID: 22563
		MemberTypes MemberType { get; }

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06005824 RID: 22564
		string Name { get; }

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06005825 RID: 22565
		Type ReflectedType { get; }

		// Token: 0x06005826 RID: 22566
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005827 RID: 22567
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005828 RID: 22568
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005829 RID: 22569
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
