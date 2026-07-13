using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000938 RID: 2360
	[Guid("03973551-57A1-3900-A2B5-9083E3FF2943")]
	[TypeLibImportClass(typeof(Activator))]
	[CLSCompliant(false)]
	[ComVisible(true)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface _Activator
	{
		// Token: 0x06005752 RID: 22354
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005753 RID: 22355
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005754 RID: 22356
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005755 RID: 22357
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
