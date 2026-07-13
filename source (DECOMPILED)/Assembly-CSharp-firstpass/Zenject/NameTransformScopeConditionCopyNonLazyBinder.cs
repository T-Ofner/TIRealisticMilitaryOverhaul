using System;

namespace Zenject
{
	// Token: 0x02000053 RID: 83
	public class NameTransformScopeConditionCopyNonLazyBinder : TransformScopeConditionCopyNonLazyBinder
	{
		// Token: 0x0600025C RID: 604 RVA: 0x00006D7A File Offset: 0x00004F7A
		public NameTransformScopeConditionCopyNonLazyBinder(BindInfo bindInfo, GameObjectCreationParameters gameObjectInfo)
			: base(bindInfo, gameObjectInfo)
		{
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00006D84 File Offset: 0x00004F84
		public TransformScopeConditionCopyNonLazyBinder WithGameObjectName(string gameObjectName)
		{
			base.GameObjectInfo.Name = gameObjectName;
			return this;
		}
	}
}
