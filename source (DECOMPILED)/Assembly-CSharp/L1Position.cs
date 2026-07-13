using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200036B RID: 875
public class L1Position : LagrangePosition
{
	// Token: 0x06000FD2 RID: 4050 RVA: 0x0005216C File Offset: 0x0005036C
	public override LagrangeValue GetLagrangePointNumber()
	{
		return LagrangeValue.L1;
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x00052170 File Offset: 0x00050370
	public override Vector3d GetPosition(Vector3d position, Vector3d barycenterPos, double m1, double m2)
	{
		double magnitude = (position - barycenterPos).magnitude;
		double num = 1.0 - base.HillRadius(magnitude, m1, m2) / magnitude;
		return barycenterPos * (1.0 - num) + position * num;
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x000521C4 File Offset: 0x000503C4
	public override Vector3d GetPosition(TISpaceObjectState relatedObject, TIDateTime dateTime = null, bool display = true)
	{
		if (Error.IsNull<TISpaceObjectState>(relatedObject))
		{
			return Vector3d.zero;
		}
		base.GetStates(relatedObject, dateTime);
		double num = 1.0 - base.GetHillRadius() / this.relpos.magnitude;
		if (display)
		{
			return (1.0 - num) * this.center.positionDisplay + num * this.state.positionDisplay;
		}
		return this.center.position + num * (this.state.position - this.center.position);
	}
}
