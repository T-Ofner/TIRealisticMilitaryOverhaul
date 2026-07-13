using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000705 RID: 1797
	internal sealed class OpCodeHandler_Simple2Iw : OpCodeHandler
	{
		// Token: 0x060023DE RID: 9182 RVA: 0x000794D4 File Offset: 0x000776D4
		public OpCodeHandler_Simple2Iw(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x060023DF RID: 9183 RVA: 0x000794EC File Offset: 0x000776EC
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			instruction.Op0Kind = OpKind.Immediate16;
			instruction.InternalImmediate16 = decoder.ReadUInt16();
		}

		// Token: 0x04003708 RID: 14088
		private readonly Code3 codes;
	}
}
