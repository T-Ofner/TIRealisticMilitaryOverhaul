using System;
using System.Globalization;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000101 RID: 257
	[NativeHeader("Runtime/Math/Rect.h")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeClass("Rectf", "template<typename T> class RectT; typedef RectT<float> Rectf;")]
	public struct Rect : IEquatable<Rect>, IFormattable
	{
		// Token: 0x06000687 RID: 1671 RVA: 0x00009D7E File Offset: 0x00007F7E
		public Rect(float x, float y, float width, float height)
		{
			this.m_XMin = x;
			this.m_YMin = y;
			this.m_Width = width;
			this.m_Height = height;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00009D9E File Offset: 0x00007F9E
		public Rect(Vector2 position, Vector2 size)
		{
			this.m_XMin = position.x;
			this.m_YMin = position.y;
			this.m_Width = size.x;
			this.m_Height = size.y;
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00009DD1 File Offset: 0x00007FD1
		public Rect(Rect source)
		{
			this.m_XMin = source.m_XMin;
			this.m_YMin = source.m_YMin;
			this.m_Width = source.m_Width;
			this.m_Height = source.m_Height;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00009E04 File Offset: 0x00008004
		public static Rect zero
		{
			get
			{
				return new Rect(0f, 0f, 0f, 0f);
			}
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00009E20 File Offset: 0x00008020
		public static Rect MinMaxRect(float xmin, float ymin, float xmax, float ymax)
		{
			return new Rect(xmin, ymin, xmax - xmin, ymax - ymin);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00009D7E File Offset: 0x00007F7E
		public void Set(float x, float y, float width, float height)
		{
			this.m_XMin = x;
			this.m_YMin = y;
			this.m_Width = width;
			this.m_Height = height;
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x00009E40 File Offset: 0x00008040
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x00009E58 File Offset: 0x00008058
		public float x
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

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x00009E64 File Offset: 0x00008064
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x00009E7C File Offset: 0x0000807C
		public float y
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

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00009E88 File Offset: 0x00008088
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x00009EAB File Offset: 0x000080AB
		public Vector2 position
		{
			get
			{
				return new Vector2(this.m_XMin, this.m_YMin);
			}
			set
			{
				this.m_XMin = value.x;
				this.m_YMin = value.y;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x00009EC8 File Offset: 0x000080C8
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x00009F05 File Offset: 0x00008105
		public Vector2 center
		{
			get
			{
				return new Vector2(this.x + this.m_Width / 2f, this.y + this.m_Height / 2f);
			}
			set
			{
				this.m_XMin = value.x - this.m_Width / 2f;
				this.m_YMin = value.y - this.m_Height / 2f;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x00009F3C File Offset: 0x0000813C
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x00009F5F File Offset: 0x0000815F
		public Vector2 min
		{
			get
			{
				return new Vector2(this.xMin, this.yMin);
			}
			set
			{
				this.xMin = value.x;
				this.yMin = value.y;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00009F7C File Offset: 0x0000817C
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x00009F9F File Offset: 0x0000819F
		public Vector2 max
		{
			get
			{
				return new Vector2(this.xMax, this.yMax);
			}
			set
			{
				this.xMax = value.x;
				this.yMax = value.y;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x00009FBC File Offset: 0x000081BC
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x00009FD4 File Offset: 0x000081D4
		public float width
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

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x00009FE0 File Offset: 0x000081E0
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x00009FF8 File Offset: 0x000081F8
		public float height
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

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0000A004 File Offset: 0x00008204
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x0000A027 File Offset: 0x00008227
		public Vector2 size
		{
			get
			{
				return new Vector2(this.m_Width, this.m_Height);
			}
			set
			{
				this.m_Width = value.x;
				this.m_Height = value.y;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0000A044 File Offset: 0x00008244
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x0000A05C File Offset: 0x0000825C
		public float xMin
		{
			get
			{
				return this.m_XMin;
			}
			set
			{
				float xMax = this.xMax;
				this.m_XMin = value;
				this.m_Width = xMax - this.m_XMin;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0000A088 File Offset: 0x00008288
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x0000A0A0 File Offset: 0x000082A0
		public float yMin
		{
			get
			{
				return this.m_YMin;
			}
			set
			{
				float yMax = this.yMax;
				this.m_YMin = value;
				this.m_Height = yMax - this.m_YMin;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0000A0CC File Offset: 0x000082CC
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0000A0EB File Offset: 0x000082EB
		public float xMax
		{
			get
			{
				return this.m_Width + this.m_XMin;
			}
			set
			{
				this.m_Width = value - this.m_XMin;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0000A0FC File Offset: 0x000082FC
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x0000A11B File Offset: 0x0000831B
		public float yMax
		{
			get
			{
				return this.m_Height + this.m_YMin;
			}
			set
			{
				this.m_Height = value - this.m_YMin;
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0000A12C File Offset: 0x0000832C
		public bool Contains(Vector2 point)
		{
			return point.x >= this.xMin && point.x < this.xMax && point.y >= this.yMin && point.y < this.yMax;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0000A17C File Offset: 0x0000837C
		public bool Contains(Vector3 point)
		{
			return point.x >= this.xMin && point.x < this.xMax && point.y >= this.yMin && point.y < this.yMax;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0000A1CC File Offset: 0x000083CC
		public bool Contains(Vector3 point, bool allowInverse)
		{
			bool flag = !allowInverse;
			bool flag2;
			if (flag)
			{
				flag2 = this.Contains(point);
			}
			else
			{
				bool flag3 = (this.width < 0f && point.x <= this.xMin && point.x > this.xMax) || (this.width >= 0f && point.x >= this.xMin && point.x < this.xMax);
				bool flag4 = (this.height < 0f && point.y <= this.yMin && point.y > this.yMax) || (this.height >= 0f && point.y >= this.yMin && point.y < this.yMax);
				flag2 = flag3 && flag4;
			}
			return flag2;
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0000A2AC File Offset: 0x000084AC
		private static Rect OrderMinMax(Rect rect)
		{
			bool flag = rect.xMin > rect.xMax;
			if (flag)
			{
				float xMin = rect.xMin;
				rect.xMin = rect.xMax;
				rect.xMax = xMin;
			}
			bool flag2 = rect.yMin > rect.yMax;
			if (flag2)
			{
				float yMin = rect.yMin;
				rect.yMin = rect.yMax;
				rect.yMax = yMin;
			}
			return rect;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x0000A330 File Offset: 0x00008530
		public bool Overlaps(Rect other)
		{
			return other.xMax > this.xMin && other.xMin < this.xMax && other.yMax > this.yMin && other.yMin < this.yMax;
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x0000A384 File Offset: 0x00008584
		public bool Overlaps(Rect other, bool allowInverse)
		{
			Rect rect = this;
			if (allowInverse)
			{
				rect = Rect.OrderMinMax(rect);
				other = Rect.OrderMinMax(other);
			}
			return rect.Overlaps(other);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x0000A3BC File Offset: 0x000085BC
		public static Vector2 NormalizedToPoint(Rect rectangle, Vector2 normalizedRectCoordinates)
		{
			return new Vector2(Mathf.Lerp(rectangle.x, rectangle.xMax, normalizedRectCoordinates.x), Mathf.Lerp(rectangle.y, rectangle.yMax, normalizedRectCoordinates.y));
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x0000A408 File Offset: 0x00008608
		public static Vector2 PointToNormalized(Rect rectangle, Vector2 point)
		{
			return new Vector2(Mathf.InverseLerp(rectangle.x, rectangle.xMax, point.x), Mathf.InverseLerp(rectangle.y, rectangle.yMax, point.y));
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x0000A454 File Offset: 0x00008654
		public static bool operator !=(Rect lhs, Rect rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x0000A470 File Offset: 0x00008670
		public static bool operator ==(Rect lhs, Rect rhs)
		{
			return lhs.x == rhs.x && lhs.y == rhs.y && lhs.width == rhs.width && lhs.height == rhs.height;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x0000A4C8 File Offset: 0x000086C8
		public override int GetHashCode()
		{
			return this.x.GetHashCode() ^ (this.width.GetHashCode() << 2) ^ (this.y.GetHashCode() >> 2) ^ (this.height.GetHashCode() >> 1);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x0000A51C File Offset: 0x0000871C
		public override bool Equals(object other)
		{
			bool flag = !(other is Rect);
			return !flag && this.Equals((Rect)other);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x0000A550 File Offset: 0x00008750
		public bool Equals(Rect other)
		{
			return this.x.Equals(other.x) && this.y.Equals(other.y) && this.width.Equals(other.width) && this.height.Equals(other.height);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0000A5C0 File Offset: 0x000087C0
		public override string ToString()
		{
			return this.ToString(null, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x0000A5E4 File Offset: 0x000087E4
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x0000A608 File Offset: 0x00008808
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = "F2";
			}
			return UnityString.Format("(x:{0}, y:{1}, width:{2}, height:{3})", new object[]
			{
				this.x.ToString(format, formatProvider),
				this.y.ToString(format, formatProvider),
				this.width.ToString(format, formatProvider),
				this.height.ToString(format, formatProvider)
			});
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x0000A688 File Offset: 0x00008888
		[Obsolete("use xMin")]
		public float left
		{
			get
			{
				return this.m_XMin;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0000A6A0 File Offset: 0x000088A0
		[Obsolete("use xMax")]
		public float right
		{
			get
			{
				return this.m_XMin + this.m_Width;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x0000A6C0 File Offset: 0x000088C0
		[Obsolete("use yMin")]
		public float top
		{
			get
			{
				return this.m_YMin;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0000A6D8 File Offset: 0x000088D8
		[Obsolete("use yMax")]
		public float bottom
		{
			get
			{
				return this.m_YMin + this.m_Height;
			}
		}

		// Token: 0x0400033C RID: 828
		[NativeName("x")]
		private float m_XMin;

		// Token: 0x0400033D RID: 829
		[NativeName("y")]
		private float m_YMin;

		// Token: 0x0400033E RID: 830
		[NativeName("width")]
		private float m_Width;

		// Token: 0x0400033F RID: 831
		[NativeName("height")]
		private float m_Height;
	}
}
