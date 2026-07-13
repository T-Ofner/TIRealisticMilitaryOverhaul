using System;

namespace System.Reflection.Emit
{
	// Token: 0x0200035F RID: 863
	internal struct ILExceptionInfo
	{
		// Token: 0x060026EC RID: 9964 RVA: 0x00089748 File Offset: 0x00087948
		internal int NumHandlers()
		{
			return this.handlers.Length;
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x00089754 File Offset: 0x00087954
		internal void AddCatch(Type extype, int offset)
		{
			this.End(offset);
			this.add_block(offset);
			int num = this.handlers.Length - 1;
			this.handlers[num].type = 0;
			this.handlers[num].start = offset;
			this.handlers[num].extype = extype;
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x000897B0 File Offset: 0x000879B0
		internal void AddFinally(int offset)
		{
			this.End(offset);
			this.add_block(offset);
			int num = this.handlers.Length - 1;
			this.handlers[num].type = 2;
			this.handlers[num].start = offset;
			this.handlers[num].extype = null;
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x0008980C File Offset: 0x00087A0C
		internal void AddFault(int offset)
		{
			this.End(offset);
			this.add_block(offset);
			int num = this.handlers.Length - 1;
			this.handlers[num].type = 4;
			this.handlers[num].start = offset;
			this.handlers[num].extype = null;
		}

		// Token: 0x060026F0 RID: 9968 RVA: 0x00089868 File Offset: 0x00087A68
		internal void AddFilter(int offset)
		{
			this.End(offset);
			this.add_block(offset);
			int num = this.handlers.Length - 1;
			this.handlers[num].type = -1;
			this.handlers[num].extype = null;
			this.handlers[num].filter_offset = offset;
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x000898C4 File Offset: 0x00087AC4
		internal void End(int offset)
		{
			if (this.handlers == null)
			{
				return;
			}
			int num = this.handlers.Length - 1;
			if (num >= 0)
			{
				this.handlers[num].len = offset - this.handlers[num].start;
			}
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x0008990D File Offset: 0x00087B0D
		internal int LastClauseType()
		{
			if (this.handlers != null)
			{
				return this.handlers[this.handlers.Length - 1].type;
			}
			return 0;
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x00089934 File Offset: 0x00087B34
		internal void PatchFilterClause(int start)
		{
			if (this.handlers != null && this.handlers.Length != 0)
			{
				this.handlers[this.handlers.Length - 1].start = start;
				this.handlers[this.handlers.Length - 1].type = 1;
			}
		}

		// Token: 0x060026F4 RID: 9972 RVA: 0x00002194 File Offset: 0x00000394
		internal void Debug(int b)
		{
		}

		// Token: 0x060026F5 RID: 9973 RVA: 0x00089988 File Offset: 0x00087B88
		private void add_block(int offset)
		{
			if (this.handlers != null)
			{
				int num = this.handlers.Length;
				ILExceptionBlock[] array = new ILExceptionBlock[num + 1];
				Array.Copy(this.handlers, array, num);
				this.handlers = array;
				this.handlers[num].len = offset - this.handlers[num].start;
				return;
			}
			this.handlers = new ILExceptionBlock[1];
			this.len = offset - this.start;
		}

		// Token: 0x04001437 RID: 5175
		internal ILExceptionBlock[] handlers;

		// Token: 0x04001438 RID: 5176
		internal int start;

		// Token: 0x04001439 RID: 5177
		internal int len;

		// Token: 0x0400143A RID: 5178
		internal Label end;
	}
}
