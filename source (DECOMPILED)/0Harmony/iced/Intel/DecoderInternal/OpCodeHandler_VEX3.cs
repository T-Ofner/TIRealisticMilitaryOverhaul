using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006C5 RID: 1733
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_VEX3 : OpCodeHandlerModRM
	{
		// Token: 0x0600235A RID: 9050 RVA: 0x00076AA9 File Offset: 0x00074CA9
		public OpCodeHandler_VEX3(OpCodeHandler handlerMem)
		{
			if (handlerMem == null)
			{
				throw new ArgumentNullException("handlerMem");
			}
			this.handlerMem = handlerMem;
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x00076AC7 File Offset: 0x00074CC7
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				decoder.VEX3(ref instruction);
				return;
			}
			if (decoder.state.mod == 3U)
			{
				decoder.VEX3(ref instruction);
				return;
			}
			this.handlerMem.Decode(decoder, ref instruction);
		}

		// Token: 0x04003697 RID: 13975
		private readonly OpCodeHandler handlerMem;
	}
}
