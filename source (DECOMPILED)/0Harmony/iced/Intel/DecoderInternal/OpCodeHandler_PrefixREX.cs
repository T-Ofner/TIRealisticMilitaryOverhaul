using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006CF RID: 1743
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class OpCodeHandler_PrefixREX : OpCodeHandler
	{
		// Token: 0x0600236E RID: 9070 RVA: 0x00076D19 File Offset: 0x00074F19
		public OpCodeHandler_PrefixREX(OpCodeHandler handler, uint rex)
		{
			if (handler == null)
			{
				throw new InvalidOperationException();
			}
			this.handler = handler;
			this.rex = rex;
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x00076D3C File Offset: 0x00074F3C
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				if ((this.rex & 8U) != 0U)
				{
					decoder.state.operandSize = OpSize.Size64;
					decoder.state.zs.flags = decoder.state.zs.flags | (StateFlags.HasRex | StateFlags.W);
				}
				else
				{
					decoder.state.zs.flags = decoder.state.zs.flags | StateFlags.HasRex;
					decoder.state.zs.flags = decoder.state.zs.flags & ~StateFlags.W;
					if ((decoder.state.zs.flags & StateFlags.Has66) == (StateFlags)0U)
					{
						decoder.state.operandSize = OpSize.Size32;
					}
					else
					{
						decoder.state.operandSize = OpSize.Size16;
					}
				}
				decoder.state.zs.extraRegisterBase = (this.rex << 1) & 8U;
				decoder.state.zs.extraIndexRegisterBase = (this.rex << 2) & 8U;
				decoder.state.zs.extraBaseRegisterBase = (this.rex << 3) & 8U;
				decoder.CallOpCodeHandlerXXTable(ref instruction);
				return;
			}
			this.handler.Decode(decoder, ref instruction);
		}

		// Token: 0x0400369C RID: 13980
		private readonly OpCodeHandler handler;

		// Token: 0x0400369D RID: 13981
		private readonly uint rex;
	}
}
