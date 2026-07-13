using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200097B RID: 2427
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00000102-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IEnumMoniker
	{
		// Token: 0x060059C1 RID: 22977
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] IMoniker[] rgelt, IntPtr pceltFetched);

		// Token: 0x060059C2 RID: 22978
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x060059C3 RID: 22979
		void Reset();

		// Token: 0x060059C4 RID: 22980
		void Clone(out IEnumMoniker ppenum);
	}
}
