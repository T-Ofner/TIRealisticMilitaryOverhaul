using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200076B RID: 1899
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_VectorLength_NoModRM_VEX : OpCodeHandler
	{
		// Token: 0x060024B3 RID: 9395 RVA: 0x0007D834 File Offset: 0x0007BA34
		public OpCodeHandler_VectorLength_NoModRM_VEX(OpCodeHandler handler128, OpCodeHandler handler256)
		{
			OpCodeHandler[] array = new OpCodeHandler[4];
			int num = 0;
			if (handler128 == null)
			{
				throw new ArgumentNullException("handler128");
			}
			array[num] = handler128;
			int num2 = 1;
			if (handler256 == null)
			{
				throw new ArgumentNullException("handler256");
			}
			array[num2] = handler256;
			array[2] = OpCodeHandler_Invalid.Instance;
			array[3] = OpCodeHandler_Invalid.Instance;
			this.handlers = array;
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x0007D889 File Offset: 0x0007BA89
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			this.handlers[(int)decoder.state.vectorLength].Decode(decoder, ref instruction);
		}

		// Token: 0x040037B4 RID: 14260
		private readonly OpCodeHandler[] handlers;
	}
}
