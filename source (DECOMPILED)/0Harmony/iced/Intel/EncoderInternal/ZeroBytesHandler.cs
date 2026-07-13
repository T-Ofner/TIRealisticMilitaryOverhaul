using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200063F RID: 1599
	internal sealed class ZeroBytesHandler : OpCodeHandler
	{
		// Token: 0x0600224F RID: 8783 RVA: 0x0006EBB0 File Offset: 0x0006CDB0
		public ZeroBytesHandler(Code code)
			: base(EncFlags2.None, EncFlags3.Bit16or32 | EncFlags3.Bit64, true, null, Array2.Empty<Op>())
		{
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x000193CD File Offset: 0x000175CD
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction)
		{
		}
	}
}
