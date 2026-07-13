using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000930 RID: 2352
	[Guid("00000101-0000-0000-c000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Obsolete]
	[ComImport]
	public interface UCOMIEnumString
	{
		// Token: 0x06005712 RID: 22290
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 0)] [Out] string[] rgelt, out int pceltFetched);

		// Token: 0x06005713 RID: 22291
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x06005714 RID: 22292
		[PreserveSig]
		int Reset();

		// Token: 0x06005715 RID: 22293
		void Clone(out UCOMIEnumString ppenum);
	}
}
