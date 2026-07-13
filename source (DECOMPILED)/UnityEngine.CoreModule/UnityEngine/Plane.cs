using System;
using System.Globalization;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000FE RID: 254
	[UsedByNativeCode]
	public struct Plane : IFormattable
	{
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x000097E4 File Offset: 0x000079E4
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x000097FC File Offset: 0x000079FC
		public Vector3 normal
		{
			get
			{
				return this.m_Normal;
			}
			set
			{
				this.m_Normal = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00009808 File Offset: 0x00007A08
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00009820 File Offset: 0x00007A20
		public float distance
		{
			get
			{
				return this.m_Distance;
			}
			set
			{
				this.m_Distance = value;
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0000982A File Offset: 0x00007A2A
		public Plane(Vector3 inNormal, Vector3 inPoint)
		{
			this.m_Normal = Vector3.Normalize(inNormal);
			this.m_Distance = -Vector3.Dot(this.m_Normal, inPoint);
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0000984C File Offset: 0x00007A4C
		public Plane(Vector3 inNormal, float d)
		{
			this.m_Normal = Vector3.Normalize(inNormal);
			this.m_Distance = d;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00009862 File Offset: 0x00007A62
		public Plane(Vector3 a, Vector3 b, Vector3 c)
		{
			this.m_Normal = Vector3.Normalize(Vector3.Cross(b - a, c - a));
			this.m_Distance = -Vector3.Dot(this.m_Normal, a);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00009896 File Offset: 0x00007A96
		public void SetNormalAndPosition(Vector3 inNormal, Vector3 inPoint)
		{
			this.m_Normal = Vector3.Normalize(inNormal);
			this.m_Distance = -Vector3.Dot(inNormal, inPoint);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00009862 File Offset: 0x00007A62
		public void Set3Points(Vector3 a, Vector3 b, Vector3 c)
		{
			this.m_Normal = Vector3.Normalize(Vector3.Cross(b - a, c - a));
			this.m_Distance = -Vector3.Dot(this.m_Normal, a);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x000098B3 File Offset: 0x00007AB3
		public void Flip()
		{
			this.m_Normal = -this.m_Normal;
			this.m_Distance = -this.m_Distance;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x000098D4 File Offset: 0x00007AD4
		public Plane flipped
		{
			get
			{
				return new Plane(-this.m_Normal, -this.m_Distance);
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x000098FD File Offset: 0x00007AFD
		public void Translate(Vector3 translation)
		{
			this.m_Distance += Vector3.Dot(this.m_Normal, translation);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0000991C File Offset: 0x00007B1C
		public static Plane Translate(Plane plane, Vector3 translation)
		{
			return new Plane(plane.m_Normal, plane.m_Distance += Vector3.Dot(plane.m_Normal, translation));
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00009954 File Offset: 0x00007B54
		public Vector3 ClosestPointOnPlane(Vector3 point)
		{
			float num = Vector3.Dot(this.m_Normal, point) + this.m_Distance;
			return point - this.m_Normal * num;
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0000998C File Offset: 0x00007B8C
		public float GetDistanceToPoint(Vector3 point)
		{
			return Vector3.Dot(this.m_Normal, point) + this.m_Distance;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x000099B4 File Offset: 0x00007BB4
		public bool GetSide(Vector3 point)
		{
			return Vector3.Dot(this.m_Normal, point) + this.m_Distance > 0f;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x000099E0 File Offset: 0x00007BE0
		public bool SameSide(Vector3 inPt0, Vector3 inPt1)
		{
			float distanceToPoint = this.GetDistanceToPoint(inPt0);
			float distanceToPoint2 = this.GetDistanceToPoint(inPt1);
			return (distanceToPoint > 0f && distanceToPoint2 > 0f) || (distanceToPoint <= 0f && distanceToPoint2 <= 0f);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00009A2C File Offset: 0x00007C2C
		public bool Raycast(Ray ray, out float enter)
		{
			float num = Vector3.Dot(ray.direction, this.m_Normal);
			float num2 = -Vector3.Dot(ray.origin, this.m_Normal) - this.m_Distance;
			bool flag = Mathf.Approximately(num, 0f);
			bool flag2;
			if (flag)
			{
				enter = 0f;
				flag2 = false;
			}
			else
			{
				enter = num2 / num;
				flag2 = enter > 0f;
			}
			return flag2;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00009A98 File Offset: 0x00007C98
		public override string ToString()
		{
			return this.ToString(null, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00009ABC File Offset: 0x00007CBC
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00009AE0 File Offset: 0x00007CE0
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = "F1";
			}
			return UnityString.Format("(normal:{0}, distance:{1})", new object[]
			{
				this.m_Normal.ToString(format, formatProvider),
				this.m_Distance.ToString(format, formatProvider)
			});
		}

		// Token: 0x04000335 RID: 821
		internal const int size = 16;

		// Token: 0x04000336 RID: 822
		private Vector3 m_Normal;

		// Token: 0x04000337 RID: 823
		private float m_Distance;
	}
}
