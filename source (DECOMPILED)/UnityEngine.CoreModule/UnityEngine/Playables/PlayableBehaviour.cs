using System;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x020003F9 RID: 1017
	[RequiredByNativeCode]
	[Serializable]
	public abstract class PlayableBehaviour : IPlayableBehaviour, ICloneable
	{
		// Token: 0x060022A8 RID: 8872 RVA: 0x00018CE2 File Offset: 0x00016EE2
		public PlayableBehaviour()
		{
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void OnGraphStart(Playable playable)
		{
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void OnGraphStop(Playable playable)
		{
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void OnPlayableCreate(Playable playable)
		{
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void OnPlayableDestroy(Playable playable)
		{
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x00004097 File Offset: 0x00002297
		[Obsolete("OnBehaviourDelay is obsolete; use a custom ScriptPlayable to implement this feature", false)]
		public virtual void OnBehaviourDelay(Playable playable, FrameData info)
		{
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void OnBehaviourPlay(Playable playable, FrameData info)
		{
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void OnBehaviourPause(Playable playable, FrameData info)
		{
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void PrepareData(Playable playable, FrameData info)
		{
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void PrepareFrame(Playable playable, FrameData info)
		{
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x00004097 File Offset: 0x00002297
		public virtual void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x0003A5D4 File Offset: 0x000387D4
		public virtual object Clone()
		{
			return base.MemberwiseClone();
		}
	}
}
