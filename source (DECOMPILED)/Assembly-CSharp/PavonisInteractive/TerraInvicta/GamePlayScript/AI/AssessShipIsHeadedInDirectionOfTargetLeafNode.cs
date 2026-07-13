using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A33 RID: 2611
	public class AssessShipIsHeadedInDirectionOfTargetLeafNode : LeafNode
	{
		// Token: 0x06006432 RID: 25650 RVA: 0x002ECCC2 File Offset: 0x002EAEC2
		protected AssessShipIsHeadedInDirectionOfTargetLeafNode()
		{
		}

		// Token: 0x06006433 RID: 25651 RVA: 0x002ECCCA File Offset: 0x002EAECA
		public AssessShipIsHeadedInDirectionOfTargetLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006434 RID: 25652 RVA: 0x002ECCD4 File Offset: 0x002EAED4
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			CombatShipController shipController = this._sharedData.ShipController;
			CombatantController combatantController;
			if (this._localData.TargetShip)
			{
				combatantController = this._localData.TargetShip;
			}
			else
			{
				if (!this._localData.TargetModule)
				{
					return CombatShipBehaviourTree.ConditionResponse.Failed;
				}
				combatantController = this._localData.TargetModule;
			}
			if (Vector3.Angle((combatantController.position - shipController.position).normalized, this._sharedData.ShipController.velocityVector.normalized) < this._localData.TargetHeadingTestAngle)
			{
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}
	}
}
