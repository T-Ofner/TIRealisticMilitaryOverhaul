using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006A3 RID: 1699
	internal sealed class OpCodeHandler_EVEX_WV : OpCodeHandlerModRM
	{
		// Token: 0x06002314 RID: 8980 RVA: 0x00074B0E File Offset: 0x00072D0E
		public OpCodeHandler_EVEX_WV(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002315 RID: 8981 RVA: 0x00074B34 File Offset: 0x00072D34
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)decoder.state.vvvv_invalidCheck | (StateFlags)decoder.state.aaa) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg1;
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.extraBaseRegisterBaseEVEX) + this.baseReg2;
				if ((decoder.state.zs.flags & StateFlags.b & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
				{
					decoder.SetInvalidInstruction();
					return;
				}
			}
			else
			{
				instruction.Op0Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction, this.tupleType);
			}
		}

		// Token: 0x04003627 RID: 13863
		private readonly Register baseReg1;

		// Token: 0x04003628 RID: 13864
		private readonly Register baseReg2;

		// Token: 0x04003629 RID: 13865
		private readonly Code code;

		// Token: 0x0400362A RID: 13866
		private readonly TupleType tupleType;
	}
}
