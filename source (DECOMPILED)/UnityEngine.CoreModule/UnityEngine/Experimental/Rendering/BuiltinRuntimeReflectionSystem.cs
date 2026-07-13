using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000427 RID: 1063
	[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
	internal class BuiltinRuntimeReflectionSystem : IScriptableRuntimeReflectionSystem, IDisposable
	{
		// Token: 0x06002461 RID: 9313 RVA: 0x0003D534 File Offset: 0x0003B734
		public bool TickRealtimeProbes()
		{
			return BuiltinRuntimeReflectionSystem.BuiltinUpdate();
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x0003D54B File Offset: 0x0003B74B
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x00004097 File Offset: 0x00002297
		private void Dispose(bool disposing)
		{
		}

		// Token: 0x06002464 RID: 9316
		[StaticAccessor("GetReflectionProbes()", Type = StaticAccessorType.Dot)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool BuiltinUpdate();

		// Token: 0x06002465 RID: 9317 RVA: 0x0003D558 File Offset: 0x0003B758
		[RequiredByNativeCode]
		private static BuiltinRuntimeReflectionSystem Internal_BuiltinRuntimeReflectionSystem_New()
		{
			return new BuiltinRuntimeReflectionSystem();
		}
	}
}
