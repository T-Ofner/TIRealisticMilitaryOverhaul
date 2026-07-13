using System;
using UnityEngine;

namespace Pixelplacement
{
	// Token: 0x02000516 RID: 1302
	[ExecuteInEditMode]
	[RequireComponent(typeof(LineRenderer))]
	[RequireComponent(typeof(Spline))]
	public class SplineRenderer : MonoBehaviour
	{
		// Token: 0x06002018 RID: 8216 RVA: 0x000A6FD4 File Offset: 0x000A51D4
		private void Reset()
		{
			this._lineRenderer = base.GetComponent<LineRenderer>();
			this._initialized = false;
			this._lineRenderer.startWidth = 0.03f;
			this._lineRenderer.endWidth = 0.03f;
			this._lineRenderer.startColor = Color.white;
			this._lineRenderer.endColor = Color.yellow;
			this._lineRenderer.material = Resources.Load("SplineRenderer") as Material;
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x000A7050 File Offset: 0x000A5250
		private void Update()
		{
			if (!this._initialized)
			{
				this._lineRenderer = base.GetComponent<LineRenderer>();
				this._spline = base.GetComponent<Spline>();
				this.ConfigureLineRenderer();
				this.UpdateLineRenderer();
				this._initialized = true;
			}
			if (this.segmentsPerCurve != this._previousSegmentsPerCurve || this._previousAnchorsLength != this._spline.Anchors.Length)
			{
				this.ConfigureLineRenderer();
				this.UpdateLineRenderer();
			}
			if (this._spline.Anchors.Length <= 1)
			{
				this._lineRenderer.positionCount = 0;
				return;
			}
			foreach (SplineAnchor splineAnchor in this._spline.Anchors)
			{
				if (splineAnchor.RenderingChange)
				{
					splineAnchor.RenderingChange = false;
					this.UpdateLineRenderer();
				}
			}
			if (this.startPercentage != this._previousStart || this.endPercentage != this._previousEnd)
			{
				this.UpdateLineRenderer();
				this._previousStart = this.startPercentage;
				this._previousEnd = this.endPercentage;
			}
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x000A714C File Offset: 0x000A534C
		private void UpdateLineRenderer()
		{
			if (this._spline.Anchors.Length < 2)
			{
				return;
			}
			for (int i = 0; i < this._vertexCount; i++)
			{
				float num = (float)i / (float)(this._vertexCount - 1);
				float num2 = Mathf.Lerp(this.startPercentage, this.endPercentage, num);
				this._lineRenderer.SetPosition(i, this._spline.GetPosition(num2, false));
			}
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x000A71B4 File Offset: 0x000A53B4
		private void ConfigureLineRenderer()
		{
			this.segmentsPerCurve = Mathf.Max(0, this.segmentsPerCurve);
			this._vertexCount = this.segmentsPerCurve * (this._spline.Anchors.Length - 1) + 2;
			if (Mathf.Sign((float)this._vertexCount) == 1f)
			{
				this._lineRenderer.positionCount = this._vertexCount;
			}
			this._previousSegmentsPerCurve = this.segmentsPerCurve;
			this._previousAnchorsLength = this._spline.Anchors.Length;
		}

		// Token: 0x04001891 RID: 6289
		public int segmentsPerCurve = 25;

		// Token: 0x04001892 RID: 6290
		[Range(0f, 1f)]
		public float startPercentage;

		// Token: 0x04001893 RID: 6291
		[Range(0f, 1f)]
		public float endPercentage = 1f;

		// Token: 0x04001894 RID: 6292
		private LineRenderer _lineRenderer;

		// Token: 0x04001895 RID: 6293
		private Spline _spline;

		// Token: 0x04001896 RID: 6294
		private bool _initialized;

		// Token: 0x04001897 RID: 6295
		private int _previousAnchorsLength;

		// Token: 0x04001898 RID: 6296
		private int _previousSegmentsPerCurve;

		// Token: 0x04001899 RID: 6297
		private int _vertexCount;

		// Token: 0x0400189A RID: 6298
		private float _previousStart;

		// Token: 0x0400189B RID: 6299
		private float _previousEnd;
	}
}
