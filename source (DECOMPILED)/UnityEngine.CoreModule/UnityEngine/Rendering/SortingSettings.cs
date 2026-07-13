using System;

namespace UnityEngine.Rendering
{
	// Token: 0x020003DA RID: 986
	public struct SortingSettings : IEquatable<SortingSettings>
	{
		// Token: 0x06002188 RID: 8584 RVA: 0x00038A78 File Offset: 0x00036C78
		public SortingSettings(Camera camera)
		{
			ScriptableRenderContext.InitializeSortSettings(camera, out this);
			this.m_Criteria = this.criteria;
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06002189 RID: 8585 RVA: 0x00038A90 File Offset: 0x00036C90
		// (set) Token: 0x0600218A RID: 8586 RVA: 0x00038AA8 File Offset: 0x00036CA8
		public Matrix4x4 worldToCameraMatrix
		{
			get
			{
				return this.m_WorldToCameraMatrix;
			}
			set
			{
				this.m_WorldToCameraMatrix = value;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x00038AB4 File Offset: 0x00036CB4
		// (set) Token: 0x0600218C RID: 8588 RVA: 0x00038ACC File Offset: 0x00036CCC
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

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x0600218D RID: 8589 RVA: 0x00038AD8 File Offset: 0x00036CD8
		// (set) Token: 0x0600218E RID: 8590 RVA: 0x00038AF0 File Offset: 0x00036CF0
		public Vector3 customAxis
		{
			get
			{
				return this.m_CustomAxis;
			}
			set
			{
				this.m_CustomAxis = value;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x00038AFC File Offset: 0x00036CFC
		// (set) Token: 0x06002190 RID: 8592 RVA: 0x00038B14 File Offset: 0x00036D14
		public SortingCriteria criteria
		{
			get
			{
				return this.m_Criteria;
			}
			set
			{
				this.m_Criteria = value;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x00038B20 File Offset: 0x00036D20
		// (set) Token: 0x06002192 RID: 8594 RVA: 0x00038B38 File Offset: 0x00036D38
		public DistanceMetric distanceMetric
		{
			get
			{
				return this.m_DistanceMetric;
			}
			set
			{
				this.m_DistanceMetric = value;
			}
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x00038B44 File Offset: 0x00036D44
		public bool Equals(SortingSettings other)
		{
			return this.m_WorldToCameraMatrix.Equals(other.m_WorldToCameraMatrix) && this.m_CameraPosition.Equals(other.m_CameraPosition) && this.m_CustomAxis.Equals(other.m_CustomAxis) && this.m_Criteria == other.m_Criteria && this.m_DistanceMetric == other.m_DistanceMetric && this.m_PreviousVPMatrix.Equals(other.m_PreviousVPMatrix) && this.m_NonJitteredVPMatrix.Equals(other.m_NonJitteredVPMatrix);
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x00038BD4 File Offset: 0x00036DD4
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is SortingSettings && this.Equals((SortingSettings)obj);
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x00038C0C File Offset: 0x00036E0C
		public override int GetHashCode()
		{
			int num = this.m_WorldToCameraMatrix.GetHashCode();
			num = (num * 397) ^ this.m_CameraPosition.GetHashCode();
			num = (num * 397) ^ this.m_CustomAxis.GetHashCode();
			num = (num * 397) ^ (int)this.m_Criteria;
			num = (num * 397) ^ (int)this.m_DistanceMetric;
			num = (num * 397) ^ this.m_PreviousVPMatrix.GetHashCode();
			return (num * 397) ^ this.m_NonJitteredVPMatrix.GetHashCode();
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x00038CB8 File Offset: 0x00036EB8
		public static bool operator ==(SortingSettings left, SortingSettings right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002197 RID: 8599 RVA: 0x00038CD4 File Offset: 0x00036ED4
		public static bool operator !=(SortingSettings left, SortingSettings right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000C64 RID: 3172
		private Matrix4x4 m_WorldToCameraMatrix;

		// Token: 0x04000C65 RID: 3173
		private Vector3 m_CameraPosition;

		// Token: 0x04000C66 RID: 3174
		private Vector3 m_CustomAxis;

		// Token: 0x04000C67 RID: 3175
		private SortingCriteria m_Criteria;

		// Token: 0x04000C68 RID: 3176
		private DistanceMetric m_DistanceMetric;

		// Token: 0x04000C69 RID: 3177
		private Matrix4x4 m_PreviousVPMatrix;

		// Token: 0x04000C6A RID: 3178
		private Matrix4x4 m_NonJitteredVPMatrix;
	}
}
