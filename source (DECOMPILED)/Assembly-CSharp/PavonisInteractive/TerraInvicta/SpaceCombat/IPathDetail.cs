using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E1 RID: 2529
	public interface IPathDetail
	{
		// Token: 0x06005FAC RID: 24492
		bool IsInBurn(TIDateTime time);

		// Token: 0x06005FAD RID: 24493
		bool IsAcceleratingRight(TIDateTime time);

		// Token: 0x06005FAE RID: 24494
		bool IsAcceleratingLeft(TIDateTime time);

		// Token: 0x06005FAF RID: 24495
		bool IsAcceleratingUp(TIDateTime time);

		// Token: 0x06005FB0 RID: 24496
		bool IsAcceleratingDown(TIDateTime time);

		// Token: 0x06005FB1 RID: 24497
		bool IsAcceleratingRollRight(TIDateTime time);

		// Token: 0x06005FB2 RID: 24498
		bool IsAcceleratingRollLeft(TIDateTime time);

		// Token: 0x06005FB3 RID: 24499
		Vector3 PositionAt(TIDateTime time);

		// Token: 0x06005FB4 RID: 24500
		Vector3 VelocityAt(TIDateTime time);

		// Token: 0x06005FB5 RID: 24501
		Vector3 AccelerationAt(TIDateTime time);

		// Token: 0x06005FB6 RID: 24502
		Vector3 HeadingAt(TIDateTime time);

		// Token: 0x06005FB7 RID: 24503
		Quaternion RotationAt(TIDateTime time);

		// Token: 0x06005FB8 RID: 24504
		float AngularVelocityAt_Rad(TIDateTime time);

		// Token: 0x06005FB9 RID: 24505
		[return: TupleElementNames(new string[] { "time", "isBurn" })]
		List<ValueTuple<TIDateTime, bool>> GetBurnTimings();
	}
}
