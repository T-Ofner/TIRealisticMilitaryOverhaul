using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B05 RID: 2821
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class EventSourceAttribute : Attribute
	{
		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06006581 RID: 25985 RVA: 0x0014D85C File Offset: 0x0014BA5C
		// (set) Token: 0x06006582 RID: 25986 RVA: 0x0014D864 File Offset: 0x0014BA64
		public string Name { get; set; }

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06006583 RID: 25987 RVA: 0x0014D86D File Offset: 0x0014BA6D
		// (set) Token: 0x06006584 RID: 25988 RVA: 0x0014D875 File Offset: 0x0014BA75
		public string Guid { get; set; }

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x06006585 RID: 25989 RVA: 0x0014D87E File Offset: 0x0014BA7E
		// (set) Token: 0x06006586 RID: 25990 RVA: 0x0014D886 File Offset: 0x0014BA86
		public string LocalizationResources { get; set; }
	}
}
