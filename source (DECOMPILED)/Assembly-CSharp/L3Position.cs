using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200036D RID: 877
public class L3Position : LagrangePosition
{
	// Token: 0x06000FDA RID: 4058 RVA: 0x0005236E File Offset: 0x0005056E
	public override LagrangeValue GetLagrangePointNumber()
	{
		return LagrangeValue.L3;
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x00052371 File Offset: 0x00050571
	public override Vector3d GetPosition(Vector3d position, Vector3d barycenterPos, double m1, double m2)
	{
		return barycenterPos - (1.0 + 7.0 * m2 / (12.0 * m1)) * (position - barycenterPos);
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x000523A8 File Offset: 0x000505A8
	public override Vector3d GetPosition(TISpaceObjectState relatedObject, TIDateTime dateTime = null, bool display = true)
	{
		if (Error.IsNull<TISpaceObjectState>(relatedObject))
		{
			return Vector3d.zero;
		}
		base.GetStates(relatedObject, dateTime);
		double num = 1.0 + 7.0 * this.M2 / (12.0 * this.M1);
		if (display)
		{
			return this.center.positionDisplay - num * (this.state.positionDisplay - this.center.positionDisplay);
		}
		return this.center.position - num * (this.state.position - this.center.position);
	}
}
