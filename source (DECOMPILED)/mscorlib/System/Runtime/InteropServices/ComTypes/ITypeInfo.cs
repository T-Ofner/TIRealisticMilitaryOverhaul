using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200099F RID: 2463
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00020401-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ITypeInfo
	{
		// Token: 0x06005A0B RID: 23051
		void GetTypeAttr(out IntPtr ppTypeAttr);

		// Token: 0x06005A0C RID: 23052
		void GetTypeComp(out ITypeComp ppTComp);

		// Token: 0x06005A0D RID: 23053
		void GetFuncDesc(int index, out IntPtr ppFuncDesc);

		// Token: 0x06005A0E RID: 23054
		void GetVarDesc(int index, out IntPtr ppVarDesc);

		// Token: 0x06005A0F RID: 23055
		void GetNames(int memid, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] string[] rgBstrNames, int cMaxNames, out int pcNames);

		// Token: 0x06005A10 RID: 23056
		void GetRefTypeOfImplType(int index, out int href);

		// Token: 0x06005A11 RID: 23057
		void GetImplTypeFlags(int index, out IMPLTYPEFLAGS pImplTypeFlags);

		// Token: 0x06005A12 RID: 23058
		void GetIDsOfNames([MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 1)] [In] string[] rgszNames, int cNames, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] int[] pMemId);

		// Token: 0x06005A13 RID: 23059
		void Invoke([MarshalAs(UnmanagedType.IUnknown)] object pvInstance, int memid, short wFlags, ref DISPPARAMS pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, out int puArgErr);

		// Token: 0x06005A14 RID: 23060
		void GetDocumentation(int index, out string strName, out string strDocString, out int dwHelpContext, out string strHelpFile);

		// Token: 0x06005A15 RID: 23061
		void GetDllEntry(int memid, INVOKEKIND invKind, IntPtr pBstrDllName, IntPtr pBstrName, IntPtr pwOrdinal);

		// Token: 0x06005A16 RID: 23062
		void GetRefTypeInfo(int hRef, out ITypeInfo ppTI);

		// Token: 0x06005A17 RID: 23063
		void AddressOfMember(int memid, INVOKEKIND invKind, out IntPtr ppv);

		// Token: 0x06005A18 RID: 23064
		void CreateInstance([MarshalAs(UnmanagedType.IUnknown)] object pUnkOuter, [In] ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppvObj);

		// Token: 0x06005A19 RID: 23065
		void GetMops(int memid, out string pBstrMops);

		// Token: 0x06005A1A RID: 23066
		void GetContainingTypeLib(out ITypeLib ppTLB, out int pIndex);

		// Token: 0x06005A1B RID: 23067
		[PreserveSig]
		void ReleaseTypeAttr(IntPtr pTypeAttr);

		// Token: 0x06005A1C RID: 23068
		[PreserveSig]
		void ReleaseFuncDesc(IntPtr pFuncDesc);

		// Token: 0x06005A1D RID: 23069
		[PreserveSig]
		void ReleaseVarDesc(IntPtr pVarDesc);
	}
}
