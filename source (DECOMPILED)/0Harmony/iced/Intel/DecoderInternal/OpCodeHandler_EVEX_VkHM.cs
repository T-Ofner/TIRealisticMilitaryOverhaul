using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006A9 RID: 1705
	internal sealed class OpCodeHandler_EVEX_VkHM : OpCodeHandlerModRM
	{
		// Token: 0x06002321 RID: 8993 RVA: 0x0007515F File Offset: 0x0007335F
		public OpCodeHandler_EVEX_VkHM(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x00075184 File Offset: 0x00073384
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg1;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg2;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op2Kind = OpKind.Memory;
			if ((decoder.state.zs.flags & StateFlags.b & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			decoder.ReadOpMem(ref instruction, this.tupleType);
		}

		// Token: 0x0400363C RID: 13884
		private readonly Register baseReg1;

		// Token: 0x0400363D RID: 13885
		private readonly Register baseReg2;

		// Token: 0x0400363E RID: 13886
		private readonly Code code;

		// Token: 0x0400363F RID: 13887
		private readonly TupleType tupleType;
	}
}
