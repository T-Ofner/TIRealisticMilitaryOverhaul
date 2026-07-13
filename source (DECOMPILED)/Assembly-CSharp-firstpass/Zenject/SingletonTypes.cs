using System;

namespace Zenject
{
	// Token: 0x02000102 RID: 258
	public enum SingletonTypes
	{
		// Token: 0x04000131 RID: 305
		FromNew,
		// Token: 0x04000132 RID: 306
		FromMethod,
		// Token: 0x04000133 RID: 307
		FromSubContainerMethod,
		// Token: 0x04000134 RID: 308
		FromSubContainerInstaller,
		// Token: 0x04000135 RID: 309
		FromInstance,
		// Token: 0x04000136 RID: 310
		FromPrefab,
		// Token: 0x04000137 RID: 311
		FromPrefabResource,
		// Token: 0x04000138 RID: 312
		FromFactory,
		// Token: 0x04000139 RID: 313
		FromGameObject,
		// Token: 0x0400013A RID: 314
		FromComponent,
		// Token: 0x0400013B RID: 315
		FromComponentGameObject,
		// Token: 0x0400013C RID: 316
		FromGetter,
		// Token: 0x0400013D RID: 317
		FromResolve,
		// Token: 0x0400013E RID: 318
		FromResource,
		// Token: 0x0400013F RID: 319
		FromNewScriptableObjectResource,
		// Token: 0x04000140 RID: 320
		FromSubContainerPrefab,
		// Token: 0x04000141 RID: 321
		FromSubContainerPrefabResource,
		// Token: 0x04000142 RID: 322
		FromScriptableObjectResource
	}
}
