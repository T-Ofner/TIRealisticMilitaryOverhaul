using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006B1 RID: 1713
	internal sealed class OpCodeHandler_EVEX_VHW : OpCodeHandlerModRM
	{
		// Token: 0x06002332 RID: 9010 RVA: 0x00075AB4 File Offset: 0x00073CB4
		public OpCodeHandler_EVEX_VHW(Register baseReg, Code codeR, Code codeM, TupleType tupleType)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.baseReg3 = baseReg;
			this.codeR = codeR;
			this.codeM = codeM;
			this.tupleType = tupleType;
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x00075AE7 File Offset: 0x00073CE7
		public OpCodeHandler_EVEX_VHW(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.baseReg3 = baseReg;
			this.codeR = code;
			this.codeM = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x00075B1C File Offset: 0x00073D1C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)decoder.state.aaa) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg1;
			instruction.Op1Register = (int)decoder.state.vvvv + this.baseReg2;
			if (decoder.state.mod == 3U)
			{
				instruction.InternalSetCodeNoCheck(this.codeR);
				instruction.Op2Register = (int)(decoder.state.rm + decoder.state.extraBaseRegisterBaseEVEX) + this.baseReg3;
				return;
			}
			instruction.InternalSetCodeNoCheck(this.codeM);
			instruction.Op2Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction, this.tupleType);
		}

		// Token: 0x0400365C RID: 13916
		private readonly Register baseReg1;

		// Token: 0x0400365D RID: 13917
		private readonly Register baseReg2;

		// Token: 0x0400365E RID: 13918
		private readonly Register baseReg3;

		// Token: 0x0400365F RID: 13919
		private readonly Code codeR;

		// Token: 0x04003660 RID: 13920
		private readonly Code codeM;

		// Token: 0x04003661 RID: 13921
		private readonly TupleType tupleType;
	}
}
