using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200067D RID: 1661
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Group8x8 : OpCodeHandlerModRM
	{
		// Token: 0x060022BF RID: 8895 RVA: 0x0007299F File Offset: 0x00070B9F
		public OpCodeHandler_Group8x8(OpCodeHandler[] tableLow, OpCodeHandler[] tableHigh)
		{
			if (tableLow.Length != 8)
			{
				throw new ArgumentOutOfRangeException("tableLow");
			}
			if (tableHigh.Length != 8)
			{
				throw new ArgumentOutOfRangeException("tableHigh");
			}
			this.tableLow = tableLow;
			this.tableHigh = tableHigh;
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x000729D8 File Offset: 0x00070BD8
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			OpCodeHandler opCodeHandler;
			if (decoder.state.mod == 3U)
			{
				opCodeHandler = this.tableHigh[(int)decoder.state.reg];
			}
			else
			{
				opCodeHandler = this.tableLow[(int)decoder.state.reg];
			}
			opCodeHandler.Decode(decoder, ref instruction);
		}

		// Token: 0x0400359F RID: 13727
		private readonly OpCodeHandler[] tableLow;

		// Token: 0x040035A0 RID: 13728
		private readonly OpCodeHandler[] tableHigh;
	}
}
