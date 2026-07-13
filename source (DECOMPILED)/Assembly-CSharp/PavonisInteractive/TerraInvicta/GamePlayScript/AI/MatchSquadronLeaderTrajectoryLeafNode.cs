using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A22 RID: 2594
	public class MatchSquadronLeaderTrajectoryLeafNode : LeafNode
	{
		// Token: 0x060063F7 RID: 25591 RVA: 0x002EADE9 File Offset: 0x002E8FE9
		protected MatchSquadronLeaderTrajectoryLeafNode()
		{
		}

		// Token: 0x060063F8 RID: 25592 RVA: 0x002EADF1 File Offset: 0x002E8FF1
		public MatchSquadronLeaderTrajectoryLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
			this.trajectoryValidUntilTime = shared.CurrentTime;
		}

		// Token: 0x060063F9 RID: 25593 RVA: 0x002EAE08 File Offset: 0x002E9008
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._sharedData.CurrentTime <= this.trajectoryValidUntilTime)
			{
				return CombatShipBehaviourTree.ConditionResponse.Running;
			}
			this.trajectoryValidUntilTime = new TIDateTime(this._sharedData.ShipController.TimeOfNextWaypoint);
			bool flag;
			this._sharedData.ShipController._waypointNavigationController.MatchRelativeTrajectory(this._localData.SquadronController.SquadLeader._waypointNavigationController, this._localData.SquadronController.ManeuverConstraints, out flag);
			this._localData.SquadronController.UpdateTrajectoryMatchedShips(this._sharedData.ShipController, flag);
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x04004636 RID: 17974
		private TIDateTime trajectoryValidUntilTime;
	}
}
