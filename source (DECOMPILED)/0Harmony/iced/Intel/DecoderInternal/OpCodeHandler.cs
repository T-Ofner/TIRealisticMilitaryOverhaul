using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000677 RID: 1655
	internal abstract class OpCodeHandler
	{
		// Token: 0x060022B1 RID: 8881 RVA: 0x00002B15 File Offset: 0x00000D15
		protected OpCodeHandler()
		{
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x0007291D File Offset: 0x00070B1D
		protected OpCodeHandler(bool hasModRM)
		{
			this.HasModRM = hasModRM;
		}

		// Token: 0x060022B3 RID: 8883
		[NullableContext(1)]
		public abstract void Decode(Decoder decoder, ref Instruction instruction);

		// Token: 0x0400359A RID: 13722
		public readonly bool HasModRM;
	}
}
