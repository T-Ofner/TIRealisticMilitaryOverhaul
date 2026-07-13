using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200058E RID: 1422
	public class CometTailPath : BezierPath
	{
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060025E2 RID: 9698 RVA: 0x000CD89F File Offset: 0x000CBA9F
		// (set) Token: 0x060025E3 RID: 9699 RVA: 0x000CD8A7 File Offset: 0x000CBAA7
		public List<CometTailSample> Samples { get; private set; }

		// Token: 0x060025E4 RID: 9700 RVA: 0x000CD8B0 File Offset: 0x000CBAB0
		public CometTailPath(List<CometTailSample> samples)
			: base(null)
		{
			this.Samples = samples;
			for (int i = 1; i < samples.Count; i++)
			{
				Vector3d position_m = samples[i - 1].Position_m;
				Vector3d position_m2 = samples[i].Position_m;
				this.Segments.Add(new BezierCurve
				{
					A = position_m,
					B = position_m2,
					ControlPointA = Vector3d.Lerp(position_m, position_m2, 0.30000001192092896),
					ControlPointB = Vector3d.Lerp(position_m, position_m2, 0.699999988079071)
				});
			}
			base.Smooth();
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x000CD948 File Offset: 0x000CBB48
		public double GetRadius(float t)
		{
			return (double)((float)base.GetValue((double)t, (int i) => this.Samples[i].Radius_m));
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x000CD960 File Offset: 0x000CBB60
		public float GetOpacity(float t)
		{
			return (float)base.GetValue((double)t, (int i) => this.Samples[i].Opacity);
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x000CD978 File Offset: 0x000CBB78
		public Color GetColor(float t)
		{
			double num;
			int index = base.GetIndex((double)t, out num);
			return Color.Lerp(this.Samples[index].Color, this.Samples[index].Color, (float)num);
		}
	}
}
