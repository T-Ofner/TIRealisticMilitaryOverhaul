using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006FA RID: 1786
	internal sealed class OpCodeHandler_PushOpSizeReg : OpCodeHandler
	{
		// Token: 0x060023C7 RID: 9159 RVA: 0x00078C65 File Offset: 0x00076E65
		public OpCodeHandler_PushOpSizeReg(Code code16, Code code32, Code code64, Register reg)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
			this.reg = reg;
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x00078C8C File Offset: 0x00076E8C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				if (decoder.state.operandSize != OpSize.Size16)
				{
					instruction.InternalSetCodeNoCheck(this.code64);
				}
				else
				{
					instruction.InternalSetCodeNoCheck(this.code16);
				}
			}
			else if (decoder.state.operandSize == OpSize.Size32)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code16);
			}
			instruction.Op0Register = this.reg;
		}

		// Token: 0x040036F2 RID: 14066
		private readonly Code code16;

		// Token: 0x040036F3 RID: 14067
		private readonly Code code32;

		// Token: 0x040036F4 RID: 14068
		private readonly Code code64;

		// Token: 0x040036F5 RID: 14069
		private readonly Register reg;
	}
}
