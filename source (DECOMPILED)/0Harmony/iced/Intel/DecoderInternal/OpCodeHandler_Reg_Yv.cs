using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000720 RID: 1824
	internal sealed class OpCodeHandler_Reg_Yv : OpCodeHandler
	{
		// Token: 0x06002416 RID: 9238 RVA: 0x0007A68B File Offset: 0x0007888B
		public OpCodeHandler_Reg_Yv(Code code16, Code code32, Code code64)
		{
			this.codes = new Code3(code16, code32, code64);
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x0007A6A4 File Offset: 0x000788A4
		[NullableContext(1)]
		public unsafe override void Decode(Decoder decoder, ref Instruction instruction)
		{
			UIntPtr uintPtr = (UIntPtr)decoder.state.operandSize;
			instruction.InternalSetCodeNoCheck((Code)(*((ref this.codes.codes.FixedElementField) + (UIntPtr)((ulong)uintPtr * 2UL))));
			instruction.Op0Register = ((int)uintPtr << 4) + Register.AX;
			if (decoder.state.addressSize == OpSize.Size64)
			{
				instruction.Op1Kind = OpKind.MemoryESRDI;
				return;
			}
			if (decoder.state.addressSize == OpSize.Size32)
			{
				instruction.Op1Kind = OpKind.MemoryESEDI;
				return;
			}
			instruction.Op1Kind = OpKind.MemoryESDI;
		}

		// Token: 0x0400373F RID: 14143
		private readonly Code3 codes;
	}
}
