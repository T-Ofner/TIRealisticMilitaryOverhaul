using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.BlockEncoderInternal
{
	// Token: 0x020007B0 RID: 1968
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class JccInstr : Instr
	{
		// Token: 0x06002560 RID: 9568 RVA: 0x00040307 File Offset: 0x0003E507
		private static uint GetLongInstructionSize64(in Instruction instruction)
		{
			return 8U;
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x0008186C File Offset: 0x0007FA6C
		public JccInstr(BlockEncoder blockEncoder, Block block, in Instruction instruction)
			: base(block, instruction.IP)
		{
			this.bitness = (byte)blockEncoder.Bitness;
			this.instruction = instruction;
			this.instrKind = JccInstr.InstrKind.Uninitialized;
			this.longInstructionSize64 = (byte)JccInstr.GetLongInstructionSize64(in instruction);
			Instruction instruction2;
			if (!blockEncoder.FixBranches)
			{
				this.instrKind = JccInstr.InstrKind.Unchanged;
				instruction2 = instruction;
				instruction2.NearBranch64 = 0UL;
				this.Size = blockEncoder.GetInstructionSize(in instruction2, 0UL);
				return;
			}
			instruction2 = instruction;
			instruction2.InternalSetCodeNoCheck(instruction.Code.ToShortBranch());
			instruction2.NearBranch64 = 0UL;
			this.shortInstructionSize = (byte)blockEncoder.GetInstructionSize(in instruction2, 0UL);
			instruction2 = instruction;
			instruction2.InternalSetCodeNoCheck(instruction.Code.ToNearBranch());
			instruction2.NearBranch64 = 0UL;
			this.nearInstructionSize = (byte)blockEncoder.GetInstructionSize(in instruction2, 0UL);
			if (blockEncoder.Bitness == 64)
			{
				this.Size = (uint)Math.Max(this.nearInstructionSize, this.longInstructionSize64);
				return;
			}
			this.Size = (uint)this.nearInstructionSize;
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x00081977 File Offset: 0x0007FB77
		public override void Initialize(BlockEncoder blockEncoder)
		{
			this.targetInstr = blockEncoder.GetTarget(this.instruction.NearBranchTarget);
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x00081990 File Offset: 0x0007FB90
		public override bool Optimize(ulong gained)
		{
			return this.TryOptimize(gained);
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x0008199C File Offset: 0x0007FB9C
		private bool TryOptimize(ulong gained)
		{
			if (this.instrKind == JccInstr.InstrKind.Unchanged || this.instrKind == JccInstr.InstrKind.Short)
			{
				this.Done = true;
				return false;
			}
			long address = (long)this.targetInstr.GetAddress();
			ulong num = this.IP + (ulong)this.shortInstructionSize;
			long num2 = address - (long)num;
			num2 = Instr.ConvertDiffToBitnessDiff((int)this.bitness, Instr.CorrectDiff(this.targetInstr.IsInBlock(this.Block), num2, gained));
			if (-128L <= num2 && num2 <= 127L)
			{
				if (this.pointerData != null)
				{
					this.pointerData.IsValid = false;
				}
				this.instrKind = JccInstr.InstrKind.Short;
				this.Size = (uint)this.shortInstructionSize;
				this.Done = true;
				return true;
			}
			bool flag = this.bitness != 64 || this.targetInstr.IsInBlock(this.Block);
			if (!flag)
			{
				long address2 = (long)this.targetInstr.GetAddress();
				num = this.IP + (ulong)this.nearInstructionSize;
				num2 = address2 - (long)num;
				num2 = Instr.ConvertDiffToBitnessDiff((int)this.bitness, Instr.CorrectDiff(this.targetInstr.IsInBlock(this.Block), num2, gained));
				flag = -2147483648L <= num2 && num2 <= 2147483647L;
			}
			if (flag)
			{
				if (this.pointerData != null)
				{
					this.pointerData.IsValid = false;
				}
				if (num2 < -1920L || num2 > 1905L)
				{
					this.Done = true;
				}
				this.instrKind = JccInstr.InstrKind.Near;
				this.Size = (uint)this.nearInstructionSize;
				return true;
			}
			if (this.pointerData == null)
			{
				this.pointerData = this.Block.AllocPointerLocation();
			}
			this.instrKind = JccInstr.InstrKind.Long;
			return false;
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x00081B24 File Offset: 0x0007FD24
		[return: Nullable(2)]
		public override string TryEncode(Encoder encoder, out ConstantOffsets constantOffsets, out bool isOriginalInstruction)
		{
			switch (this.instrKind)
			{
			case JccInstr.InstrKind.Unchanged:
			case JccInstr.InstrKind.Short:
			case JccInstr.InstrKind.Near:
			{
				isOriginalInstruction = true;
				if (this.instrKind != JccInstr.InstrKind.Unchanged)
				{
					if (this.instrKind == JccInstr.InstrKind.Short)
					{
						this.instruction.InternalSetCodeNoCheck(this.instruction.Code.ToShortBranch());
					}
					else
					{
						this.instruction.InternalSetCodeNoCheck(this.instruction.Code.ToNearBranch());
					}
				}
				this.instruction.NearBranch64 = this.targetInstr.GetAddress();
				uint num;
				string text;
				if (!encoder.TryEncode(in this.instruction, this.IP, out num, out text))
				{
					constantOffsets = default(ConstantOffsets);
					return Instr.CreateErrorMessage(text, in this.instruction);
				}
				constantOffsets = encoder.GetConstantOffsets();
				return null;
			}
			case JccInstr.InstrKind.Long:
			{
				isOriginalInstruction = false;
				constantOffsets = default(ConstantOffsets);
				this.pointerData.Data = this.targetInstr.GetAddress();
				Instruction instruction = default(Instruction);
				instruction.InternalSetCodeNoCheck(JccInstr.ShortBrToNativeBr(this.instruction.Code.NegateConditionCode().ToShortBranch(), encoder.Bitness));
				if (this.instruction.OpCount != 1)
				{
					throw new InvalidOperationException();
				}
				instruction.Op0Kind = OpKind.NearBranch64;
				instruction.NearBranch64 = this.IP + (ulong)this.longInstructionSize64;
				string text;
				uint num2;
				if (!encoder.TryEncode(in instruction, this.IP, out num2, out text))
				{
					return Instr.CreateErrorMessage(text, in this.instruction);
				}
				uint num;
				text = base.EncodeBranchToPointerData(encoder, false, this.IP + (ulong)num2, this.pointerData, out num, this.Size - num2);
				if (text != null)
				{
					return Instr.CreateErrorMessage(text, in this.instruction);
				}
				return null;
			}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x00081CD0 File Offset: 0x0007FED0
		private static Code ShortBrToNativeBr(Code code, int bitness)
		{
			Code code2;
			Code code3;
			Code code4;
			switch (code)
			{
			case Code.Jo_rel8_16:
			case Code.Jo_rel8_32:
			case Code.Jo_rel8_64:
				code2 = Code.Jo_rel8_16;
				code3 = Code.Jo_rel8_32;
				code4 = Code.Jo_rel8_64;
				break;
			case Code.Jno_rel8_16:
			case Code.Jno_rel8_32:
			case Code.Jno_rel8_64:
				code2 = Code.Jno_rel8_16;
				code3 = Code.Jno_rel8_32;
				code4 = Code.Jno_rel8_64;
				break;
			case Code.Jb_rel8_16:
			case Code.Jb_rel8_32:
			case Code.Jb_rel8_64:
				code2 = Code.Jb_rel8_16;
				code3 = Code.Jb_rel8_32;
				code4 = Code.Jb_rel8_64;
				break;
			case Code.Jae_rel8_16:
			case Code.Jae_rel8_32:
			case Code.Jae_rel8_64:
				code2 = Code.Jae_rel8_16;
				code3 = Code.Jae_rel8_32;
				code4 = Code.Jae_rel8_64;
				break;
			case Code.Je_rel8_16:
			case Code.Je_rel8_32:
			case Code.Je_rel8_64:
				code2 = Code.Je_rel8_16;
				code3 = Code.Je_rel8_32;
				code4 = Code.Je_rel8_64;
				break;
			case Code.Jne_rel8_16:
			case Code.Jne_rel8_32:
			case Code.Jne_rel8_64:
				code2 = Code.Jne_rel8_16;
				code3 = Code.Jne_rel8_32;
				code4 = Code.Jne_rel8_64;
				break;
			case Code.Jbe_rel8_16:
			case Code.Jbe_rel8_32:
			case Code.Jbe_rel8_64:
				code2 = Code.Jbe_rel8_16;
				code3 = Code.Jbe_rel8_32;
				code4 = Code.Jbe_rel8_64;
				break;
			case Code.Ja_rel8_16:
			case Code.Ja_rel8_32:
			case Code.Ja_rel8_64:
				code2 = Code.Ja_rel8_16;
				code3 = Code.Ja_rel8_32;
				code4 = Code.Ja_rel8_64;
				break;
			case Code.Js_rel8_16:
			case Code.Js_rel8_32:
			case Code.Js_rel8_64:
				code2 = Code.Js_rel8_16;
				code3 = Code.Js_rel8_32;
				code4 = Code.Js_rel8_64;
				break;
			case Code.Jns_rel8_16:
			case Code.Jns_rel8_32:
			case Code.Jns_rel8_64:
				code2 = Code.Jns_rel8_16;
				code3 = Code.Jns_rel8_32;
				code4 = Code.Jns_rel8_64;
				break;
			case Code.Jp_rel8_16:
			case Code.Jp_rel8_32:
			case Code.Jp_rel8_64:
				code2 = Code.Jp_rel8_16;
				code3 = Code.Jp_rel8_32;
				code4 = Code.Jp_rel8_64;
				break;
			case Code.Jnp_rel8_16:
			case Code.Jnp_rel8_32:
			case Code.Jnp_rel8_64:
				code2 = Code.Jnp_rel8_16;
				code3 = Code.Jnp_rel8_32;
				code4 = Code.Jnp_rel8_64;
				break;
			case Code.Jl_rel8_16:
			case Code.Jl_rel8_32:
			case Code.Jl_rel8_64:
				code2 = Code.Jl_rel8_16;
				code3 = Code.Jl_rel8_32;
				code4 = Code.Jl_rel8_64;
				break;
			case Code.Jge_rel8_16:
			case Code.Jge_rel8_32:
			case Code.Jge_rel8_64:
				code2 = Code.Jge_rel8_16;
				code3 = Code.Jge_rel8_32;
				code4 = Code.Jge_rel8_64;
				break;
			case Code.Jle_rel8_16:
			case Code.Jle_rel8_32:
			case Code.Jle_rel8_64:
				code2 = Code.Jle_rel8_16;
				code3 = Code.Jle_rel8_32;
				code4 = Code.Jle_rel8_64;
				break;
			case Code.Jg_rel8_16:
			case Code.Jg_rel8_32:
			case Code.Jg_rel8_64:
				code2 = Code.Jg_rel8_16;
				code3 = Code.Jg_rel8_32;
				code4 = Code.Jg_rel8_64;
				break;
			default:
				throw new ArgumentOutOfRangeException("code");
			}
			Code code5;
			if (bitness != 16)
			{
				if (bitness != 32)
				{
					if (bitness != 64)
					{
						throw new ArgumentOutOfRangeException("bitness");
					}
					code5 = code4;
				}
				else
				{
					code5 = code3;
				}
			}
			else
			{
				code5 = code2;
			}
			return code5;
		}

		// Token: 0x040038A7 RID: 14503
		private readonly byte bitness;

		// Token: 0x040038A8 RID: 14504
		private Instruction instruction;

		// Token: 0x040038A9 RID: 14505
		private TargetInstr targetInstr;

		// Token: 0x040038AA RID: 14506
		private BlockData pointerData;

		// Token: 0x040038AB RID: 14507
		private JccInstr.InstrKind instrKind;

		// Token: 0x040038AC RID: 14508
		private readonly byte shortInstructionSize;

		// Token: 0x040038AD RID: 14509
		private readonly byte nearInstructionSize;

		// Token: 0x040038AE RID: 14510
		private readonly byte longInstructionSize64;

		// Token: 0x020007B1 RID: 1969
		private enum InstrKind : byte
		{
			// Token: 0x040038B0 RID: 14512
			Unchanged,
			// Token: 0x040038B1 RID: 14513
			Short,
			// Token: 0x040038B2 RID: 14514
			Near,
			// Token: 0x040038B3 RID: 14515
			Long,
			// Token: 0x040038B4 RID: 14516
			Uninitialized
		}
	}
}
