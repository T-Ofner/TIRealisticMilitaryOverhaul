using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x0200073E RID: 1854
	internal sealed class OpCodeHandler_MemBx : OpCodeHandler
	{
		// Token: 0x06002457 RID: 9303 RVA: 0x0007B95D File Offset: 0x00079B5D
		public OpCodeHandler_MemBx(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x0007B96C File Offset: 0x00079B6C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			instruction.InternalMemoryIndex = Register.AL;
			instruction.Op0Kind = OpKind.Memory;
			if (decoder.state.addressSize == OpSize.Size64)
			{
				instruction.InternalMemoryBase = Register.RBX;
				return;
			}
			if (decoder.state.addressSize == OpSize.Size32)
			{
				instruction.InternalMemoryBase = Register.EBX;
				return;
			}
			instruction.InternalMemoryBase = Register.BX;
		}

		// Token: 0x04003771 RID: 14193
		private readonly Code code;
	}
}
