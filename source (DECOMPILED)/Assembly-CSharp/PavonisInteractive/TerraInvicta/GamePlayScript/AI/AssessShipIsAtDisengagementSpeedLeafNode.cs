using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A39 RID: 2617
	public class AssessShipIsAtDisengagementSpeedLeafNode : LeafNode
	{
		// Token: 0x06006444 RID: 25668 RVA: 0x002ED14C File Offset: 0x002EB34C
		protected AssessShipIsAtDisengagementSpeedLeafNode()
		{
		}

		// Token: 0x06006445 RID: 25669 RVA: 0x002ED15F File Offset: 0x002EB35F
		public AssessShipIsAtDisengagementSpeedLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006446 RID: 25670 RVA: 0x002ED174 File Offset: 0x002EB374
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			Vector3 vector = Vector3.zero;
			Vector3 vector2 = Vector3.zero;
			if (this._sharedData.OpposingFleetController != null && !this._sharedData.OpposingFleetController.AllActiveShipsDestroyed())
			{
				vector = this._sharedData.OpposingFleetController.GetFleetVelocityVector();
				vector2 = this._sharedData.OpposingFleetController.GetCenterOfMass();
			}
			else if (this._sharedData.HabModuleControllers.Length != 0)
			{
				vector2 = this._sharedData.HabModuleControllers[0].position;
			}
			Vector3 vector3 = vector - this._sharedData.ShipController.velocityVector;
			Vector3 vector4 = vector2 - this._sharedData.ShipController.position;
			if (vector3.Dot(vector4) > 0f && vector.sqrMagnitude * this.escapeVelocityMultiplier < this._sharedData.ShipController.velocityVector.sqrMagnitude)
			{
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}

		// Token: 0x04004646 RID: 17990
		private float escapeVelocityMultiplier = 2f;
	}
}
