using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000703 RID: 1795
	internal sealed class OpCodeHandler_PushSimple2 : OpCodeHandler
	{
		// Token: 0x060023DA RID: 9178 RVA: 0x00079402 File Offset: 0x00077602
		public OpCodeHandler_PushSimple2(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x00079420 File Offset: 0x00077620
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				if (decoder.state.operandSize != OpSize.Size16)
				{
					instruction.InternalSetCodeNoCheck(this.code64);
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				return;
			}
			else
			{
				if (decoder.state.operandSize == OpSize.Size32)
				{
					instruction.InternalSetCodeNoCheck(this.code32);
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				return;
			}
		}

		// Token: 0x04003704 RID: 14084
		private readonly Code code16;

		// Token: 0x04003705 RID: 14085
		private readonly Code code32;

		// Token: 0x04003706 RID: 14086
		private readonly Code code64;
	}
}
