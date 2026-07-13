using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006C8 RID: 1736
	internal sealed class OpCodeHandler_PrefixEsCsSsDs : OpCodeHandler
	{
		// Token: 0x06002360 RID: 9056 RVA: 0x00076B95 File Offset: 0x00074D95
		public OpCodeHandler_PrefixEsCsSsDs(Register seg)
		{
			this.seg = seg;
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x00076BA4 File Offset: 0x00074DA4
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (!decoder.is64bMode || decoder.state.zs.segmentPrio <= 0)
			{
				instruction.SegmentPrefix = this.seg;
			}
			decoder.ResetRexPrefixState();
			decoder.CallOpCodeHandlerXXTable(ref instruction);
		}

		// Token: 0x0400369A RID: 13978
		private readonly Register seg;
	}
}
