using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000711 RID: 1809
	internal sealed class OpCodeHandler_PushIb2 : OpCodeHandler
	{
		// Token: 0x060023F8 RID: 9208 RVA: 0x00079BDF File Offset: 0x00077DDF
		public OpCodeHandler_PushIb2(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x00079BFC File Offset: 0x00077DFC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				if (decoder.state.operandSize != OpSize.Size16)
				{
					instruction.InternalSetCodeNoCheck(this.code64);
					instruction.Op0Kind = OpKind.Immediate8to64;
					instruction.InternalImmediate8 = decoder.ReadByte();
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Kind = OpKind.Immediate8to16;
				instruction.InternalImmediate8 = decoder.ReadByte();
				return;
			}
			else
			{
				if (decoder.state.operandSize == OpSize.Size32)
				{
					instruction.InternalSetCodeNoCheck(this.code32);
					instruction.Op0Kind = OpKind.Immediate8to32;
					instruction.InternalImmediate8 = decoder.ReadByte();
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Kind = OpKind.Immediate8to16;
				instruction.InternalImmediate8 = decoder.ReadByte();
				return;
			}
		}

		// Token: 0x04003721 RID: 14113
		private readonly Code code16;

		// Token: 0x04003722 RID: 14114
		private readonly Code code32;

		// Token: 0x04003723 RID: 14115
		private readonly Code code64;
	}
}
