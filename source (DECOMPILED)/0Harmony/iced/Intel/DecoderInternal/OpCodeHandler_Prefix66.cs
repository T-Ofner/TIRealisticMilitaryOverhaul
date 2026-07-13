using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006CA RID: 1738
	internal sealed class OpCodeHandler_Prefix66 : OpCodeHandler
	{
		// Token: 0x06002365 RID: 9061 RVA: 0x00076C18 File Offset: 0x00074E18
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			decoder.state.zs.flags = decoder.state.zs.flags | StateFlags.Has66;
			decoder.state.operandSize = decoder.defaultInvertedOperandSize;
			if (decoder.state.zs.mandatoryPrefix == MandatoryPrefixByte.None)
			{
				decoder.state.zs.mandatoryPrefix = MandatoryPrefixByte.P66;
			}
			decoder.ResetRexPrefixState();
			decoder.CallOpCodeHandlerXXTable(ref instruction);
		}
	}
}
