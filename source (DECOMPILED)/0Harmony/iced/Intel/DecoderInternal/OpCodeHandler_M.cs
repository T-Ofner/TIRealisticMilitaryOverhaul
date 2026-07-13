using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200073C RID: 1852
	internal sealed class OpCodeHandler_M : OpCodeHandlerModRM
	{
		// Token: 0x06002451 RID: 9297 RVA: 0x0007B7E0 File Offset: 0x000799E0
		public OpCodeHandler_M(Code codeW0, Code codeW1)
		{
			this.codeW0 = codeW0;
			this.codeW1 = codeW1;
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x0007B7F6 File Offset: 0x000799F6
		public OpCodeHandler_M(Code codeW0)
		{
			this.codeW0 = codeW0;
			this.codeW1 = codeW0;
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x0007B80C File Offset: 0x00079A0C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.codeW1);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.codeW0);
			}
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400376B RID: 14187
		private readonly Code codeW0;

		// Token: 0x0400376C RID: 14188
		private readonly Code codeW1;
	}
}
