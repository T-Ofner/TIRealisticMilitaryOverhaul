using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006DA RID: 1754
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_MandatoryPrefix4 : OpCodeHandler
	{
		// Token: 0x06002383 RID: 9091 RVA: 0x00077208 File Offset: 0x00075408
		public OpCodeHandler_MandatoryPrefix4(OpCodeHandler handlerNP, OpCodeHandler handler66, OpCodeHandler handlerF3, OpCodeHandler handlerF2, uint flags)
		{
			if (handlerNP == null)
			{
				throw new ArgumentNullException("handlerNP");
			}
			this.handlerNP = handlerNP;
			if (handler66 == null)
			{
				throw new ArgumentNullException("handler66");
			}
			this.handler66 = handler66;
			if (handlerF3 == null)
			{
				throw new ArgumentNullException("handlerF3");
			}
			this.handlerF3 = handlerF3;
			if (handlerF2 == null)
			{
				throw new ArgumentNullException("handlerF2");
			}
			this.handlerF2 = handlerF2;
			this.flags = flags;
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x0007727C File Offset: 0x0007547C
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			OpCodeHandler opCodeHandler;
			switch (decoder.state.zs.mandatoryPrefix)
			{
			case MandatoryPrefixByte.None:
				opCodeHandler = this.handlerNP;
				break;
			case MandatoryPrefixByte.P66:
				opCodeHandler = this.handler66;
				break;
			case MandatoryPrefixByte.PF3:
				if ((this.flags & 4U) != 0U)
				{
					decoder.ClearMandatoryPrefixF3(ref instruction);
				}
				opCodeHandler = this.handlerF3;
				break;
			case MandatoryPrefixByte.PF2:
				if ((this.flags & 8U) != 0U)
				{
					decoder.ClearMandatoryPrefixF2(ref instruction);
				}
				opCodeHandler = this.handlerF2;
				break;
			default:
				throw new InvalidOperationException();
			}
			if (opCodeHandler.HasModRM && (this.flags & 16U) != 0U)
			{
				decoder.ReadModRM();
			}
			opCodeHandler.Decode(decoder, ref instruction);
		}

		// Token: 0x040036AD RID: 13997
		private readonly OpCodeHandler handlerNP;

		// Token: 0x040036AE RID: 13998
		private readonly OpCodeHandler handler66;

		// Token: 0x040036AF RID: 13999
		private readonly OpCodeHandler handlerF3;

		// Token: 0x040036B0 RID: 14000
		private readonly OpCodeHandler handlerF2;

		// Token: 0x040036B1 RID: 14001
		private readonly uint flags;
	}
}
