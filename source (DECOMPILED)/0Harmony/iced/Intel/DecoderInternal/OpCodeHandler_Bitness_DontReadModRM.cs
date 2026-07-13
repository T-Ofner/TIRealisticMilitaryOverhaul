using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000685 RID: 1669
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Bitness_DontReadModRM : OpCodeHandlerModRM
	{
		// Token: 0x060022D0 RID: 8912 RVA: 0x00072D0F File Offset: 0x00070F0F
		public OpCodeHandler_Bitness_DontReadModRM(OpCodeHandler handler1632, OpCodeHandler handler64)
		{
			this.handler1632 = handler1632;
			this.handler64 = handler64;
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x00072D28 File Offset: 0x00070F28
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			OpCodeHandler opCodeHandler;
			if (decoder.is64bMode)
			{
				opCodeHandler = this.handler64;
			}
			else
			{
				opCodeHandler = this.handler1632;
			}
			opCodeHandler.Decode(decoder, ref instruction);
		}

		// Token: 0x040035AB RID: 13739
		private readonly OpCodeHandler handler1632;

		// Token: 0x040035AC RID: 13740
		private readonly OpCodeHandler handler64;
	}
}
