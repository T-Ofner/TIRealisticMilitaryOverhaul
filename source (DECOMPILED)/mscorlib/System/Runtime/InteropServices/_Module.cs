using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200094D RID: 2381
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComVisible(true)]
	[Guid("D002E9BA-D9E3-3749-B1D3-D565A08B13E7")]
	[CLSCompliant(false)]
	[TypeLibImportClass(typeof(Module))]
	public interface _Module
	{
		// Token: 0x0600587B RID: 22651
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x0600587C RID: 22652
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x0600587D RID: 22653
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x0600587E RID: 22654
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
