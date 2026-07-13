using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000056 RID: 86
	public class TransformScopeArgNonLazyBinder : ScopeArgNonLazyBinder
	{
		// Token: 0x0600026A RID: 618 RVA: 0x00006E2F File Offset: 0x0000502F
		public TransformScopeArgNonLazyBinder(BindInfo bindInfo, GameObjectCreationParameters gameObjectInfo)
			: base(bindInfo)
		{
			this.GameObjectInfo = gameObjectInfo;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00006E3F File Offset: 0x0000503F
		// (set) Token: 0x0600026C RID: 620 RVA: 0x00006E47 File Offset: 0x00005047
		private protected GameObjectCreationParameters GameObjectInfo { protected get; private set; }

		// Token: 0x0600026D RID: 621 RVA: 0x00006E50 File Offset: 0x00005050
		public ScopeArgNonLazyBinder UnderTransform(Transform parent)
		{
			this.GameObjectInfo.ParentTransform = parent;
			return this;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00006E5F File Offset: 0x0000505F
		public ScopeArgNonLazyBinder UnderTransform(Func<InjectContext, Transform> parentGetter)
		{
			this.GameObjectInfo.ParentTransformGetter = parentGetter;
			return this;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00006E6E File Offset: 0x0000506E
		public ScopeArgNonLazyBinder UnderTransformGroup(string transformGroupname)
		{
			this.GameObjectInfo.GroupName = transformGroupname;
			return this;
		}
	}
}
