using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000933 RID: 2355
	[Obsolete]
	[Guid("0000010b-0000-0000-c000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIPersistFile
	{
		// Token: 0x0600572E RID: 22318
		void GetClassID(out Guid pClassID);

		// Token: 0x0600572F RID: 22319
		[PreserveSig]
		int IsDirty();

		// Token: 0x06005730 RID: 22320
		void Load([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, int dwMode);

		// Token: 0x06005731 RID: 22321
		void Save([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, [MarshalAs(UnmanagedType.Bool)] bool fRemember);

		// Token: 0x06005732 RID: 22322
		void SaveCompleted([MarshalAs(UnmanagedType.LPWStr)] string pszFileName);

		// Token: 0x06005733 RID: 22323
		void GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string ppszFileName);
	}
}
