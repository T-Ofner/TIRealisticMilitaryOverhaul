using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003C5 RID: 965
	public struct LODParameters : IEquatable<LODParameters>
	{
		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x00036974 File Offset: 0x00034B74
		// (set) Token: 0x06002071 RID: 8305 RVA: 0x00036991 File Offset: 0x00034B91
		public bool isOrthographic
		{
			get
			{
				return Convert.ToBoolean(this.m_IsOrthographic);
			}
			set
			{
				this.m_IsOrthographic = Convert.ToInt32(value);
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x000369A0 File Offset: 0x00034BA0
		// (set) Token: 0x06002073 RID: 8307 RVA: 0x000369B8 File Offset: 0x00034BB8
		public Vector3 cameraPosition
		{
			get
			{
				return this.m_CameraPosition;
			}
			set
			{
				this.m_CameraPosition = value;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06002074 RID: 8308 RVA: 0x000369C4 File Offset: 0x00034BC4
		// (set) Token: 0x06002075 RID: 8309 RVA: 0x000369DC File Offset: 0x00034BDC
		public float fieldOfView
		{
			get
			{
				return this.m_FieldOfView;
			}
			set
			{
				this.m_FieldOfView = value;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06002076 RID: 8310 RVA: 0x000369E8 File Offset: 0x00034BE8
		// (set) Token: 0x06002077 RID: 8311 RVA: 0x00036A00 File Offset: 0x00034C00
		public float orthoSize
		{
			get
			{
				return this.m_OrthoSize;
			}
			set
			{
				this.m_OrthoSize = value;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06002078 RID: 8312 RVA: 0x00036A0C File Offset: 0x00034C0C
		// (set) Token: 0x06002079 RID: 8313 RVA: 0x00036A24 File Offset: 0x00034C24
		public int cameraPixelHeight
		{
			get
			{
				return this.m_CameraPixelHeight;
			}
			set
			{
				this.m_CameraPixelHeight = value;
			}
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x00036A30 File Offset: 0x00034C30
		public bool Equals(LODParameters other)
		{
			return this.m_IsOrthographic == other.m_IsOrthographic && this.m_CameraPosition.Equals(other.m_CameraPosition) && this.m_FieldOfView.Equals(other.m_FieldOfView) && this.m_OrthoSize.Equals(other.m_OrthoSize) && this.m_CameraPixelHeight == other.m_CameraPixelHeight;
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x00036A9C File Offset: 0x00034C9C
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is LODParameters && this.Equals((LODParameters)obj);
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x00036AD4 File Offset: 0x00034CD4
		public override int GetHashCode()
		{
			int num = this.m_IsOrthographic;
			num = (num * 397) ^ this.m_CameraPosition.GetHashCode();
			num = (num * 397) ^ this.m_FieldOfView.GetHashCode();
			num = (num * 397) ^ this.m_OrthoSize.GetHashCode();
			return (num * 397) ^ this.m_CameraPixelHeight;
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x00036B40 File Offset: 0x00034D40
		public static bool operator ==(LODParameters left, LODParameters right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x00036B5C File Offset: 0x00034D5C
		public static bool operator !=(LODParameters left, LODParameters right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000BFE RID: 3070
		private int m_IsOrthographic;

		// Token: 0x04000BFF RID: 3071
		private Vector3 m_CameraPosition;

		// Token: 0x04000C00 RID: 3072
		private float m_FieldOfView;

		// Token: 0x04000C01 RID: 3073
		private float m_OrthoSize;

		// Token: 0x04000C02 RID: 3074
		private int m_CameraPixelHeight;
	}
}
