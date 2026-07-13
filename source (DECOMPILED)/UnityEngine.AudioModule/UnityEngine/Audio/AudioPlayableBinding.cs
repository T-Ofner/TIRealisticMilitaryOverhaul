using System;
using UnityEngine.Playables;

namespace UnityEngine.Audio
{
	// Token: 0x02000029 RID: 41
	public static class AudioPlayableBinding
	{
		// Token: 0x060001BF RID: 447 RVA: 0x0000360C File Offset: 0x0000180C
		public static PlayableBinding Create(string name, Object key)
		{
			return PlayableBinding.CreateInternal(name, key, typeof(AudioSource), new PlayableBinding.CreateOutputMethod(AudioPlayableBinding.CreateAudioOutput));
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000363C File Offset: 0x0000183C
		private static PlayableOutput CreateAudioOutput(PlayableGraph graph, string name)
		{
			return AudioPlayableOutput.Create(graph, name, null);
		}
	}
}
