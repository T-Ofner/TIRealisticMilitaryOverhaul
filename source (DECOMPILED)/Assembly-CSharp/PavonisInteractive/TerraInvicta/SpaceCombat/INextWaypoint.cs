using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.SpaceCombat
{
	// Token: 0x020009E3 RID: 2531
	public interface INextWaypoint : IPathDetail
	{
		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06005FBC RID: 24508
		ITrajectory ValidTrajectorySequence { get; }

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06005FBD RID: 24509
		bool IsRecursivelyLocked { get; }

		// Token: 0x06005FBE RID: 24510
		bool IsRecursiveStartChangeViable(IWaypoint changeProposal);

		// Token: 0x06005FBF RID: 24511
		void ResetLocksRecursive();

		// Token: 0x06005FC0 RID: 24512
		void SetPreviousWaypoint(IPreviousWaypoint previousWaypoint);

		// Token: 0x06005FC1 RID: 24513
		void RecalculateTrajectoryPathRecursive();

		// Token: 0x06005FC2 RID: 24514
		void ResumePreviousTargetPosition(Vector3 targetDisplacement);

		// Token: 0x06005FC3 RID: 24515
		void CacheWaypointOrientationRecursively();

		// Token: 0x06005FC4 RID: 24516
		void AllignToTrajectoryPathRecursively(WaypointTrajectorySequence sequence, TIDateTime endTime, Vector3 targetDisplacement);

		// Token: 0x06005FC5 RID: 24517
		void HoldRecursively();

		// Token: 0x06005FC6 RID: 24518
		void UpdatePathRender(TIDateTime timingStart, Camera cam, Vector3 shipPosition);
	}
}
