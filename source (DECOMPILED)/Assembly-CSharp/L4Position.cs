using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x0200036E RID: 878
public class L4Position : LagrangePosition
{
	// Token: 0x06000FDE RID: 4062 RVA: 0x00052465 File Offset: 0x00050665
	public override LagrangeValue GetLagrangePointNumber()
	{
		return LagrangeValue.L4;
	}

	// Token: 0x06000FDF RID: 4063 RVA: 0x00052468 File Offset: 0x00050668
	public override Vector3d GetPosition(Vector3d position, Vector3d barycenterPos, double m1, double m2)
	{
		return position;
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x0005246C File Offset: 0x0005066C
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
			Quaterniond quaterniond = Quaterniond.AngleAxis(60.0, normalized);
			vector3d = quaterniond * vector3d;
			vector3d2 = quaterniond * vector3d2;
			vector3d = relatedObject.barycenter.SpatialRotation * vector3d;
			vector3d2 = relatedObject.barycenter.SpatialRotation * vector3d2;
			double y = vector3d.y;
			vector3d.y = vector3d.z;
			vector3d.z = y;
			double y2 = vector3d2.y;
			vector3d2.y = vector3d2.z;
			vector3d2.z = y2;
			cartesianState = relatedObject.barycenter.ToGlobalCartesianStateAtTime(dateTime) + new CartesianState(vector3d, vector3d2);
		}
		return cartesianState;
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x0005255C File Offset: 0x0005075C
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
