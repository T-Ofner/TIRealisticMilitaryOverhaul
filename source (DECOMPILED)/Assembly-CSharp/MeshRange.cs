using System;
using UnityEngine;

// Token: 0x02000400 RID: 1024
public class MeshRange : MonoBehaviour
{
	// Token: 0x060014FD RID: 5373 RVA: 0x000665A4 File Offset: 0x000647A4
	private void Start()
	{
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x000665A8 File Offset: 0x000647A8
	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Alpha2))
		{
			Mesh mesh = base.GetComponent<MeshFilter>().mesh;
			this.meshVerts = mesh.vertices;
			foreach (Vector3 vector in this.meshVerts)
			{
				this.vertPos = base.transform.TransformPoint(vector);
				Debug.Log(this.vertPos);
				float num = Vector3.Distance(this.vertPos, base.transform.position);
				Debug.Log(num);
				if (num > this.range)
				{
					Vector3.MoveTowards(this.vertPos, this.referencePoint.transform.position, num);
					vector.Set(this.vertPos.x, this.vertPos.y, this.vertPos.z);
				}
			}
			mesh.vertices = this.meshVerts;
			mesh.RecalculateBounds();
			mesh.RecalculateNormals();
		}
	}

	// Token: 0x0400123B RID: 4667
	public GameObject referencePoint;

	// Token: 0x0400123C RID: 4668
	public float range = 20f;

	// Token: 0x0400123D RID: 4669
	public Vector3[] meshVerts;

	// Token: 0x0400123E RID: 4670
	public Vector3 vertPos;
}
