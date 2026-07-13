using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006C4 RID: 1732
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_VEX2 : OpCodeHandlerModRM
	{
		// Token: 0x06002358 RID: 9048 RVA: 0x00076A56 File Offset: 0x00074C56
		public OpCodeHandler_VEX2(OpCodeHandler handlerMem)
		{
			if (handlerMem == null)
			{
				throw new ArgumentNullException("handlerMem");
			}
			this.handlerMem = handlerMem;
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x00076A74 File Offset: 0x00074C74
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				decoder.VEX2(ref instruction);
				return;
			}
			if (decoder.state.mod == 3U)
			{
				decoder.VEX2(ref instruction);
				return;
			}
			this.handlerMem.Decode(decoder, ref instruction);
		}

		// Token: 0x04003696 RID: 13974
		private readonly OpCodeHandler handlerMem;
	}
}
