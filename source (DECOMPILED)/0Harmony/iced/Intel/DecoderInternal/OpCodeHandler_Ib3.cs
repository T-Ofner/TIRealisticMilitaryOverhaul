using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006D6 RID: 1750
	internal sealed class OpCodeHandler_Ib3 : OpCodeHandlerModRM
	{
		// Token: 0x0600237C RID: 9084 RVA: 0x00076F86 File Offset: 0x00075186
		public OpCodeHandler_Ib3(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x00076F95 File Offset: 0x00075195
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040036A7 RID: 13991
		private readonly Code code;
	}
}
