using System;
using UnityEngine;
using UnityEngine.UI;

namespace Vectrosity
{
	// Token: 0x0200049C RID: 1180
	[Serializable]
	public class VectorObject2D : RawImage, IVectorObject
	{
		// Token: 0x06001A66 RID: 6758 RVA: 0x0008FD96 File Offset: 0x0008DF96
		public void SetVectorLine(VectorLine vectorLine, Texture tex, Material mat, bool useCustomMaterial)
		{
			this.vectorLine = vectorLine;
			this.SetTexture(tex);
			this.SetMaterial(mat);
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x0008FDAD File Offset: 0x0008DFAD
		public void Destroy()
		{
			global::UnityEngine.Object.Destroy(this.m_mesh);
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x0008FDBA File Offset: 0x0008DFBA
		public void DestroyNow()
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_mesh);
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x0008FDC7 File Offset: 0x0008DFC7
		public void Enable(bool enable)
		{
			if (this == null)
			{
				return;
			}
			base.enabled = enable;
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x0008FDDA File Offset: 0x0008DFDA
		public void SetTexture(Texture tex)
		{
			base.texture = tex;
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x0008FDE3 File Offset: 0x0008DFE3
		public void SetMaterial(Material mat)
		{
			this.material = mat;
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x0008FDEC File Offset: 0x0008DFEC
		protected override void UpdateGeometry()
		{
			if (this.m_mesh == null)
			{
				this.SetupMesh();
			}
			if (base.rectTransform != null && base.rectTransform.rect.width >= 0f && base.rectTransform.rect.height >= 0f)
			{
				this.OnPopulateMesh(VectorObject2D.vertexHelper);
			}
			base.canvasRenderer.SetMesh(this.m_mesh);
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x0008FE6B File Offset: 0x0008E06B
		private void SetupMesh()
		{
			this.m_mesh = new Mesh();
			this.m_mesh.name = this.vectorLine.name;
			this.m_mesh.hideFlags = HideFlags.HideAndDontSave;
			this.SetMeshBounds();
		}

		// Token: 0x06001A6E RID: 6766 RVA: 0x0008FEA4 File Offset: 0x0008E0A4
		private void SetMeshBounds()
		{
			if (this.m_mesh != null)
			{
				this.m_mesh.bounds = new Bounds(new Vector3((float)(Screen.width / 2), (float)(Screen.height / 2), 0f), new Vector3((float)Screen.width, (float)Screen.height, 0f));
			}
		}

		// Token: 0x06001A6F RID: 6767 RVA: 0x0008FF00 File Offset: 0x0008E100
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			if (this.m_updateVerts)
			{
				this.m_mesh.vertices = this.vectorLine.lineVertices;
				this.m_updateVerts = false;
			}
			if (this.m_updateUVs)
			{
				if (this.vectorLine.lineUVs.Length == this.m_mesh.vertexCount)
				{
					this.m_mesh.uv = this.vectorLine.lineUVs;
				}
				this.m_updateUVs = false;
			}
			if (this.m_updateColors)
			{
				if (this.vectorLine.lineColors.Length == this.m_mesh.vertexCount)
				{
					this.m_mesh.colors = this.vectorLine.lineColors;
				}
				this.m_updateColors = false;
			}
			if (this.m_updateTris)
			{
				this.m_mesh.SetTriangles(this.vectorLine.lineTriangles, 0);
				this.m_updateTris = false;
				this.SetMeshBounds();
			}
			if (this.m_updateNormals && this.m_mesh != null)
			{
				this.m_mesh.RecalculateNormals();
				this.m_updateNormals = false;
				this.UpdateGeometry();
			}
			if (this.m_updateTangents && this.m_mesh != null)
			{
				this.m_mesh.tangents = this.vectorLine.CalculateTangents(this.m_mesh.normals);
				this.m_updateTangents = false;
			}
		}

		// Token: 0x06001A70 RID: 6768 RVA: 0x00090048 File Offset: 0x0008E248
		public void SetName(string name)
		{
			if (this.m_mesh == null)
			{
				return;
			}
			this.m_mesh.name = name;
		}

		// Token: 0x06001A71 RID: 6769 RVA: 0x00090065 File Offset: 0x0008E265
		public void UpdateVerts()
		{
			this.m_updateVerts = true;
			this.SetVerticesDirty();
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x00090074 File Offset: 0x0008E274
		public void UpdateUVs()
		{
			this.m_updateUVs = true;
			this.SetVerticesDirty();
		}

		// Token: 0x06001A73 RID: 6771 RVA: 0x00090083 File Offset: 0x0008E283
		public void UpdateColors()
		{
			this.m_updateColors = true;
			this.SetVerticesDirty();
		}

		// Token: 0x06001A74 RID: 6772 RVA: 0x00090092 File Offset: 0x0008E292
		public void UpdateNormals()
		{
			this.m_updateNormals = true;
			this.SetVerticesDirty();
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x000900A1 File Offset: 0x0008E2A1
		public void UpdateTangents()
		{
			this.m_updateTangents = true;
			this.SetVerticesDirty();
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x000900B0 File Offset: 0x0008E2B0
		public void UpdateTris()
		{
			this.m_updateTris = true;
			this.SetVerticesDirty();
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x000900C0 File Offset: 0x0008E2C0
		public void UpdateMeshAttributes()
		{
			if (this.m_mesh != null)
			{
				this.m_mesh.Clear();
			}
			this.m_updateVerts = true;
			this.m_updateUVs = true;
			this.m_updateColors = true;
			this.m_updateTris = true;
			this.SetVerticesDirty();
			this.SetMeshBounds();
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x0009010E File Offset: 0x0008E30E
		public void ClearMesh()
		{
			if (this.m_mesh == null)
			{
				return;
			}
			this.m_mesh.Clear();
			this.UpdateGeometry();
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x00090130 File Offset: 0x0008E330
		public int VertexCount()
		{
			return this.m_mesh.vertexCount;
		}

		// Token: 0x0400164B RID: 5707
		private bool m_updateVerts = true;

		// Token: 0x0400164C RID: 5708
		private bool m_updateUVs = true;

		// Token: 0x0400164D RID: 5709
		private bool m_updateColors = true;

		// Token: 0x0400164E RID: 5710
		private bool m_updateNormals;

		// Token: 0x0400164F RID: 5711
		private bool m_updateTangents;

		// Token: 0x04001650 RID: 5712
		private bool m_updateTris = true;

		// Token: 0x04001651 RID: 5713
		private Mesh m_mesh;

		// Token: 0x04001652 RID: 5714
		public VectorLine vectorLine;

		// Token: 0x04001653 RID: 5715
		private static VertexHelper vertexHelper;
	}
}
