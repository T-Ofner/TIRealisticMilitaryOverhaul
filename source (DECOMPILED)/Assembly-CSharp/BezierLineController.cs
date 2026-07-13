using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000445 RID: 1093
[ExecuteAlways]
public class BezierLineController : MonoBehaviour
{
	// Token: 0x060016E4 RID: 5860 RVA: 0x000769F9 File Offset: 0x00074BF9
	private void Start()
	{
		this.SetPositions();
	}

	// Token: 0x060016E5 RID: 5861 RVA: 0x00076A01 File Offset: 0x00074C01
	private void Update()
	{
		this.SetPositions();
	}

	// Token: 0x060016E6 RID: 5862 RVA: 0x00076A0C File Offset: 0x00074C0C
	private void SetPositions()
	{
		if (this.BezierCurve.Type == BezierCurveType.Linear)
		{
			this.LineRenderer.positionCount = 2;
			this.LineRenderer.SetPosition(0, (Vector3)this.BezierCurve.A);
			this.LineRenderer.SetPosition(1, (Vector3)this.BezierCurve.B);
			return;
		}
		int num = Mathf.Max(1, this.SampleCount - 1);
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i <= num; i++)
		{
			list.Add((Vector3)this.BezierCurve.GetPosition((double)((float)i * 1f / (float)num)));
		}
		this.LineRenderer.positionCount = list.Count;
		this.LineRenderer.SetPositions(list.ToArray());
		this.SetDebugHandlesPositions();
	}

	// Token: 0x060016E7 RID: 5863 RVA: 0x00076AD8 File Offset: 0x00074CD8
	private void SetDebugHandlesPositions()
	{
		if (this.DebugHandleA != null)
		{
			if (this.LineRenderer.useWorldSpace)
			{
				this.DebugHandleA.transform.position = (Vector3)this.BezierCurve.A;
			}
			else
			{
				this.DebugHandleA.transform.localPosition = (Vector3)this.BezierCurve.A;
			}
		}
		if (this.DebugHandleB != null)
		{
			if (this.LineRenderer.useWorldSpace)
			{
				this.DebugHandleB.transform.position = (Vector3)this.BezierCurve.B;
			}
			else
			{
				this.DebugHandleB.transform.localPosition = (Vector3)this.BezierCurve.B;
			}
		}
		if (this.DebugHandleControlA != null)
		{
			if (this.LineRenderer.useWorldSpace)
			{
				this.DebugHandleControlA.transform.position = (Vector3)this.BezierCurve.ControlPointA;
			}
			else
			{
				this.DebugHandleControlA.transform.localPosition = (Vector3)this.BezierCurve.ControlPointA;
			}
		}
		if (this.DebugHandleControlB != null)
		{
			if (this.LineRenderer.useWorldSpace)
			{
				this.DebugHandleControlB.transform.position = (Vector3)this.BezierCurve.ControlPointB;
				return;
			}
			this.DebugHandleControlB.transform.localPosition = (Vector3)this.BezierCurve.ControlPointB;
		}
	}

	// Token: 0x04001529 RID: 5417
	public LineRenderer LineRenderer;

	// Token: 0x0400152A RID: 5418
	public GameObject DebugHandleControlA;

	// Token: 0x0400152B RID: 5419
	public GameObject DebugHandleControlB;

	// Token: 0x0400152C RID: 5420
	public GameObject DebugHandleA;

	// Token: 0x0400152D RID: 5421
	public GameObject DebugHandleB;

	// Token: 0x0400152E RID: 5422
	public BezierCurve BezierCurve;

	// Token: 0x0400152F RID: 5423
	public int SampleCount = 10;
}
