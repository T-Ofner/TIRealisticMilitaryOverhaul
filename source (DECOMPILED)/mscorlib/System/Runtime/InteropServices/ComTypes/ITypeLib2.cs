using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020009A5 RID: 2469
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00020411-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ITypeLib2 : ITypeLib
	{
		// Token: 0x06005A4A RID: 23114
		[PreserveSig]
		int GetTypeInfoCount();

		// Token: 0x06005A4B RID: 23115
		void GetTypeInfo(int index, out ITypeInfo ppTI);

		// Token: 0x06005A4C RID: 23116
		void GetTypeInfoType(int index, out TYPEKIND pTKind);

		// Token: 0x06005A4D RID: 23117
		void GetTypeInfoOfGuid(ref Guid guid, out ITypeInfo ppTInfo);

		// Token: 0x06005A4E RID: 23118
		void GetLibAttr(out IntPtr ppTLibAttr);

		// Token: 0x06005A4F RID: 23119
		void GetTypeComp(out ITypeComp ppTComp);

		// Token: 0x06005A50 RID: 23120
		void GetDocumentation(int index, out string strName, out string strDocString, out int dwHelpContext, out string strHelpFile);

		// Token: 0x06005A51 RID: 23121
		[return: MarshalAs(UnmanagedType.Bool)]
		bool IsName([MarshalAs(UnmanagedType.LPWStr)] string szNameBuf, int lHashVal);

		// Token: 0x06005A52 RID: 23122
		void FindName([MarshalAs(UnmanagedType.LPWStr)] string szNameBuf, int lHashVal, [MarshalAs(UnmanagedType.LPArray)] [Out] ITypeInfo[] ppTInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] rgMemId, ref short pcFound);

		// Token: 0x06005A53 RID: 23123
		[PreserveSig]
		void ReleaseTLibAttr(IntPtr pTLibAttr);

		// Token: 0x06005A54 RID: 23124
		void GetCustData(ref Guid guid, out object pVarVal);

		// Token: 0x06005A55 RID: 23125
		[LCIDConversion(1)]
		void GetDocumentation2(int index, out string pbstrHelpString, out int pdwHelpStringContext, out string pbstrHelpStringDll);

		// Token: 0x06005A56 RID: 23126
		void GetLibStatistics(IntPtr pcUniqueNames, out int pcchUniqueNames);

		// Token: 0x06005A57 RID: 23127
		void GetAllCustData(IntPtr pCustData);
	}
}
