using System;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x0200042B RID: 1067
	[RequiredByNativeCode]
	internal class ScriptableRuntimeReflectionSystemWrapper
	{
		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06002473 RID: 9331 RVA: 0x0003D6BB File Offset: 0x0003B8BB
		// (set) Token: 0x06002474 RID: 9332 RVA: 0x0003D6C3 File Offset: 0x0003B8C3
		internal IScriptableRuntimeReflectionSystem implementation { get; set; }

		// Token: 0x06002475 RID: 9333 RVA: 0x0003D6CC File Offset: 0x0003B8CC
		[RequiredByNativeCode]
		private void Internal_ScriptableRuntimeReflectionSystemWrapper_TickRealtimeProbes(out bool result)
		{
			result = this.implementation != null && this.implementation.TickRealtimeProbes();
		}
	}
}
