using System;
using System.Reflection.Emit;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000940 RID: 2368
	[Guid("C7BD73DE-9F85-3290-88EE-090B8BDFE2DF")]
	[CLSCompliant(false)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComVisible(true)]
	[TypeLibImportClass(typeof(EnumBuilder))]
	public interface _EnumBuilder
	{
		// Token: 0x060057BB RID: 22459
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x060057BC RID: 22460
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x060057BD RID: 22461
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x060057BE RID: 22462
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
