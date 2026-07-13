using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A1F RID: 2591
	public class UpdateWithdrawTrajectoryLeafNode : LeafNode
	{
		// Token: 0x060063EC RID: 25580 RVA: 0x002EA912 File Offset: 0x002E8B12
		protected UpdateWithdrawTrajectoryLeafNode()
		{
		}

		// Token: 0x060063ED RID: 25581 RVA: 0x002EA91A File Offset: 0x002E8B1A
		public UpdateWithdrawTrajectoryLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
			this.trajectoryValidUntilTime = shared.CurrentTime;
		}

		// Token: 0x060063EE RID: 25582 RVA: 0x002EA930 File Offset: 0x002E8B30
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
			this.trajectoryValidUntilTime.AddSeconds(300.0);
			float num = this._sharedData.ShipController.ShipState.AvailableDeltaVForCombat_kps();
			if (!this.TryAssignWithdrawPosition(num))
			{
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x060063EF RID: 25583 RVA: 0x002EA9BC File Offset: 0x002E8BBC
		private bool TryAssignWithdrawPosition(float remainingDeltaV)
		{
			float num = float.MaxValue;
			CombatantController combatantController = null;
			if (this._sharedData.OpposingFleetController != null)
			{
				foreach (CombatShipController combatShipController in this._sharedData.OpposingFleetController.activeShipControllers)
				{
					if (!combatShipController.isDestroyed && !combatShipController.destructionTriggered)
					{
						float sqrMagnitude = (combatShipController.position - this._sharedData.ShipController.position).sqrMagnitude;
						if (num > sqrMagnitude)
						{
							num = sqrMagnitude;
							combatantController = combatShipController;
						}
					}
				}
				foreach (CombatHabModuleController combatHabModuleController in this._sharedData.HabModuleControllers)
				{
					if (this._sharedData.FactionState != combatHabModuleController.faction && !combatHabModuleController.isDestroyed && !combatHabModuleController.destructionTriggered)
					{
						float sqrMagnitude2 = (combatHabModuleController.position - this._sharedData.ShipController.position).sqrMagnitude;
						if (sqrMagnitude2 < num)
						{
							num = sqrMagnitude2;
							combatantController = combatHabModuleController;
						}
					}
				}
			}
			if (combatantController != null && !this._sharedData.ShipController.ShipState.overheated)
			{
				float num2 = 250f;
				Vector3 vector = this._sharedData.ShipController.position - combatantController.position;
				if (vector.sqrMagnitude >= num2 * num2)
				{
					return true;
				}
				if (remainingDeltaV > this._sharedData.MinimumDVThreshold && this.TryAssignPathToPosition(this._sharedData.ShipController.position, vector * 2f, this._localData.MinimumScaledCombatRange))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060063F0 RID: 25584 RVA: 0x002EAB80 File Offset: 0x002E8D80
		private bool TryAssignPathToPosition(Vector3 startPosition, Vector3 endPosition, float scaledCombatRange)
		{
			AccelerationConstraints dvconservingAccelerationConstraints = this._sharedData.ShipController.GetDVConservingAccelerationConstraints(false);
			TIDateTime tidateTime = new TIDateTime(this._sharedData.ShipController.TimeOfNextWaypoint);
			tidateTime.AddSeconds(300.0);
			Vector3 vector = (endPosition - startPosition).normalized * scaledCombatRange;
			ProposedWaypoint proposedWaypoint = new ProposedWaypoint
			{
				Timing = tidateTime,
				Velocity = this._sharedData.ShipController.velocityVector,
				Position = endPosition - vector,
				Rotation = Quaternion.LookRotation(vector.normalized)
			};
			Vector3[] array = new Vector3[10];
			this._sharedData.PathFinder.FindPath(this._sharedData.ShipController.position, this._sharedData.ShipController.velocityVector.normalized, proposedWaypoint.Position, this._sharedData.FleetController, ref array);
			if (array.Length > 1)
			{
				this._sharedData.ShipController.ProposePath(array, proposedWaypoint, dvconservingAccelerationConstraints);
			}
			return true;
		}

		// Token: 0x04004633 RID: 17971
		private TIDateTime trajectoryValidUntilTime;
	}
}
