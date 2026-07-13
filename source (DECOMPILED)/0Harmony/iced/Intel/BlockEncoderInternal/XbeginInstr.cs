using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.BlockEncoderInternal
{
	// Token: 0x020007B8 RID: 1976
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class XbeginInstr : Instr
	{
		// Token: 0x0600257A RID: 9594 RVA: 0x00082BE8 File Offset: 0x00080DE8
		public XbeginInstr(BlockEncoder blockEncoder, Block block, in Instruction instruction)
			: base(block, instruction.IP)
		{
			this.instruction = instruction;
			this.instrKind = XbeginInstr.InstrKind.Uninitialized;
			Instruction instruction2;
			if (!blockEncoder.FixBranches)
			{
				this.instrKind = XbeginInstr.InstrKind.Unchanged;
				instruction2 = instruction;
				instruction2.NearBranch64 = 0UL;
				this.Size = blockEncoder.GetInstructionSize(in instruction2, 0UL);
				return;
			}
			instruction2 = instruction;
			instruction2.InternalSetCodeNoCheck(Code.Xbegin_rel16);
			instruction2.NearBranch64 = 0UL;
			this.shortInstructionSize = (byte)blockEncoder.GetInstructionSize(in instruction2, 0UL);
			instruction2 = instruction;
			instruction2.InternalSetCodeNoCheck(Code.Xbegin_rel32);
			instruction2.NearBranch64 = 0UL;
			this.nearInstructionSize = (byte)blockEncoder.GetInstructionSize(in instruction2, 0UL);
			this.Size = (uint)this.nearInstructionSize;
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x00082CAB File Offset: 0x00080EAB
		public override void Initialize(BlockEncoder blockEncoder)
		{
			this.targetInstr = blockEncoder.GetTarget(this.instruction.NearBranchTarget);
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x00082CC4 File Offset: 0x00080EC4
		public override bool Optimize(ulong gained)
		{
			return this.TryOptimize(gained);
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x00082CD0 File Offset: 0x00080ED0
		private bool TryOptimize(ulong gained)
		{
			if (this.instrKind == XbeginInstr.InstrKind.Unchanged || this.instrKind == XbeginInstr.InstrKind.Rel16)
			{
				this.Done = true;
				return false;
			}
			long address = (long)this.targetInstr.GetAddress();
			ulong num = this.IP + (ulong)this.shortInstructionSize;
			long num2 = address - (long)num;
			num2 = Instr.CorrectDiff(this.targetInstr.IsInBlock(this.Block), num2, gained);
			if (-32768L <= num2 && num2 <= 32767L)
			{
				this.instrKind = XbeginInstr.InstrKind.Rel16;
				this.Size = (uint)this.shortInstructionSize;
				return true;
			}
			this.instrKind = XbeginInstr.InstrKind.Rel32;
			this.Size = (uint)this.nearInstructionSize;
			return false;
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x00082D68 File Offset: 0x00080F68
		[return: Nullable(2)]
		public override string TryEncode(Encoder encoder, out ConstantOffsets constantOffsets, out bool isOriginalInstruction)
		{
			XbeginInstr.InstrKind instrKind = this.instrKind;
			if (instrKind > XbeginInstr.InstrKind.Rel32)
			{
				if (instrKind != XbeginInstr.InstrKind.Uninitialized)
				{
				}
				throw new InvalidOperationException();
			}
			isOriginalInstruction = true;
			if (this.instrKind != XbeginInstr.InstrKind.Unchanged)
			{
				if (this.instrKind == XbeginInstr.InstrKind.Rel16)
				{
					this.instruction.InternalSetCodeNoCheck(Code.Xbegin_rel16);
				}
				else
				{
					this.instruction.InternalSetCodeNoCheck(Code.Xbegin_rel32);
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

		// Token: 0x040038D5 RID: 14549
		private Instruction instruction;

		// Token: 0x040038D6 RID: 14550
		private TargetInstr targetInstr;

		// Token: 0x040038D7 RID: 14551
		private XbeginInstr.InstrKind instrKind;

		// Token: 0x040038D8 RID: 14552
		private readonly byte shortInstructionSize;

		// Token: 0x040038D9 RID: 14553
		private readonly byte nearInstructionSize;

		// Token: 0x020007B9 RID: 1977
		private enum InstrKind : byte
		{
			// Token: 0x040038DB RID: 14555
			Unchanged,
			// Token: 0x040038DC RID: 14556
			Rel16,
			// Token: 0x040038DD RID: 14557
			Rel32,
			// Token: 0x040038DE RID: 14558
			Uninitialized
		}
	}
}
