using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000953 RID: 2387
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("7D13DD37-5A04-393C-BBCA-A5FEA802893D")]
	[CLSCompliant(false)]
	[ComVisible(true)]
	[TypeLibImportClass(typeof(SignatureHelper))]
	public interface _SignatureHelper
	{
		// Token: 0x060058AE RID: 22702
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x060058AF RID: 22703
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x060058B0 RID: 22704
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x060058B1 RID: 22705
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
