using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006E7 RID: 1767
	internal sealed class OpCodeHandler_Ev_REXW : OpCodeHandlerModRM
	{
		// Token: 0x060023A1 RID: 9121 RVA: 0x00077ADF File Offset: 0x00075CDF
		public OpCodeHandler_Ev_REXW(Code code32, Code code64, uint flags)
		{
			this.code32 = code32;
			this.code64 = code64;
			this.flags = flags;
			this.disallowReg = (((flags & 1U) != 0U) ? 0U : uint.MaxValue);
			this.disallowMem = (((flags & 2U) != 0U) ? 0U : uint.MaxValue);
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x00077B1C File Offset: 0x00075D1C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
			}
			if ((((this.flags & 4U) | (uint)(decoder.state.zs.flags & StateFlags.Has66)) & decoder.invalidCheckMask) == 32772U)
			{
				decoder.SetInvalidInstruction();
			}
			if (decoder.state.mod == 3U)
			{
				if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
				{
					instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.RAX;
				}
				else
				{
					instruction.Op0Register = (int)(decoder.state.rm + decoder.state.zs.extraBaseRegisterBase) + Register.EAX;
				}
				if ((this.disallowReg & decoder.invalidCheckMask) != 0U)
				{
					decoder.SetInvalidInstruction();
					return;
				}
			}
			else
			{
				if ((this.disallowMem & decoder.invalidCheckMask) != 0U)
				{
					decoder.SetInvalidInstruction();
				}
				instruction.Op0Kind = OpKind.Memory;
				decoder.ReadOpMem(ref instruction);
			}
		}

		// Token: 0x040036C4 RID: 14020
		private readonly Code code32;

		// Token: 0x040036C5 RID: 14021
		private readonly Code code64;

		// Token: 0x040036C6 RID: 14022
		private readonly uint flags;

		// Token: 0x040036C7 RID: 14023
		private readonly uint disallowReg;

		// Token: 0x040036C8 RID: 14024
		private readonly uint disallowMem;
	}
}
