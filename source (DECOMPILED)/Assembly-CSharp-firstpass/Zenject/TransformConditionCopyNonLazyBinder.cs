using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000054 RID: 84
	public class TransformConditionCopyNonLazyBinder : ConditionCopyNonLazyBinder
	{
		// Token: 0x0600025E RID: 606 RVA: 0x00006D93 File Offset: 0x00004F93
		public TransformConditionCopyNonLazyBinder(BindInfo bindInfo, GameObjectCreationParameters gameObjInfo)
			: base(bindInfo)
		{
			this.GameObjectInfo = gameObjInfo;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00006DA3 File Offset: 0x00004FA3
		// (set) Token: 0x06000260 RID: 608 RVA: 0x00006DAB File Offset: 0x00004FAB
		private protected GameObjectCreationParameters GameObjectInfo { protected get; private set; }

		// Token: 0x06000261 RID: 609 RVA: 0x00006DB4 File Offset: 0x00004FB4
		public ConditionCopyNonLazyBinder UnderTransform(Transform parent)
		{
			this.GameObjectInfo.ParentTransform = parent;
			return this;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00006DC3 File Offset: 0x00004FC3
		public ConditionCopyNonLazyBinder UnderTransform(Func<InjectContext, Transform> parentGetter)
		{
			this.GameObjectInfo.ParentTransformGetter = parentGetter;
			return this;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00006DD2 File Offset: 0x00004FD2
		public ConditionCopyNonLazyBinder UnderTransformGroup(string transformGroupname)
		{
			this.GameObjectInfo.GroupName = transformGroupname;
			return this;
		}
	}
}
