using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200076C RID: 1900
	internal sealed class OpCodeHandler_VEX_Simple : OpCodeHandler
	{
		// Token: 0x060024B5 RID: 9397 RVA: 0x0007D8A4 File Offset: 0x0007BAA4
		public OpCodeHandler_VEX_Simple(Code code)
		{
			this.code = code;
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x0007D8B3 File Offset: 0x0007BAB3
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if ((decoder.state.vvvv_invalidCheck & decoder.invalidCheckMask) != 0U)
			{
				decoder.SetInvalidInstruction();
			}
			instruction.InternalSetCodeNoCheck(this.code);
		}

		// Token: 0x040037B5 RID: 14261
		private readonly Code code;
	}
}
