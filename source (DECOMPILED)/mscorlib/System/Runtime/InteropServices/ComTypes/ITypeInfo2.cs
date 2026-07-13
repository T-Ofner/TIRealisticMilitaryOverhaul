using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x020009A0 RID: 2464
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("00020412-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ITypeInfo2 : ITypeInfo
	{
		// Token: 0x06005A1E RID: 23070
		void GetTypeAttr(out IntPtr ppTypeAttr);

		// Token: 0x06005A1F RID: 23071
		void GetTypeComp(out ITypeComp ppTComp);

		// Token: 0x06005A20 RID: 23072
		void GetFuncDesc(int index, out IntPtr ppFuncDesc);

		// Token: 0x06005A21 RID: 23073
		void GetVarDesc(int index, out IntPtr ppVarDesc);

		// Token: 0x06005A22 RID: 23074
		void GetNames(int memid, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] string[] rgBstrNames, int cMaxNames, out int pcNames);

		// Token: 0x06005A23 RID: 23075
		void GetRefTypeOfImplType(int index, out int href);

		// Token: 0x06005A24 RID: 23076
		void GetImplTypeFlags(int index, out IMPLTYPEFLAGS pImplTypeFlags);

		// Token: 0x06005A25 RID: 23077
		void GetIDsOfNames([MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 1)] [In] string[] rgszNames, int cNames, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] int[] pMemId);

		// Token: 0x06005A26 RID: 23078
		void Invoke([MarshalAs(UnmanagedType.IUnknown)] object pvInstance, int memid, short wFlags, ref DISPPARAMS pDispParams, IntPtr pVarResult, IntPtr pExcepInfo, out int puArgErr);

		// Token: 0x06005A27 RID: 23079
		void GetDocumentation(int index, out string strName, out string strDocString, out int dwHelpContext, out string strHelpFile);

		// Token: 0x06005A28 RID: 23080
		void GetDllEntry(int memid, INVOKEKIND invKind, IntPtr pBstrDllName, IntPtr pBstrName, IntPtr pwOrdinal);

		// Token: 0x06005A29 RID: 23081
		void GetRefTypeInfo(int hRef, out ITypeInfo ppTI);

		// Token: 0x06005A2A RID: 23082
		void AddressOfMember(int memid, INVOKEKIND invKind, out IntPtr ppv);

		// Token: 0x06005A2B RID: 23083
		void CreateInstance([MarshalAs(UnmanagedType.IUnknown)] object pUnkOuter, [In] ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppvObj);

		// Token: 0x06005A2C RID: 23084
		void GetMops(int memid, out string pBstrMops);

		// Token: 0x06005A2D RID: 23085
		void GetContainingTypeLib(out ITypeLib ppTLB, out int pIndex);

		// Token: 0x06005A2E RID: 23086
		[PreserveSig]
		void ReleaseTypeAttr(IntPtr pTypeAttr);

		// Token: 0x06005A2F RID: 23087
		[PreserveSig]
		void ReleaseFuncDesc(IntPtr pFuncDesc);

		// Token: 0x06005A30 RID: 23088
		[PreserveSig]
		void ReleaseVarDesc(IntPtr pVarDesc);

		// Token: 0x06005A31 RID: 23089
		void GetTypeKind(out TYPEKIND pTypeKind);

		// Token: 0x06005A32 RID: 23090
		void GetTypeFlags(out int pTypeFlags);

		// Token: 0x06005A33 RID: 23091
		void GetFuncIndexOfMemId(int memid, INVOKEKIND invKind, out int pFuncIndex);

		// Token: 0x06005A34 RID: 23092
		void GetVarIndexOfMemId(int memid, out int pVarIndex);

		// Token: 0x06005A35 RID: 23093
		void GetCustData(ref Guid guid, out object pVarVal);

		// Token: 0x06005A36 RID: 23094
		void GetFuncCustData(int index, ref Guid guid, out object pVarVal);

		// Token: 0x06005A37 RID: 23095
		void GetParamCustData(int indexFunc, int indexParam, ref Guid guid, out object pVarVal);

		// Token: 0x06005A38 RID: 23096
		void GetVarCustData(int index, ref Guid guid, out object pVarVal);

		// Token: 0x06005A39 RID: 23097
		void GetImplTypeCustData(int index, ref Guid guid, out object pVarVal);

		// Token: 0x06005A3A RID: 23098
		[LCIDConversion(1)]
		void GetDocumentation2(int memid, out string pbstrHelpString, out int pdwHelpStringContext, out string pbstrHelpStringDll);

		// Token: 0x06005A3B RID: 23099
		void GetAllCustData(IntPtr pCustData);

		// Token: 0x06005A3C RID: 23100
		void GetAllFuncCustData(int index, IntPtr pCustData);

		// Token: 0x06005A3D RID: 23101
		void GetAllParamCustData(int indexFunc, int indexParam, IntPtr pCustData);

		// Token: 0x06005A3E RID: 23102
		void GetAllVarCustData(int index, IntPtr pCustData);

		// Token: 0x06005A3F RID: 23103
		void GetAllImplTypeCustData(int index, IntPtr pCustData);
	}
}
