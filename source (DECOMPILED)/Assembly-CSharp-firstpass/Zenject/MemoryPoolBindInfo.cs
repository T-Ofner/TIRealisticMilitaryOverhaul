using System;

namespace Zenject
{
	// Token: 0x02000021 RID: 33
	public class MemoryPoolBindInfo
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00003E24 File Offset: 0x00002024
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00003E2C File Offset: 0x0000202C
		public PoolExpandMethods ExpandMethod { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00003E35 File Offset: 0x00002035
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00003E3D File Offset: 0x0000203D
		public int InitialSize { get; set; }
	}
}
