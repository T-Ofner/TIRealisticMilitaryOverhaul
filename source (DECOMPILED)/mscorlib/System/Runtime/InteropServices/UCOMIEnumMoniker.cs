using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200092F RID: 2351
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00000102-0000-0000-c000-000000000046")]
	[Obsolete]
	[ComImport]
	public interface UCOMIEnumMoniker
	{
		// Token: 0x0600570E RID: 22286
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] UCOMIMoniker[] rgelt, out int pceltFetched);

		// Token: 0x0600570F RID: 22287
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x06005710 RID: 22288
		[PreserveSig]
		int Reset();

		// Token: 0x06005711 RID: 22289
		void Clone(out UCOMIEnumMoniker ppenum);
	}
}
