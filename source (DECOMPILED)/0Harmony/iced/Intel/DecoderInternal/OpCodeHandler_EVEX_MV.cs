using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006B7 RID: 1719
	internal sealed class OpCodeHandler_EVEX_MV : OpCodeHandlerModRM
	{
		// Token: 0x0600233F RID: 9023 RVA: 0x000761D7 File Offset: 0x000743D7
		public OpCodeHandler_EVEX_MV(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg = baseReg;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x000761F4 File Offset: 0x000743F4
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)decoder.state.vvvv_invalidCheck | (StateFlags)decoder.state.aaa) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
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
			decoder.ReadOpMem(ref instruction, this.tupleType);
		}

		// Token: 0x04003675 RID: 13941
		private readonly Register baseReg;

		// Token: 0x04003676 RID: 13942
		private readonly Code code;

		// Token: 0x04003677 RID: 13943
		private readonly TupleType tupleType;
	}
}
