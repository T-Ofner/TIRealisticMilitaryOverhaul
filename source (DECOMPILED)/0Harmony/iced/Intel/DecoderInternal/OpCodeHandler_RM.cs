using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000686 RID: 1670
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_RM : OpCodeHandlerModRM
	{
		// Token: 0x060022D2 RID: 8914 RVA: 0x00072D55 File Offset: 0x00070F55
		public OpCodeHandler_RM(OpCodeHandler reg, OpCodeHandler mem)
		{
			if (reg == null)
			{
				throw new ArgumentNullException("reg");
			}
			this.reg = reg;
			if (mem == null)
			{
				throw new ArgumentNullException("mem");
			}
			this.mem = mem;
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x00072D89 File Offset: 0x00070F89
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			((decoder.state.mod == 3U) ? this.reg : this.mem).Decode(decoder, ref instruction);
		}

		// Token: 0x040035AD RID: 13741
		private readonly OpCodeHandler reg;

		// Token: 0x040035AE RID: 13742
		private readonly OpCodeHandler mem;
	}
}
