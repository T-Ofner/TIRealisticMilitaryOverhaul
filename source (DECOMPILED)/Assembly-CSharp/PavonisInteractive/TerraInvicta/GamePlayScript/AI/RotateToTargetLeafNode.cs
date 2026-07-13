using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A25 RID: 2597
	public class RotateToTargetLeafNode : LeafNode
	{
		// Token: 0x06006400 RID: 25600 RVA: 0x002EAFC3 File Offset: 0x002E91C3
		protected RotateToTargetLeafNode()
		{
		}

		// Token: 0x06006401 RID: 25601 RVA: 0x002EAFCB File Offset: 0x002E91CB
		public RotateToTargetLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
			this.trajectoryValidUntilTime = shared.CurrentTime;
		}

		// Token: 0x06006402 RID: 25602 RVA: 0x002EAFE4 File Offset: 0x002E91E4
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
			if (this._sharedData.ShipController.ShipState.CanRotateAndRoll())
			{
				this._sharedData.ShipController._waypointNavigationController.RotateToFaceTarget();
				this.trajectoryValidUntilTime = new TIDateTime(this._sharedData.ShipController.TimeOfNextWaypoint);
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}

		// Token: 0x04004638 RID: 17976
		private TIDateTime trajectoryValidUntilTime;
	}
}
