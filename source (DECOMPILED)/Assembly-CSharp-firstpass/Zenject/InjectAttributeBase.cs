using System;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000169 RID: 361
	public abstract class InjectAttributeBase : PreserveAttribute
	{
		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00013E11 File Offset: 0x00012011
		// (set) Token: 0x0600076C RID: 1900 RVA: 0x00013E19 File Offset: 0x00012019
		public bool Optional { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00013E22 File Offset: 0x00012022
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x00013E2A File Offset: 0x0001202A
		public object Id { get; set; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00013E33 File Offset: 0x00012033
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x00013E3B File Offset: 0x0001203B
		public InjectSources Source { get; set; }
	}
}
