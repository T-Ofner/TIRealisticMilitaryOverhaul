using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006D5 RID: 1749
	internal sealed class OpCodeHandler_Ib : OpCodeHandler
	{
		// Token: 0x0600237A RID: 9082 RVA: 0x00076F56 File Offset: 0x00075156
		public OpCodeHandler_Ib(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600237B RID: 9083 RVA: 0x00076F65 File Offset: 0x00075165
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040036A6 RID: 13990
		private readonly Code code;
	}
}
