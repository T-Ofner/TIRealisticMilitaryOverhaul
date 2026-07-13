using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200071B RID: 1819
	internal sealed class OpCodeHandler_Yv_Reg2 : OpCodeHandler
	{
		// Token: 0x0600240C RID: 9228 RVA: 0x0007A3EF File Offset: 0x000785EF
		public OpCodeHandler_Yv_Reg2(Code code16, Code code32)
		{
			this.code16 = code16;
			this.code32 = code32;
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x0007A408 File Offset: 0x00078608
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.state.operandSize != OpSize.Size16)
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op1Register = Register.DX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op1Register = Register.DX;
			}
			if (decoder.state.addressSize == OpSize.Size64)
			{
				instruction.Op0Kind = OpKind.MemoryESRDI;
				return;
			}
			if (decoder.state.addressSize == OpSize.Size32)
			{
				instruction.Op0Kind = OpKind.MemoryESEDI;
				return;
			}
			instruction.Op0Kind = OpKind.MemoryESDI;
		}

		// Token: 0x04003736 RID: 14134
		private readonly Code code16;

		// Token: 0x04003737 RID: 14135
		private readonly Code code32;
	}
}
