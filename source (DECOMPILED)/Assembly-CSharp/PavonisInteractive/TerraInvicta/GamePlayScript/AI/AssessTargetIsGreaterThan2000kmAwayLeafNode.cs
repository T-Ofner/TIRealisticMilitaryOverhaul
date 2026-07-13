using System;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A37 RID: 2615
	public class AssessTargetIsGreaterThan2000kmAwayLeafNode : LeafNode
	{
		// Token: 0x0600643E RID: 25662 RVA: 0x002ECFD0 File Offset: 0x002EB1D0
		protected AssessTargetIsGreaterThan2000kmAwayLeafNode()
		{
		}

		// Token: 0x0600643F RID: 25663 RVA: 0x002ECFD8 File Offset: 0x002EB1D8
		public AssessTargetIsGreaterThan2000kmAwayLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006440 RID: 25664 RVA: 0x002ECFE4 File Offset: 0x002EB1E4
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			float num = SpaceCombatManager.km_to_scale(2000f);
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
			if (vector.sqrMagnitude < num * num)
			{
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}
	}
}
