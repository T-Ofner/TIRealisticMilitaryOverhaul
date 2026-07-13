using System;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200063B RID: 1595
	// (Invoke) Token: 0x06002245 RID: 8773
	internal delegate bool TryConvertToDisp8N(Encoder encoder, OpCodeHandler handler, in Instruction instruction, int displ, out sbyte compressedValue);
}
