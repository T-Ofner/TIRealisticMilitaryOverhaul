using System;

namespace Zenject
{
	// Token: 0x02000084 RID: 132
	public interface IMemoryPool
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000329 RID: 809
		int NumTotal { get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600032A RID: 810
		int NumActive { get; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600032B RID: 811
		int NumInactive { get; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600032C RID: 812
		Type ItemType { get; }
	}
}
