using System;

namespace UnityEngine.Rendering
{
	// Token: 0x02000385 RID: 901
	public struct SubMeshDescriptor
	{
		// Token: 0x06001D34 RID: 7476 RVA: 0x0002F708 File Offset: 0x0002D908
		public SubMeshDescriptor(int indexStart, int indexCount, MeshTopology topology = MeshTopology.Triangles)
		{
			this.indexStart = indexStart;
			this.indexCount = indexCount;
			this.topology = topology;
			this.bounds = default(Bounds);
			this.baseVertex = 0;
			this.firstVertex = 0;
			this.vertexCount = 0;
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x0002F756 File Offset: 0x0002D956
		// (set) Token: 0x06001D36 RID: 7478 RVA: 0x0002F75E File Offset: 0x0002D95E
		public Bounds bounds { readonly get; set; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001D37 RID: 7479 RVA: 0x0002F767 File Offset: 0x0002D967
		// (set) Token: 0x06001D38 RID: 7480 RVA: 0x0002F76F File Offset: 0x0002D96F
		public MeshTopology topology { readonly get; set; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001D39 RID: 7481 RVA: 0x0002F778 File Offset: 0x0002D978
		// (set) Token: 0x06001D3A RID: 7482 RVA: 0x0002F780 File Offset: 0x0002D980
		public int indexStart { readonly get; set; }

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001D3B RID: 7483 RVA: 0x0002F789 File Offset: 0x0002D989
		// (set) Token: 0x06001D3C RID: 7484 RVA: 0x0002F791 File Offset: 0x0002D991
		public int indexCount { readonly get; set; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001D3D RID: 7485 RVA: 0x0002F79A File Offset: 0x0002D99A
		// (set) Token: 0x06001D3E RID: 7486 RVA: 0x0002F7A2 File Offset: 0x0002D9A2
		public int baseVertex { readonly get; set; }

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001D3F RID: 7487 RVA: 0x0002F7AB File Offset: 0x0002D9AB
		// (set) Token: 0x06001D40 RID: 7488 RVA: 0x0002F7B3 File Offset: 0x0002D9B3
		public int firstVertex { readonly get; set; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001D41 RID: 7489 RVA: 0x0002F7BC File Offset: 0x0002D9BC
		// (set) Token: 0x06001D42 RID: 7490 RVA: 0x0002F7C4 File Offset: 0x0002D9C4
		public int vertexCount { readonly get; set; }

		// Token: 0x06001D43 RID: 7491 RVA: 0x0002F7D0 File Offset: 0x0002D9D0
		public override string ToString()
		{
			return string.Format("(topo={0} indices={1},{2} vertices={3},{4} basevtx={5} bounds={6})", new object[] { this.topology, this.indexStart, this.indexCount, this.firstVertex, this.vertexCount, this.baseVertex, this.bounds });
		}
	}
}
