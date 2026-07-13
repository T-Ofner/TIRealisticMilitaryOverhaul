using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x0200066B RID: 1643
	internal sealed class OpO : Op
	{
		// Token: 0x060022A1 RID: 8865 RVA: 0x00070004 File Offset: 0x0006E204
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction, int operand)
		{
			encoder.AddAbsMem(in instruction, operand);
		}
	}
}
