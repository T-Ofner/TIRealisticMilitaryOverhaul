using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000704 RID: 1796
	internal sealed class OpCodeHandler_Simple2 : OpCodeHandler
	{
		// Token: 0x060023DC RID: 9180 RVA: 0x00079483 File Offset: 0x00077683
		public OpCodeHandler_Simple2(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x0007949C File Offset: 0x0007769C
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
		}

		// Token: 0x04003707 RID: 14087
		private readonly Code3 codes;
	}
}
