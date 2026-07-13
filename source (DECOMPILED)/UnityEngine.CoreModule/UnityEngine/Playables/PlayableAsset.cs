using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UnityEngine.Playables
{
	// Token: 0x020003F8 RID: 1016
	[RequiredByNativeCode]
	[AssetFileNameExtension("playable", new string[] { })]
	[Serializable]
	public abstract class PlayableAsset : ScriptableObject, IPlayableAsset
	{
		// Token: 0x060022A2 RID: 8866
		public abstract Playable CreatePlayable(PlayableGraph graph, GameObject owner);

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060022A3 RID: 8867 RVA: 0x0003A544 File Offset: 0x00038744
		public virtual double duration
		{
			get
			{
				return PlayableBinding.DefaultDuration;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x0003A55C File Offset: 0x0003875C
		public virtual IEnumerable<PlayableBinding> outputs
		{
			get
			{
				return PlayableBinding.None;
			}
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x0003A574 File Offset: 0x00038774
		[RequiredByNativeCode]
		internal unsafe static void Internal_CreatePlayable(PlayableAsset asset, PlayableGraph graph, GameObject go, IntPtr ptr)
		{
			bool flag = asset == null;
			Playable playable;
			if (flag)
			{
				playable = Playable.Null;
			}
			else
			{
				playable = asset.CreatePlayable(graph, go);
			}
			Playable* ptr2 = (Playable*)ptr.ToPointer();
			*ptr2 = playable;
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x0003A5B0 File Offset: 0x000387B0
		[RequiredByNativeCode]
		internal unsafe static void Internal_GetPlayableAssetDuration(PlayableAsset asset, IntPtr ptrToDouble)
		{
			double duration = asset.duration;
			double* ptr = (double*)ptrToDouble.ToPointer();
			*ptr = duration;
		}
	}
}
