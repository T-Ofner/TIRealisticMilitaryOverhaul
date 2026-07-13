using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200079F RID: 1951
	internal sealed class OpCodeHandler_VEX_K_Jb : OpCodeHandlerModRM
	{
		// Token: 0x06002520 RID: 9504 RVA: 0x00080091 File Offset: 0x0007E291
		public OpCodeHandler_VEX_K_Jb(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x000800A0 File Offset: 0x0007E2A0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			decoder.state.zs.flags = decoder.state.zs.flags | StateFlags.BranchImm8;
			if (decoder.invalidCheckMask != 0U && decoder.state.vvvv > 7U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op0Register = (int)(decoder.state.vvvv & 7U) + Register.K0;
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Kind = OpKind.NearBranch64;
			instruction.NearBranch64 = (ulong)((long)((sbyte)decoder.state.modrm) + (long)decoder.GetCurrentInstructionPointer64());
		}

		// Token: 0x04003822 RID: 14370
		private readonly Code code;
	}
}
