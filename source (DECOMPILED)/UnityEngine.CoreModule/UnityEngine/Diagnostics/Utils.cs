using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.Diagnostics
{
	// Token: 0x0200040A RID: 1034
	[NativeHeader("Runtime/Export/Diagnostics/DiagnosticsUtils.bindings.h")]
	public static class Utils
	{
		// Token: 0x060023F0 RID: 9200
		[FreeFunction("DiagnosticsUtils_Bindings::ForceCrash", ThrowsException = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void ForceCrash(ForcedCrashCategory crashCategory);

		// Token: 0x060023F1 RID: 9201
		[FreeFunction("DiagnosticsUtils_Bindings::NativeAssert")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void NativeAssert(string message);

		// Token: 0x060023F2 RID: 9202
		[FreeFunction("DiagnosticsUtils_Bindings::NativeError")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void NativeError(string message);

		// Token: 0x060023F3 RID: 9203
		[FreeFunction("DiagnosticsUtils_Bindings::NativeWarning")]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void NativeWarning(string message);
	}
}
