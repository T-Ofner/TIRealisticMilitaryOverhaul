using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.BlockEncoderInternal
{
	// Token: 0x020007B6 RID: 1974
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class SimpleInstr : Instr
	{
		// Token: 0x06002572 RID: 9586 RVA: 0x00082B09 File Offset: 0x00080D09
		public SimpleInstr(BlockEncoder blockEncoder, Block block, in Instruction instruction)
			: base(block, instruction.IP)
		{
			this.Done = true;
			this.instruction = instruction;
			this.Size = blockEncoder.GetInstructionSize(in instruction, instruction.IP);
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x000193CD File Offset: 0x000175CD
		public override void Initialize(BlockEncoder blockEncoder)
		{
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x0001908C File Offset: 0x0001728C
		public override bool Optimize(ulong gained)
		{
			return false;
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x00082B40 File Offset: 0x00080D40
		[return: Nullable(2)]
		public override string TryEncode(Encoder encoder, out ConstantOffsets constantOffsets, out bool isOriginalInstruction)
		{
			isOriginalInstruction = true;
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

		// Token: 0x040038D2 RID: 14546
		private Instruction instruction;
	}
}
