using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002E7 RID: 743
	internal sealed class SequencePoint
	{
		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001309 RID: 4873 RVA: 0x0003D864 File Offset: 0x0003BA64
		public int Offset
		{
			get
			{
				return this.offset.Offset;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x0003D871 File Offset: 0x0003BA71
		// (set) Token: 0x0600130B RID: 4875 RVA: 0x0003D879 File Offset: 0x0003BA79
		public int StartLine
		{
			get
			{
				return this.start_line;
			}
			set
			{
				this.start_line = value;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x0003D882 File Offset: 0x0003BA82
		// (set) Token: 0x0600130D RID: 4877 RVA: 0x0003D88A File Offset: 0x0003BA8A
		public int StartColumn
		{
			get
			{
				return this.start_column;
			}
			set
			{
				this.start_column = value;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x0003D893 File Offset: 0x0003BA93
		// (set) Token: 0x0600130F RID: 4879 RVA: 0x0003D89B File Offset: 0x0003BA9B
		public int EndLine
		{
			get
			{
				return this.end_line;
			}
			set
			{
				this.end_line = value;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x0003D8A4 File Offset: 0x0003BAA4
		// (set) Token: 0x06001311 RID: 4881 RVA: 0x0003D8AC File Offset: 0x0003BAAC
		public int EndColumn
		{
			get
			{
				return this.end_column;
			}
			set
			{
				this.end_column = value;
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x0003D8B5 File Offset: 0x0003BAB5
		public bool IsHidden
		{
			get
			{
				return this.start_line == 16707566 && this.start_line == this.end_line;
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001313 RID: 4883 RVA: 0x0003D8D4 File Offset: 0x0003BAD4
		// (set) Token: 0x06001314 RID: 4884 RVA: 0x0003D8DC File Offset: 0x0003BADC
		public Document Document
		{
			get
			{
				return this.document;
			}
			set
			{
				this.document = value;
			}
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x0003D8E5 File Offset: 0x0003BAE5
		internal SequencePoint(int offset, Document document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.offset = new InstructionOffset(offset);
			this.document = document;
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0003D90E File Offset: 0x0003BB0E
		public SequencePoint(Instruction instruction, Document document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.offset = new InstructionOffset(instruction);
			this.document = document;
		}

		// Token: 0x0400096C RID: 2412
		internal InstructionOffset offset;

		// Token: 0x0400096D RID: 2413
		private Document document;

		// Token: 0x0400096E RID: 2414
		private int start_line;

		// Token: 0x0400096F RID: 2415
		private int start_column;

		// Token: 0x04000970 RID: 2416
		private int end_line;

		// Token: 0x04000971 RID: 2417
		private int end_column;
	}
}
