using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000FA RID: 250
	[NativeType(Header = "Runtime/Geometry/AABB.h")]
	[NativeHeader("Runtime/Math/MathScripting.h")]
	[NativeHeader("Runtime/Geometry/Ray.h")]
	[NativeHeader("Runtime/Geometry/Intersection.h")]
	[NativeHeader("Runtime/Geometry/AABB.h")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	[NativeClass("AABB")]
	public struct Bounds : IEquatable<Bounds>, IFormattable
	{
		// Token: 0x06000600 RID: 1536 RVA: 0x00008659 File Offset: 0x00006859
		public Bounds(Vector3 center, Vector3 size)
		{
			this.m_Center = center;
			this.m_Extents = size * 0.5f;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00008674 File Offset: 0x00006874
		public override int GetHashCode()
		{
			return this.center.GetHashCode() ^ (this.extents.GetHashCode() << 2);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000086B4 File Offset: 0x000068B4
		public override bool Equals(object other)
		{
			bool flag = !(other is Bounds);
			return !flag && this.Equals((Bounds)other);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000086E8 File Offset: 0x000068E8
		public bool Equals(Bounds other)
		{
			return this.center.Equals(other.center) && this.extents.Equals(other.extents);
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0000872C File Offset: 0x0000692C
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x00008744 File Offset: 0x00006944
		public Vector3 center
		{
			get
			{
				return this.m_Center;
			}
			set
			{
				this.m_Center = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x00008750 File Offset: 0x00006950
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x00008772 File Offset: 0x00006972
		public Vector3 size
		{
			get
			{
				return this.m_Extents * 2f;
			}
			set
			{
				this.m_Extents = value * 0.5f;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00008788 File Offset: 0x00006988
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x000087A0 File Offset: 0x000069A0
		public Vector3 extents
		{
			get
			{
				return this.m_Extents;
			}
			set
			{
				this.m_Extents = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x000087AC File Offset: 0x000069AC
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x000087CF File Offset: 0x000069CF
		public Vector3 min
		{
			get
			{
				return this.center - this.extents;
			}
			set
			{
				this.SetMinMax(value, this.max);
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x000087E0 File Offset: 0x000069E0
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x00008803 File Offset: 0x00006A03
		public Vector3 max
		{
			get
			{
				return this.center + this.extents;
			}
			set
			{
				this.SetMinMax(this.min, value);
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00008814 File Offset: 0x00006A14
		public static bool operator ==(Bounds lhs, Bounds rhs)
		{
			return lhs.center == rhs.center && lhs.extents == rhs.extents;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00008854 File Offset: 0x00006A54
		public static bool operator !=(Bounds lhs, Bounds rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00008870 File Offset: 0x00006A70
		public void SetMinMax(Vector3 min, Vector3 max)
		{
			this.extents = (max - min) * 0.5f;
			this.center = min + this.extents;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0000889E File Offset: 0x00006A9E
		public void Encapsulate(Vector3 point)
		{
			this.SetMinMax(Vector3.Min(this.min, point), Vector3.Max(this.max, point));
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x000088C0 File Offset: 0x00006AC0
		public void Encapsulate(Bounds bounds)
		{
			this.Encapsulate(bounds.center - bounds.extents);
			this.Encapsulate(bounds.center + bounds.extents);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x000088F7 File Offset: 0x00006AF7
		public void Expand(float amount)
		{
			amount *= 0.5f;
			this.extents += new Vector3(amount, amount, amount);
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x0000891D File Offset: 0x00006B1D
		public void Expand(Vector3 amount)
		{
			this.extents += amount * 0.5f;
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00008940 File Offset: 0x00006B40
		public bool Intersects(Bounds bounds)
		{
			return this.min.x <= bounds.max.x && this.max.x >= bounds.min.x && this.min.y <= bounds.max.y && this.max.y >= bounds.min.y && this.min.z <= bounds.max.z && this.max.z >= bounds.min.z;
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x000089F4 File Offset: 0x00006BF4
		public bool IntersectRay(Ray ray)
		{
			float num;
			return Bounds.IntersectRayAABB(ray, this, out num);
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00008A14 File Offset: 0x00006C14
		public bool IntersectRay(Ray ray, out float distance)
		{
			return Bounds.IntersectRayAABB(ray, this, out distance);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00008A34 File Offset: 0x00006C34
		public override string ToString()
		{
			return this.ToString(null, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00008A58 File Offset: 0x00006C58
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00008A7C File Offset: 0x00006C7C
		public string ToString(string format, IFormatProvider formatProvider)
		{
			bool flag = string.IsNullOrEmpty(format);
			if (flag)
			{
				format = "F1";
			}
			return UnityString.Format("Center: {0}, Extents: {1}", new object[]
			{
				this.m_Center.ToString(format, formatProvider),
				this.m_Extents.ToString(format, formatProvider)
			});
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00008ACF File Offset: 0x00006CCF
		[NativeMethod("IsInside", IsThreadSafe = true)]
		public bool Contains(Vector3 point)
		{
			return Bounds.Contains_Injected(ref this, ref point);
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00008AD9 File Offset: 0x00006CD9
		[FreeFunction("BoundsScripting::SqrDistance", HasExplicitThis = true, IsThreadSafe = true)]
		public float SqrDistance(Vector3 point)
		{
			return Bounds.SqrDistance_Injected(ref this, ref point);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00008AE3 File Offset: 0x00006CE3
		[FreeFunction("IntersectRayAABB", IsThreadSafe = true)]
		private static bool IntersectRayAABB(Ray ray, Bounds bounds, out float dist)
		{
			return Bounds.IntersectRayAABB_Injected(ref ray, ref bounds, out dist);
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00008AF0 File Offset: 0x00006CF0
		[FreeFunction("BoundsScripting::ClosestPoint", HasExplicitThis = true, IsThreadSafe = true)]
		public Vector3 ClosestPoint(Vector3 point)
		{
			Vector3 vector;
			Bounds.ClosestPoint_Injected(ref this, ref point, out vector);
			return vector;
		}

		// Token: 0x0600061F RID: 1567
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool Contains_Injected(ref Bounds _unity_self, ref Vector3 point);

		// Token: 0x06000620 RID: 1568
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern float SqrDistance_Injected(ref Bounds _unity_self, ref Vector3 point);

		// Token: 0x06000621 RID: 1569
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern bool IntersectRayAABB_Injected(ref Ray ray, ref Bounds bounds, out float dist);

		// Token: 0x06000622 RID: 1570
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void ClosestPoint_Injected(ref Bounds _unity_self, ref Vector3 point, out Vector3 ret);

		// Token: 0x0400032E RID: 814
		private Vector3 m_Center;

		// Token: 0x0400032F RID: 815
		[NativeName("m_Extent")]
		private Vector3 m_Extents;
	}
}
