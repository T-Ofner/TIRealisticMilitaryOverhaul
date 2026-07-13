using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000706 RID: 1798
	internal sealed class OpCodeHandler_Simple3 : OpCodeHandler
	{
		// Token: 0x060023E0 RID: 9184 RVA: 0x00079537 File Offset: 0x00077737
		public OpCodeHandler_Simple3(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x00079554 File Offset: 0x00077754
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

		// Token: 0x04003709 RID: 14089
		private readonly Code code16;

		// Token: 0x0400370A RID: 14090
		private readonly Code code32;

		// Token: 0x0400370B RID: 14091
		private readonly Code code64;
	}
}
