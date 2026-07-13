using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006C9 RID: 1737
	internal sealed class OpCodeHandler_PrefixFsGs : OpCodeHandler
	{
		// Token: 0x06002362 RID: 9058 RVA: 0x00076BDA File Offset: 0x00074DDA
		public OpCodeHandler_PrefixFsGs(Register seg)
		{
			this.seg = seg;
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x00076BE9 File Offset: 0x00074DE9
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.SegmentPrefix = this.seg;
			decoder.state.zs.segmentPrio = 1;
			decoder.ResetRexPrefixState();
			decoder.CallOpCodeHandlerXXTable(ref instruction);
		}

		// Token: 0x0400369B RID: 13979
		private readonly Register seg;
	}
}
