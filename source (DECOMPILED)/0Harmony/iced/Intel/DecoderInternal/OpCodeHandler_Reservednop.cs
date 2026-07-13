using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006DD RID: 1757
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Reservednop : OpCodeHandlerModRM
	{
		// Token: 0x06002389 RID: 9097 RVA: 0x0007741D File Offset: 0x0007561D
		public OpCodeHandler_Reservednop(OpCodeHandler reservedNopHandler, OpCodeHandler otherHandler)
		{
			if (reservedNopHandler == null)
			{
				throw new ArgumentNullException("reservedNopHandler");
			}
			this.reservedNopHandler = reservedNopHandler;
			if (otherHandler == null)
			{
				throw new ArgumentNullException("otherHandler");
			}
			this.otherHandler = otherHandler;
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x00077451 File Offset: 0x00075651
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			(((decoder.options & DecoderOptions.ForceReservedNop) != DecoderOptions.None) ? this.reservedNopHandler : this.otherHandler).Decode(decoder, ref instruction);
		}

		// Token: 0x040036B4 RID: 14004
		private readonly OpCodeHandler reservedNopHandler;

		// Token: 0x040036B5 RID: 14005
		private readonly OpCodeHandler otherHandler;
	}
}
