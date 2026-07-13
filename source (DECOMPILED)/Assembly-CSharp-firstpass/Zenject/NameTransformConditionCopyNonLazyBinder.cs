using System;

namespace Zenject
{
	// Token: 0x02000050 RID: 80
	public class NameTransformConditionCopyNonLazyBinder : TransformConditionCopyNonLazyBinder
	{
		// Token: 0x06000256 RID: 598 RVA: 0x00006D2F File Offset: 0x00004F2F
		public NameTransformConditionCopyNonLazyBinder(BindInfo bindInfo, GameObjectCreationParameters gameObjectInfo)
			: base(bindInfo, gameObjectInfo)
		{
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00006D39 File Offset: 0x00004F39
		public TransformConditionCopyNonLazyBinder WithGameObjectName(string gameObjectName)
		{
			base.GameObjectInfo.Name = gameObjectName;
			return this;
		}
	}
}
