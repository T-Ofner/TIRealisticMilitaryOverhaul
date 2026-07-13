using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A0F RID: 2575
	public class ShipIsMovingAwayFromTargetAtSpeedBranchNode : BranchNode
	{
		// Token: 0x060063B1 RID: 25521 RVA: 0x002E8D15 File Offset: 0x002E6F15
		protected ShipIsMovingAwayFromTargetAtSpeedBranchNode()
		{
		}

		// Token: 0x060063B2 RID: 25522 RVA: 0x002E8D1D File Offset: 0x002E6F1D
		public ShipIsMovingAwayFromTargetAtSpeedBranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x060063B3 RID: 25523 RVA: 0x002E8D28 File Offset: 0x002E6F28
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
			if (this.IsMovingAwayFromTarget(combatantController))
			{
				ITreeNode[] childNodes = this._childNodes;
				for (int i = 0; i < childNodes.Length; i++)
				{
					childNodes[i].Execute();
				}
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}

		// Token: 0x060063B4 RID: 25524 RVA: 0x002E8DA4 File Offset: 0x002E6FA4
		protected virtual bool IsMovingAwayFromTarget(CombatantController target)
		{
			float num = 1f;
			Vector3 vector = target.velocityVector_kps - this._sharedData.ShipController.velocityVector_kps;
			Vector3 vector2 = target.position - this._sharedData.ShipController.position;
			float num2 = vector.Dot(vector2);
			bool flag = Vector3.Angle(vector2.normalized, this._sharedData.ShipController.velocityVector.normalized) < this._localData.TargetHeadingTestAngle;
			if (this._sharedData.ShipController.velocityVector_kps.sqrMagnitude < num * num)
			{
				return false;
			}
			if (num2 > 0f)
			{
				return true;
			}
			bool flag2 = num2 < 0f && flag;
			return false;
		}
	}
}
