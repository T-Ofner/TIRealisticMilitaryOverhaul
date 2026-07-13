using System;
using System.Threading;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000954 RID: 2388
	[CLSCompliant(false)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[TypeLibImportClass(typeof(Thread))]
	[Guid("C281C7F1-4AA9-3517-961A-463CFED57E75")]
	[ComVisible(true)]
	public interface _Thread
	{
		// Token: 0x060058B2 RID: 22706
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x060058B3 RID: 22707
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x060058B4 RID: 22708
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x060058B5 RID: 22709
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
