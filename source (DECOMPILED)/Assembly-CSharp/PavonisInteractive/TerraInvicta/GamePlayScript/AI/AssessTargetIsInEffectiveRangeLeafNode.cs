using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A36 RID: 2614
	public class AssessTargetIsInEffectiveRangeLeafNode : LeafNode
	{
		// Token: 0x0600643B RID: 25659 RVA: 0x002ECF18 File Offset: 0x002EB118
		protected AssessTargetIsInEffectiveRangeLeafNode()
		{
		}

		// Token: 0x0600643C RID: 25660 RVA: 0x002ECF20 File Offset: 0x002EB120
		public AssessTargetIsInEffectiveRangeLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x0600643D RID: 25661 RVA: 0x002ECF2C File Offset: 0x002EB12C
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			CombatShipController shipController = this._sharedData.ShipController;
			Vector3 vector = default(Vector3);
			if (this._localData.TargetShip != null)
			{
				vector = shipController.position - this._localData.TargetShip.position;
			}
			else if (this._localData.TargetModule != null)
			{
				vector = shipController.position - this._localData.TargetModule.position;
			}
			if (vector.sqrMagnitude > this._localData.MinimumScaledCombatRange * this._localData.MinimumScaledCombatRange)
			{
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}
	}
}
