using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200067B RID: 1659
	internal sealed class OpCodeHandler_Simple : OpCodeHandler
	{
		// Token: 0x060022BB RID: 8891 RVA: 0x00072965 File Offset: 0x00070B65
		public OpCodeHandler_Simple(Code code)
		{
			this.code = code;
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x00072974 File Offset: 0x00070B74
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
		}

		// Token: 0x0400359D RID: 13725
		private readonly Code code;
	}
}
