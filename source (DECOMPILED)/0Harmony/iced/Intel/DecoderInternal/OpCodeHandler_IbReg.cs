using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006D2 RID: 1746
	internal sealed class OpCodeHandler_IbReg : OpCodeHandler
	{
		// Token: 0x06002374 RID: 9076 RVA: 0x00076EBB File Offset: 0x000750BB
		public OpCodeHandler_IbReg(Code code, Register reg)
		{
			this.code = code;
			this.reg = reg;
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x00076ED1 File Offset: 0x000750D1
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.Op1Register = this.reg;
			instruction.Op0Kind = OpKind.Immediate8;
			instruction.InternalImmediate8 = decoder.ReadByte();
		}

		// Token: 0x040036A2 RID: 13986
		private readonly Code code;

		// Token: 0x040036A3 RID: 13987
		private readonly Register reg;
	}
}
