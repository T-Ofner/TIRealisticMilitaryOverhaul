using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000738 RID: 1848
	internal sealed class OpCodeHandler_Eb_CL : OpCodeHandlerModRM
	{
		// Token: 0x06002447 RID: 9287 RVA: 0x0007B4C1 File Offset: 0x000796C1
		public OpCodeHandler_Eb_CL(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x0007B4D0 File Offset: 0x000796D0
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = Register.CL;
			if (decoder.state.mod == 3U)
			{
				uint num = decoder.state.rm + decoder.state.zs.extraBaseRegisterBase;
				if ((decoder.state.zs.flags & StateFlags.HasRex) != (StateFlags)0U && num >= 4U)
				{
					num += 4U;
				}
				instruction.Op0Register = (int)num + Register.AL;
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x04003765 RID: 14181
		private readonly Code code;
	}
}
