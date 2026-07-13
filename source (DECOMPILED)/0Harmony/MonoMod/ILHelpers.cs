using System;
using System.Runtime.CompilerServices;

namespace MonoMod
{
	// Token: 0x020007DA RID: 2010
	internal static class ILHelpers
	{
		// Token: 0x06002598 RID: 9624 RVA: 0x00082F03 File Offset: 0x00081103
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T TailCallDelegatePtr<T>(IntPtr source)
		{
			return calli(T(), source);
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x00082F0B File Offset: 0x0008110B
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T TailCallFunc<T>(Func<T> func)
		{
			return func();
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x00082F18 File Offset: 0x00081118
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static ref T ObjectAsRef<T>(object obj)
		{
			fixed (object obj2 = obj)
			{
				T** ptr = (T**)(&obj2);
				return *(IntPtr*)ptr;
			}
		}
	}
}
