using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200069B RID: 1691
	internal sealed class OpCodeHandler_EVEX_VkM : OpCodeHandlerModRM
	{
		// Token: 0x06002304 RID: 8964 RVA: 0x0007425B File Offset: 0x0007245B
		public OpCodeHandler_EVEX_VkM(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg = baseReg;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002305 RID: 8965 RVA: 0x00074278 File Offset: 0x00072478
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & StateFlags.b) | (StateFlags)decoder.state.vvvv_invalidCheck) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction, this.tupleType);
		}

		// Token: 0x04003606 RID: 13830
		private readonly Register baseReg;

		// Token: 0x04003607 RID: 13831
		private readonly Code code;

		// Token: 0x04003608 RID: 13832
		private readonly TupleType tupleType;
	}
}
