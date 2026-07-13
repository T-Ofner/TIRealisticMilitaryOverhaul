using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000934 RID: 2356
	[Obsolete]
	[Guid("00000010-0000-0000-c000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIRunningObjectTable
	{
		// Token: 0x06005734 RID: 22324
		void Register(int grfFlags, [MarshalAs(UnmanagedType.Interface)] object punkObject, UCOMIMoniker pmkObjectName, out int pdwRegister);

		// Token: 0x06005735 RID: 22325
		void Revoke(int dwRegister);

		// Token: 0x06005736 RID: 22326
		void IsRunning(UCOMIMoniker pmkObjectName);

		// Token: 0x06005737 RID: 22327
		void GetObject(UCOMIMoniker pmkObjectName, [MarshalAs(UnmanagedType.Interface)] out object ppunkObject);

		// Token: 0x06005738 RID: 22328
		void NoteChangeTime(int dwRegister, ref FILETIME pfiletime);

		// Token: 0x06005739 RID: 22329
		void GetTimeOfLastChange(UCOMIMoniker pmkObjectName, out FILETIME pfiletime);

		// Token: 0x0600573A RID: 22330
		void EnumRunning(out UCOMIEnumMoniker ppenumMoniker);
	}
}
