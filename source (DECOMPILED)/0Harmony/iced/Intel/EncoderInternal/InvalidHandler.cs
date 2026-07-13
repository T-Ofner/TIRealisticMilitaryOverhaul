using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200063D RID: 1597
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class InvalidHandler : OpCodeHandler
	{
		// Token: 0x0600224B RID: 8779 RVA: 0x0006EA9B File Offset: 0x0006CC9B
		public InvalidHandler()
			: base(EncFlags2.None, EncFlags3.Bit16or32 | EncFlags3.Bit64, false, null, Array2.Empty<Op>())
		{
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x0006EAB0 File Offset: 0x0006CCB0
		public override void Encode(Encoder encoder, in Instruction instruction)
		{
			encoder.ErrorMessage = "Can't encode an invalid instruction";
		}

		// Token: 0x0400338C RID: 13196
		internal const string ERROR_MESSAGE = "Can't encode an invalid instruction";
	}
}
