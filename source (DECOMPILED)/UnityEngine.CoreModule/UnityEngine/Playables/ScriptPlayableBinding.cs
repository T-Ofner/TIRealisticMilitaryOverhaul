using System;

namespace UnityEngine.Playables
{
	// Token: 0x02000407 RID: 1031
	public static class ScriptPlayableBinding
	{
		// Token: 0x060023E8 RID: 9192 RVA: 0x0003BD9C File Offset: 0x00039F9C
		public static PlayableBinding Create(string name, Object key, Type type)
		{
			return PlayableBinding.CreateInternal(name, key, type, new PlayableBinding.CreateOutputMethod(ScriptPlayableBinding.CreateScriptOutput));
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x0003BDC4 File Offset: 0x00039FC4
		private static PlayableOutput CreateScriptOutput(PlayableGraph graph, string name)
		{
			return ScriptPlayableOutput.Create(graph, name);
		}
	}
}
