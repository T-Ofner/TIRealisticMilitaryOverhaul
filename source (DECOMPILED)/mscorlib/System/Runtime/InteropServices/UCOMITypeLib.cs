using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000937 RID: 2359
	[Guid("00020402-0000-0000-c000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Obsolete]
	[ComImport]
	public interface UCOMITypeLib
	{
		// Token: 0x06005748 RID: 22344
		[PreserveSig]
		int GetTypeInfoCount();

		// Token: 0x06005749 RID: 22345
		void GetTypeInfo(int index, out UCOMITypeInfo ppTI);

		// Token: 0x0600574A RID: 22346
		void GetTypeInfoType(int index, out TYPEKIND pTKind);

		// Token: 0x0600574B RID: 22347
		void GetTypeInfoOfGuid(ref Guid guid, out UCOMITypeInfo ppTInfo);

		// Token: 0x0600574C RID: 22348
		void GetLibAttr(out IntPtr ppTLibAttr);

		// Token: 0x0600574D RID: 22349
		void GetTypeComp(out UCOMITypeComp ppTComp);

		// Token: 0x0600574E RID: 22350
		void GetDocumentation(int index, out string strName, out string strDocString, out int dwHelpContext, out string strHelpFile);

		// Token: 0x0600574F RID: 22351
		[return: MarshalAs(UnmanagedType.Bool)]
		bool IsName([MarshalAs(UnmanagedType.LPWStr)] string szNameBuf, int lHashVal);

		// Token: 0x06005750 RID: 22352
		void FindName([MarshalAs(UnmanagedType.LPWStr)] string szNameBuf, int lHashVal, [MarshalAs(UnmanagedType.LPArray)] [Out] UCOMITypeInfo[] ppTInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] rgMemId, ref short pcFound);

		// Token: 0x06005751 RID: 22353
		[PreserveSig]
		void ReleaseTLibAttr(IntPtr pTLibAttr);
	}
}
