using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000656 RID: 1622
	internal sealed class OpModRM_rm : Op
	{
		// Token: 0x0600226B RID: 8811 RVA: 0x0006F7A8 File Offset: 0x0006D9A8
		public OpModRM_rm(Register regLo, Register regHi)
		{
			this.regLo = regLo;
			this.regHi = regHi;
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x0006F7BE File Offset: 0x0006D9BE
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddRegOrMem(in instruction, operand, this.regLo, this.regHi, true, true);
		}

		// Token: 0x04003446 RID: 13382
		private readonly Register regLo;

		// Token: 0x04003447 RID: 13383
		private readonly Register regHi;
	}
}
