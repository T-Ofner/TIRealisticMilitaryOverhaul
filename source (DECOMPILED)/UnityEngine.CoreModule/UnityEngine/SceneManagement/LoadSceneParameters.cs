using System;

namespace UnityEngine.SceneManagement
{
	// Token: 0x020002BF RID: 703
	[Serializable]
	public struct LoadSceneParameters
	{
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001C8A RID: 7306 RVA: 0x0002E328 File Offset: 0x0002C528
		// (set) Token: 0x06001C8B RID: 7307 RVA: 0x0002E340 File Offset: 0x0002C540
		public LoadSceneMode loadSceneMode
		{
			get
			{
				return this.m_LoadSceneMode;
			}
			set
			{
				this.m_LoadSceneMode = value;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001C8C RID: 7308 RVA: 0x0002E34C File Offset: 0x0002C54C
		// (set) Token: 0x06001C8D RID: 7309 RVA: 0x0002E364 File Offset: 0x0002C564
		public LocalPhysicsMode localPhysicsMode
		{
			get
			{
				return this.m_LocalPhysicsMode;
			}
			set
			{
				this.m_LocalPhysicsMode = value;
			}
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x0002E36E File Offset: 0x0002C56E
		public LoadSceneParameters(LoadSceneMode mode)
		{
			this.m_LoadSceneMode = mode;
			this.m_LocalPhysicsMode = LocalPhysicsMode.None;
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x0002E37F File Offset: 0x0002C57F
		public LoadSceneParameters(LoadSceneMode mode, LocalPhysicsMode physicsMode)
		{
			this.m_LoadSceneMode = mode;
			this.m_LocalPhysicsMode = physicsMode;
		}

		// Token: 0x0400092D RID: 2349
		[SerializeField]
		private LoadSceneMode m_LoadSceneMode;

		// Token: 0x0400092E RID: 2350
		[SerializeField]
		private LocalPhysicsMode m_LocalPhysicsMode;
	}
}
