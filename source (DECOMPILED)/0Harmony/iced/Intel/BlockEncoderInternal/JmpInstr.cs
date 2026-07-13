using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.BlockEncoderInternal
{
	// Token: 0x020007B2 RID: 1970
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class JmpInstr : Instr
	{
		// Token: 0x06002567 RID: 9575 RVA: 0x00081F40 File Offset: 0x00080140
		public JmpInstr(BlockEncoder blockEncoder, Block block, in Instruction instruction)
			: base(block, instruction.IP)
		{
			this.bitness = (byte)blockEncoder.Bitness;
			this.instruction = instruction;
			this.instrKind = JmpInstr.InstrKind.Uninitialized;
			Instruction instruction2;
			if (!blockEncoder.FixBranches)
			{
				this.instrKind = JmpInstr.InstrKind.Unchanged;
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
				this.Size = Math.Max((uint)this.nearInstructionSize, 6U);
				return;
			}
			this.Size = (uint)this.nearInstructionSize;
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x00082039 File Offset: 0x00080239
		public override void Initialize(BlockEncoder blockEncoder)
		{
			this.targetInstr = blockEncoder.GetTarget(this.instruction.NearBranchTarget);
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x00082052 File Offset: 0x00080252
		public override bool Optimize(ulong gained)
		{
			return this.TryOptimize(gained);
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x0008205C File Offset: 0x0008025C
		private bool TryOptimize(ulong gained)
		{
			if (this.instrKind == JmpInstr.InstrKind.Unchanged || this.instrKind == JmpInstr.InstrKind.Short)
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
				this.instrKind = JmpInstr.InstrKind.Short;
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
				this.instrKind = JmpInstr.InstrKind.Near;
				this.Size = (uint)this.nearInstructionSize;
				return true;
			}
			if (this.pointerData == null)
			{
				this.pointerData = this.Block.AllocPointerLocation();
			}
			this.instrKind = JmpInstr.InstrKind.Long;
			return false;
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x000821E4 File Offset: 0x000803E4
		[return: Nullable(2)]
		public override string TryEncode(Encoder encoder, out ConstantOffsets constantOffsets, out bool isOriginalInstruction)
		{
			switch (this.instrKind)
			{
			case JmpInstr.InstrKind.Unchanged:
			case JmpInstr.InstrKind.Short:
			case JmpInstr.InstrKind.Near:
			{
				isOriginalInstruction = true;
				if (this.instrKind != JmpInstr.InstrKind.Unchanged)
				{
					if (this.instrKind == JmpInstr.InstrKind.Short)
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
			case JmpInstr.InstrKind.Long:
			{
				isOriginalInstruction = false;
				constantOffsets = default(ConstantOffsets);
				this.pointerData.Data = this.targetInstr.GetAddress();
				uint num;
				string text = base.EncodeBranchToPointerData(encoder, false, this.IP, this.pointerData, out num, this.Size);
				if (text != null)
				{
					return Instr.CreateErrorMessage(text, in this.instruction);
				}
				return null;
			}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x040038B5 RID: 14517
		private readonly byte bitness;

		// Token: 0x040038B6 RID: 14518
		private Instruction instruction;

		// Token: 0x040038B7 RID: 14519
		private TargetInstr targetInstr;

		// Token: 0x040038B8 RID: 14520
		private BlockData pointerData;

		// Token: 0x040038B9 RID: 14521
		private JmpInstr.InstrKind instrKind;

		// Token: 0x040038BA RID: 14522
		private readonly byte shortInstructionSize;

		// Token: 0x040038BB RID: 14523
		private readonly byte nearInstructionSize;

		// Token: 0x020007B3 RID: 1971
		private enum InstrKind : byte
		{
			// Token: 0x040038BD RID: 14525
			Unchanged,
			// Token: 0x040038BE RID: 14526
			Short,
			// Token: 0x040038BF RID: 14527
			Near,
			// Token: 0x040038C0 RID: 14528
			Long,
			// Token: 0x040038C1 RID: 14529
			Uninitialized
		}
	}
}
