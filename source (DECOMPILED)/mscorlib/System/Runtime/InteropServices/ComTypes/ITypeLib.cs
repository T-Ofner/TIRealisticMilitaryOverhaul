using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020009A4 RID: 2468
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00020402-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ITypeLib
	{
		// Token: 0x06005A40 RID: 23104
		[PreserveSig]
		int GetTypeInfoCount();

		// Token: 0x06005A41 RID: 23105
		void GetTypeInfo(int index, out ITypeInfo ppTI);

		// Token: 0x06005A42 RID: 23106
		void GetTypeInfoType(int index, out TYPEKIND pTKind);

		// Token: 0x06005A43 RID: 23107
		void GetTypeInfoOfGuid(ref Guid guid, out ITypeInfo ppTInfo);

		// Token: 0x06005A44 RID: 23108
		void GetLibAttr(out IntPtr ppTLibAttr);

		// Token: 0x06005A45 RID: 23109
		void GetTypeComp(out ITypeComp ppTComp);

		// Token: 0x06005A46 RID: 23110
		void GetDocumentation(int index, out string strName, out string strDocString, out int dwHelpContext, out string strHelpFile);

		// Token: 0x06005A47 RID: 23111
		[return: MarshalAs(UnmanagedType.Bool)]
		bool IsName([MarshalAs(UnmanagedType.LPWStr)] string szNameBuf, int lHashVal);

		// Token: 0x06005A48 RID: 23112
		void FindName([MarshalAs(UnmanagedType.LPWStr)] string szNameBuf, int lHashVal, [MarshalAs(UnmanagedType.LPArray)] [Out] ITypeInfo[] ppTInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] rgMemId, ref short pcFound);

		// Token: 0x06005A49 RID: 23113
		[PreserveSig]
		void ReleaseTLibAttr(IntPtr pTLibAttr);
	}
}
