using System;

namespace UnityEngine.SceneManagement
{
	// Token: 0x020002C0 RID: 704
	[Serializable]
	public struct CreateSceneParameters
	{
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001C90 RID: 7312 RVA: 0x0002E390 File Offset: 0x0002C590
		// (set) Token: 0x06001C91 RID: 7313 RVA: 0x0002E3A8 File Offset: 0x0002C5A8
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

		// Token: 0x06001C92 RID: 7314 RVA: 0x0002E3A8 File Offset: 0x0002C5A8
		public CreateSceneParameters(LocalPhysicsMode physicsMode)
		{
			this.m_LocalPhysicsMode = physicsMode;
		}

		// Token: 0x0400092F RID: 2351
		[SerializeField]
		private LocalPhysicsMode m_LocalPhysicsMode;
	}
}
