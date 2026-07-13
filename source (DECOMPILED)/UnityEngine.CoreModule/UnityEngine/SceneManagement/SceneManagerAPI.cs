using System;

namespace UnityEngine.SceneManagement
{
	// Token: 0x020002BB RID: 699
	public class SceneManagerAPI
	{
		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001C44 RID: 7236 RVA: 0x0002DC82 File Offset: 0x0002BE82
		internal static SceneManagerAPI ActiveAPI
		{
			get
			{
				return SceneManagerAPI.overrideAPI ?? SceneManagerAPI.s_DefaultAPI;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x0002DC92 File Offset: 0x0002BE92
		// (set) Token: 0x06001C46 RID: 7238 RVA: 0x0002DC99 File Offset: 0x0002BE99
		public static SceneManagerAPI overrideAPI { get; set; }

		// Token: 0x06001C47 RID: 7239 RVA: 0x00018CE2 File Offset: 0x00016EE2
		protected internal SceneManagerAPI()
		{
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x0002DCA1 File Offset: 0x0002BEA1
		protected internal virtual int GetNumScenesInBuildSettings()
		{
			return SceneManagerAPIInternal.GetNumScenesInBuildSettings();
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x0002DCA8 File Offset: 0x0002BEA8
		protected internal virtual Scene GetSceneByBuildIndex(int buildIndex)
		{
			return SceneManagerAPIInternal.GetSceneByBuildIndex(buildIndex);
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x0002DCB0 File Offset: 0x0002BEB0
		protected internal virtual AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
		{
			return SceneManagerAPIInternal.LoadSceneAsyncNameIndexInternal(sceneName, sceneBuildIndex, parameters, mustCompleteNextFrame);
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x0002DCBC File Offset: 0x0002BEBC
		protected internal virtual AsyncOperation UnloadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess)
		{
			return SceneManagerAPIInternal.UnloadSceneNameIndexInternal(sceneName, sceneBuildIndex, immediately, options, out outSuccess);
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x0002DCCA File Offset: 0x0002BECA
		protected internal virtual AsyncOperation LoadFirstScene(bool mustLoadAsync)
		{
			return null;
		}

		// Token: 0x04000920 RID: 2336
		private static SceneManagerAPI s_DefaultAPI = new SceneManagerAPI();
	}
}
