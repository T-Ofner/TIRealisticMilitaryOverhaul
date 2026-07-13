using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200067F RID: 1663
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Group : OpCodeHandlerModRM
	{
		// Token: 0x060022C3 RID: 8899 RVA: 0x00072AC0 File Offset: 0x00070CC0
		public OpCodeHandler_Group(OpCodeHandler[] groupHandlers)
		{
			if (groupHandlers == null)
			{
				throw new ArgumentNullException("groupHandlers");
			}
			this.groupHandlers = groupHandlers;
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x00072ADE File Offset: 0x00070CDE
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			this.groupHandlers[(int)decoder.state.reg].Decode(decoder, ref instruction);
		}

		// Token: 0x040035A3 RID: 13731
		private readonly OpCodeHandler[] groupHandlers;
	}
}
