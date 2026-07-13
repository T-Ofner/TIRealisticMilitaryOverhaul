using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A1D RID: 2589
	public class UpdateFullSpeedAheadTrajectoryLeafNode : LeafNode
	{
		// Token: 0x060063E6 RID: 25574 RVA: 0x002EA70A File Offset: 0x002E890A
		protected UpdateFullSpeedAheadTrajectoryLeafNode()
		{
		}

		// Token: 0x060063E7 RID: 25575 RVA: 0x002EA712 File Offset: 0x002E8912
		public UpdateFullSpeedAheadTrajectoryLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
			this.trajectoryValidUntilTime = shared.CurrentTime;
		}

		// Token: 0x060063E8 RID: 25576 RVA: 0x002EA728 File Offset: 0x002E8928
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._sharedData.CurrentTime <= this.trajectoryValidUntilTime)
			{
				return CombatShipBehaviourTree.ConditionResponse.Running;
			}
			if (this._sharedData.ShipController.InCollisionAvoidanceManeuver)
			{
				return CombatShipBehaviourTree.ConditionResponse.Running;
			}
			this.trajectoryValidUntilTime = new TIDateTime(this._sharedData.ShipController.TimeOfNextWaypoint);
			this.trajectoryValidUntilTime.AddSeconds((double)this._localData.SecondsPerTrajectoryUpdate);
			if (this._sharedData.ShipController.ShipState.AvailableDeltaVForCombat_kps() < this._sharedData.MinimumDVThreshold)
			{
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			}
			CombatSquadronController squadronController = this._localData.SquadronController;
			AccelerationConstraints accelerationConstraints;
			if (((squadronController != null) ? squadronController.ManeuverConstraints : null) != null)
			{
				accelerationConstraints = this._localData.SquadronController.ManeuverConstraints;
			}
			else
			{
				accelerationConstraints = this._sharedData.ShipController.GetDVConservingAccelerationConstraints(true);
			}
			this._sharedData.ShipController._waypointNavigationController.FullSpeedAhead(accelerationConstraints);
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x04004631 RID: 17969
		private TIDateTime trajectoryValidUntilTime;
	}
}
