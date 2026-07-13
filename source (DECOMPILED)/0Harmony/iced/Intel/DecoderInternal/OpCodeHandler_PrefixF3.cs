using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006CE RID: 1742
	internal sealed class OpCodeHandler_PrefixF3 : OpCodeHandler
	{
		// Token: 0x0600236D RID: 9069 RVA: 0x00076CF3 File Offset: 0x00074EF3
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetHasRepePrefix();
			decoder.state.zs.mandatoryPrefix = MandatoryPrefixByte.PF3;
			decoder.ResetRexPrefixState();
			decoder.CallOpCodeHandlerXXTable(ref instruction);
		}
	}
}
