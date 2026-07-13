using System;
using System.Collections.Generic;
using PavonisInteractive.TerraInvicta.SpaceCombat;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A24 RID: 2596
	public class KeepNoseToThreatLeafNode : LeafNode
	{
		// Token: 0x060063FD RID: 25597 RVA: 0x002EAEF1 File Offset: 0x002E90F1
		protected KeepNoseToThreatLeafNode()
		{
		}

		// Token: 0x060063FE RID: 25598 RVA: 0x002EAEF9 File Offset: 0x002E90F9
		public KeepNoseToThreatLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
			this.trajectoryValidUntilTime = shared.CurrentTime;
		}

		// Token: 0x060063FF RID: 25599 RVA: 0x002EAF10 File Offset: 0x002E9110
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._sharedData.ShipController.ShipState.AvailableDeltaVForCombat_kps() < this._sharedData.MinimumDVThreshold)
			{
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			}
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
			if (!this._sharedData.ShipController.TryToKeepNoseTowardsThreat(allThreateningProjectiles))
			{
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			}
			this.trajectoryValidUntilTime = new TIDateTime(this._sharedData.ShipController.TimeOfNextWaypoint);
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x04004637 RID: 17975
		private TIDateTime trajectoryValidUntilTime;
	}
}
