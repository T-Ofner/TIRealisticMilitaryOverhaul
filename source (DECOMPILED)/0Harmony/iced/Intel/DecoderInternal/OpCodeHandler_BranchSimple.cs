using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000730 RID: 1840
	internal sealed class OpCodeHandler_BranchSimple : OpCodeHandler
	{
		// Token: 0x06002436 RID: 9270 RVA: 0x0007B087 File Offset: 0x00079287
		public OpCodeHandler_BranchSimple(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x0007B0A4 File Offset: 0x000792A4
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				if ((decoder.options & DecoderOptions.AMD) == DecoderOptions.None || decoder.state.operandSize != OpSize.Size16)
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

		// Token: 0x04003754 RID: 14164
		private readonly Code code16;

		// Token: 0x04003755 RID: 14165
		private readonly Code code32;

		// Token: 0x04003756 RID: 14166
		private readonly Code code64;
	}
}
