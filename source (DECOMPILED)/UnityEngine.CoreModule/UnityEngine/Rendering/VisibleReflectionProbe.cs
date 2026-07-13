using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020003E1 RID: 993
	[UsedByNativeCode]
	public struct VisibleReflectionProbe : IEquatable<VisibleReflectionProbe>
	{
		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x00039B21 File Offset: 0x00037D21
		public Texture texture
		{
			get
			{
				return (Texture)Object.FindObjectFromInstanceID(this.m_TextureId);
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06002219 RID: 8729 RVA: 0x00039B33 File Offset: 0x00037D33
		public ReflectionProbe reflectionProbe
		{
			get
			{
				return (ReflectionProbe)Object.FindObjectFromInstanceID(this.m_InstanceId);
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x00039B48 File Offset: 0x00037D48
		// (set) Token: 0x0600221B RID: 8731 RVA: 0x00039B60 File Offset: 0x00037D60
		public Bounds bounds
		{
			get
			{
				return this.m_Bounds;
			}
			set
			{
				this.m_Bounds = value;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x00039B6C File Offset: 0x00037D6C
		// (set) Token: 0x0600221D RID: 8733 RVA: 0x00039B84 File Offset: 0x00037D84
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

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x00039B90 File Offset: 0x00037D90
		// (set) Token: 0x0600221F RID: 8735 RVA: 0x00039BA8 File Offset: 0x00037DA8
		public Vector4 hdrData
		{
			get
			{
				return this.m_HdrData;
			}
			set
			{
				this.m_HdrData = value;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x00039BB4 File Offset: 0x00037DB4
		// (set) Token: 0x06002221 RID: 8737 RVA: 0x00039BCC File Offset: 0x00037DCC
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

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002222 RID: 8738 RVA: 0x00039BD8 File Offset: 0x00037DD8
		// (set) Token: 0x06002223 RID: 8739 RVA: 0x00039BF0 File Offset: 0x00037DF0
		public float blendDistance
		{
			get
			{
				return this.m_BlendDistance;
			}
			set
			{
				this.m_BlendDistance = value;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002224 RID: 8740 RVA: 0x00039BFC File Offset: 0x00037DFC
		// (set) Token: 0x06002225 RID: 8741 RVA: 0x00039C14 File Offset: 0x00037E14
		public int importance
		{
			get
			{
				return this.m_Importance;
			}
			set
			{
				this.m_Importance = value;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06002226 RID: 8742 RVA: 0x00039C20 File Offset: 0x00037E20
		// (set) Token: 0x06002227 RID: 8743 RVA: 0x00039C3D File Offset: 0x00037E3D
		public bool isBoxProjection
		{
			get
			{
				return Convert.ToBoolean(this.m_BoxProjection);
			}
			set
			{
				this.m_BoxProjection = Convert.ToInt32(value);
			}
		}

		// Token: 0x06002228 RID: 8744 RVA: 0x00039C4C File Offset: 0x00037E4C
		public bool Equals(VisibleReflectionProbe other)
		{
			return this.m_Bounds.Equals(other.m_Bounds) && this.m_LocalToWorldMatrix.Equals(other.m_LocalToWorldMatrix) && this.m_HdrData.Equals(other.m_HdrData) && this.m_Center.Equals(other.m_Center) && this.m_BlendDistance.Equals(other.m_BlendDistance) && this.m_Importance == other.m_Importance && this.m_BoxProjection == other.m_BoxProjection && this.m_InstanceId == other.m_InstanceId && this.m_TextureId == other.m_TextureId;
		}

		// Token: 0x06002229 RID: 8745 RVA: 0x00039CFC File Offset: 0x00037EFC
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is VisibleReflectionProbe && this.Equals((VisibleReflectionProbe)obj);
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x00039D34 File Offset: 0x00037F34
		public override int GetHashCode()
		{
			int num = this.m_Bounds.GetHashCode();
			num = (num * 397) ^ this.m_LocalToWorldMatrix.GetHashCode();
			num = (num * 397) ^ this.m_HdrData.GetHashCode();
			num = (num * 397) ^ this.m_Center.GetHashCode();
			num = (num * 397) ^ this.m_BlendDistance.GetHashCode();
			num = (num * 397) ^ this.m_Importance;
			num = (num * 397) ^ this.m_BoxProjection;
			num = (num * 397) ^ this.m_InstanceId;
			return (num * 397) ^ this.m_TextureId;
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x00039DF8 File Offset: 0x00037FF8
		public static bool operator ==(VisibleReflectionProbe left, VisibleReflectionProbe right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x00039E14 File Offset: 0x00038014
		public static bool operator !=(VisibleReflectionProbe left, VisibleReflectionProbe right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000CA5 RID: 3237
		private Bounds m_Bounds;

		// Token: 0x04000CA6 RID: 3238
		private Matrix4x4 m_LocalToWorldMatrix;

		// Token: 0x04000CA7 RID: 3239
		private Vector4 m_HdrData;

		// Token: 0x04000CA8 RID: 3240
		private Vector3 m_Center;

		// Token: 0x04000CA9 RID: 3241
		private float m_BlendDistance;

		// Token: 0x04000CAA RID: 3242
		private int m_Importance;

		// Token: 0x04000CAB RID: 3243
		private int m_BoxProjection;

		// Token: 0x04000CAC RID: 3244
		private int m_InstanceId;

		// Token: 0x04000CAD RID: 3245
		private int m_TextureId;
	}
}
