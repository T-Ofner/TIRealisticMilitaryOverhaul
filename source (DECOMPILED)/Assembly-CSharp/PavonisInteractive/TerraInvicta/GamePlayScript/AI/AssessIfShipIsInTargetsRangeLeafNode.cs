using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A38 RID: 2616
	public class AssessIfShipIsInTargetsRangeLeafNode : LeafNode
	{
		// Token: 0x06006441 RID: 25665 RVA: 0x002ED07F File Offset: 0x002EB27F
		protected AssessIfShipIsInTargetsRangeLeafNode()
		{
		}

		// Token: 0x06006442 RID: 25666 RVA: 0x002ED087 File Offset: 0x002EB287
		public AssessIfShipIsInTargetsRangeLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006443 RID: 25667 RVA: 0x002ED094 File Offset: 0x002EB294
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			CombatShipController shipController = this._sharedData.ShipController;
			Vector3 vector = default(Vector3);
			float num = 0f;
			if (this._localData.TargetShip != null)
			{
				num = this._localData.TargetShip.GetShipMaxScaledCombatRange();
				vector = shipController.position - this._localData.TargetShip.position;
			}
			else if (this._localData.TargetModule != null)
			{
				num = this._localData.TargetModule.GetHabModuleEffectiveScaledCombatRange();
				vector = shipController.position - this._localData.TargetModule.position;
			}
			if (vector.sqrMagnitude > num * num)
			{
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}
	}
}
