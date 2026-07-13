using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000721 RID: 1825
	internal sealed class OpCodeHandler_Yb_Xb : OpCodeHandler
	{
		// Token: 0x06002418 RID: 9240 RVA: 0x0007A71F File Offset: 0x0007891F
		public OpCodeHandler_Yb_Xb(Code code)
		{
			this.code = code;
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x0007A730 File Offset: 0x00078930
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			if (decoder.state.addressSize == OpSize.Size64)
			{
				instruction.Op0Kind = OpKind.MemoryESRDI;
				instruction.Op1Kind = OpKind.MemorySegRSI;
				return;
			}
			if (decoder.state.addressSize == OpSize.Size32)
			{
				instruction.Op0Kind = OpKind.MemoryESEDI;
				instruction.Op1Kind = OpKind.MemorySegESI;
				return;
			}
			instruction.Op0Kind = OpKind.MemoryESDI;
			instruction.Op1Kind = OpKind.MemorySegSI;
		}

		// Token: 0x04003740 RID: 14144
		private readonly Code code;
	}
}
