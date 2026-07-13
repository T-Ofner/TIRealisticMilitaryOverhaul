using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006D1 RID: 1745
	internal sealed class OpCodeHandler_RegIb : OpCodeHandler
	{
		// Token: 0x06002372 RID: 9074 RVA: 0x00076E78 File Offset: 0x00075078
		public OpCodeHandler_RegIb(Code code, Register reg)
		{
			this.code = code;
			this.reg = reg;
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x00076E8E File Offset: 0x0007508E
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op0Register = this.reg;
			instruction.Op1Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040036A0 RID: 13984
		private readonly Code code;

		// Token: 0x040036A1 RID: 13985
		private readonly Register reg;
	}
}
