using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000689 RID: 1673
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_Options : OpCodeHandler
	{
		// Token: 0x060022D8 RID: 8920 RVA: 0x00072EF7 File Offset: 0x000710F7
		public OpCodeHandler_Options(OpCodeHandler defaultHandler, OpCodeHandler handler1, DecoderOptions options1)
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
			this.infoOptions = options1;
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x00072F38 File Offset: 0x00071138
		public OpCodeHandler_Options(OpCodeHandler defaultHandler, OpCodeHandler handler1, DecoderOptions options1, OpCodeHandler handler2, DecoderOptions options2)
		{
			if (defaultHandler == null)
			{
				throw new ArgumentNullException("defaultHandler");
			}
			this.defaultHandler = defaultHandler;
			HandlerOptions[] array = new HandlerOptions[2];
			int num = 0;
			if (handler1 == null)
			{
				throw new ArgumentNullException("handler1");
			}
			array[num] = new HandlerOptions(handler1, options1);
			int num2 = 1;
			if (handler2 == null)
			{
				throw new ArgumentNullException("handler2");
			}
			array[num2] = new HandlerOptions(handler2, options2);
			this.infos = array;
			this.infoOptions = options1 | options2;
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x00072FB4 File Offset: 0x000711B4
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			OpCodeHandler handler = this.defaultHandler;
			DecoderOptions options = decoder.options;
			if ((decoder.options & this.infoOptions) != DecoderOptions.None)
			{
				foreach (HandlerOptions handlerOptions in this.infos)
				{
					if ((options & handlerOptions.options) != DecoderOptions.None)
					{
						handler = handlerOptions.handler;
						break;
					}
				}
			}
			if (handler.HasModRM)
			{
				decoder.ReadModRM();
			}
			handler.Decode(decoder, ref instruction);
		}

		// Token: 0x040035B4 RID: 13748
		private readonly OpCodeHandler defaultHandler;

		// Token: 0x040035B5 RID: 13749
		private readonly HandlerOptions[] infos;

		// Token: 0x040035B6 RID: 13750
		private readonly DecoderOptions infoOptions;
	}
}
