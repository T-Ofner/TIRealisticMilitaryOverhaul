using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002FB RID: 763
	internal sealed class StateMachineScope
	{
		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001372 RID: 4978 RVA: 0x0003DFC4 File Offset: 0x0003C1C4
		// (set) Token: 0x06001373 RID: 4979 RVA: 0x0003DFCC File Offset: 0x0003C1CC
		public InstructionOffset Start
		{
			get
			{
				return this.start;
			}
			set
			{
				this.start = value;
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001374 RID: 4980 RVA: 0x0003DFD5 File Offset: 0x0003C1D5
		// (set) Token: 0x06001375 RID: 4981 RVA: 0x0003DFDD File Offset: 0x0003C1DD
		public InstructionOffset End
		{
			get
			{
				return this.end;
			}
			set
			{
				this.end = value;
			}
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x0003DFE6 File Offset: 0x0003C1E6
		internal StateMachineScope(int start, int end)
		{
			this.start = new InstructionOffset(start);
			this.end = new InstructionOffset(end);
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0003E008 File Offset: 0x0003C208
		public StateMachineScope(Instruction start, Instruction end)
		{
			this.start = new InstructionOffset(start);
			this.end = ((end != null) ? new InstructionOffset(end) : default(InstructionOffset));
		}

		// Token: 0x040009B8 RID: 2488
		internal InstructionOffset start;

		// Token: 0x040009B9 RID: 2489
		internal InstructionOffset end;
	}
}
