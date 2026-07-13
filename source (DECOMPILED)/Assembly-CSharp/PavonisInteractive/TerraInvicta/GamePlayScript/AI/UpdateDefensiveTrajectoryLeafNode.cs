using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.SpaceCombat;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A20 RID: 2592
	public class UpdateDefensiveTrajectoryLeafNode : LeafNode
	{
		// Token: 0x060063F1 RID: 25585 RVA: 0x002EAC8E File Offset: 0x002E8E8E
		protected UpdateDefensiveTrajectoryLeafNode()
		{
		}

		// Token: 0x060063F2 RID: 25586 RVA: 0x002EAC96 File Offset: 0x002E8E96
		public UpdateDefensiveTrajectoryLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
			this.trajectoryValidUntilTime = shared.CurrentTime;
		}

		// Token: 0x060063F3 RID: 25587 RVA: 0x002EACAC File Offset: 0x002E8EAC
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
			List<ProjectileController> allThreateningProjectiles = this._sharedData.ShipController.GetAllThreateningProjectiles();
			this._sharedData.ShipController.FilterForImminentImpactThreats(ref allThreateningProjectiles);
			AccelerationConstraints dvconservingAccelerationConstraints = this._sharedData.ShipController.GetDVConservingAccelerationConstraints(false);
			if (!this._sharedData.ShipController.TryAssignDefensivePosition(allThreateningProjectiles, dvconservingAccelerationConstraints))
			{
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			}
			this.trajectoryValidUntilTime = new TIDateTime(this._sharedData.ShipController.TimeOfNextWaypoint);
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x04004634 RID: 17972
		private TIDateTime trajectoryValidUntilTime;
	}
}
