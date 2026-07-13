using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020007A4 RID: 1956
	internal abstract class OpCodeHandlerReader
	{
		// Token: 0x06002528 RID: 9512
		public abstract int ReadHandlers(ref TableDeserializer deserializer, [Nullable(new byte[] { 1, 2 })] OpCodeHandler[] result, int resultIndex);
	}
}
