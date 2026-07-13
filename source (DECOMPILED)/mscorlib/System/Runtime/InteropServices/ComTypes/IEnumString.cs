using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200097C RID: 2428
	[Guid("00000101-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IEnumString
	{
		// Token: 0x060059C5 RID: 22981
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 0)] [Out] string[] rgelt, IntPtr pceltFetched);

		// Token: 0x060059C6 RID: 22982
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x060059C7 RID: 22983
		void Reset();

		// Token: 0x060059C8 RID: 22984
		void Clone(out IEnumString ppenum);
	}
}
