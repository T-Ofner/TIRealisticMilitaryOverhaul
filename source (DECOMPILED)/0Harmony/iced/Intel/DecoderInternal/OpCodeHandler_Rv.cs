using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006E4 RID: 1764
	internal sealed class OpCodeHandler_Rv : OpCodeHandlerModRM
	{
		// Token: 0x0600239B RID: 9115 RVA: 0x000779B4 File Offset: 0x00075BB4
		public OpCodeHandler_Rv(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x000779CC File Offset: 0x00075BCC
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			instruction.Op0Register = ((int)uintPtr << 4) + (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
		}

		// Token: 0x040036C0 RID: 14016
		private readonly Code3 codes;
	}
}
