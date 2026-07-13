using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001E1 RID: 481
	[NativeHeader("Runtime/Mono/Coroutine.h")]
	[RequiredByNativeCode]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class Coroutine : YieldInstruction
	{
		// Token: 0x06001512 RID: 5394 RVA: 0x000220C0 File Offset: 0x000202C0
		private Coroutine()
		{
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000220CC File Offset: 0x000202CC
		~Coroutine()
		{
			Coroutine.ReleaseCoroutine(this.m_Ptr);
		}

		// Token: 0x06001514 RID: 5396
		[FreeFunction("Coroutine::CleanupCoroutineGC", true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ReleaseCoroutine(IntPtr ptr);

		// Token: 0x04000753 RID: 1875
		internal IntPtr m_Ptr;
	}
}
