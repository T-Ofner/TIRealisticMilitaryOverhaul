using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000935 RID: 2357
	[Obsolete]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("0000000c-0000-0000-c000-000000000046")]
	[ComImport]
	public interface UCOMIStream
	{
		// Token: 0x0600573B RID: 22331
		void Read([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] byte[] pv, int cb, IntPtr pcbRead);

		// Token: 0x0600573C RID: 22332
		void Write([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, int cb, IntPtr pcbWritten);

		// Token: 0x0600573D RID: 22333
		void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition);

		// Token: 0x0600573E RID: 22334
		void SetSize(long libNewSize);

		// Token: 0x0600573F RID: 22335
		void CopyTo(UCOMIStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten);

		// Token: 0x06005740 RID: 22336
		void Commit(int grfCommitFlags);

		// Token: 0x06005741 RID: 22337
		void Revert();

		// Token: 0x06005742 RID: 22338
		void LockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x06005743 RID: 22339
		void UnlockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x06005744 RID: 22340
		void Stat(out STATSTG pstatstg, int grfStatFlag);

		// Token: 0x06005745 RID: 22341
		void Clone(out UCOMIStream ppstm);
	}
}
