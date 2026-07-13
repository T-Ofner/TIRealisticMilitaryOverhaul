using System;

namespace UnityEngine
{
	// Token: 0x02000184 RID: 388
	public struct CombineInstance
	{
		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x00014520 File Offset: 0x00012720
		// (set) Token: 0x06000F36 RID: 3894 RVA: 0x0001453D File Offset: 0x0001273D
		public Mesh mesh
		{
			get
			{
				return Mesh.FromInstanceID(this.m_MeshInstanceID);
			}
			set
			{
				this.m_MeshInstanceID = ((value != null) ? value.GetInstanceID() : 0);
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00014558 File Offset: 0x00012758
		// (set) Token: 0x06000F38 RID: 3896 RVA: 0x00014570 File Offset: 0x00012770
		public int subMeshIndex
		{
			get
			{
				return this.m_SubMeshIndex;
			}
			set
			{
				this.m_SubMeshIndex = value;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x0001457C File Offset: 0x0001277C
		// (set) Token: 0x06000F3A RID: 3898 RVA: 0x00014594 File Offset: 0x00012794
		public Matrix4x4 transform
		{
			get
			{
				return this.m_Transform;
			}
			set
			{
				this.m_Transform = value;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x000145A0 File Offset: 0x000127A0
		// (set) Token: 0x06000F3C RID: 3900 RVA: 0x000145B8 File Offset: 0x000127B8
		public Vector4 lightmapScaleOffset
		{
			get
			{
				return this.m_LightmapScaleOffset;
			}
			set
			{
				this.m_LightmapScaleOffset = value;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x000145C4 File Offset: 0x000127C4
		// (set) Token: 0x06000F3E RID: 3902 RVA: 0x000145DC File Offset: 0x000127DC
		public Vector4 realtimeLightmapScaleOffset
		{
			get
			{
				return this.m_RealtimeLightmapScaleOffset;
			}
			set
			{
				this.m_RealtimeLightmapScaleOffset = value;
			}
		}

		// Token: 0x0400052C RID: 1324
		private int m_MeshInstanceID;

		// Token: 0x0400052D RID: 1325
		private int m_SubMeshIndex;

		// Token: 0x0400052E RID: 1326
		private Matrix4x4 m_Transform;

		// Token: 0x0400052F RID: 1327
		private Vector4 m_LightmapScaleOffset;

		// Token: 0x04000530 RID: 1328
		private Vector4 m_RealtimeLightmapScaleOffset;
	}
}
