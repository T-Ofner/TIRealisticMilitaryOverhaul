using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A34 RID: 2612
	public class AssessShipIsPointedTowardsTargetLeafNode : LeafNode
	{
		// Token: 0x06006435 RID: 25653 RVA: 0x002ECD77 File Offset: 0x002EAF77
		protected AssessShipIsPointedTowardsTargetLeafNode()
		{
		}

		// Token: 0x06006436 RID: 25654 RVA: 0x002ECD7F File Offset: 0x002EAF7F
		public AssessShipIsPointedTowardsTargetLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006437 RID: 25655 RVA: 0x002ECD8C File Offset: 0x002EAF8C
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
			if (Vector3.Angle((combatantController.position - shipController.position).normalized, shipController.heading) < this._localData.TargetHeadingTestAngle)
			{
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}
	}
}
