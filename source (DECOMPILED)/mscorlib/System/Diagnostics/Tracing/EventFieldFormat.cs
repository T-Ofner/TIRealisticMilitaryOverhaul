using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000AA3 RID: 2723
	public enum EventFieldFormat
	{
		// Token: 0x0400314F RID: 12623
		Default,
		// Token: 0x04003150 RID: 12624
		String = 2,
		// Token: 0x04003151 RID: 12625
		Boolean,
		// Token: 0x04003152 RID: 12626
		Hexadecimal,
		// Token: 0x04003153 RID: 12627
		Xml = 11,
		// Token: 0x04003154 RID: 12628
		Json,
		// Token: 0x04003155 RID: 12629
		HResult = 15
	}
}
