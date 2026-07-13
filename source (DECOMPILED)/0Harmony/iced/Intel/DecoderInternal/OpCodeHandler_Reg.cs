using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006D0 RID: 1744
	internal sealed class OpCodeHandler_Reg : OpCodeHandler
	{
		// Token: 0x06002370 RID: 9072 RVA: 0x00076E48 File Offset: 0x00075048
		public OpCodeHandler_Reg(Code code, Register reg)
		{
			this.code = code;
			this.reg = reg;
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x00076E5E File Offset: 0x0007505E
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = this.reg;
		}

		// Token: 0x0400369E RID: 13982
		private readonly Code code;

		// Token: 0x0400369F RID: 13983
		private readonly Register reg;
	}
}
