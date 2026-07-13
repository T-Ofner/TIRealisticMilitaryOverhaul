using System;
using PavonisInteractive.TerraInvicta.GamePlayScript.PathFinding;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class PathFindingTestScript : MonoBehaviour
{
	// Token: 0x060000ED RID: 237 RVA: 0x000082F9 File Offset: 0x000064F9
	private void Start()
	{
		this.ClearMap();
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00008301 File Offset: 0x00006501
	[ContextMenu("Clear")]
	public void ClearMap()
	{
		this._tree = new OcTree(this.SquareUnitCount, this.BaseUnitSize, Vector3.zero);
		this._pathFinder = new Pathfinding(this._tree);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00008330 File Offset: 0x00006530
	[ContextMenu("Reset")]
	public void ResetMap()
	{
		this._tree = new OcTree(this.SquareUnitCount, this.BaseUnitSize, Vector3.one * 20f);
		this._pathFinder = new Pathfinding(this._tree);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x0000836C File Offset: 0x0000656C
	[ContextMenu("Stress Test")]
	public void StressTest()
	{
		Debug.Log("Start: " + DateTime.Now.ToString());
		Debug.Log("End: " + DateTime.Now.ToString());
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x000083B4 File Offset: 0x000065B4
	private void OnDrawGizmos()
	{
		if (!this.DrawDebug)
		{
			return;
		}
		if (this._tree != null)
		{
			this._tree.DrawGizmos(this.ForceDrawAll);
			for (int i = 0; i < this._positions.Length - 1; i++)
			{
				Debug.DrawLine(this._positions[i], this._positions[i + 1], Color.green);
			}
		}
	}

	// Token: 0x040000E3 RID: 227
	public int COUNT;

	// Token: 0x040000E4 RID: 228
	public int DEPTH;

	// Token: 0x040000E5 RID: 229
	public Transform _pointA;

	// Token: 0x040000E6 RID: 230
	public Transform _pointB;

	// Token: 0x040000E7 RID: 231
	[Range(1f, 100f)]
	public int SquareUnitCount = 10;

	// Token: 0x040000E8 RID: 232
	public float BaseUnitSize = 100f;

	// Token: 0x040000E9 RID: 233
	public bool DrawDebug;

	// Token: 0x040000EA RID: 234
	public bool ForceDrawAll;

	// Token: 0x040000EB RID: 235
	private OcTree _tree;

	// Token: 0x040000EC RID: 236
	private Pathfinding _pathFinder;

	// Token: 0x040000ED RID: 237
	private Vector3[] _positions = new Vector3[20];
}
