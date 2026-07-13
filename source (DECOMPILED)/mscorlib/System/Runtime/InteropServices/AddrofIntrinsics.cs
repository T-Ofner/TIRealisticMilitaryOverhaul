using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000957 RID: 2391
	internal static class AddrofIntrinsics
	{
		// Token: 0x0600592A RID: 22826 RVA: 0x0012AE67 File Offset: 0x00129067
		internal static IntPtr AddrOf<T>(T ftn)
		{
			return Marshal.GetFunctionPointerForDelegate<T>(ftn);
		}
	}
}
