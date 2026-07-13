using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000680 RID: 1664
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_AnotherTable : OpCodeHandler
	{
		// Token: 0x060022C5 RID: 8901 RVA: 0x00072AF9 File Offset: 0x00070CF9
		public OpCodeHandler_AnotherTable(OpCodeHandler[] otherTable)
		{
			if (otherTable == null)
			{
				throw new ArgumentNullException("otherTable");
			}
			this.otherTable = otherTable;
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x00072B17 File Offset: 0x00070D17
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			decoder.DecodeTable(this.otherTable, ref instruction);
		}

		// Token: 0x040035A4 RID: 13732
		private readonly OpCodeHandler[] otherTable;
	}
}
