using System;

namespace Zenject
{
	// Token: 0x02000052 RID: 82
	public class NameTransformScopeArgNonLazyBinder : TransformScopeArgNonLazyBinder
	{
		// Token: 0x0600025A RID: 602 RVA: 0x00006D61 File Offset: 0x00004F61
		public NameTransformScopeArgNonLazyBinder(BindInfo bindInfo, GameObjectCreationParameters gameObjectInfo)
			: base(bindInfo, gameObjectInfo)
		{
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00006D6B File Offset: 0x00004F6B
		public TransformScopeArgNonLazyBinder WithGameObjectName(string gameObjectName)
		{
			base.GameObjectInfo.Name = gameObjectName;
			return this;
		}
	}
}
