using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200048C RID: 1164
	[NullableContext(2)]
	[Nullable(0)]
	internal static class MarshalEx
	{
		// Token: 0x0600199B RID: 6555 RVA: 0x00054321 File Offset: 0x00052521
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetLastPInvokeError()
		{
			return Marshal.GetLastWin32Error();
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x00054328 File Offset: 0x00052528
		public static void SetLastPInvokeError(int error)
		{
			Action<int> marshal_SetLastWin32Error = MarshalEx.Marshal_SetLastWin32Error;
			if (marshal_SetLastWin32Error == null)
			{
				throw new PlatformNotSupportedException("Cannot set last P/Invoke error (no method Marshal.SetLastWin32Error or Marshal.SetLastPInvokeError)");
			}
			marshal_SetLastWin32Error(error);
		}

		// Token: 0x04001085 RID: 4229
		private static readonly MethodInfo Marshal_SetLastWin32Error_Meth = typeof(Marshal).GetMethod("SetLastPInvokeError", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) ?? typeof(Marshal).GetMethod("SetLastWin32Error", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

		// Token: 0x04001086 RID: 4230
		private static readonly Action<int> Marshal_SetLastWin32Error = ((MarshalEx.Marshal_SetLastWin32Error_Meth == null) ? null : ((Action<int>)Delegate.CreateDelegate(typeof(Action<int>), MarshalEx.Marshal_SetLastWin32Error_Meth)));
	}
}
