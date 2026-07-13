using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200069A RID: 1690
	internal sealed class OpCodeHandler_EVEX_WkV : OpCodeHandlerModRM
	{
		// Token: 0x06002300 RID: 8960 RVA: 0x000740C1 File Offset: 0x000722C1
		public OpCodeHandler_EVEX_WkV(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.code = code;
			this.tupleType = tupleType;
			this.disallowZeroingMasking = 0U;
		}

		// Token: 0x06002301 RID: 8961 RVA: 0x000740EC File Offset: 0x000722EC
		public OpCodeHandler_EVEX_WkV(Register baseReg, Code code, TupleType tupleType, bool allowZeroingMasking)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.code = code;
			this.tupleType = tupleType;
			this.disallowZeroingMasking = (allowZeroingMasking ? 0U : uint.MaxValue);
		}

		// Token: 0x06002302 RID: 8962 RVA: 0x0007411E File Offset: 0x0007231E
		public OpCodeHandler_EVEX_WkV(Register baseReg1, Register baseReg2, Code code, TupleType tupleType)
		{
			this.baseReg1 = baseReg1;
			this.baseReg2 = baseReg2;
			this.code = code;
			this.tupleType = tupleType;
			this.disallowZeroingMasking = 0U;
		}

		// Token: 0x06002303 RID: 8963 RVA: 0x0007414C File Offset: 0x0007234C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((((decoder.state.zs.flags & StateFlags.b) | (StateFlags)decoder.state.vvvv_invalidCheck) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase + decoder.state.extraRegisterBaseEVEX) + this.baseReg2;
			if ((decoder.state.zs.flags & StateFlags.z & (StateFlags)this.disallowZeroingMasking & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.extraBaseRegisterBaseEVEX) + this.baseReg1;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			if ((decoder.state.zs.flags & StateFlags.z & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			decoder.ReadOpMem(ref instruction, this.tupleType);
		}

		// Token: 0x04003601 RID: 13825
		private readonly Register baseReg1;

		// Token: 0x04003602 RID: 13826
		private readonly Register baseReg2;

		// Token: 0x04003603 RID: 13827
		private readonly Code code;

		// Token: 0x04003604 RID: 13828
		private readonly TupleType tupleType;

		// Token: 0x04003605 RID: 13829
		private readonly uint disallowZeroingMasking;
	}
}
