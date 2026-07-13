using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000657 RID: 1623
	internal sealed class OpRegEmbed8 : Op
	{
		// Token: 0x0600226D RID: 8813 RVA: 0x0006F7D6 File Offset: 0x0006D9D6
		public OpRegEmbed8(Register regLo, Register regHi)
		{
			this.regLo = regLo;
			this.regHi = regHi;
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x0006F7EC File Offset: 0x0006D9EC
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddReg(in instruction, operand, this.regLo, this.regHi);
		}

		// Token: 0x04003448 RID: 13384
		private readonly Register regLo;

		// Token: 0x04003449 RID: 13385
		private readonly Register regHi;
	}
}
