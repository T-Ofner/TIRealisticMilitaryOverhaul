using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000022 RID: 34
public class CombatFormationVisualTestScript : MonoBehaviour
{
	// Token: 0x060000E3 RID: 227 RVA: 0x00007B3A File Offset: 0x00005D3A
	private void Awake()
	{
		this._render = true;
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00007B44 File Offset: 0x00005D44
	private void OnDrawGizmos()
	{
		if (!this._render)
		{
			return;
		}
		this.points.Clear();
		Quaternion quaternion = base.transform.rotation;
		float num = this.MaxDepthDegrees / (float)(this.ShipCount_PerRow.Length + 1);
		for (int i = 0; i < this.ShipCount_PerRow.Length; i++)
		{
			quaternion = Quaternion.AngleAxis(num, -base.transform.right) * quaternion;
			for (int j = 0; j < this.ShipCount_PerRow[i]; j++)
			{
				if (this.ShipCount_PerRow[i] > 0)
				{
					Vector3 vector = Quaternion.AngleAxis(this.MaxRotationDegrees / (float)this.ShipCount_PerRow[i] * (float)j + 1f, base.transform.forward) * quaternion * Vector3.forward + base.transform.position;
					Vector3 normalized = (vector - base.transform.position).normalized;
					vector += normalized.x * this.ShipSpacing.x * base.transform.right;
					vector += normalized.y * this.ShipSpacing.y * base.transform.up;
					vector += normalized.z * this.ShipSpacing.z * base.transform.forward;
					this.points.Add(vector);
				}
			}
		}
		foreach (Vector3 vector2 in this.points)
		{
			Gizmos.color = this.DebugColor;
			Gizmos.DrawSphere(vector2, this.PointSize);
		}
	}

	// Token: 0x040000D0 RID: 208
	public int ShipCountTotal;

	// Token: 0x040000D1 RID: 209
	public int[] ShipCount_PerRow;

	// Token: 0x040000D2 RID: 210
	public float MaxDepthDegrees = 180f;

	// Token: 0x040000D3 RID: 211
	public float MaxRotationDegrees = 360f;

	// Token: 0x040000D4 RID: 212
	public Vector3 ShipSpacing = Vector3.zero;

	// Token: 0x040000D5 RID: 213
	public float PointSize = 0.1f;

	// Token: 0x040000D6 RID: 214
	public Color DebugColor = Color.green;

	// Token: 0x040000D7 RID: 215
	private List<Vector3> points = new List<Vector3>();

	// Token: 0x040000D8 RID: 216
	private bool _render;
}
