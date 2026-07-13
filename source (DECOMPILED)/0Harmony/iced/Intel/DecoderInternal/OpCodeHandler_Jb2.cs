using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020006F8 RID: 1784
	internal sealed class OpCodeHandler_Jb2 : OpCodeHandler
	{
		// Token: 0x060023C3 RID: 9155 RVA: 0x00078A4F File Offset: 0x00076C4F
		public OpCodeHandler_Jb2(Code code16_16, Code code16_32, Code code16_64, Code code32_16, Code code32_32, Code code64_32, Code code64_64)
		{
			this.code16_16 = code16_16;
			this.code16_32 = code16_32;
			this.code16_64 = code16_64;
			this.code32_16 = code32_16;
			this.code32_32 = code32_32;
			this.code64_32 = code64_32;
			this.code64_64 = code64_64;
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x00078A8C File Offset: 0x00076C8C
		[NullableContext(1)]
		public override void Decode(Decoder decoder, ref Instruction instruction)
		{
			decoder.state.zs.flags = decoder.state.zs.flags | StateFlags.BranchImm8;
			if (decoder.is64bMode)
			{
				if ((decoder.options & DecoderOptions.AMD) == DecoderOptions.None || decoder.state.operandSize != OpSize.Size16)
				{
					if (decoder.state.addressSize == OpSize.Size64)
					{
						instruction.InternalSetCodeNoCheck(this.code64_64);
					}
					else
					{
						instruction.InternalSetCodeNoCheck(this.code64_32);
					}
					instruction.Op0Kind = OpKind.NearBranch64;
					instruction.NearBranch64 = (ulong)((long)((sbyte)decoder.ReadByte()) + (long)decoder.GetCurrentInstructionPointer64());
					return;
				}
				if (decoder.state.addressSize == OpSize.Size64)
				{
					instruction.InternalSetCodeNoCheck(this.code16_64);
				}
				else
				{
					instruction.InternalSetCodeNoCheck(this.code16_32);
				}
				instruction.Op0Kind = OpKind.NearBranch16;
				instruction.InternalNearBranch16 = (uint)((ushort)((uint)((sbyte)decoder.ReadByte()) + decoder.GetCurrentInstructionPointer32()));
				return;
			}
			else
			{
				if (decoder.state.operandSize == OpSize.Size32)
				{
					if (decoder.state.addressSize == OpSize.Size32)
					{
						instruction.InternalSetCodeNoCheck(this.code32_32);
					}
					else
					{
						instruction.InternalSetCodeNoCheck(this.code32_16);
					}
					instruction.Op0Kind = OpKind.NearBranch32;
					instruction.NearBranch32 = (uint)((sbyte)decoder.ReadByte()) + decoder.GetCurrentInstructionPointer32();
					return;
				}
				if (decoder.state.addressSize == OpSize.Size32)
				{
					instruction.InternalSetCodeNoCheck(this.code16_32);
				}
				else
				{
					instruction.InternalSetCodeNoCheck(this.code16_16);
				}
				instruction.Op0Kind = OpKind.NearBranch16;
				instruction.InternalNearBranch16 = (uint)((ushort)((uint)((sbyte)decoder.ReadByte()) + decoder.GetCurrentInstructionPointer32()));
				return;
			}
		}

		// Token: 0x040036E9 RID: 14057
		private readonly Code code16_16;

		// Token: 0x040036EA RID: 14058
		private readonly Code code16_32;

		// Token: 0x040036EB RID: 14059
		private readonly Code code16_64;

		// Token: 0x040036EC RID: 14060
		private readonly Code code32_16;

		// Token: 0x040036ED RID: 14061
		private readonly Code code32_32;

		// Token: 0x040036EE RID: 14062
		private readonly Code code64_32;

		// Token: 0x040036EF RID: 14063
		private readonly Code code64_64;
	}
}
