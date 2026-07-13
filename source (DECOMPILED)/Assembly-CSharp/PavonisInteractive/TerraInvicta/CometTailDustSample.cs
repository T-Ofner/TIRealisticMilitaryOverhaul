using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000589 RID: 1417
	public class CometTailDustSample : CometTailSample
	{
		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060025B6 RID: 9654 RVA: 0x000CCB6F File Offset: 0x000CAD6F
		public override Color Color
		{
			get
			{
				return Color.white;
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x000CCB76 File Offset: 0x000CAD76
		// (set) Token: 0x060025B8 RID: 9656 RVA: 0x000CCB7E File Offset: 0x000CAD7E
		public double GrainDiameter_mm { get; private set; }

		// Token: 0x060025B9 RID: 9657 RVA: 0x000CCB87 File Offset: 0x000CAD87
		public CometTailDustSample(TIDateTime date, Vector3d position, Vector3d velocity, double radius_m, double opacity, double expansionVelocity_mps, double grainDiameter_mm = 0.001)
			: base(date, position, velocity, radius_m, opacity, expansionVelocity_mps)
		{
			this.GrainDiameter_mm = grainDiameter_mm;
		}

		// Token: 0x060025BA RID: 9658 RVA: 0x000CCBA0 File Offset: 0x000CADA0
		public override Vector3d GetAccelerationVector_mps2(Vector3d position_m)
		{
			double num = position_m.magnitude / GameStateManager.Earth().semiMajorAxis_m;
			double num2 = 1.0 / Mathd.Pow(num, 2.0) * 1361.0 / 299792458.0;
			return position_m.normalized * num2;
		}
	}
}
