using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A31 RID: 2609
	public class AssessShipIsClosingWithTargetLeafNode : LeafNode
	{
		// Token: 0x0600642A RID: 25642 RVA: 0x002ECB21 File Offset: 0x002EAD21
		protected AssessShipIsClosingWithTargetLeafNode()
		{
		}

		// Token: 0x0600642B RID: 25643 RVA: 0x002ECB29 File Offset: 0x002EAD29
		public AssessShipIsClosingWithTargetLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x0600642C RID: 25644 RVA: 0x002ECB34 File Offset: 0x002EAD34
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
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
			if (this.IsClosingWithTarget(combatantController))
			{
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}

		// Token: 0x0600642D RID: 25645 RVA: 0x002ECB90 File Offset: 0x002EAD90
		protected virtual bool IsClosingWithTarget(CombatantController target)
		{
			Vector3 vector = target.velocityVector_kps - this._sharedData.ShipController.velocityVector_kps;
			Vector3 vector2 = target.position - this._sharedData.ShipController.position;
			float num = vector.Dot(vector2);
			bool flag = Vector3.Angle(vector2, -vector) < this._localData.TargetHeadingTestAngle;
			return num <= 0f && (num < 0f && flag);
		}
	}
}
