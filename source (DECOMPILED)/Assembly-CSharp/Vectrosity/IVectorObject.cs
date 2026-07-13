using System;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x02000490 RID: 1168
	internal interface IVectorObject
	{
		// Token: 0x060018F6 RID: 6390
		void SetName(string name);

		// Token: 0x060018F7 RID: 6391
		void UpdateVerts();

		// Token: 0x060018F8 RID: 6392
		void UpdateUVs();

		// Token: 0x060018F9 RID: 6393
		void UpdateColors();

		// Token: 0x060018FA RID: 6394
		void UpdateTris();

		// Token: 0x060018FB RID: 6395
		void UpdateNormals();

		// Token: 0x060018FC RID: 6396
		void UpdateTangents();

		// Token: 0x060018FD RID: 6397
		void UpdateMeshAttributes();

		// Token: 0x060018FE RID: 6398
		void ClearMesh();

		// Token: 0x060018FF RID: 6399
		void SetMaterial(Material material);

		// Token: 0x06001900 RID: 6400
		void SetTexture(Texture texture);

		// Token: 0x06001901 RID: 6401
		void Enable(bool enable);

		// Token: 0x06001902 RID: 6402
		void SetVectorLine(VectorLine vectorLine, Texture texture, Material material, bool useCustomMaterial);

		// Token: 0x06001903 RID: 6403
		void Destroy();

		// Token: 0x06001904 RID: 6404
		int VertexCount();
	}
}
