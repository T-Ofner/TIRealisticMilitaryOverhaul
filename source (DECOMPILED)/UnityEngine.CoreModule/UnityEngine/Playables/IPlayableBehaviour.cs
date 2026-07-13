using System;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x020003F2 RID: 1010
	public interface IPlayableBehaviour
	{
		// Token: 0x0600228C RID: 8844
		[RequiredByNativeCode]
		void OnGraphStart(Playable playable);

		// Token: 0x0600228D RID: 8845
		[RequiredByNativeCode]
		void OnGraphStop(Playable playable);

		// Token: 0x0600228E RID: 8846
		[RequiredByNativeCode]
		void OnPlayableCreate(Playable playable);

		// Token: 0x0600228F RID: 8847
		[RequiredByNativeCode]
		void OnPlayableDestroy(Playable playable);

		// Token: 0x06002290 RID: 8848
		[RequiredByNativeCode]
		void OnBehaviourPlay(Playable playable, FrameData info);

		// Token: 0x06002291 RID: 8849
		[RequiredByNativeCode]
		void OnBehaviourPause(Playable playable, FrameData info);

		// Token: 0x06002292 RID: 8850
		[RequiredByNativeCode]
		void PrepareFrame(Playable playable, FrameData info);

		// Token: 0x06002293 RID: 8851
		[RequiredByNativeCode]
		void ProcessFrame(Playable playable, FrameData info, object playerData);
	}
}
