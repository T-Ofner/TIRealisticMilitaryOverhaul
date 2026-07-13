using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000055 RID: 85
	public class TransformScopeArgConditionCopyNonLazyBinder : ScopeArgConditionCopyNonLazyBinder
	{
		// Token: 0x06000264 RID: 612 RVA: 0x00006DE1 File Offset: 0x00004FE1
		public TransformScopeArgConditionCopyNonLazyBinder(BindInfo bindInfo, GameObjectCreationParameters gameObjectInfo)
			: base(bindInfo)
		{
			this.GameObjectInfo = gameObjectInfo;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00006DF1 File Offset: 0x00004FF1
		// (set) Token: 0x06000266 RID: 614 RVA: 0x00006DF9 File Offset: 0x00004FF9
		private protected GameObjectCreationParameters GameObjectInfo { protected get; private set; }

		// Token: 0x06000267 RID: 615 RVA: 0x00006E02 File Offset: 0x00005002
		public ScopeArgConditionCopyNonLazyBinder UnderTransform(Transform parent)
		{
			this.GameObjectInfo.ParentTransform = parent;
			return this;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00006E11 File Offset: 0x00005011
		public ScopeArgConditionCopyNonLazyBinder UnderTransform(Func<InjectContext, Transform> parentGetter)
		{
			this.GameObjectInfo.ParentTransformGetter = parentGetter;
			return this;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00006E20 File Offset: 0x00005020
		public ScopeArgConditionCopyNonLazyBinder UnderTransformGroup(string transformGroupname)
		{
			this.GameObjectInfo.GroupName = transformGroupname;
			return this;
		}
	}
}
