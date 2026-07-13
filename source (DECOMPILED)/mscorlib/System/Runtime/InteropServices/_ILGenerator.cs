using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000946 RID: 2374
	[ComVisible(true)]
	[CLSCompliant(false)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("A4924B27-6E3B-37F7-9B83-A4501955E6A7")]
	[TypeLibImportClass(typeof(ILGenerator))]
	public interface _ILGenerator
	{
		// Token: 0x06005813 RID: 22547
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005814 RID: 22548
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005815 RID: 22549
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005816 RID: 22550
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
