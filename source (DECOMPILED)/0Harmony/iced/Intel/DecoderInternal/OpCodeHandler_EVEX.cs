using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006C7 RID: 1735
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_EVEX : OpCodeHandlerModRM
	{
		// Token: 0x0600235E RID: 9054 RVA: 0x00076B42 File Offset: 0x00074D42
		public OpCodeHandler_EVEX(OpCodeHandler handlerMem)
		{
			if (handlerMem == null)
			{
				throw new ArgumentNullException("handlerMem");
			}
			this.handlerMem = handlerMem;
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x00076B60 File Offset: 0x00074D60
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				decoder.EVEX_MVEX(ref instruction);
				return;
			}
			if (decoder.state.mod == 3U)
			{
				decoder.EVEX_MVEX(ref instruction);
				return;
			}
			this.handlerMem.Decode(decoder, ref instruction);
		}

		// Token: 0x04003699 RID: 13977
		private readonly OpCodeHandler handlerMem;
	}
}
