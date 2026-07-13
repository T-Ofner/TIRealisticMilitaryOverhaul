using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000102 RID: 258
	[UsedByNativeCode]
	public struct RectInt : IEquatable<RectInt>, IFormattable
	{
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x0000A6F8 File Offset: 0x000088F8
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x0000A710 File Offset: 0x00008910
		public int x
		{
			get
			{
				return this.m_XMin;
			}
			set
			{
				this.m_XMin = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0000A71C File Offset: 0x0000891C
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x0000A734 File Offset: 0x00008934
		public int y
		{
			get
			{
				return this.m_YMin;
			}
			set
			{
				this.m_YMin = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0000A740 File Offset: 0x00008940
		public Vector2 center
		{
			get
			{
				return new Vector2((float)this.x + (float)this.m_Width / 2f, (float)this.y + (float)this.m_Height / 2f);
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0000A784 File Offset: 0x00008984
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0000A7A7 File Offset: 0x000089A7
		public Vector2Int min
		{
			get
			{
				return new Vector2Int(this.xMin, this.yMin);
			}
			set
			{
				this.xMin = value.x;
				this.yMin = value.y;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0000A7C8 File Offset: 0x000089C8
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x0000A7EB File Offset: 0x000089EB
		public Vector2Int max
		{
			get
			{
				return new Vector2Int(this.xMax, this.yMax);
			}
			set
			{
				this.xMax = value.x;
				this.yMax = value.y;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0000A80C File Offset: 0x00008A0C
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x0000A824 File Offset: 0x00008A24
		public int width
		{
			get
			{
				return this.m_Width;
			}
			set
			{
				this.m_Width = value;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0000A830 File Offset: 0x00008A30
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0000A848 File Offset: 0x00008A48
		public int height
		{
			get
			{
				return this.m_Height;
			}
			set
			{
				this.m_Height = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0000A854 File Offset: 0x00008A54
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x0000A880 File Offset: 0x00008A80
		public int xMin
		{
			get
			{
				return Math.Min(this.m_XMin, this.m_XMin + this.m_Width);
			}
			set
			{
				int xMax = this.xMax;
				this.m_XMin = value;
				this.m_Width = xMax - this.m_XMin;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0000A8AC File Offset: 0x00008AAC
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x0000A8D8 File Offset: 0x00008AD8
		public int yMin
		{
			get
			{
				return Math.Min(this.m_YMin, this.m_YMin + this.m_Height);
			}
			set
			{
				int yMax = this.yMax;
				this.m_YMin = value;
				this.m_Height = yMax - this.m_YMin;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0000A904 File Offset: 0x00008B04
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x0000A92E File Offset: 0x00008B2E
		public int xMax
		{
			get
			{
				return Math.Max(this.m_XMin, this.m_XMin + this.m_Width);
			}
			set
			{
				this.m_Width = value - this.m_XMin;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x0000A940 File Offset: 0x00008B40
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x0000A96A File Offset: 0x00008B6A
		public int yMax
		{
			get
			{
				return Math.Max(this.m_YMin, this.m_YMin + this.m_Height);
			}
			set
			{
				this.m_Height = value - this.m_YMin;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0000A97C File Offset: 0x00008B7C
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x0000A99F File Offset: 0x00008B9F
		public Vector2Int position
		{
			get
			{
				return new Vector2Int(this.m_XMin, this.m_YMin);
			}
			set
			{
				this.m_XMin = value.x;
				this.m_YMin = value.y;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0000A9BC File Offset: 0x00008BBC
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x0000A9DF File Offset: 0x00008BDF
		public Vector2Int size
		{
			get
			{
				return new Vector2Int(this.m_Width, this.m_Height);
			}
			set
			{
				this.m_Width = value.x;
				this.m_Height = value.y;
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0000A9FC File Offset: 0x00008BFC
		public void SetMinMax(Vector2Int minPosition, Vector2Int maxPosition)
		{
			this.min = minPosition;
			this.max = maxPosition;
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0000AA0F File Offset: 0x00008C0F
		public RectInt(int xMin, int yMin, int width, int height)
		{
			this.m_XMin = xMin;
			this.m_YMin = yMin;
			this.m_Width = width;
			this.m_Height = height;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0000AA2F File Offset: 0x00008C2F
		public RectInt(Vector2Int position, Vector2Int size)
		{
			this.m_XMin = position.x;
			this.m_YMin = position.y;
			this.m_Width = size.x;
			this.m_Height = size.y;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0000AA68 File Offset: 0x00008C68
		public void ClampToBounds(RectInt bounds)
		{
			this.position = new Vector2Int(Math.Max(Math.Min(bounds.xMax, this.position.x), bounds.xMin), Math.Max(Math.Min(bounds.yMax, this.position.y), bounds.yMin));
			this.size = new Vector2Int(Math.Min(bounds.xMax - this.position.x, this.size.x), Math.Min(bounds.yMax - this.position.y, this.size.y));
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0000AB2C File Offset: 0x00008D2C
		public bool Contains(Vector2Int position)
		{
			return position.x >= this.xMin && position.y >= this.yMin && position.x < this.xMax && position.y < this.yMax;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0000AB80 File Offset: 0x00008D80
		public bool Overlaps(RectInt other)
		{
			return other.xMin < this.xMax && other.xMax > this.xMin && other.yMin < this.yMax && other.yMax > this.yMin;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0000ABD4 File Offset: 0x00008DD4
		public override string ToString()
		{
			return this.ToString(null, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0000ABF8 File Offset: 0x00008DF8
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0000AC1C File Offset: 0x00008E1C
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return UnityString.Format("(x:{0}, y:{1}, width:{2}, height:{3})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider),
				this.width.ToString(format, formatProvider),
				this.height.ToString(format, formatProvider)
			});
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0000AC8C File Offset: 0x00008E8C
		public bool Equals(RectInt other)
		{
			return this.m_XMin == other.m_XMin && this.m_YMin == other.m_YMin && this.m_Width == other.m_Width && this.m_Height == other.m_Height;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x0000ACDC File Offset: 0x00008EDC
		public RectInt.PositionEnumerator allPositionsWithin
		{
			get
			{
				return new RectInt.PositionEnumerator(this.min, this.max);
			}
		}

		// Token: 0x04000340 RID: 832
		private int m_XMin;

		// Token: 0x04000341 RID: 833
		private int m_YMin;

		// Token: 0x04000342 RID: 834
		private int m_Width;

		// Token: 0x04000343 RID: 835
		private int m_Height;

		// Token: 0x02000103 RID: 259
		public struct PositionEnumerator : IEnumerator<Vector2Int>, IEnumerator, IDisposable
		{
			// Token: 0x060006DF RID: 1759 RVA: 0x0000AD00 File Offset: 0x00008F00
			public PositionEnumerator(Vector2Int min, Vector2Int max)
			{
				this._current = min;
				this._min = min;
				this._max = max;
				this.Reset();
			}

			// Token: 0x060006E0 RID: 1760 RVA: 0x0000AD2C File Offset: 0x00008F2C
			public RectInt.PositionEnumerator GetEnumerator()
			{
				return this;
			}

			// Token: 0x060006E1 RID: 1761 RVA: 0x0000AD44 File Offset: 0x00008F44
			public bool MoveNext()
			{
				bool flag = this._current.y >= this._max.y;
				bool flag2;
				if (flag)
				{
					flag2 = false;
				}
				else
				{
					int num = this._current.x;
					this._current.x = num + 1;
					bool flag3 = this._current.x >= this._max.x;
					if (flag3)
					{
						this._current.x = this._min.x;
						bool flag4 = this._current.x >= this._max.x;
						if (flag4)
						{
							return false;
						}
						num = this._current.y;
						this._current.y = num + 1;
						bool flag5 = this._current.y >= this._max.y;
						if (flag5)
						{
							return false;
						}
					}
					flag2 = true;
				}
				return flag2;
			}

			// Token: 0x060006E2 RID: 1762 RVA: 0x0000AE40 File Offset: 0x00009040
			public void Reset()
			{
				this._current = this._min;
				int x = this._current.x;
				this._current.x = x - 1;
			}

			// Token: 0x17000191 RID: 401
			// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0000AE70 File Offset: 0x00009070
			public Vector2Int Current
			{
				get
				{
					return this._current;
				}
			}

			// Token: 0x17000192 RID: 402
			// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0000AE88 File Offset: 0x00009088
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x060006E5 RID: 1765 RVA: 0x00004097 File Offset: 0x00002297
			void IDisposable.Dispose()
			{
			}

			// Token: 0x04000344 RID: 836
			private readonly Vector2Int _min;

			// Token: 0x04000345 RID: 837
			private readonly Vector2Int _max;

			// Token: 0x04000346 RID: 838
			private Vector2Int _current;
		}
	}
}
