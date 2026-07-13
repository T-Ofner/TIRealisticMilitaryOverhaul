using System;
using System.Globalization;

namespace UnityEngine
{
	// Token: 0x02000100 RID: 256
	public struct Ray2D : IFormattable
	{
		// Token: 0x0600067E RID: 1662 RVA: 0x00009C5F File Offset: 0x00007E5F
		public Ray2D(Vector2 origin, Vector2 direction)
		{
			this.m_Origin = origin;
			this.m_Direction = direction.normalized;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x00009C78 File Offset: 0x00007E78
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x00009C90 File Offset: 0x00007E90
		public Vector2 origin
		{
			get
			{
				return this.m_Origin;
			}
			set
			{
				this.m_Origin = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x00009C9C File Offset: 0x00007E9C
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x00009CB4 File Offset: 0x00007EB4
		public Vector2 direction
		{
			get
			{
				return this.m_Direction;
			}
			set
			{
				this.m_Direction = value.normalized;
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00009CC4 File Offset: 0x00007EC4
		public Vector2 GetPoint(float distance)
		{
			return this.m_Origin + this.m_Direction * distance;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00009CF0 File Offset: 0x00007EF0
		public override string ToString()
		{
			return this.ToString("F1", CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00009D18 File Offset: 0x00007F18
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00009D3C File Offset: 0x00007F3C
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return UnityString.Format("Origin: {0}, Dir: {1}", new object[]
			{
				this.m_Origin.ToString(format, formatProvider),
				this.m_Direction.ToString(format, formatProvider)
			});
		}

		// Token: 0x0400033A RID: 826
		private Vector2 m_Origin;

		// Token: 0x0400033B RID: 827
		private Vector2 m_Direction;
	}
}
