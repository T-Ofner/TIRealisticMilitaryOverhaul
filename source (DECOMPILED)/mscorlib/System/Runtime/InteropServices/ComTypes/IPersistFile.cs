using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000981 RID: 2433
	[Guid("0000010b-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IPersistFile
	{
		// Token: 0x060059E5 RID: 23013
		void GetClassID(out Guid pClassID);

		// Token: 0x060059E6 RID: 23014
		[PreserveSig]
		int IsDirty();

		// Token: 0x060059E7 RID: 23015
		void Load([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, int dwMode);

		// Token: 0x060059E8 RID: 23016
		void Save([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, [MarshalAs(UnmanagedType.Bool)] bool fRemember);

		// Token: 0x060059E9 RID: 23017
		void SaveCompleted([MarshalAs(UnmanagedType.LPWStr)] string pszFileName);

		// Token: 0x060059EA RID: 23018
		void GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string ppszFileName);
	}
}
