using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.BlockEncoderInternal
{
	// Token: 0x020007AB RID: 1963
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class CallInstr : Instr
	{
		// Token: 0x0600254B RID: 9547 RVA: 0x00080FF0 File Offset: 0x0007F1F0
		public CallInstr(BlockEncoder blockEncoder, Block block, in Instruction instruction)
			: base(block, instruction.IP)
		{
			this.bitness = (byte)blockEncoder.Bitness;
			this.instruction = instruction;
			Instruction instruction2 = instruction;
			instruction2.NearBranch64 = 0UL;
			this.origInstructionSize = (byte)blockEncoder.GetInstructionSize(in instruction2, 0UL);
			if (!blockEncoder.FixBranches)
			{
				this.Size = (uint)this.origInstructionSize;
				this.useOrigInstruction = true;
				return;
			}
			if (blockEncoder.Bitness == 64)
			{
				this.Size = Math.Max((uint)this.origInstructionSize, 6U);
				return;
			}
			this.Size = (uint)this.origInstructionSize;
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x00081089 File Offset: 0x0007F289
		public override void Initialize(BlockEncoder blockEncoder)
		{
			this.targetInstr = blockEncoder.GetTarget(this.instruction.NearBranchTarget);
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x000810A2 File Offset: 0x0007F2A2
		public override bool Optimize(ulong gained)
		{
			return this.TryOptimize(gained);
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x000810AC File Offset: 0x0007F2AC
		private bool TryOptimize(ulong gained)
		{
			if (this.Done || this.useOrigInstruction)
			{
				this.Done = true;
				return false;
			}
			bool flag = this.bitness != 64 || this.targetInstr.IsInBlock(this.Block);
			if (!flag)
			{
				long address = (long)this.targetInstr.GetAddress();
				ulong num = this.IP + (ulong)this.origInstructionSize;
				long num2 = address - (long)num;
				num2 = Instr.CorrectDiff(this.targetInstr.IsInBlock(this.Block), num2, gained);
				flag = -2147483648L <= num2 && num2 <= 2147483647L;
			}
			if (flag)
			{
				if (this.pointerData != null)
				{
					this.pointerData.IsValid = false;
				}
				this.Size = (uint)this.origInstructionSize;
				this.useOrigInstruction = true;
				this.Done = true;
				return true;
			}
			if (this.pointerData == null)
			{
				this.pointerData = this.Block.AllocPointerLocation();
			}
			return false;
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x00081190 File Offset: 0x0007F390
		[return: Nullable(2)]
		public override string TryEncode(Encoder encoder, out ConstantOffsets constantOffsets, out bool isOriginalInstruction)
		{
			if (this.useOrigInstruction)
			{
				isOriginalInstruction = true;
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
			else
			{
				isOriginalInstruction = false;
				constantOffsets = default(ConstantOffsets);
				this.pointerData.Data = this.targetInstr.GetAddress();
				uint num;
				string text2 = base.EncodeBranchToPointerData(encoder, true, this.IP, this.pointerData, out num, this.Size);
				if (text2 != null)
				{
					return Instr.CreateErrorMessage(text2, in this.instruction);
				}
				return null;
			}
		}

		// Token: 0x0400388E RID: 14478
		private readonly byte bitness;

		// Token: 0x0400388F RID: 14479
		private Instruction instruction;

		// Token: 0x04003890 RID: 14480
		private TargetInstr targetInstr;

		// Token: 0x04003891 RID: 14481
		private readonly byte origInstructionSize;

		// Token: 0x04003892 RID: 14482
		private BlockData pointerData;

		// Token: 0x04003893 RID: 14483
		private bool useOrigInstruction;
	}
}
