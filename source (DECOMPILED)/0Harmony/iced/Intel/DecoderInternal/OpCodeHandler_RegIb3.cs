using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200070F RID: 1807
	internal sealed class OpCodeHandler_RegIb3 : OpCodeHandler
	{
		// Token: 0x060023F3 RID: 9203 RVA: 0x00079A3A File Offset: 0x00077C3A
		public OpCodeHandler_RegIb3(int index)
		{
			this.index = index;
			this.withRexPrefix = OpCodeHandler_RegIb3.s_withRexPrefix;
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x00079A54 File Offset: 0x00077C54
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			Register register;
			if ((decoder.state.zs.flags & StateFlags.HasRex) != (StateFlags)0U)
			{
				register = this.withRexPrefix[this.index + (int)decoder.state.zs.extraBaseRegisterBase];
			}
			else
			{
				register = this.index + Register.AL;
			}
			instruction.InternalSetCodeNoCheck(Code.Mov_r8_imm8);
			instruction.Op0Register = register;
			instruction.Op1Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x0400371D RID: 14109
		private readonly int index;

		// Token: 0x0400371E RID: 14110
		private readonly Register[] withRexPrefix;

		// Token: 0x0400371F RID: 14111
		private static readonly Register[] s_withRexPrefix = new Register[]
		{
			Register.AL,
			Register.CL,
			Register.DL,
			Register.BL,
			Register.SPL,
			Register.BPL,
			Register.SIL,
			Register.DIL,
			Register.R8L,
			Register.R9L,
			Register.R10L,
			Register.R11L,
			Register.R12L,
			Register.R13L,
			Register.R14L,
			Register.R15L
		};
	}
}
