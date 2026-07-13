using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200075F RID: 1887
	internal sealed class OpCodeHandler_Mv_Gv_REXW : OpCodeHandlerModRM
	{
		// Token: 0x0600249B RID: 9371 RVA: 0x0007CF6A File Offset: 0x0007B16A
		public OpCodeHandler_Mv_Gv_REXW(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x0600249C RID: 9372 RVA: 0x0007CF80 File Offset: 0x0007B180
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
				instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.RAX;
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
				instruction.Op1Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.EAX;
			}
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037A2 RID: 14242
		private readonly Code code32;

		// Token: 0x040037A3 RID: 14243
		private readonly Code code64;
	}
}
