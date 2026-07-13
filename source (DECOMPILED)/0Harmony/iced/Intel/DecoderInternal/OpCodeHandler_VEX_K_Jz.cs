using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020007A0 RID: 1952
	internal sealed class OpCodeHandler_VEX_K_Jz : OpCodeHandlerModRM
	{
		// Token: 0x06002522 RID: 9506 RVA: 0x00080128 File Offset: 0x0007E328
		public OpCodeHandler_VEX_K_Jz(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x00080138 File Offset: 0x0007E338
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.invalidCheckMask != 0U && decoder.state.vvvv > 7U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.Op0Register = (int)(decoder.state.vvvv & 7U) + Register.K0;
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Kind = OpKind.NearBranch64;
			uint num = decoder.state.modrm | (decoder.ReadByte() << 8) | (decoder.ReadByte() << 16) | (decoder.ReadByte() << 24);
			instruction.NearBranch64 = (ulong)((long)num + (long)decoder.GetCurrentInstructionPointer64());
		}

		// Token: 0x04003823 RID: 14371
		private readonly Code code;
	}
}
