using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000896 RID: 2198
	[FriendAccessAllowed]
	internal static class JitHelpers
	{
		// Token: 0x0600547A RID: 21626 RVA: 0x00127A15 File Offset: 0x00125C15
		internal static T UnsafeCast<T>(object o) where T : class
		{
			return Array.UnsafeMov<object, T>(o);
		}

		// Token: 0x0600547B RID: 21627 RVA: 0x00127A1D File Offset: 0x00125C1D
		internal static int UnsafeEnumCast<T>(T val) where T : struct
		{
			return Array.UnsafeMov<T, int>(val);
		}

		// Token: 0x0600547C RID: 21628 RVA: 0x00127A25 File Offset: 0x00125C25
		internal static long UnsafeEnumCastLong<T>(T val) where T : struct
		{
			return Array.UnsafeMov<T, long>(val);
		}
	}
}
