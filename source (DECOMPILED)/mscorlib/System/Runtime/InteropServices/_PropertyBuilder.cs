using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000951 RID: 2385
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("15F9A479-9397-3A63-ACBD-F51977FB0F02")]
	[ComVisible(true)]
	[TypeLibImportClass(typeof(PropertyBuilder))]
	[CLSCompliant(false)]
	public interface _PropertyBuilder
	{
		// Token: 0x0600588B RID: 22667
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x0600588C RID: 22668
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x0600588D RID: 22669
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x0600588E RID: 22670
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
