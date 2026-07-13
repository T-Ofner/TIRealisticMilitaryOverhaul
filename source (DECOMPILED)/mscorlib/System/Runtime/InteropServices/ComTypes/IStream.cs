using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000985 RID: 2437
	[Guid("0000000c-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IStream
	{
		// Token: 0x060059FE RID: 23038
		void Read([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] byte[] pv, int cb, IntPtr pcbRead);

		// Token: 0x060059FF RID: 23039
		void Write([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] pv, int cb, IntPtr pcbWritten);

		// Token: 0x06005A00 RID: 23040
		void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition);

		// Token: 0x06005A01 RID: 23041
		void SetSize(long libNewSize);

		// Token: 0x06005A02 RID: 23042
		void CopyTo(IStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten);

		// Token: 0x06005A03 RID: 23043
		void Commit(int grfCommitFlags);

		// Token: 0x06005A04 RID: 23044
		void Revert();

		// Token: 0x06005A05 RID: 23045
		void LockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x06005A06 RID: 23046
		void UnlockRegion(long libOffset, long cb, int dwLockType);

		// Token: 0x06005A07 RID: 23047
		void Stat(out STATSTG pstatstg, int grfStatFlag);

		// Token: 0x06005A08 RID: 23048
		void Clone(out IStream ppstm);
	}
}
