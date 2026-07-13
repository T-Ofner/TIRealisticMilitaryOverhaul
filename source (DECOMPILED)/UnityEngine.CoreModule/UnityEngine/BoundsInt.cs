using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000FB RID: 251
	[UsedByNativeCode]
	public struct BoundsInt : IEquatable<BoundsInt>, IFormattable
	{
		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00008B08 File Offset: 0x00006D08
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x00008B25 File Offset: 0x00006D25
		public int x
		{
			get
			{
				return this.m_Position.x;
			}
			set
			{
				this.m_Position.x = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00008B38 File Offset: 0x00006D38
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x00008B55 File Offset: 0x00006D55
		public int y
		{
			get
			{
				return this.m_Position.y;
			}
			set
			{
				this.m_Position.y = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00008B68 File Offset: 0x00006D68
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x00008B85 File Offset: 0x00006D85
		public int z
		{
			get
			{
				return this.m_Position.z;
			}
			set
			{
				this.m_Position.z = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x00008B98 File Offset: 0x00006D98
		public Vector3 center
		{
			get
			{
				return new Vector3((float)this.x + (float)this.m_Size.x / 2f, (float)this.y + (float)this.m_Size.y / 2f, (float)this.z + (float)this.m_Size.z / 2f);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00008C00 File Offset: 0x00006E00
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x00008C29 File Offset: 0x00006E29
		public Vector3Int min
		{
			get
			{
				return new Vector3Int(this.xMin, this.yMin, this.zMin);
			}
			set
			{
				this.xMin = value.x;
				this.yMin = value.y;
				this.zMin = value.z;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x00008C58 File Offset: 0x00006E58
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x00008C81 File Offset: 0x00006E81
		public Vector3Int max
		{
			get
			{
				return new Vector3Int(this.xMax, this.yMax, this.zMax);
			}
			set
			{
				this.xMax = value.x;
				this.yMax = value.y;
				this.zMax = value.z;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00008CB0 File Offset: 0x00006EB0
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x00008CEC File Offset: 0x00006EEC
		public int xMin
		{
			get
			{
				return Math.Min(this.m_Position.x, this.m_Position.x + this.m_Size.x);
			}
			set
			{
				int xMax = this.xMax;
				this.m_Position.x = value;
				this.m_Size.x = xMax - this.m_Position.x;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00008D28 File Offset: 0x00006F28
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x00008D64 File Offset: 0x00006F64
		public int yMin
		{
			get
			{
				return Math.Min(this.m_Position.y, this.m_Position.y + this.m_Size.y);
			}
			set
			{
				int yMax = this.yMax;
				this.m_Position.y = value;
				this.m_Size.y = yMax - this.m_Position.y;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x00008DA0 File Offset: 0x00006FA0
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x00008DDC File Offset: 0x00006FDC
		public int zMin
		{
			get
			{
				return Math.Min(this.m_Position.z, this.m_Position.z + this.m_Size.z);
			}
			set
			{
				int zMax = this.zMax;
				this.m_Position.z = value;
				this.m_Size.z = zMax - this.m_Position.z;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00008E18 File Offset: 0x00007018
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x00008E51 File Offset: 0x00007051
		public int xMax
		{
			get
			{
				return Math.Max(this.m_Position.x, this.m_Position.x + this.m_Size.x);
			}
			set
			{
				this.m_Size.x = value - this.m_Position.x;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x00008E70 File Offset: 0x00007070
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00008EA9 File Offset: 0x000070A9
		public int yMax
		{
			get
			{
				return Math.Max(this.m_Position.y, this.m_Position.y + this.m_Size.y);
			}
			set
			{
				this.m_Size.y = value - this.m_Position.y;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00008EC8 File Offset: 0x000070C8
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x00008F01 File Offset: 0x00007101
		public int zMax
		{
			get
			{
				return Math.Max(this.m_Position.z, this.m_Position.z + this.m_Size.z);
			}
			set
			{
				this.m_Size.z = value - this.m_Position.z;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x00008F20 File Offset: 0x00007120
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x00008F38 File Offset: 0x00007138
		public Vector3Int position
		{
			get
			{
				return this.m_Position;
			}
			set
			{
				this.m_Position = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00008F44 File Offset: 0x00007144
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x00008F5C File Offset: 0x0000715C
		public Vector3Int size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00008F66 File Offset: 0x00007166
		public BoundsInt(int xMin, int yMin, int zMin, int sizeX, int sizeY, int sizeZ)
		{
			this.m_Position = new Vector3Int(xMin, yMin, zMin);
			this.m_Size = new Vector3Int(sizeX, sizeY, sizeZ);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00008F88 File Offset: 0x00007188
		public BoundsInt(Vector3Int position, Vector3Int size)
		{
			this.m_Position = position;
			this.m_Size = size;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00008F99 File Offset: 0x00007199
		public void SetMinMax(Vector3Int minPosition, Vector3Int maxPosition)
		{
			this.min = minPosition;
			this.max = maxPosition;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00008FAC File Offset: 0x000071AC
		public void ClampToBounds(BoundsInt bounds)
		{
			this.position = new Vector3Int(Math.Max(Math.Min(bounds.xMax, this.position.x), bounds.xMin), Math.Max(Math.Min(bounds.yMax, this.position.y), bounds.yMin), Math.Max(Math.Min(bounds.zMax, this.position.z), bounds.zMin));
			this.size = new Vector3Int(Math.Min(bounds.xMax - this.position.x, this.size.x), Math.Min(bounds.yMax - this.position.y, this.size.y), Math.Min(bounds.zMax - this.position.z, this.size.z));
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x000090C0 File Offset: 0x000072C0
		public bool Contains(Vector3Int position)
		{
			return position.x >= this.xMin && position.y >= this.yMin && position.z >= this.zMin && position.x < this.xMax && position.y < this.yMax && position.z < this.zMax;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00009130 File Offset: 0x00007330
		public override string ToString()
		{
			return this.ToString(null, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00009154 File Offset: 0x00007354
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00009178 File Offset: 0x00007378
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return UnityString.Format("Position: {0}, Size: {1}", new object[]
			{
				this.m_Position.ToString(format, formatProvider),
				this.m_Size.ToString(format, formatProvider)
			});
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x000091BC File Offset: 0x000073BC
		public static bool operator ==(BoundsInt lhs, BoundsInt rhs)
		{
			return lhs.m_Position == rhs.m_Position && lhs.m_Size == rhs.m_Size;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000091F8 File Offset: 0x000073F8
		public static bool operator !=(BoundsInt lhs, BoundsInt rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00009214 File Offset: 0x00007414
		public override bool Equals(object other)
		{
			bool flag = !(other is BoundsInt);
			return !flag && this.Equals((BoundsInt)other);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00009248 File Offset: 0x00007448
		public bool Equals(BoundsInt other)
		{
			return this.m_Position.Equals(other.m_Position) && this.m_Size.Equals(other.m_Size);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00009284 File Offset: 0x00007484
		public override int GetHashCode()
		{
			return this.m_Position.GetHashCode() ^ (this.m_Size.GetHashCode() << 2);
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x000092BC File Offset: 0x000074BC
		public BoundsInt.PositionEnumerator allPositionsWithin
		{
			get
			{
				return new BoundsInt.PositionEnumerator(this.min, this.max);
			}
		}

		// Token: 0x04000330 RID: 816
		private Vector3Int m_Position;

		// Token: 0x04000331 RID: 817
		private Vector3Int m_Size;

		// Token: 0x020000FC RID: 252
		public struct PositionEnumerator : IEnumerator<Vector3Int>, IEnumerator, IDisposable
		{
			// Token: 0x0600064C RID: 1612 RVA: 0x000092E0 File Offset: 0x000074E0
			public PositionEnumerator(Vector3Int min, Vector3Int max)
			{
				this._current = min;
				this._min = min;
				this._max = max;
				this.Reset();
			}

			// Token: 0x0600064D RID: 1613 RVA: 0x0000930C File Offset: 0x0000750C
			public BoundsInt.PositionEnumerator GetEnumerator()
			{
				return this;
			}

			// Token: 0x0600064E RID: 1614 RVA: 0x00009324 File Offset: 0x00007524
			public bool MoveNext()
			{
				bool flag = this._current.z >= this._max.z || this._current.y >= this._max.y;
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
							this._current.y = this._min.y;
							num = this._current.z;
							this._current.z = num + 1;
							bool flag6 = this._current.z >= this._max.z;
							if (flag6)
							{
								return false;
							}
						}
					}
					flag2 = true;
				}
				return flag2;
			}

			// Token: 0x0600064F RID: 1615 RVA: 0x00009498 File Offset: 0x00007698
			public void Reset()
			{
				this._current = this._min;
				int x = this._current.x;
				this._current.x = x - 1;
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x06000650 RID: 1616 RVA: 0x000094C8 File Offset: 0x000076C8
			public Vector3Int Current
			{
				get
				{
					return this._current;
				}
			}

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x06000651 RID: 1617 RVA: 0x000094E0 File Offset: 0x000076E0
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06000652 RID: 1618 RVA: 0x00004097 File Offset: 0x00002297
			void IDisposable.Dispose()
			{
			}

			// Token: 0x04000332 RID: 818
			private readonly Vector3Int _min;

			// Token: 0x04000333 RID: 819
			private readonly Vector3Int _max;

			// Token: 0x04000334 RID: 820
			private Vector3Int _current;
		}
	}
}
