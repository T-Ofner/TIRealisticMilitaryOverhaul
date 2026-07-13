using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000764 RID: 1892
	internal sealed class OpCodeHandler_Mv_Gv : OpCodeHandlerModRM
	{
		// Token: 0x060024A5 RID: 9381 RVA: 0x0007D327 File Offset: 0x0007B527
		public OpCodeHandler_Mv_Gv(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x0007D340 File Offset: 0x0007B540
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			instruction.Op1Register = ((int)uintPtr << 4) + (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.AX;
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037AA RID: 14250
		private readonly Code3 codes;
	}
}
