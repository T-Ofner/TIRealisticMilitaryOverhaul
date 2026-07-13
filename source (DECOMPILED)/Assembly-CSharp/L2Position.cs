using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200036C RID: 876
public class L2Position : LagrangePosition
{
	// Token: 0x06000FD6 RID: 4054 RVA: 0x00052272 File Offset: 0x00050472
	public override LagrangeValue GetLagrangePointNumber()
	{
		return LagrangeValue.L2;
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x00052278 File Offset: 0x00050478
	public override Vector3d GetPosition(Vector3d position, Vector3d barycenterPos, double m1, double m2)
	{
		double magnitude = (position - barycenterPos).magnitude;
		double num = 1.0 + base.HillRadius(magnitude, m1, m2) / magnitude;
		return barycenterPos + num * (position - barycenterPos);
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x000522C0 File Offset: 0x000504C0
	public override Vector3d GetPosition(TISpaceObjectState relatedObject, TIDateTime dateTime = null, bool display = true)
	{
		if (Error.IsNull<TISpaceObjectState>(relatedObject))
		{
			return Vector3d.zero;
		}
		base.GetStates(relatedObject, dateTime);
		double num = 1.0 + base.GetHillRadius() / this.relpos.magnitude;
		if (display)
		{
			return (1.0 - num) * this.center.positionDisplay + num * this.state.positionDisplay;
		}
		return this.center.position + num * (this.state.position - this.center.position);
	}
}
