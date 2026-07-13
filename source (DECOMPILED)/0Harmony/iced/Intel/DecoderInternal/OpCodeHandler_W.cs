using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000683 RID: 1667
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_W : OpCodeHandlerModRM
	{
		// Token: 0x060022CC RID: 8908 RVA: 0x00072C58 File Offset: 0x00070E58
		public OpCodeHandler_W(OpCodeHandler handlerW0, OpCodeHandler handlerW1)
		{
			if (handlerW0 == null)
			{
				throw new ArgumentNullException("handlerW0");
			}
			this.handlerW0 = handlerW0;
			if (handlerW1 == null)
			{
				throw new ArgumentNullException("handlerW1");
			}
			this.handlerW1 = handlerW1;
		}

		// Token: 0x060022CD RID: 8909 RVA: 0x00072C8C File Offset: 0x00070E8C
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			(((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U) ? this.handlerW1 : this.handlerW0).Decode(decoder, ref instruction);
		}

		// Token: 0x040035A7 RID: 13735
		private readonly OpCodeHandler handlerW0;

		// Token: 0x040035A8 RID: 13736
		private readonly OpCodeHandler handlerW1;
	}
}
