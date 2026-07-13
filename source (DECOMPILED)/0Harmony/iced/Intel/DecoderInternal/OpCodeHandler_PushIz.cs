using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000712 RID: 1810
	internal sealed class OpCodeHandler_PushIz : OpCodeHandler
	{
		// Token: 0x060023FA RID: 9210 RVA: 0x00079CAF File Offset: 0x00077EAF
		public OpCodeHandler_PushIz(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x00079CCC File Offset: 0x00077ECC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				if (decoder.state.operandSize != OpSize.Size16)
				{
					instruction.InternalSetCodeNoCheck(this.code64);
					instruction.Op0Kind = OpKind.Immediate32to64;
					instruction.Immediate32 = decoder.ReadUInt32();
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Kind = OpKind.Immediate16;
				instruction.InternalImmediate16 = decoder.ReadUInt16();
				return;
			}
			else
			{
				if (decoder.state.operandSize == OpSize.Size32)
				{
					instruction.InternalSetCodeNoCheck(this.code32);
					instruction.Op0Kind = OpKind.Immediate32;
					instruction.Immediate32 = decoder.ReadUInt32();
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Kind = OpKind.Immediate16;
				instruction.InternalImmediate16 = decoder.ReadUInt16();
				return;
			}
		}

		// Token: 0x04003724 RID: 14116
		private readonly Code code16;

		// Token: 0x04003725 RID: 14117
		private readonly Code code32;

		// Token: 0x04003726 RID: 14118
		private readonly Code code64;
	}
}
