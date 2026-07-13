using System;
using System.Collections.Generic;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000031 RID: 49
	[NativeHeader("Modules/Physics/ArticulationBody.h")]
	public struct ArticulationJacobian
	{
		// Token: 0x0600027F RID: 639 RVA: 0x00003FB4 File Offset: 0x000021B4
		public ArticulationJacobian(int rows, int cols)
		{
			this.rowsCount = rows;
			this.colsCount = cols;
			this.matrixData = new List<float>(rows * cols);
			for (int i = 0; i < rows * cols; i++)
			{
				this.matrixData.Add(0f);
			}
		}

		// Token: 0x170000D5 RID: 213
		public float this[int row, int col]
		{
			get
			{
				bool flag = row < 0 || row >= this.rowsCount;
				if (flag)
				{
					throw new IndexOutOfRangeException();
				}
				bool flag2 = col < 0 || col >= this.colsCount;
				if (flag2)
				{
					throw new IndexOutOfRangeException();
				}
				return this.matrixData[row * this.colsCount + col];
			}
			set
			{
				bool flag = row < 0 || row >= this.rowsCount;
				if (flag)
				{
					throw new IndexOutOfRangeException();
				}
				bool flag2 = col < 0 || col >= this.colsCount;
				if (flag2)
				{
					throw new IndexOutOfRangeException();
				}
				this.matrixData[row * this.colsCount + col] = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000282 RID: 642 RVA: 0x000040C8 File Offset: 0x000022C8
		// (set) Token: 0x06000283 RID: 643 RVA: 0x000040E0 File Offset: 0x000022E0
		public int rows
		{
			get
			{
				return this.rowsCount;
			}
			set
			{
				this.rowsCount = value;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000284 RID: 644 RVA: 0x000040EC File Offset: 0x000022EC
		// (set) Token: 0x06000285 RID: 645 RVA: 0x00004104 File Offset: 0x00002304
		public int columns
		{
			get
			{
				return this.colsCount;
			}
			set
			{
				this.colsCount = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00004110 File Offset: 0x00002310
		// (set) Token: 0x06000287 RID: 647 RVA: 0x00004128 File Offset: 0x00002328
		public List<float> elements
		{
			get
			{
				return this.matrixData;
			}
			set
			{
				this.matrixData = value;
			}
		}

		// Token: 0x0400008C RID: 140
		private int rowsCount;

		// Token: 0x0400008D RID: 141
		private int colsCount;

		// Token: 0x0400008E RID: 142
		private List<float> matrixData;
	}
}
