using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006C6 RID: 1734
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_XOP : OpCodeHandlerModRM
	{
		// Token: 0x0600235C RID: 9052 RVA: 0x00076AFC File Offset: 0x00074CFC
		public OpCodeHandler_XOP(OpCodeHandler handler_reg0)
		{
			if (handler_reg0 == null)
			{
				throw new ArgumentNullException("handler_reg0");
			}
			this.handler_reg0 = handler_reg0;
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x00076B1A File Offset: 0x00074D1A
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.modrm & 31U) < 8U)
			{
				this.handler_reg0.Decode(decoder, ref instruction);
				return;
			}
			decoder.XOP(ref instruction);
		}

		// Token: 0x04003698 RID: 13976
		private readonly OpCodeHandler handler_reg0;
	}
}
