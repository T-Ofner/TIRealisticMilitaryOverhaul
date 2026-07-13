using System;
using UnityEngine.Playables;

namespace UnityEngine.Experimental.Playables
{
	// Token: 0x02000424 RID: 1060
	public static class TexturePlayableBinding
	{
		// Token: 0x06002454 RID: 9300 RVA: 0x0003D3C4 File Offset: 0x0003B5C4
		public static PlayableBinding Create(string name, Object key)
		{
			return PlayableBinding.CreateInternal(name, key, typeof(RenderTexture), new PlayableBinding.CreateOutputMethod(TexturePlayableBinding.CreateTextureOutput));
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x0003D3F4 File Offset: 0x0003B5F4
		private static PlayableOutput CreateTextureOutput(PlayableGraph graph, string name)
		{
			return TexturePlayableOutput.Create(graph, name, null);
		}
	}
}
