using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200066E RID: 1646
	internal sealed class OpVsib : Op
	{
		// Token: 0x060022A8 RID: 8872 RVA: 0x00070122 File Offset: 0x0006E322
		public OpVsib(Register regLo, Register regHi)
		{
			this.vsibIndexRegLo = regLo;
			this.vsibIndexRegHi = regHi;
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x00070138 File Offset: 0x0006E338
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.EncoderFlags |= EncoderFlags.MustUseSib;
			encoder.AddRegOrMem(in instruction, operand, Register.None, Register.None, this.vsibIndexRegLo, this.vsibIndexRegHi, true, false);
		}

		// Token: 0x0400345D RID: 13405
		private readonly Register vsibIndexRegLo;

		// Token: 0x0400345E RID: 13406
		private readonly Register vsibIndexRegHi;
	}
}
