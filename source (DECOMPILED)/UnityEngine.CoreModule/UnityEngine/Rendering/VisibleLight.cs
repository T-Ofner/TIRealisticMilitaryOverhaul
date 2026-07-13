using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003DF RID: 991
	[UsedByNativeCode]
	public struct VisibleLight : IEquatable<VisibleLight>
	{
		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x000397CB File Offset: 0x000379CB
		public Light light
		{
			get
			{
				return (Light)Object.FindObjectFromInstanceID(this.m_InstanceId);
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002203 RID: 8707 RVA: 0x000397E0 File Offset: 0x000379E0
		// (set) Token: 0x06002204 RID: 8708 RVA: 0x000397F8 File Offset: 0x000379F8
		public LightType lightType
		{
			get
			{
				return this.m_LightType;
			}
			set
			{
				this.m_LightType = value;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06002205 RID: 8709 RVA: 0x00039804 File Offset: 0x00037A04
		// (set) Token: 0x06002206 RID: 8710 RVA: 0x0003981C File Offset: 0x00037A1C
		public Color finalColor
		{
			get
			{
				return this.m_FinalColor;
			}
			set
			{
				this.m_FinalColor = value;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06002207 RID: 8711 RVA: 0x00039828 File Offset: 0x00037A28
		// (set) Token: 0x06002208 RID: 8712 RVA: 0x00039840 File Offset: 0x00037A40
		public Rect screenRect
		{
			get
			{
				return this.m_ScreenRect;
			}
			set
			{
				this.m_ScreenRect = value;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002209 RID: 8713 RVA: 0x0003984C File Offset: 0x00037A4C
		// (set) Token: 0x0600220A RID: 8714 RVA: 0x00039864 File Offset: 0x00037A64
		public Matrix4x4 localToWorldMatrix
		{
			get
			{
				return this.m_LocalToWorldMatrix;
			}
			set
			{
				this.m_LocalToWorldMatrix = value;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x00039870 File Offset: 0x00037A70
		// (set) Token: 0x0600220C RID: 8716 RVA: 0x00039888 File Offset: 0x00037A88
		public float range
		{
			get
			{
				return this.m_Range;
			}
			set
			{
				this.m_Range = value;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x00039894 File Offset: 0x00037A94
		// (set) Token: 0x0600220E RID: 8718 RVA: 0x000398AC File Offset: 0x00037AAC
		public float spotAngle
		{
			get
			{
				return this.m_SpotAngle;
			}
			set
			{
				this.m_SpotAngle = value;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x000398B8 File Offset: 0x00037AB8
		// (set) Token: 0x06002210 RID: 8720 RVA: 0x000398D8 File Offset: 0x00037AD8
		public bool intersectsNearPlane
		{
			get
			{
				return (this.m_Flags & VisibleLightFlags.IntersectsNearPlane) > (VisibleLightFlags)0;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= VisibleLightFlags.IntersectsNearPlane;
				}
				else
				{
					this.m_Flags &= ~VisibleLightFlags.IntersectsNearPlane;
				}
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x0003990C File Offset: 0x00037B0C
		// (set) Token: 0x06002212 RID: 8722 RVA: 0x0003992C File Offset: 0x00037B2C
		public bool intersectsFarPlane
		{
			get
			{
				return (this.m_Flags & VisibleLightFlags.IntersectsFarPlane) > (VisibleLightFlags)0;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= VisibleLightFlags.IntersectsFarPlane;
				}
				else
				{
					this.m_Flags &= ~VisibleLightFlags.IntersectsFarPlane;
				}
			}
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x00039960 File Offset: 0x00037B60
		public bool Equals(VisibleLight other)
		{
			return this.m_LightType == other.m_LightType && this.m_FinalColor.Equals(other.m_FinalColor) && this.m_ScreenRect.Equals(other.m_ScreenRect) && this.m_LocalToWorldMatrix.Equals(other.m_LocalToWorldMatrix) && this.m_Range.Equals(other.m_Range) && this.m_SpotAngle.Equals(other.m_SpotAngle) && this.m_InstanceId == other.m_InstanceId && this.m_Flags == other.m_Flags;
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x00039A00 File Offset: 0x00037C00
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is VisibleLight && this.Equals((VisibleLight)obj);
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x00039A38 File Offset: 0x00037C38
		public override int GetHashCode()
		{
			int num = (int)this.m_LightType;
			num = (num * 397) ^ this.m_FinalColor.GetHashCode();
			num = (num * 397) ^ this.m_ScreenRect.GetHashCode();
			num = (num * 397) ^ this.m_LocalToWorldMatrix.GetHashCode();
			num = (num * 397) ^ this.m_Range.GetHashCode();
			num = (num * 397) ^ this.m_SpotAngle.GetHashCode();
			num = (num * 397) ^ this.m_InstanceId;
			return (num * 397) ^ (int)this.m_Flags;
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x00039AE8 File Offset: 0x00037CE8
		public static bool operator ==(VisibleLight left, VisibleLight right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x00039B04 File Offset: 0x00037D04
		public static bool operator !=(VisibleLight left, VisibleLight right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C9A RID: 3226
		private LightType m_LightType;

		// Token: 0x04000C9B RID: 3227
		private Color m_FinalColor;

		// Token: 0x04000C9C RID: 3228
		private Rect m_ScreenRect;

		// Token: 0x04000C9D RID: 3229
		private Matrix4x4 m_LocalToWorldMatrix;

		// Token: 0x04000C9E RID: 3230
		private float m_Range;

		// Token: 0x04000C9F RID: 3231
		private float m_SpotAngle;

		// Token: 0x04000CA0 RID: 3232
		private int m_InstanceId;

		// Token: 0x04000CA1 RID: 3233
		private VisibleLightFlags m_Flags;
	}
}
