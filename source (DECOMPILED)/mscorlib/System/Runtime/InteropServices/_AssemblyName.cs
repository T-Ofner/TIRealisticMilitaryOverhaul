using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200093B RID: 2363
	[TypeLibImportClass(typeof(AssemblyName))]
	[ComVisible(true)]
	[CLSCompliant(false)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("B42B6AAC-317E-34D5-9FA9-093BB4160C50")]
	public interface _AssemblyName
	{
		// Token: 0x06005786 RID: 22406
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005787 RID: 22407
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005788 RID: 22408
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x06005789 RID: 22409
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
