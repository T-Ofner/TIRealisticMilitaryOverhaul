using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.LowLevel
{
	// Token: 0x020002C3 RID: 707
	[NativeType(Header = "Runtime/Misc/PlayerLoop.h")]
	[RequiredByNativeCode]
	[MovedFrom("UnityEngine.Experimental.LowLevel")]
	internal struct PlayerLoopSystemInternal
	{
		// Token: 0x04000933 RID: 2355
		public Type type;

		// Token: 0x04000934 RID: 2356
		public PlayerLoopSystem.UpdateFunction updateDelegate;

		// Token: 0x04000935 RID: 2357
		public IntPtr updateFunction;

		// Token: 0x04000936 RID: 2358
		public IntPtr loopConditionFunction;

		// Token: 0x04000937 RID: 2359
		public int numSubSystems;
	}
}
