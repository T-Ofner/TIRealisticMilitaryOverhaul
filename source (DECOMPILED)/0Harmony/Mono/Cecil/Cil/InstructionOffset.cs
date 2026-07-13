using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002ED RID: 749
	internal struct InstructionOffset
	{
		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x0003DB3C File Offset: 0x0003BD3C
		public int Offset
		{
			get
			{
				if (this.instruction != null)
				{
					return this.instruction.Offset;
				}
				if (this.offset != null)
				{
					return this.offset.Value;
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x0003DB70 File Offset: 0x0003BD70
		public bool IsEndOfMethod
		{
			get
			{
				return this.instruction == null && this.offset == null;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x0003DB8A File Offset: 0x0003BD8A
		internal bool IsResolved
		{
			get
			{
				return this.instruction != null || this.offset == null;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x0003DBA4 File Offset: 0x0003BDA4
		internal Instruction ResolvedInstruction
		{
			get
			{
				return this.instruction;
			}
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0003DBAC File Offset: 0x0003BDAC
		public InstructionOffset(Instruction instruction)
		{
			if (instruction == null)
			{
				throw new ArgumentNullException("instruction");
			}
			this.instruction = instruction;
			this.offset = null;
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0003DBCF File Offset: 0x0003BDCF
		public InstructionOffset(int offset)
		{
			this.instruction = null;
			this.offset = new int?(offset);
		}

		// Token: 0x04000989 RID: 2441
		private readonly Instruction instruction;

		// Token: 0x0400098A RID: 2442
		private readonly int? offset;
	}
}
