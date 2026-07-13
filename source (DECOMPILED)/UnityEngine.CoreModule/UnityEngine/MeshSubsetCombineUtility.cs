using System;
using System.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000222 RID: 546
	internal class MeshSubsetCombineUtility
	{
		// Token: 0x02000223 RID: 547
		public struct MeshInstance
		{
			// Token: 0x040007B5 RID: 1973
			public int meshInstanceID;

			// Token: 0x040007B6 RID: 1974
			public int rendererInstanceID;

			// Token: 0x040007B7 RID: 1975
			public int additionalVertexStreamsMeshInstanceID;

			// Token: 0x040007B8 RID: 1976
			public int enlightenVertexStreamMeshInstanceID;

			// Token: 0x040007B9 RID: 1977
			public Matrix4x4 transform;

			// Token: 0x040007BA RID: 1978
			public Vector4 lightmapScaleOffset;

			// Token: 0x040007BB RID: 1979
			public Vector4 realtimeLightmapScaleOffset;
		}

		// Token: 0x02000224 RID: 548
		public struct SubMeshInstance
		{
			// Token: 0x040007BC RID: 1980
			public int meshInstanceID;

			// Token: 0x040007BD RID: 1981
			public int vertexOffset;

			// Token: 0x040007BE RID: 1982
			public int gameObjectInstanceID;

			// Token: 0x040007BF RID: 1983
			public int subMeshIndex;

			// Token: 0x040007C0 RID: 1984
			public Matrix4x4 transform;
		}

		// Token: 0x02000225 RID: 549
		public struct MeshContainer
		{
			// Token: 0x040007C1 RID: 1985
			public GameObject gameObject;

			// Token: 0x040007C2 RID: 1986
			public MeshSubsetCombineUtility.MeshInstance instance;

			// Token: 0x040007C3 RID: 1987
			public List<MeshSubsetCombineUtility.SubMeshInstance> subMeshInstances;
		}
	}
}
