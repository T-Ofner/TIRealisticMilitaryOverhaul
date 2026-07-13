using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A2F RID: 2607
	public class AssessShipCanMoveLeafNode : LeafNode
	{
		// Token: 0x06006422 RID: 25634 RVA: 0x002EC8FC File Offset: 0x002EAAFC
		protected AssessShipCanMoveLeafNode()
		{
		}

		// Token: 0x06006423 RID: 25635 RVA: 0x002EC933 File Offset: 0x002EAB33
		public AssessShipCanMoveLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006424 RID: 25636 RVA: 0x002EC96C File Offset: 0x002EAB6C
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._sharedData.ShipController.ShipState.ThrustEffectivenessRatio <= 0f || this._sharedData.ShipController.InCollisionAvoidanceManeuver)
			{
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x04004645 RID: 17989
		private IShipCommand disengageCommand = ShipCommandsManager.shipCommands.Find((IShipCommand x) => x is DisengageCommand);
	}
}
