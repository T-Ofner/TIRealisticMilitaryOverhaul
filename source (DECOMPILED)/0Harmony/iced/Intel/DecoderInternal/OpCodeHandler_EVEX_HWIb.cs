using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200069F RID: 1695
	internal sealed class OpCodeHandler_EVEX_HWIb : OpCodeHandlerModRM
	{
		// Token: 0x0600230C RID: 8972 RVA: 0x00074696 File Offset: 0x00072896
		public OpCodeHandler_EVEX_HWIb(Register baseReg, Code code, TupleType tupleType)
		{
			this.baseReg1 = baseReg;
			this.baseReg2 = baseReg;
			this.code = code;
			this.tupleType = tupleType;
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x000746BC File Offset: 0x000728BC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			if ((((decoder.state.zs.flags & (StateFlags.b | StateFlags.z)) | (StateFlags)decoder.state.aaa) & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op0Register = (int)decoder.state.vvvv + this.baseReg1;
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)(decoder.state.rm + decoder.state.extraBaseRegisterBaseEVEX) + this.baseReg2;
				if ((decoder.state.zs.flags & StateFlags.b & (StateFlags)decoder.invalidCheckMask) != (StateFlags)0U)
				{
					decoder.SetInvalidInstruction();
				}
			}
			else
			{
				instruction.Op1Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction, this.tupleType);
			}
			instruction.Op2Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x04003617 RID: 13847
		private readonly Register baseReg1;

		// Token: 0x04003618 RID: 13848
		private readonly Register baseReg2;

		// Token: 0x04003619 RID: 13849
		private readonly Code code;

		// Token: 0x0400361A RID: 13850
		private readonly TupleType tupleType;
	}
}
