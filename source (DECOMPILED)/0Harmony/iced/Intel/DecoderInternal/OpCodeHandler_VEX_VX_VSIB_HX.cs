using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000790 RID: 1936
	internal sealed class OpCodeHandler_VEX_VX_VSIB_HX : OpCodeHandlerModRM
	{
		// Token: 0x06002502 RID: 9474 RVA: 0x0007F48E File Offset: 0x0007D68E
		public OpCodeHandler_VEX_VX_VSIB_HX(Register baseReg1, Register vsibIndex, Register baseReg3, Code code)
		{
			this.baseReg1 = baseReg1;
			this.vsibIndex = vsibIndex;
			this.baseReg3 = baseReg3;
			this.code = code;
		}

		// Token: 0x06002503 RID: 9475 RVA: 0x0007F4B4 File Offset: 0x0007D6B4
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			int num = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase);
			instruction.Op0Register = num + this.baseReg1;
			instruction.Op2Register = (int)decoder.state.vvvv + this.baseReg3;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op1Kind = OpKind.Memory;
			decoder.ReadOpMem_VSIB(ref instruction, this.vsibIndex, TupleType.N1);
			if (decoder.invalidCheckMask != 0U)
			{
				uint num2 = (uint)((instruction.MemoryIndex - Register.XMM0) % 32);
				if (num == (int)num2 || decoder.state.vvvv == num2 || num == (int)decoder.state.vvvv)
				{
					decoder.SetInvalidInstruction();
				}
			}
		}

		// Token: 0x04003806 RID: 14342
		private readonly Register baseReg1;

		// Token: 0x04003807 RID: 14343
		private readonly Register vsibIndex;

		// Token: 0x04003808 RID: 14344
		private readonly Register baseReg3;

		// Token: 0x04003809 RID: 14345
		private readonly Code code;
	}
}
