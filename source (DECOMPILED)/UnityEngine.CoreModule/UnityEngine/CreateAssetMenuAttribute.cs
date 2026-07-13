using System;

namespace UnityEngine
{
	// Token: 0x020001D4 RID: 468
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class CreateAssetMenuAttribute : Attribute
	{
		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x00021BD4 File Offset: 0x0001FDD4
		// (set) Token: 0x060014CA RID: 5322 RVA: 0x00021BDC File Offset: 0x0001FDDC
		public string menuName { get; set; }

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x00021BE5 File Offset: 0x0001FDE5
		// (set) Token: 0x060014CC RID: 5324 RVA: 0x00021BED File Offset: 0x0001FDED
		public string fileName { get; set; }

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x00021BF6 File Offset: 0x0001FDF6
		// (set) Token: 0x060014CE RID: 5326 RVA: 0x00021BFE File Offset: 0x0001FDFE
		public int order { get; set; }
	}
}
