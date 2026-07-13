using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200092B RID: 2347
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Obsolete]
	[Guid("0000000e-0000-0000-c000-000000000046")]
	[ComImport]
	public interface UCOMIBindCtx
	{
		// Token: 0x060056F9 RID: 22265
		void RegisterObjectBound([MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x060056FA RID: 22266
		void RevokeObjectBound([MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x060056FB RID: 22267
		void ReleaseBoundObjects();

		// Token: 0x060056FC RID: 22268
		void SetBindOptions([In] ref BIND_OPTS pbindopts);

		// Token: 0x060056FD RID: 22269
		void GetBindOptions(ref BIND_OPTS pbindopts);

		// Token: 0x060056FE RID: 22270
		void GetRunningObjectTable(out UCOMIRunningObjectTable pprot);

		// Token: 0x060056FF RID: 22271
		void RegisterObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey, [MarshalAs(UnmanagedType.Interface)] object punk);

		// Token: 0x06005700 RID: 22272
		void GetObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

		// Token: 0x06005701 RID: 22273
		void EnumObjectParam(out UCOMIEnumString ppenum);

		// Token: 0x06005702 RID: 22274
		void RevokeObjectParam([MarshalAs(UnmanagedType.LPWStr)] string pszKey);
	}
}
