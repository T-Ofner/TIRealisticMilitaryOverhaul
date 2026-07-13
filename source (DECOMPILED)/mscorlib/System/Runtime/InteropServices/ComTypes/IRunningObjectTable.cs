using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000983 RID: 2435
	[Guid("00000010-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IRunningObjectTable
	{
		// Token: 0x060059F7 RID: 23031
		int Register(int grfFlags, [MarshalAs(UnmanagedType.Interface)] object punkObject, IMoniker pmkObjectName);

		// Token: 0x060059F8 RID: 23032
		void Revoke(int dwRegister);

		// Token: 0x060059F9 RID: 23033
		[PreserveSig]
		int IsRunning(IMoniker pmkObjectName);

		// Token: 0x060059FA RID: 23034
		[PreserveSig]
		int GetObject(IMoniker pmkObjectName, [MarshalAs(UnmanagedType.Interface)] out object ppunkObject);

		// Token: 0x060059FB RID: 23035
		void NoteChangeTime(int dwRegister, ref FILETIME pfiletime);

		// Token: 0x060059FC RID: 23036
		[PreserveSig]
		int GetTimeOfLastChange(IMoniker pmkObjectName, out FILETIME pfiletime);

		// Token: 0x060059FD RID: 23037
		void EnumRunning(out IEnumMoniker ppenumMoniker);
	}
}
