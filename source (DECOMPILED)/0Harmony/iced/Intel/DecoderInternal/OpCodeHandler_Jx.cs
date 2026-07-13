using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006F6 RID: 1782
	internal sealed class OpCodeHandler_Jx : OpCodeHandler
	{
		// Token: 0x060023BF RID: 9151 RVA: 0x00078818 File Offset: 0x00076A18
		public OpCodeHandler_Jx(Code code16, Code code32, Code code64)
		{
			this.code16 = code16;
			this.code32 = code32;
			this.code64 = code64;
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x00078838 File Offset: 0x00076A38
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			decoder.state.zs.flags = decoder.state.zs.flags | StateFlags.Xbegin;
			if (decoder.is64bMode)
			{
				if (decoder.state.operandSize == OpSize.Size32)
				{
					instruction.InternalSetCodeNoCheck(this.code32);
					instruction.Op0Kind = OpKind.NearBranch64;
					instruction.NearBranch64 = (ulong)((long)decoder.ReadUInt32() + (long)decoder.GetCurrentInstructionPointer64());
					return;
				}
				if (decoder.state.operandSize == OpSize.Size64)
				{
					instruction.InternalSetCodeNoCheck(this.code64);
					instruction.Op0Kind = OpKind.NearBranch64;
					instruction.NearBranch64 = (ulong)((long)decoder.ReadUInt32() + (long)decoder.GetCurrentInstructionPointer64());
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Kind = OpKind.NearBranch64;
				instruction.NearBranch64 = (ulong)((long)((short)decoder.ReadUInt16()) + (long)decoder.GetCurrentInstructionPointer64());
				return;
			}
			else
			{
				if (decoder.state.operandSize == OpSize.Size32)
				{
					instruction.InternalSetCodeNoCheck(this.code32);
					instruction.Op0Kind = OpKind.NearBranch32;
					instruction.NearBranch32 = decoder.ReadUInt32() + decoder.GetCurrentInstructionPointer32();
					return;
				}
				instruction.InternalSetCodeNoCheck(this.code16);
				instruction.Op0Kind = OpKind.NearBranch32;
				instruction.NearBranch32 = (uint)((short)decoder.ReadUInt16()) + decoder.GetCurrentInstructionPointer32();
				return;
			}
		}

		// Token: 0x040036E3 RID: 14051
		private readonly Code code16;

		// Token: 0x040036E4 RID: 14052
		private readonly Code code32;

		// Token: 0x040036E5 RID: 14053
		private readonly Code code64;
	}
}
