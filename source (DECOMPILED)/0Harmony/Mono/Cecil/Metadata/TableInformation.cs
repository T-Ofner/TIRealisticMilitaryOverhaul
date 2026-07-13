using System;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002C4 RID: 708
	internal struct TableInformation
	{
		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x00038411 File Offset: 0x00036611
		public bool IsLarge
		{
			get
			{
				return this.Length > 65535U;
			}
		}

		// Token: 0x040006FD RID: 1789
		public uint Offset;

		// Token: 0x040006FE RID: 1790
		public uint Length;

		// Token: 0x040006FF RID: 1791
		public uint RowSize;
	}
}
