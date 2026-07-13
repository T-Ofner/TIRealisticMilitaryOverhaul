using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200097D RID: 2429
	[Guid("00020404-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IEnumVARIANT
	{
		// Token: 0x060059C9 RID: 22985
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] object[] rgVar, IntPtr pceltFetched);

		// Token: 0x060059CA RID: 22986
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x060059CB RID: 22987
		[PreserveSig]
		int Reset();

		// Token: 0x060059CC RID: 22988
		IEnumVARIANT Clone();
	}
}
