using System;
using PavonisInteractive.TerraInvicta;
using UnityEngine;

// Token: 0x02000369 RID: 873
public abstract class TINavigablePosition
{
	// Token: 0x06000FC9 RID: 4041
	public abstract Vector3d GetPosition(TISpaceObjectState relatedObject, TIDateTime dateTime = null, bool display = true);

	// Token: 0x06000FCA RID: 4042
	public abstract Vector3d GetPosition(Vector3d position, Vector3d barycenterPos, double m1, double m2);
}
