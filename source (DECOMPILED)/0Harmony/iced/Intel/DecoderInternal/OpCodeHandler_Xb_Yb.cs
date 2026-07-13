using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000723 RID: 1827
	internal sealed class OpCodeHandler_Xb_Yb : OpCodeHandler
	{
		// Token: 0x0600241C RID: 9244 RVA: 0x0007A836 File Offset: 0x00078A36
		public OpCodeHandler_Xb_Yb(Code code)
		{
			this.code = code;
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x0007A848 File Offset: 0x00078A48
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			instruction.InternalSetCodeNoCheck(this.code);
			if (decoder.state.addressSize == OpSize.Size64)
			{
				instruction.Op0Kind = OpKind.MemorySegRSI;
				instruction.Op1Kind = OpKind.MemoryESRDI;
				return;
			}
			if (decoder.state.addressSize == OpSize.Size32)
			{
				instruction.Op0Kind = OpKind.MemorySegESI;
				instruction.Op1Kind = OpKind.MemoryESEDI;
				return;
			}
			instruction.Op0Kind = OpKind.MemorySegSI;
			instruction.Op1Kind = OpKind.MemoryESDI;
		}

		// Token: 0x04003742 RID: 14146
		private readonly Code code;
	}
}
