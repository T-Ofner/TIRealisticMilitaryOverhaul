using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006CB RID: 1739
	internal sealed class OpCodeHandler_Prefix67 : OpCodeHandler
	{
		// Token: 0x06002367 RID: 9063 RVA: 0x00076C7F File Offset: 0x00074E7F
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			decoder.state.addressSize = decoder.defaultInvertedAddressSize;
			decoder.ResetRexPrefixState();
			decoder.CallOpCodeHandlerXXTable(ref instruction);
		}
	}
}
