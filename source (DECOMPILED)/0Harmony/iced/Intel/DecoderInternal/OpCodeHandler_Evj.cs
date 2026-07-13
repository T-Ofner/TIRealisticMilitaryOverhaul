using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006E8 RID: 1768
	internal sealed class OpCodeHandler_Evj : OpCodeHandlerModRM
	{
		// Token: 0x060023A3 RID: 9123 RVA: 0x00077C3B File Offset: 0x00075E3B
		public OpCodeHandler_Evj(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023A4 RID: 9124 RVA: 0x00077C58 File Offset: 0x00075E58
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
				if (decoder.state.mod < 3U)
				{
					instruction.Op0Kind = OpKind.Memory;
					decoder.ReadOpMem(ref instruction);
					return;
				}
				if ((decoder.options & DecoderOptions.AMD) == DecoderOptions.None || decoder.state.operandSize != OpSize.Size16)
				{
					instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.RAX;
					return;
				}
				instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.AX;
				return;
			}
			else
			{
				if (decoder.state.operandSize == OpSize.Size32)
				{
					instruction.InternalSetCodeNoCheck(this.code32);
				}
				else
				{
					instruction.InternalSetCodeNoCheck(this.code16);
				}
				if (decoder.state.mod < 3U)
				{
					instruction.Op0Kind = OpKind.Memory;
					decoder.ReadOpMem(ref instruction);
					return;
				}
				if (decoder.state.operandSize == OpSize.Size32)
				{
					instruction.Op0Register = (int)decoder.state.rm + Register.EAX;
					return;
				}
				instruction.Op0Register = (int)decoder.state.rm + Register.AX;
				return;
			}
		}

		// Token: 0x040036C9 RID: 14025
		private readonly Code code16;

		// Token: 0x040036CA RID: 14026
		private readonly Code code32;

		// Token: 0x040036CB RID: 14027
		private readonly Code code64;
	}
}
