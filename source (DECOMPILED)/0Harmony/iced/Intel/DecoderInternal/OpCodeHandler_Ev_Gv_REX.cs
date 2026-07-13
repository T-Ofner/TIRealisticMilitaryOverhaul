using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000767 RID: 1895
	internal sealed class OpCodeHandler_Ev_Gv_REX : OpCodeHandlerModRM
	{
		// Token: 0x060024AB RID: 9387 RVA: 0x0007D5EB File Offset: 0x0007B7EB
		public OpCodeHandler_Ev_Gv_REX(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x0007D604 File Offset: 0x0007B804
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
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x040037AF RID: 14255
		private readonly Code code32;

		// Token: 0x040037B0 RID: 14256
		private readonly Code code64;
	}
}
