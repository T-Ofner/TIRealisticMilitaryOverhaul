using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A35 RID: 2613
	public class AssessShipIsPointedTowardsEnemyFleetCenterOfMassLeafNode : LeafNode
	{
		// Token: 0x06006438 RID: 25656 RVA: 0x002ECE1D File Offset: 0x002EB01D
		protected AssessShipIsPointedTowardsEnemyFleetCenterOfMassLeafNode()
		{
		}

		// Token: 0x06006439 RID: 25657 RVA: 0x002ECE25 File Offset: 0x002EB025
		public AssessShipIsPointedTowardsEnemyFleetCenterOfMassLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x0600643A RID: 25658 RVA: 0x002ECE30 File Offset: 0x002EB030
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			Vector3 vector = default(Vector3);
			if (this._sharedData.OpposingFleetController == null && this._sharedData.HabModuleControllers.Length != 0)
			{
				foreach (CombatHabModuleController combatHabModuleController in this._sharedData.HabModuleControllers)
				{
					vector += combatHabModuleController.position;
				}
				vector /= (float)this._sharedData.HabModuleControllers.Length;
			}
			else
			{
				if (this._sharedData.OpposingFleetController != null && this._sharedData.OpposingFleetController.AllActiveShipsDestroyed())
				{
					return CombatShipBehaviourTree.ConditionResponse.Success;
				}
				vector = this._sharedData.OpposingFleetController.GetCenterOfMass();
			}
			CombatShipController shipController = this._sharedData.ShipController;
			if (Vector3.Angle((vector - shipController.position).normalized, shipController.heading) < this._localData.TargetHeadingTestAngle)
			{
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}
	}
}
