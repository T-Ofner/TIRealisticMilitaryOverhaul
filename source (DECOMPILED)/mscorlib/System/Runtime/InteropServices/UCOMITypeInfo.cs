using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000909 RID: 2313
	[Guid("00020401-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Obsolete("Use System.Runtime.InteropServices.ComTypes.ITypeInfo instead. http://go.microsoft.com/fwlink/?linkid=14202", false)]
	[ComImport]
	public interface UCOMITypeInfo
	{
		// Token: 0x060055BC RID: 21948
		void GetTypeAttr(out IntPtr ppTypeAttr);

		// Token: 0x060055BD RID: 21949
		void GetTypeComp(out UCOMITypeComp ppTComp);

		// Token: 0x060055BE RID: 21950
		void GetFuncDesc(int index, out IntPtr ppFuncDesc);

		// Token: 0x060055BF RID: 21951
		void GetVarDesc(int index, out IntPtr ppVarDesc);

		// Token: 0x060055C0 RID: 21952
		void GetNames(int memid, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [Out] string[] rgBstrNames, int cMaxNames, out int pcNames);

		// Token: 0x060055C1 RID: 21953
		void GetRefTypeOfImplType(int index, out int href);

		// Token: 0x060055C2 RID: 21954
		void GetImplTypeFlags(int index, out int pImplTypeFlags);

		// Token: 0x060055C3 RID: 21955
		void GetIDsOfNames([MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr, SizeParamIndex = 1)] [In] string[] rgszNames, int cNames, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] int[] pMemId);

		// Token: 0x060055C4 RID: 21956
		void Invoke([MarshalAs(UnmanagedType.IUnknown)] object pvInstance, int memid, short wFlags, ref DISPPARAMS pDispParams, out object pVarResult, out EXCEPINFO pExcepInfo, out int puArgErr);

		// Token: 0x060055C5 RID: 21957
		void GetDocumentation(int index, out string strName, out string strDocString, out int dwHelpContext, out string strHelpFile);

		// Token: 0x060055C6 RID: 21958
		void GetDllEntry(int memid, INVOKEKIND invKind, out string pBstrDllName, out string pBstrName, out short pwOrdinal);

		// Token: 0x060055C7 RID: 21959
		void GetRefTypeInfo(int hRef, out UCOMITypeInfo ppTI);

		// Token: 0x060055C8 RID: 21960
		void AddressOfMember(int memid, INVOKEKIND invKind, out IntPtr ppv);

		// Token: 0x060055C9 RID: 21961
		void CreateInstance([MarshalAs(UnmanagedType.IUnknown)] object pUnkOuter, ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppvObj);

		// Token: 0x060055CA RID: 21962
		void GetMops(int memid, out string pBstrMops);

		// Token: 0x060055CB RID: 21963
		void GetContainingTypeLib(out UCOMITypeLib ppTLB, out int pIndex);

		// Token: 0x060055CC RID: 21964
		void ReleaseTypeAttr(IntPtr pTypeAttr);

		// Token: 0x060055CD RID: 21965
		void ReleaseFuncDesc(IntPtr pFuncDesc);

		// Token: 0x060055CE RID: 21966
		void ReleaseVarDesc(IntPtr pVarDesc);
	}
}
