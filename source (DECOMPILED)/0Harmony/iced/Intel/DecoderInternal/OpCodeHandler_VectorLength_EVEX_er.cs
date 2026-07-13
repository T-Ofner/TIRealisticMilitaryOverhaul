using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000691 RID: 1681
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_VectorLength_EVEX_er : OpCodeHandlerModRM
	{
		// Token: 0x060022EB RID: 8939 RVA: 0x000734BC File Offset: 0x000716BC
		public OpCodeHandler_VectorLength_EVEX_er(OpCodeHandler handler128, OpCodeHandler handler256, OpCodeHandler handler512)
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
			int num3 = 2;
			if (handler512 == null)
			{
				throw new ArgumentNullException("handler512");
			}
			array[num3] = handler512;
			array[3] = OpCodeHandler_Invalid.Instance;
			this.handlers = array;
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x0007351C File Offset: 0x0007171C
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			int num = (int)decoder.state.vectorLength;
			if (decoder.state.mod == 3U && (decoder.state.zs.flags & StateFlags.b) != (StateFlags)0U)
			{
				num = 2;
			}
			this.handlers[num].Decode(decoder, ref instruction);
		}

		// Token: 0x040035D9 RID: 13785
		private readonly OpCodeHandler[] handlers;
	}
}
