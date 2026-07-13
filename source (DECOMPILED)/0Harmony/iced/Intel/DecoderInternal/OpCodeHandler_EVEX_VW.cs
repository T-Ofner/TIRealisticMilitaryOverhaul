using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006A2 RID: 1698
	internal sealed class OpCodeHandler_EVEX_VW : OpCodeHandlerModRM
	{
		// Token: 0x06002312 RID: 8978 RVA: 0x000749F5 File Offset: 0x00072BF5
		public OpCodeHandler_EVEX_VW(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x06002313 RID: 8979 RVA: 0x00074A1C File Offset: 0x00072C1C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)decoder.state.vvvv_invalidCheck | (StateFlags)decoder.state.aaa) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg1;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.extraBaseRegisterBaseEVEX) + this.baseReg2;
				if ((decoder.state.zs.flags & StateFlags.b & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
				{
					decoder.SetInvalidInstruction();
					return;
				}
			}
			else
			{
				instruction.Op1Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction, this.tupleType);
			}
		}

		// Token: 0x04003623 RID: 13859
		private readonly Register baseReg1;

		// Token: 0x04003624 RID: 13860
		private readonly Register baseReg2;

		// Token: 0x04003625 RID: 13861
		private readonly Code code;

		// Token: 0x04003626 RID: 13862
		private readonly TupleType tupleType;
	}
}
