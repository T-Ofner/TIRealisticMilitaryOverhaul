using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000684 RID: 1668
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Bitness : OpCodeHandler
	{
		// Token: 0x060022CE RID: 8910 RVA: 0x00072CBB File Offset: 0x00070EBB
		public OpCodeHandler_Bitness(OpCodeHandler handler1632, OpCodeHandler handler64)
		{
			this.handler1632 = handler1632;
			this.handler64 = handler64;
		}

		// Token: 0x060022CF RID: 8911 RVA: 0x00072CD4 File Offset: 0x00070ED4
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
			if (opCodeHandler.HasModRM)
			{
				decoder.ReadModRM();
			}
			opCodeHandler.Decode(decoder, ref instruction);
		}

		// Token: 0x040035A9 RID: 13737
		private readonly OpCodeHandler handler1632;

		// Token: 0x040035AA RID: 13738
		private readonly OpCodeHandler handler64;
	}
}
