using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200070B RID: 1803
	internal sealed class OpCodeHandler_PushSimpleReg : OpCodeHandler
	{
		// Token: 0x060023EA RID: 9194 RVA: 0x00079737 File Offset: 0x00077937
		public OpCodeHandler_PushSimpleReg(int index, Code code16, Code code32, Code code64)
		{
			this.index = index;
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x0007975C File Offset: 0x0007795C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				if (decoder.state.operandSize != OpSize.Size16)
				{
					instruction.InternalSetCodeNoCheck(this.code64);
					instruction.Op0Register = this.index + (int)decoder.state.zs.extraBaseRegisterBase + Register.RAX;
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Register = this.index + (int)decoder.state.zs.extraBaseRegisterBase + Register.AX;
				return;
			}
			else
			{
				if (decoder.state.operandSize == OpSize.Size32)
				{
					instruction.InternalSetCodeNoCheck(this.code32);
					instruction.Op0Register = this.index + (int)decoder.state.zs.extraBaseRegisterBase + Register.EAX;
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Register = this.index + (int)decoder.state.zs.extraBaseRegisterBase + Register.AX;
				return;
			}
		}

		// Token: 0x04003711 RID: 14097
		private readonly int index;

		// Token: 0x04003712 RID: 14098
		private readonly Code code16;

		// Token: 0x04003713 RID: 14099
		private readonly Code code32;

		// Token: 0x04003714 RID: 14100
		private readonly Code code64;
	}
}
