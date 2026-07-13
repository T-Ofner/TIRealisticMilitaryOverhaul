using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020007A5 RID: 1957
	[NullableContext(2)]
	[Nullable(0)]
	internal readonly struct HandlerInfo
	{
		// Token: 0x0600252A RID: 9514 RVA: 0x0008035F File Offset: 0x0007E55F
		[NullableContext(1)]
		public HandlerInfo(OpCodeHandler handler)
		{
			this.handler = handler;
			this.handlers = null;
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x0008036F File Offset: 0x0007E56F
		public HandlerInfo([Nullable(new byte[] { 1, 2 })] OpCodeHandler[] handlers)
		{
			this.handler = null;
			this.handlers = handlers;
		}

		// Token: 0x0400382B RID: 14379
		public readonly OpCodeHandler handler;

		// Token: 0x0400382C RID: 14380
		public readonly OpCodeHandler[] handlers;
	}
}
