using System;
using System.Diagnostics.SymbolStore;

namespace System.Reflection.Emit
{
	// Token: 0x02000365 RID: 869
	internal class SequencePointList
	{
		// Token: 0x0600273A RID: 10042 RVA: 0x0008BAF8 File Offset: 0x00089CF8
		public SequencePointList(ISymbolDocumentWriter doc)
		{
			this.doc = doc;
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x0008BB07 File Offset: 0x00089D07
		public ISymbolDocumentWriter Document
		{
			get
			{
				return this.doc;
			}
		}

		// Token: 0x0600273C RID: 10044 RVA: 0x0008BB10 File Offset: 0x00089D10
		public int[] GetOffsets()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].Offset;
			}
			return array;
		}

		// Token: 0x0600273D RID: 10045 RVA: 0x0008BB50 File Offset: 0x00089D50
		public int[] GetLines()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].Line;
			}
			return array;
		}

		// Token: 0x0600273E RID: 10046 RVA: 0x0008BB90 File Offset: 0x00089D90
		public int[] GetColumns()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].Col;
			}
			return array;
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x0008BBD0 File Offset: 0x00089DD0
		public int[] GetEndLines()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].EndLine;
			}
			return array;
		}

		// Token: 0x06002740 RID: 10048 RVA: 0x0008BC10 File Offset: 0x00089E10
		public int[] GetEndColumns()
		{
			int[] array = new int[this.count];
			for (int i = 0; i < this.count; i++)
			{
				array[i] = this.points[i].EndCol;
			}
			return array;
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06002741 RID: 10049 RVA: 0x0008BC4F File Offset: 0x00089E4F
		public int StartLine
		{
			get
			{
				return this.points[0].Line;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06002742 RID: 10050 RVA: 0x0008BC62 File Offset: 0x00089E62
		public int EndLine
		{
			get
			{
				return this.points[this.count - 1].Line;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06002743 RID: 10051 RVA: 0x0008BC7C File Offset: 0x00089E7C
		public int StartColumn
		{
			get
			{
				return this.points[0].Col;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06002744 RID: 10052 RVA: 0x0008BC8F File Offset: 0x00089E8F
		public int EndColumn
		{
			get
			{
				return this.points[this.count - 1].Col;
			}
		}

		// Token: 0x06002745 RID: 10053 RVA: 0x0008BCAC File Offset: 0x00089EAC
		public void AddSequencePoint(int offset, int line, int col, int endLine, int endCol)
		{
			SequencePoint sequencePoint = default(SequencePoint);
			sequencePoint.Offset = offset;
			sequencePoint.Line = line;
			sequencePoint.Col = col;
			sequencePoint.EndLine = endLine;
			sequencePoint.EndCol = endCol;
			if (this.points == null)
			{
				this.points = new SequencePoint[10];
			}
			else if (this.count >= this.points.Length)
			{
				SequencePoint[] array = new SequencePoint[this.count + 10];
				Array.Copy(this.points, array, this.points.Length);
				this.points = array;
			}
			this.points[this.count] = sequencePoint;
			this.count++;
		}

		// Token: 0x04001457 RID: 5207
		private ISymbolDocumentWriter doc;

		// Token: 0x04001458 RID: 5208
		private SequencePoint[] points;

		// Token: 0x04001459 RID: 5209
		private int count;

		// Token: 0x0400145A RID: 5210
		private const int arrayGrow = 10;
	}
}
