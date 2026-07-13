using System;
using System.Collections.Generic;

namespace UnityEngine.Playables
{
	// Token: 0x020003F7 RID: 1015
	public interface IPlayableAsset
	{
		// Token: 0x0600229F RID: 8863
		Playable CreatePlayable(PlayableGraph graph, GameObject owner);

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060022A0 RID: 8864
		double duration { get; }

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060022A1 RID: 8865
		IEnumerable<PlayableBinding> outputs { get; }
	}
}
