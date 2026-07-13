using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200067C RID: 1660
	internal sealed class OpCodeHandler_Simple_ModRM : OpCodeHandlerModRM
	{
		// Token: 0x060022BD RID: 8893 RVA: 0x00072982 File Offset: 0x00070B82
		public OpCodeHandler_Simple_ModRM(Code code)
		{
			this.code = code;
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x00072991 File Offset: 0x00070B91
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
		}

		// Token: 0x0400359E RID: 13726
		private readonly Code code;
	}
}
