using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000710 RID: 1808
	internal sealed class OpCodeHandler_RegIz2 : OpCodeHandler
	{
		// Token: 0x060023F6 RID: 9206 RVA: 0x00079ADD File Offset: 0x00077CDD
		public OpCodeHandler_RegIz2(int index)
		{
			this.index = index;
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x00079AEC File Offset: 0x00077CEC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.operandSize == OpSize.Size32)
			{
				instruction.InternalSetCodeNoCheck(Code.Mov_r32_imm32);
				instruction.Op0Register = this.index + (int)decoder.state.zs.extraBaseRegisterBase + Register.EAX;
				instruction.Op1Kind = OpKind.Immediate32;
				instruction.Immediate32 = decoder.ReadUInt32();
				return;
			}
			if (decoder.state.operandSize == OpSize.Size64)
			{
				instruction.InternalSetCodeNoCheck(Code.Mov_r64_imm64);
				instruction.Op0Register = this.index + (int)decoder.state.zs.extraBaseRegisterBase + Register.RAX;
				instruction.Op1Kind = OpKind.Immediate64;
				instruction.InternalImmediate64_lo = decoder.ReadUInt32();
				instruction.InternalImmediate64_hi = decoder.ReadUInt32();
				return;
			}
			instruction.InternalSetCodeNoCheck(Code.Mov_r16_imm16);
			instruction.Op0Register = this.index + (int)decoder.state.zs.extraBaseRegisterBase + Register.AX;
			instruction.Op1Kind = OpKind.Immediate16;
			instruction.InternalImmediate16 = decoder.ReadUInt16();
		}

		// Token: 0x04003720 RID: 14112
		private readonly int index;
	}
}
