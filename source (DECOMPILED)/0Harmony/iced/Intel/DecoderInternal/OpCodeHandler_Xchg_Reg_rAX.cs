using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200070D RID: 1805
	internal sealed class OpCodeHandler_Xchg_Reg_rAX : OpCodeHandler
	{
		// Token: 0x060023EE RID: 9198 RVA: 0x000798A4 File Offset: 0x00077AA4
		public OpCodeHandler_Xchg_Reg_rAX(int index)
		{
			this.index = index;
			this.codes = OpCodeHandler_Xchg_Reg_rAX.s_codes;
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x000798C0 File Offset: 0x00077AC0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (this.index == 0 && decoder.state.zs.mandatoryPrefix == MandatoryPrefixByte.PF3 && (decoder.options & DecoderOptions.NoPause) == DecoderOptions.None)
			{
				decoder.ClearMandatoryPrefixF3(ref instruction);
				instruction.InternalSetCodeNoCheck(Code.Pause);
				return;
			}
			int operandSize = (int)decoder.state.operandSize;
			int num = this.index + (int)decoder.state.zs.extraBaseRegisterBase;
			instruction.InternalSetCodeNoCheck(this.codes[operandSize * 16 + num]);
			if (num != 0)
			{
				Register register = operandSize * 16 + num + Register.AX;
				instruction.Op0Register = register;
				instruction.Op1Register = operandSize * 16 + Register.AX;
			}
		}

		// Token: 0x04003717 RID: 14103
		private readonly int index;

		// Token: 0x04003718 RID: 14104
		private readonly Code[] codes;

		// Token: 0x04003719 RID: 14105
		private static readonly Code[] s_codes = new Code[]
		{
			Code.Nopw,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Xchg_r16_AX,
			Code.Nopd,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Xchg_r32_EAX,
			Code.Nopq,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX,
			Code.Xchg_r64_RAX
		};
	}
}
