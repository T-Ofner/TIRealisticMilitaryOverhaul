using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.LowLevel
{
	// Token: 0x020002C4 RID: 708
	[MovedFrom("UnityEngine.Experimental.LowLevel")]
	public struct PlayerLoopSystem
	{
		// Token: 0x06001C95 RID: 7317 RVA: 0x0002E3B2 File Offset: 0x0002C5B2
		public override string ToString()
		{
			return this.type.Name;
		}

		// Token: 0x04000938 RID: 2360
		public Type type;

		// Token: 0x04000939 RID: 2361
		public PlayerLoopSystem[] subSystemList;

		// Token: 0x0400093A RID: 2362
		public PlayerLoopSystem.UpdateFunction updateDelegate;

		// Token: 0x0400093B RID: 2363
		public IntPtr updateFunction;

		// Token: 0x0400093C RID: 2364
		public IntPtr loopConditionFunction;

		// Token: 0x020002C5 RID: 709
		// (Invoke) Token: 0x06001C97 RID: 7319
		public delegate void UpdateFunction();
	}
}
