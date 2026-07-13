using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006BA RID: 1722
	internal sealed class OpCodeHandler_EVEX_VSIB_k1_VX : OpCodeHandlerModRM
	{
		// Token: 0x06002346 RID: 9030 RVA: 0x000764C4 File Offset: 0x000746C4
		public OpCodeHandler_EVEX_VSIB_k1_VX(Register vsibIndex, Register baseReg, Code code, TupleType tupleType)
		{
			this.vsibIndex = vsibIndex;
			this.baseReg = baseReg;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002347 RID: 9031 RVA: 0x000764EC File Offset: 0x000746EC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.invalidCheckMask != 0U && (((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)(decoder.state.vvvv_invalidCheck & 15U)) != (StateFlags)0U || decoder.state.aaa == 0U))
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem_VSIB(ref instruction, this.vsibIndex, this.tupleType);
		}

		// Token: 0x0400367F RID: 13951
		private readonly Register vsibIndex;

		// Token: 0x04003680 RID: 13952
		private readonly Register baseReg;

		// Token: 0x04003681 RID: 13953
		private readonly Code code;

		// Token: 0x04003682 RID: 13954
		private readonly TupleType tupleType;
	}
}
