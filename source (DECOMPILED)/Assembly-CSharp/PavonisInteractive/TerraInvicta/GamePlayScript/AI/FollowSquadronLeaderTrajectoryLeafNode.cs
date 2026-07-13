using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A21 RID: 2593
	public class FollowSquadronLeaderTrajectoryLeafNode : LeafNode
	{
		// Token: 0x060063F4 RID: 25588 RVA: 0x002EAD4E File Offset: 0x002E8F4E
		protected FollowSquadronLeaderTrajectoryLeafNode()
		{
		}

		// Token: 0x060063F5 RID: 25589 RVA: 0x002EAD56 File Offset: 0x002E8F56
		public FollowSquadronLeaderTrajectoryLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
			this.trajectoryValidUntilTime = shared.CurrentTime;
		}

		// Token: 0x060063F6 RID: 25590 RVA: 0x002EAD6C File Offset: 0x002E8F6C
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._sharedData.CurrentTime <= this.trajectoryValidUntilTime)
			{
				return CombatShipBehaviourTree.ConditionResponse.Running;
			}
			this.trajectoryValidUntilTime = new TIDateTime(this._sharedData.ShipController.TimeOfNextWaypoint);
			this._sharedData.ShipController._waypointNavigationController.FollowControllerTrajectory(this._localData.SquadronController.SquadLeader._waypointNavigationController, this._localData.SquadronController.ManeuverConstraints);
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x04004635 RID: 17973
		private TIDateTime trajectoryValidUntilTime;
	}
}
