using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AA2 RID: 2722
	[AttributeUsage(AttributeTargets.Property)]
	public class EventFieldAttribute : Attribute
	{
		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x060062F4 RID: 25332 RVA: 0x00142A3B File Offset: 0x00140C3B
		// (set) Token: 0x060062F5 RID: 25333 RVA: 0x00142A43 File Offset: 0x00140C43
		public EventFieldTags Tags { get; set; }

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x060062F6 RID: 25334 RVA: 0x00142A4C File Offset: 0x00140C4C
		// (set) Token: 0x060062F7 RID: 25335 RVA: 0x00142A54 File Offset: 0x00140C54
		internal string Name { get; set; }

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x060062F8 RID: 25336 RVA: 0x00142A5D File Offset: 0x00140C5D
		// (set) Token: 0x060062F9 RID: 25337 RVA: 0x00142A65 File Offset: 0x00140C65
		public EventFieldFormat Format { get; set; }
	}
}
