using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000973 RID: 2419
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("0000000e-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IBindCtx
	{
		// Token: 0x060059A4 RID: 22948
		void RegisterObjectBound([MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x060059A5 RID: 22949
		void RevokeObjectBound([MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x060059A6 RID: 22950
		void ReleaseBoundObjects();

		// Token: 0x060059A7 RID: 22951
		void SetBindOptions([In] ref BIND_OPTS pbindopts);

		// Token: 0x060059A8 RID: 22952
		void GetBindOptions(ref BIND_OPTS pbindopts);

		// Token: 0x060059A9 RID: 22953
		void GetRunningObjectTable(out IRunningObjectTable pprot);

		// Token: 0x060059AA RID: 22954
		void RegisterObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey, [MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x060059AB RID: 22955
		void GetObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

		// Token: 0x060059AC RID: 22956
		void EnumObjectParam(out IEnumString ppenum);

		// Token: 0x060059AD RID: 22957
		[PreserveSig]
		int RevokeObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey);
	}
}
