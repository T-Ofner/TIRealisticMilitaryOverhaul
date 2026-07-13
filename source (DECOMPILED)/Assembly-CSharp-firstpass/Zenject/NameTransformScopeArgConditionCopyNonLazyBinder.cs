using System;

namespace Zenject
{
	// Token: 0x02000051 RID: 81
	public class NameTransformScopeArgConditionCopyNonLazyBinder : TransformScopeArgConditionCopyNonLazyBinder
	{
		// Token: 0x06000258 RID: 600 RVA: 0x00006D48 File Offset: 0x00004F48
		public NameTransformScopeArgConditionCopyNonLazyBinder(BindInfo bindInfo, GameObjectCreationParameters gameObjectInfo)
			: base(bindInfo, gameObjectInfo)
		{
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00006D52 File Offset: 0x00004F52
		public TransformScopeArgConditionCopyNonLazyBinder WithGameObjectName(string gameObjectName)
		{
			base.GameObjectInfo.Name = gameObjectName;
			return this;
		}
	}
}
