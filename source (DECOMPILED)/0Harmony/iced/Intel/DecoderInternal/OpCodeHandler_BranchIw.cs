using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200072F RID: 1839
	internal sealed class OpCodeHandler_BranchIw : OpCodeHandler
	{
		// Token: 0x06002434 RID: 9268 RVA: 0x0007AFE5 File Offset: 0x000791E5
		public OpCodeHandler_BranchIw(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x0007B004 File Offset: 0x00079204
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				if ((decoder.options & DecoderOptions.AMD) == DecoderOptions.None || decoder.state.operandSize != OpSize.Size16)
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
			instruction.Op0Kind = OpKind.Immediate16;
			instruction.InternalImmediate16 = decoder.ReadUInt16();
		}

		// Token: 0x04003751 RID: 14161
		private readonly Code code16;

		// Token: 0x04003752 RID: 14162
		private readonly Code code32;

		// Token: 0x04003753 RID: 14163
		private readonly Code code64;
	}
}
