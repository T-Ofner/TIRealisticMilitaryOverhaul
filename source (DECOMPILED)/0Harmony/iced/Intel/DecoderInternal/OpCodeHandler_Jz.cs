using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006F7 RID: 1783
	internal sealed class OpCodeHandler_Jz : OpCodeHandler
	{
		// Token: 0x060023C1 RID: 9153 RVA: 0x0007895A File Offset: 0x00076B5A
		public OpCodeHandler_Jz(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x00078978 File Offset: 0x00076B78
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			if (decoder.is64bMode)
			{
				if ((decoder.options & DecoderOptions.AMD) == DecoderOptions.None || decoder.state.operandSize != OpSize.Size16)
				{
					instruction.InternalSetCodeNoCheck(this.code64);
					instruction.Op0Kind = OpKind.NearBranch64;
					instruction.NearBranch64 = (ulong)((long)decoder.ReadUInt32() + (long)decoder.GetCurrentInstructionPointer64());
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Kind = OpKind.NearBranch16;
				instruction.InternalNearBranch16 = (uint)((ushort)(decoder.ReadUInt16() + decoder.GetCurrentInstructionPointer32()));
				return;
			}
			else
			{
				if (decoder.state.operandSize != OpSize.Size16)
				{
					instruction.InternalSetCodeNoCheck(this.code32);
					instruction.Op0Kind = OpKind.NearBranch32;
					instruction.NearBranch32 = decoder.ReadUInt32() + decoder.GetCurrentInstructionPointer32();
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Kind = OpKind.NearBranch16;
				instruction.InternalNearBranch16 = (uint)((ushort)(decoder.ReadUInt16() + decoder.GetCurrentInstructionPointer32()));
				return;
			}
		}

		// Token: 0x040036E6 RID: 14054
		private readonly Code code16;

		// Token: 0x040036E7 RID: 14055
		private readonly Code code32;

		// Token: 0x040036E8 RID: 14056
		private readonly Code code64;
	}
}
