using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000731 RID: 1841
	internal sealed class OpCodeHandler_Iw_Ib : OpCodeHandler
	{
		// Token: 0x06002438 RID: 9272 RVA: 0x0007B111 File Offset: 0x00079311
		public OpCodeHandler_Iw_Ib(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x0007B130 File Offset: 0x00079330
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.Op0Kind = OpKind.Immediate16;
			instruction.InternalImmediate16 = decoder.ReadUInt16();
			instruction.Op1Kind = OpKind.Immediate8_2nd;
			instruction.InternalImmediate8_2nd = decoder.ReadByte();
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

		// Token: 0x04003757 RID: 14167
		private readonly Code code16;

		// Token: 0x04003758 RID: 14168
		private readonly Code code32;

		// Token: 0x04003759 RID: 14169
		private readonly Code code64;
	}
}
