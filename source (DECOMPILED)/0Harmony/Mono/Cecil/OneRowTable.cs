using System;

namespace Mono.Cecil
{
	// Token: 0x020001D8 RID: 472
	internal abstract class OneRowTable<TRow> : MetadataTable where TRow : struct
	{
		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x000196B5 File Offset: 0x000178B5
		public sealed override int Length
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x000193CD File Offset: 0x000175CD
		public sealed override void Sort()
		{
		}

		// Token: 0x040002B8 RID: 696
		internal TRow row;
	}
}
