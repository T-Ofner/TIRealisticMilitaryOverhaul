using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000950 RID: 2384
	[ComVisible(true)]
	[CLSCompliant(false)]
	[Guid("993634C4-E47A-32CC-BE08-85F567DC27D6")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[TypeLibImportClass(typeof(ParameterInfo))]
	public interface _ParameterInfo
	{
		// Token: 0x06005887 RID: 22663
		void GetIDsOfNames([In] ref Guid riid, IntPtr rgszNames, uint cNames, uint lcid, IntPtr rgDispId);

		// Token: 0x06005888 RID: 22664
		void GetTypeInfo(uint iTInfo, uint lcid, IntPtr ppTInfo);

		// Token: 0x06005889 RID: 22665
		void GetTypeInfoCount(out uint pcTInfo);

		// Token: 0x0600588A RID: 22666
		void Invoke(uint dispIdMember, [In] ref Guid riid, uint lcid, short wFlags, IntPtr pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, IntPtr puArgErr);
	}
}
