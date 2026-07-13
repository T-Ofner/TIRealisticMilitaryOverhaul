using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200092E RID: 2350
	[Obsolete]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("b196b285-bab4-101a-b69c-00aa00341d07")]
	[ComImport]
	public interface UCOMIEnumConnectionPoints
	{
		// Token: 0x0600570A RID: 22282
		[PreserveSig]
		int Next(int celt, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] [Out] UCOMIConnectionPoint[] rgelt, out int pceltFetched);

		// Token: 0x0600570B RID: 22283
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x0600570C RID: 22284
		[PreserveSig]
		int Reset();

		// Token: 0x0600570D RID: 22285
		void Clone(out UCOMIEnumConnectionPoints ppenum);
	}
}
