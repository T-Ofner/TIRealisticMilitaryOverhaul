using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A26 RID: 2598
	public class RotateAwayFromEnemyCenterOfMassLeafNode : LeafNode
	{
		// Token: 0x06006403 RID: 25603 RVA: 0x002EB07A File Offset: 0x002E927A
		protected RotateAwayFromEnemyCenterOfMassLeafNode()
		{
		}

		// Token: 0x06006404 RID: 25604 RVA: 0x002EB082 File Offset: 0x002E9282
		public RotateAwayFromEnemyCenterOfMassLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006405 RID: 25605 RVA: 0x002EB08C File Offset: 0x002E928C
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._sharedData.ShipController.ShipState.AvailableDeltaVForCombat_kps() < this._sharedData.MinimumDVThreshold || !this._sharedData.ShipController.ShipState.CanRotateAndRoll())
			{
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			Vector3 vector = default(Vector3);
			if (this._sharedData.OpposingFleetController != null && !this._sharedData.OpposingFleetController.AllActiveShipsDestroyed())
			{
				vector = this._sharedData.OpposingFleetController.GetCenterOfMass();
			}
			else if (this._sharedData.HabModuleControllers.Length != 0)
			{
				foreach (CombatHabModuleController combatHabModuleController in this._sharedData.HabModuleControllers)
				{
					vector += combatHabModuleController.position;
				}
				vector /= (float)this._sharedData.HabModuleControllers.Length;
			}
			CombatShipController shipController = this._sharedData.ShipController;
			Vector3 vector2 = vector - shipController.position;
			this._sharedData.ShipController._waypointNavigationController.ProposeRotation(Quaternion.LookRotation(-vector2));
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}
	}
}
