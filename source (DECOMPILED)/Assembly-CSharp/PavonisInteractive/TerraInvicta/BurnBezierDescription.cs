using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007C2 RID: 1986
	public class BurnBezierDescription
	{
		// Token: 0x0600471C RID: 18204 RVA: 0x001CF7D3 File Offset: 0x001CD9D3
		public BurnBezierDescription()
		{
		}

		// Token: 0x0600471D RID: 18205 RVA: 0x001CF7DC File Offset: 0x001CD9DC
		public BurnBezierDescription(CartesianState startState, CartesianState endState, double duration_s)
		{
			this.startPosition = startState.positionDisplay;
			this.endPosition = endState.positionDisplay;
			this.startVelocityControlPoint = startState.positionDisplay + startState.velocityDisplay * duration_s / 3.0;
			this.endVelocityControlPoint = endState.positionDisplay - endState.velocityDisplay * duration_s / 3.0;
		}

		// Token: 0x0600471E RID: 18206 RVA: 0x001CF864 File Offset: 0x001CDA64
		public Vector3d LocationInBurn(double timeInBurn, double totalBurnDuration)
		{
			double num = timeInBurn / totalBurnDuration;
			double num2 = 1.0 - num;
			return 1.0 * num2 * num2 * num2 * this.startPosition + 3.0 * num * num2 * num2 * this.startVelocityControlPoint + 3.0 * num * num * num2 * this.endVelocityControlPoint + 1.0 * num * num * num * this.endPosition;
		}

		// Token: 0x0600471F RID: 18207 RVA: 0x001CF8F8 File Offset: 0x001CDAF8
		public Vector3d VelocityInBurn(double timeInBurn, double totalBurnDuration)
		{
			double num = timeInBurn / totalBurnDuration;
			return (-3.0 * (1.0 - num) * (1.0 - num) * this.startPosition + 3.0 * (num - 1.0) * (3.0 * num - 1.0) * this.startVelocityControlPoint + 3.0 * (2.0 - 3.0 * num) * num * this.endVelocityControlPoint + 3.0 * num * num * this.endPosition) / totalBurnDuration;
		}

		// Token: 0x06004720 RID: 18208 RVA: 0x001CF9C4 File Offset: 0x001CDBC4
		public double MaxAccelerationDuringBurn_mps2(double burnDuration_s)
		{
			return Mathd.Max(this.InitialAcceleration(burnDuration_s), this.FinalAcceleration(burnDuration_s));
		}

		// Token: 0x06004721 RID: 18209 RVA: 0x001CF9DC File Offset: 0x001CDBDC
		public double InitialAcceleration(double burnDuration_s)
		{
			return 6.0 * (this.startPosition - 2.0 * this.startVelocityControlPoint + this.endVelocityControlPoint).magnitude / (burnDuration_s * burnDuration_s);
		}

		// Token: 0x06004722 RID: 18210 RVA: 0x001CFA2C File Offset: 0x001CDC2C
		public double FinalAcceleration(double burnDuration_s)
		{
			return 6.0 * (this.startVelocityControlPoint - 2.0 * this.endVelocityControlPoint + this.endPosition).magnitude / (burnDuration_s * burnDuration_s);
		}

		// Token: 0x06004723 RID: 18211 RVA: 0x001CFA7C File Offset: 0x001CDC7C
		public string deepDump()
		{
			return string.Concat(new string[]
			{
				"    Burn Bezier Description:\n     startPosition             = ",
				this.startPosition.ToString(),
				"\n     startVelocityControlPoint = ",
				this.startVelocityControlPoint.ToString(),
				"\n     endVelocityControlPoint   = ",
				this.endVelocityControlPoint.ToString(),
				"\n     endPosition               = ",
				this.endPosition.ToString(),
				"\n"
			});
		}

		// Token: 0x040028F2 RID: 10482
		public Vector3d startPosition;

		// Token: 0x040028F3 RID: 10483
		public Vector3d endPosition;

		// Token: 0x040028F4 RID: 10484
		public Vector3d startVelocityControlPoint;

		// Token: 0x040028F5 RID: 10485
		public Vector3d endVelocityControlPoint;
	}
}
