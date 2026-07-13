using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000057 RID: 87
	public class TransformScopeConditionCopyNonLazyBinder : ScopeConditionCopyNonLazyBinder
	{
		// Token: 0x06000270 RID: 624 RVA: 0x00006E7D File Offset: 0x0000507D
		public TransformScopeConditionCopyNonLazyBinder(BindInfo bindInfo, GameObjectCreationParameters gameObjectInfo)
			: base(bindInfo)
		{
			this.GameObjectInfo = gameObjectInfo;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00006E8D File Offset: 0x0000508D
		// (set) Token: 0x06000272 RID: 626 RVA: 0x00006E95 File Offset: 0x00005095
		private protected GameObjectCreationParameters GameObjectInfo { protected get; private set; }

		// Token: 0x06000273 RID: 627 RVA: 0x00006E9E File Offset: 0x0000509E
		public ScopeConditionCopyNonLazyBinder UnderTransform(Transform parent)
		{
			this.GameObjectInfo.ParentTransform = parent;
			return this;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00006EAD File Offset: 0x000050AD
		public ScopeConditionCopyNonLazyBinder UnderTransform(Func<InjectContext, Transform> parentGetter)
		{
			this.GameObjectInfo.ParentTransformGetter = parentGetter;
			return this;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00006EBC File Offset: 0x000050BC
		public ScopeConditionCopyNonLazyBinder UnderTransformGroup(string transformGroupname)
		{
			this.GameObjectInfo.GroupName = transformGroupname;
			return this;
		}
	}
}
