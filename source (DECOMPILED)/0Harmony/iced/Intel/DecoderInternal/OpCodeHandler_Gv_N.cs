using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000761 RID: 1889
	internal sealed class OpCodeHandler_Gv_N : OpCodeHandlerModRM
	{
		// Token: 0x0600249F RID: 9375 RVA: 0x0007D127 File Offset: 0x0007B327
		public OpCodeHandler_Gv_N(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x0007D140 File Offset: 0x0007B340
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
			if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
			{
				instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.RAX;
			}
			else
			{
				instruction.Op0Register = (int)(decoder.state.reg + decoder.state.zs.extraRegisterBase) + Register.EAX;
			}
			if (decoder.state.mod == 3U)
			{
				instruction.Op1Register = (int)decoder.state.rm + Register.MM0;
				return;
			}
			decoder.SetInvalidInstruction();
		}

		// Token: 0x040037A6 RID: 14246
		private readonly Code code32;

		// Token: 0x040037A7 RID: 14247
		private readonly Code code64;
	}
}
