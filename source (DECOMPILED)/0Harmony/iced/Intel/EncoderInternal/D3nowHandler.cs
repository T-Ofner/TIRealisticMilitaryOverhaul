using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.EncoderInternal
{
	// Token: 0x02000645 RID: 1605
	internal sealed class D3nowHandler : OpCodeHandler
	{
		// Token: 0x06002260 RID: 8800 RVA: 0x0006F5BD File Offset: 0x0006D7BD
		public D3nowHandler(EncFlags2 encFlags2, EncFlags3 encFlags3)
			: base((EncFlags2)(((ulong)encFlags2 & 18446744073709486080UL) | 15UL), encFlags3, false, null, D3nowHandler.operands)
		{
			this.immediate = OpCodeHandler.GetOpCode(encFlags2);
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x0006F5E7 File Offset: 0x0006D7E7
		[NullableContext(1)]
		public override void Encode(Encoder encoder, in Instruction instruction)
		{
			encoder.WritePrefixes(in instruction, true);
			encoder.WriteByteInternal(15U);
			encoder.ImmSize = ImmSize.Size1OpCode;
			encoder.Immediate = this.immediate;
		}

		// Token: 0x040033A1 RID: 13217
		private static readonly Op[] operands = new Op[]
		{
			new OpModRM_reg(Register.MM0, Register.MM7),
			new OpModRM_rm(Register.MM0, Register.MM7)
		};

		// Token: 0x040033A2 RID: 13218
		private readonly uint immediate;
	}
}
