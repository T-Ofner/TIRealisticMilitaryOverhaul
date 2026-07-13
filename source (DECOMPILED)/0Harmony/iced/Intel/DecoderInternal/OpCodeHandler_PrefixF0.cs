using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006CC RID: 1740
	internal sealed class OpCodeHandler_PrefixF0 : OpCodeHandler
	{
		// Token: 0x06002369 RID: 9065 RVA: 0x00076C9F File Offset: 0x00074E9F
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetHasLockPrefix();
			decoder.state.zs.flags = decoder.state.zs.flags | StateFlags.Lock;
			decoder.ResetRexPrefixState();
			decoder.CallOpCodeHandlerXXTable(ref instruction);
		}
	}
}
