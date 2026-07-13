using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200070A RID: 1802
	internal sealed class OpCodeHandler_Simple4 : OpCodeHandler
	{
		// Token: 0x060023E8 RID: 9192 RVA: 0x000796EE File Offset: 0x000778EE
		public OpCodeHandler_Simple4(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x00079704 File Offset: 0x00077904
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
				return;
			}
			instruction.InternalSetCodeNoCheck(this.code32);
		}

		// Token: 0x0400370F RID: 14095
		private readonly Code code32;

		// Token: 0x04003710 RID: 14096
		private readonly Code code64;
	}
}
