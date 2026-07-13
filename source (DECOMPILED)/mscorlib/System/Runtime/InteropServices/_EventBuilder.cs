using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000941 RID: 2369
	[ComVisible(true)]
	[CLSCompliant(false)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[TypeLibImportClass(typeof(EventBuilder))]
	[Guid("AADABA99-895D-3D65-9760-B1F12621FAE8")]
	public interface _EventBuilder
	{
		// Token: 0x060057BF RID: 22463
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x060057C0 RID: 22464
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x060057C1 RID: 22465
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x060057C2 RID: 22466
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
