using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200036F RID: 879
public class L5Position : LagrangePosition
{
	// Token: 0x06000FE3 RID: 4067 RVA: 0x0005258B File Offset: 0x0005078B
	public override LagrangeValue GetLagrangePointNumber()
	{
		return LagrangeValue.L5;
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x0005258E File Offset: 0x0005078E
	public override Vector3d GetPosition(Vector3d position, Vector3d barycenterPos, double m1, double m2)
	{
		return position;
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x00052594 File Offset: 0x00050794
	public override CartesianState GetCartesianState(TISpaceObjectState relatedObject, TIDateTime dateTime = null)
	{
		if (Error.IsNull<TISpaceObjectState>(relatedObject))
		{
			return CartesianState.zero;
		}
		CartesianState cartesianState = relatedObject.ToLocalCartesianStateAtTime(dateTime);
		if (relatedObject.barycenter != null)
		{
			Vector3d vector3d = cartesianState.positionDisplay;
			Vector3d vector3d2 = cartesianState.velocityDisplay;
			Vector3d normalized = Vector3d.Cross(vector3d, vector3d2).normalized;
			Quaterniond quaterniond = Quaterniond.AngleAxis(-60.0, normalized);
			vector3d = quaterniond * vector3d;
			vector3d2 = quaterniond * vector3d2;
			vector3d = relatedObject.barycenter.SpatialRotation * vector3d;
			vector3d2 = relatedObject.barycenter.SpatialRotation * vector3d2;
			cartesianState = relatedObject.barycenter.ToGlobalCartesianStateAtTime(dateTime) + new CartesianState(vector3d.xzy, vector3d2.xzy);
		}
		return cartesianState;
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x00052654 File Offset: 0x00050854
	public override Vector3d GetPosition(TISpaceObjectState relatedObject, TIDateTime dateTime = null, bool display = true)
	{
		CartesianState cartesianState = this.GetCartesianState(relatedObject, dateTime);
		if (display)
		{
			return cartesianState.positionDisplay;
		}
		return cartesianState.position;
	}
}
