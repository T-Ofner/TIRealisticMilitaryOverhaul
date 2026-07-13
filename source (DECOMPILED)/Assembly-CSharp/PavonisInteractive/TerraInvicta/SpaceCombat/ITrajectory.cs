using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E2 RID: 2530
	public interface ITrajectory : IPathDetail
	{
		// Token: 0x06005FBA RID: 24506
		ITrajectory TrajectoryAt(TIDateTime time);

		// Token: 0x06005FBB RID: 24507
		void UpdatePathNodes(TIDateTime timingCutoff, Camera cam, Vector3 shipPosition);
	}
}
