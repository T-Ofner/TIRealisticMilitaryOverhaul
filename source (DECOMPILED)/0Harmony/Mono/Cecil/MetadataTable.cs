using System;
using Mono.Cecil.Metadata;

namespace Mono.Cecil
{
	// Token: 0x020001D7 RID: 471
	internal abstract class MetadataTable
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000998 RID: 2456
		public abstract int Length { get; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x00021A06 File Offset: 0x0001FC06
		public bool IsLarge
		{
			get
			{
				return this.Length > 65535;
			}
		}

		// Token: 0x0600099A RID: 2458
		public abstract void Write(TableHeapBuffer buffer);

		// Token: 0x0600099B RID: 2459
		public abstract void Sort();
	}
}
