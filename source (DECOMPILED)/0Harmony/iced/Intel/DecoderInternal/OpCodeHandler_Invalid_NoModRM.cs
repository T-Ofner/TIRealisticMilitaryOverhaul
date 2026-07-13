using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200067A RID: 1658
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Invalid_NoModRM : OpCodeHandler
	{
		// Token: 0x060022B8 RID: 8888 RVA: 0x00072951 File Offset: 0x00070B51
		private OpCodeHandler_Invalid_NoModRM()
		{
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x0007293D File Offset: 0x00070B3D
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			decoder.SetInvalidInstruction();
		}

		// Token: 0x0400359C RID: 13724
		public static readonly OpCodeHandler_Invalid_NoModRM Instance = new OpCodeHandler_Invalid_NoModRM();
	}
}
