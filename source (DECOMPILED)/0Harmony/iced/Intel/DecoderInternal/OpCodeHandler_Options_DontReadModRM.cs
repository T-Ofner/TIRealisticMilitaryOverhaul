using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200068A RID: 1674
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Options_DontReadModRM : OpCodeHandlerModRM
	{
		// Token: 0x060022DB RID: 8923 RVA: 0x00073027 File Offset: 0x00071227
		public OpCodeHandler_Options_DontReadModRM(OpCodeHandler defaultHandler, OpCodeHandler handler1, DecoderOptions options1)
		{
			if (defaultHandler == null)
			{
				throw new ArgumentNullException("defaultHandler");
			}
			this.defaultHandler = defaultHandler;
			this.infos = new HandlerOptions[]
			{
				new HandlerOptions(handler1, options1)
			};
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x00073060 File Offset: 0x00071260
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			OpCodeHandler handler = this.defaultHandler;
			DecoderOptions options = decoder.options;
			foreach (HandlerOptions handlerOptions in this.infos)
			{
				if ((options & handlerOptions.options) != DecoderOptions.None)
				{
					handler = handlerOptions.handler;
					break;
				}
			}
			handler.Decode(decoder, ref instruction);
		}

		// Token: 0x040035B7 RID: 13751
		private readonly OpCodeHandler defaultHandler;

		// Token: 0x040035B8 RID: 13752
		private readonly HandlerOptions[] infos;
	}
}
