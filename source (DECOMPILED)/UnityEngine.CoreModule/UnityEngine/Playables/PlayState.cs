using System;

namespace UnityEngine.Playables
{
	// Token: 0x02000401 RID: 1025
	public enum PlayState
	{
		// Token: 0x04000D00 RID: 3328
		Paused,
		// Token: 0x04000D01 RID: 3329
		Playing,
		// Token: 0x04000D02 RID: 3330
		[Obsolete("Delayed is obsolete; use a custom ScriptPlayable to implement this feature", false)]
		Delayed
	}
}
