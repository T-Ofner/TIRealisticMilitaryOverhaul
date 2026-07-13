using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel.BlockEncoderInternal
{
	// Token: 0x020007B7 RID: 1975
	[NullableContext(1)]
	[Nullable(0)]
	internal readonly struct TargetInstr
	{
		// Token: 0x06002576 RID: 9590 RVA: 0x00082B89 File Offset: 0x00080D89
		public TargetInstr(Instr instruction)
		{
			this.instruction = instruction;
			this.address = 0UL;
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x00082B9A File Offset: 0x00080D9A
		public TargetInstr(ulong address)
		{
			this.instruction = null;
			this.address = address;
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x00082BAA File Offset: 0x00080DAA
		public bool IsInBlock(Block block)
		{
			Instr instr = this.instruction;
			return ((instr != null) ? instr.Block : null) == block;
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x00082BC4 File Offset: 0x00080DC4
		public ulong GetAddress()
		{
			Instr instr = this.instruction;
			if (instr == null)
			{
				return this.address;
			}
			return instr.IP;
		}

		// Token: 0x040038D3 RID: 14547
		private readonly Instr instruction;

		// Token: 0x040038D4 RID: 14548
		private readonly ulong address;
	}
}
