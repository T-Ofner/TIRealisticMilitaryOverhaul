using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200067E RID: 1662
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Group8x64 : OpCodeHandlerModRM
	{
		// Token: 0x060022C1 RID: 8897 RVA: 0x00072A23 File Offset: 0x00070C23
		public OpCodeHandler_Group8x64(OpCodeHandler[] tableLow, [Nullable(new byte[] { 1, 2 })] OpCodeHandler[] tableHigh)
		{
			if (tableLow.Length != 8)
			{
				throw new ArgumentOutOfRangeException("tableLow");
			}
			if (tableHigh.Length != 64)
			{
				throw new ArgumentOutOfRangeException("tableHigh");
			}
			this.tableLow = tableLow;
			this.tableHigh = tableHigh;
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x00072A5C File Offset: 0x00070C5C
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			OpCodeHandler opCodeHandler;
			if (decoder.state.mod == 3U)
			{
				opCodeHandler = this.tableHigh[(int)(decoder.state.modrm & 63U)] ?? this.tableLow[(int)decoder.state.reg];
			}
			else
			{
				opCodeHandler = this.tableLow[(int)decoder.state.reg];
			}
			opCodeHandler.Decode(decoder, ref instruction);
		}

		// Token: 0x040035A1 RID: 13729
		private readonly OpCodeHandler[] tableLow;

		// Token: 0x040035A2 RID: 13730
		private readonly OpCodeHandler[] tableHigh;
	}
}
