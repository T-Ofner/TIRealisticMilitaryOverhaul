using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006B2 RID: 1714
	internal sealed class OpCodeHandler_EVEX_VHM : OpCodeHandlerModRM
	{
		// Token: 0x06002335 RID: 9013 RVA: 0x00075C04 File Offset: 0x00073E04
		public OpCodeHandler_EVEX_VHM(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg = baseReg;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x00075C24 File Offset: 0x00073E24
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)decoder.state.aaa) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op2Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction, this.tupleType);
		}

		// Token: 0x04003662 RID: 13922
		private readonly Register baseReg;

		// Token: 0x04003663 RID: 13923
		private readonly Code code;

		// Token: 0x04003664 RID: 13924
		private readonly TupleType tupleType;
	}
}
