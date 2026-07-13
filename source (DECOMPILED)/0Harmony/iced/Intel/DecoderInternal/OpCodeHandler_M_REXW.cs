using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200073D RID: 1853
	internal sealed class OpCodeHandler_M_REXW : OpCodeHandlerModRM
	{
		// Token: 0x06002454 RID: 9300 RVA: 0x0007B870 File Offset: 0x00079A70
		public OpCodeHandler_M_REXW(Code code32, Code code64)
		{
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x0007B886 File Offset: 0x00079A86
		public OpCodeHandler_M_REXW(Code code32, Code code64, HandlerFlags flags32, HandlerFlags flags64)
		{
			this.code32 = code32;
			this.code64 = code64;
			this.flags32 = flags32;
			this.flags64 = flags64;
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x0007B8AC File Offset: 0x00079AAC
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U)
			{
				instruction.InternalSetCodeNoCheck(this.code64);
			}
			else
			{
				instruction.InternalSetCodeNoCheck(this.code32);
			}
			if (decoder.state.mod == 3U)
			{
				decoder.SetInvalidInstruction();
				return;
			}
			instruction.Op0Kind = OpKind.Memory;
			HandlerFlags handlerFlags = (((decoder.state.zs.flags & StateFlags.W) != (StateFlags)0U) ? this.flags64 : this.flags32);
			if ((handlerFlags & (HandlerFlags.Xacquire | HandlerFlags.Xrelease)) != HandlerFlags.None)
			{
				decoder.SetXacquireXrelease(ref instruction);
			}
			decoder.state.zs.flags = decoder.state.zs.flags | (StateFlags)((handlerFlags & HandlerFlags.Lock) << 10);
			decoder.ReadOpMem(ref instruction);
		}

		// Token: 0x0400376D RID: 14189
		private readonly Code code32;

		// Token: 0x0400376E RID: 14190
		private readonly Code code64;

		// Token: 0x0400376F RID: 14191
		private readonly HandlerFlags flags32;

		// Token: 0x04003770 RID: 14192
		private readonly HandlerFlags flags64;
	}
}
