using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000679 RID: 1657
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Invalid : OpCodeHandlerModRM
	{
		// Token: 0x060022B5 RID: 8885 RVA: 0x00072935 File Offset: 0x00070B35
		private OpCodeHandler_Invalid()
		{
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x0007293D File Offset: 0x00070B3D
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			decoder.SetInvalidInstruction();
		}

		// Token: 0x0400359B RID: 13723
		public static readonly OpCodeHandler_Invalid Instance = new OpCodeHandler_Invalid();
	}
}
