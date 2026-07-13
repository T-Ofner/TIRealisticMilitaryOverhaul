using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006FF RID: 1791
	internal sealed class OpCodeHandler_Ev_Gv_CL : OpCodeHandlerModRM
	{
		// Token: 0x060023D2 RID: 9170 RVA: 0x00079093 File Offset: 0x00077293
		public OpCodeHandler_Ev_Gv_CL(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000790AC File Offset: 0x000772AC
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op2Register = Register.CL;
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			instruction.Op1Register = ((int)uintPtr << 4) + (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.AX;
			if (decoder.state.mod == 3U)
			{
				instruction.Op0Register = ((int)uintPtr << 4) + (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040036FE RID: 14078
		private readonly Code3 codes;
	}
}
