using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000687 RID: 1671
	[NullableContext(1)]
	[Nullable(0)]
	internal readonly struct HandlerOptions
	{
		// Token: 0x060022D4 RID: 8916 RVA: 0x00072DAE File Offset: 0x00070FAE
		public HandlerOptions(OpCodeHandler handler, DecoderOptions options)
		{
			this.handler = handler;
			this.options = options;
		}

		// Token: 0x040035AF RID: 13743
		public readonly OpCodeHandler handler;

		// Token: 0x040035B0 RID: 13744
		public readonly DecoderOptions options;
	}
}
