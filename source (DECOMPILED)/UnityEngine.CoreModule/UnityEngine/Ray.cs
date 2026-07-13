using System;
using System.Globalization;

namespace UnityEngine
{
	// Token: 0x020000FF RID: 255
	public struct Ray : IFormattable
	{
		// Token: 0x06000675 RID: 1653 RVA: 0x00009B33 File Offset: 0x00007D33
		public Ray(Vector3 origin, Vector3 direction)
		{
			this.m_Origin = origin;
			this.m_Direction = direction.normalized;
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00009B4C File Offset: 0x00007D4C
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x00009B64 File Offset: 0x00007D64
		public Vector3 origin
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

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00009B70 File Offset: 0x00007D70
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x00009B88 File Offset: 0x00007D88
		public Vector3 direction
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

		// Token: 0x0600067A RID: 1658 RVA: 0x00009B98 File Offset: 0x00007D98
		public Vector3 GetPoint(float distance)
		{
			return this.m_Origin + this.m_Direction * distance;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00009BC4 File Offset: 0x00007DC4
		public override string ToString()
		{
			return this.ToString(null, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00009BE8 File Offset: 0x00007DE8
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00009C0C File Offset: 0x00007E0C
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = "F1";
			}
			return UnityString.Format("Origin: {0}, Dir: {1}", new object[]
			{
				this.m_Origin.ToString(format, formatProvider),
				this.m_Direction.ToString(format, formatProvider)
			});
		}

		// Token: 0x04000338 RID: 824
		private Vector3 m_Origin;

		// Token: 0x04000339 RID: 825
		private Vector3 m_Direction;
	}
}
