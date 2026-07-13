using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000919 RID: 2329
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("fa1f3615-acb9-486d-9eac-1bef87e36b09")]
	[ComVisible(true)]
	public interface ITypeLibExporterNameProvider
	{
		// Token: 0x060055FE RID: 22014
		[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
		string[] GetNames();
	}
}
