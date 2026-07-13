using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A32 RID: 2610
	public class AssessShipIsClosingWithTargetAtSpeedLeafNode : AssessShipIsClosingWithTargetLeafNode
	{
		// Token: 0x0600642E RID: 25646 RVA: 0x002ECC10 File Offset: 0x002EAE10
		protected AssessShipIsClosingWithTargetAtSpeedLeafNode()
		{
		}

		// Token: 0x0600642F RID: 25647 RVA: 0x002ECC18 File Offset: 0x002EAE18
		public AssessShipIsClosingWithTargetAtSpeedLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006430 RID: 25648 RVA: 0x002ECC22 File Offset: 0x002EAE22
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			return base.Execute();
		}

		// Token: 0x06006431 RID: 25649 RVA: 0x002ECC2C File Offset: 0x002EAE2C
		protected override bool IsClosingWithTarget(CombatantController target)
		{
			float num = 0.5f;
			Vector3 vector = target.velocityVector_kps - this._sharedData.ShipController.velocityVector_kps;
			Vector3 vector2 = target.position - this._sharedData.ShipController.position;
			float num2 = vector.Dot(vector2);
			bool flag = Vector3.Angle(vector2, -vector) < this._localData.TargetHeadingTestAngle;
			return vector.sqrMagnitude >= num * num && num2 <= 0f && (num2 < 0f && flag);
		}
	}
}
