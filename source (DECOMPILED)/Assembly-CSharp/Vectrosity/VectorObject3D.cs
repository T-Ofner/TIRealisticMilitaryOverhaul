using System;
using UnityEngine;

namespace Vectrosity
{
	// Token: 0x0200049D RID: 1181
	public class VectorObject3D : MonoBehaviour, IVectorObject
	{
		// Token: 0x06001A7C RID: 6780 RVA: 0x00090164 File Offset: 0x0008E364
		public void SetVectorLine(VectorLine vectorLine, Texture tex, Material mat, bool useCustomMaterial)
		{
			base.gameObject.AddComponent<MeshRenderer>();
			base.gameObject.AddComponent<MeshFilter>();
			this.m_vectorLine = vectorLine;
			this.m_material = mat;
			this.m_material.mainTexture = tex;
			base.GetComponent<MeshRenderer>().sharedMaterial = this.m_material;
			this.m_useCustomMaterial = useCustomMaterial;
			this.SetupMesh();
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x000901C2 File Offset: 0x0008E3C2
		public void Destroy()
		{
			global::UnityEngine.Object.Destroy(this.m_mesh);
			if (!this.m_useCustomMaterial)
			{
				global::UnityEngine.Object.Destroy(this.m_material);
			}
		}

		// Token: 0x06001A7E RID: 6782 RVA: 0x000901E2 File Offset: 0x0008E3E2
		public void Enable(bool enable)
		{
			if (this == null)
			{
				return;
			}
			base.GetComponent<MeshRenderer>().enabled = enable;
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x000901FA File Offset: 0x0008E3FA
		public void SetTexture(Texture tex)
		{
			base.GetComponent<MeshRenderer>().sharedMaterial.mainTexture = tex;
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x0009020D File Offset: 0x0008E40D
		public void SetMaterial(Material mat)
		{
			this.m_material = mat;
			this.m_useCustomMaterial = true;
			base.GetComponent<MeshRenderer>().sharedMaterial = mat;
			if (mat != null)
			{
				base.GetComponent<MeshRenderer>().sharedMaterial.mainTexture = this.m_vectorLine.texture;
			}
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x00090250 File Offset: 0x0008E450
		private void SetupMesh()
		{
			this.m_mesh = new Mesh();
			this.m_mesh.name = this.m_vectorLine.name;
			this.m_mesh.hideFlags = HideFlags.HideAndDontSave;
			base.GetComponent<MeshFilter>().mesh = this.m_mesh;
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x0009029C File Offset: 0x0008E49C
		private void LateUpdate()
		{
			if (this.m_updateVerts)
			{
				this.SetVerts();
			}
			if (this.m_updateUVs)
			{
				if (this.m_vectorLine.lineUVs.Length == this.m_mesh.vertexCount)
				{
					this.m_mesh.uv = this.m_vectorLine.lineUVs;
				}
				this.m_updateUVs = false;
			}
			if (this.m_updateColors)
			{
				if (this.m_vectorLine.lineColors.Length == this.m_mesh.vertexCount)
				{
					this.m_mesh.colors = this.m_vectorLine.lineColors;
				}
				this.m_updateColors = false;
			}
			if (this.m_updateTris)
			{
				this.m_mesh.SetTriangles(this.m_vectorLine.lineTriangles, 0);
				this.m_updateTris = false;
			}
			if (this.m_updateNormals)
			{
				this.m_mesh.RecalculateNormals();
				this.m_updateNormals = false;
			}
			if (this.m_updateTangents)
			{
				this.m_mesh.tangents = this.m_vectorLine.CalculateTangents(this.m_mesh.normals);
				this.m_updateTangents = false;
			}
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x000903A5 File Offset: 0x0008E5A5
		private void SetVerts()
		{
			this.m_mesh.vertices = this.m_vectorLine.lineVertices;
			this.m_updateVerts = false;
			this.m_mesh.RecalculateBounds();
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x000903CF File Offset: 0x0008E5CF
		public void SetName(string name)
		{
			if (this.m_mesh == null)
			{
				return;
			}
			this.m_mesh.name = name;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x000903EC File Offset: 0x0008E5EC
		public void UpdateVerts()
		{
			this.m_updateVerts = true;
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x000903F5 File Offset: 0x0008E5F5
		public void UpdateUVs()
		{
			this.m_updateUVs = true;
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x000903FE File Offset: 0x0008E5FE
		public void UpdateColors()
		{
			this.m_updateColors = true;
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x00090407 File Offset: 0x0008E607
		public void UpdateNormals()
		{
			this.m_updateNormals = true;
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x00090410 File Offset: 0x0008E610
		public void UpdateTangents()
		{
			this.m_updateTangents = true;
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x00090419 File Offset: 0x0008E619
		public void UpdateTris()
		{
			this.m_updateTris = true;
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x00090422 File Offset: 0x0008E622
		public void UpdateMeshAttributes()
		{
			this.m_mesh.Clear();
			this.m_updateVerts = true;
			this.m_updateUVs = true;
			this.m_updateColors = true;
			this.m_updateTris = true;
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x0009044B File Offset: 0x0008E64B
		public void ClearMesh()
		{
			if (this.m_mesh == null)
			{
				return;
			}
			this.m_mesh.Clear();
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x00090467 File Offset: 0x0008E667
		public int VertexCount()
		{
			return this.m_mesh.vertexCount;
		}

		// Token: 0x04001654 RID: 5716
		private bool m_updateVerts = true;

		// Token: 0x04001655 RID: 5717
		private bool m_updateUVs = true;

		// Token: 0x04001656 RID: 5718
		private bool m_updateColors = true;

		// Token: 0x04001657 RID: 5719
		private bool m_updateNormals;

		// Token: 0x04001658 RID: 5720
		private bool m_updateTangents;

		// Token: 0x04001659 RID: 5721
		private bool m_updateTris = true;

		// Token: 0x0400165A RID: 5722
		private Mesh m_mesh;

		// Token: 0x0400165B RID: 5723
		private VectorLine m_vectorLine;

		// Token: 0x0400165C RID: 5724
		private Material m_material;

		// Token: 0x0400165D RID: 5725
		private bool m_useCustomMaterial;
	}
}
