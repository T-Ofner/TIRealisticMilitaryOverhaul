using System;

namespace UnityEngine
{
	// Token: 0x02000108 RID: 264
	[AttributeUsage(AttributeTargets.Method)]
	public class BeforeRenderOrderAttribute : Attribute
	{
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x0000B3D7 File Offset: 0x000095D7
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x0000B3DF File Offset: 0x000095DF
		public int order { get; private set; }

		// Token: 0x06000752 RID: 1874 RVA: 0x0000B3E8 File Offset: 0x000095E8
		public BeforeRenderOrderAttribute(int order)
		{
			this.order = order;
		}
	}
}
