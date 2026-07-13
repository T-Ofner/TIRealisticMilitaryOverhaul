using System;
using System.Collections.Generic;

namespace Mono.CompilerServices.SymbolWriter
{
	// Token: 0x0200031A RID: 794
	internal class LineNumberEntry
	{
		// Token: 0x060013FD RID: 5117 RVA: 0x0003FCB7 File Offset: 0x0003DEB7
		public LineNumberEntry(int file, int row, int column, int offset)
			: this(file, row, column, offset, false)
		{
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0003FCC5 File Offset: 0x0003DEC5
		public LineNumberEntry(int file, int row, int offset)
			: this(file, row, -1, offset, false)
		{
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x0003FCD2 File Offset: 0x0003DED2
		public LineNumberEntry(int file, int row, int column, int offset, bool is_hidden)
			: this(file, row, column, -1, -1, offset, is_hidden)
		{
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0003FCE3 File Offset: 0x0003DEE3
		public LineNumberEntry(int file, int row, int column, int end_row, int end_column, int offset, bool is_hidden)
		{
			this.File = file;
			this.Row = row;
			this.Column = column;
			this.EndRow = end_row;
			this.EndColumn = end_column;
			this.Offset = offset;
			this.IsHidden = is_hidden;
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0003FD20 File Offset: 0x0003DF20
		public override string ToString()
		{
			return string.Format("[Line {0}:{1},{2}-{3},{4}:{5}]", new object[] { this.File, this.Row, this.Column, this.EndRow, this.EndColumn, this.Offset });
		}

		// Token: 0x04000A10 RID: 2576
		public readonly int Row;

		// Token: 0x04000A11 RID: 2577
		public int Column;

		// Token: 0x04000A12 RID: 2578
		public int EndRow;

		// Token: 0x04000A13 RID: 2579
		public int EndColumn;

		// Token: 0x04000A14 RID: 2580
		public readonly int File;

		// Token: 0x04000A15 RID: 2581
		public readonly int Offset;

		// Token: 0x04000A16 RID: 2582
		public readonly bool IsHidden;

		// Token: 0x04000A17 RID: 2583
		public static readonly LineNumberEntry Null = new LineNumberEntry(0, 0, 0, 0);

		// Token: 0x0200031B RID: 795
		public sealed class LocationComparer : IComparer<LineNumberEntry>
		{
			// Token: 0x06001403 RID: 5123 RVA: 0x0003FDA4 File Offset: 0x0003DFA4
			public int Compare(LineNumberEntry l1, LineNumberEntry l2)
			{
				if (l1.Row != l2.Row)
				{
					return l1.Row.CompareTo(l2.Row);
				}
				return l1.Column.CompareTo(l2.Column);
			}

			// Token: 0x04000A18 RID: 2584
			public static readonly LineNumberEntry.LocationComparer Default = new LineNumberEntry.LocationComparer();
		}
	}
}
