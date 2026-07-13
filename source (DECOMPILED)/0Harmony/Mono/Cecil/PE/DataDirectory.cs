using System;

namespace Mono.Cecil.PE
{
	// Token: 0x020002A3 RID: 675
	internal struct DataDirectory
	{
		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x00034E50 File Offset: 0x00033050
		public bool IsZero
		{
			get
			{
				return this.VirtualAddress == 0U && this.Size == 0U;
			}
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x00034E65 File Offset: 0x00033065
		public DataDirectory(uint rva, uint size)
		{
			this.VirtualAddress = rva;
			this.Size = size;
		}

		// Token: 0x0400060E RID: 1550
		public readonly uint VirtualAddress;

		// Token: 0x0400060F RID: 1551
		public readonly uint Size;
	}
}
