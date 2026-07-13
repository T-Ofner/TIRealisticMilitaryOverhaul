using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A0D RID: 2573
	public class HasCombatBeenJoinedBranchNode : BranchNode
	{
		// Token: 0x060063AB RID: 25515 RVA: 0x002E8C2B File Offset: 0x002E6E2B
		protected HasCombatBeenJoinedBranchNode()
		{
		}

		// Token: 0x060063AC RID: 25516 RVA: 0x002E8C33 File Offset: 0x002E6E33
		public HasCombatBeenJoinedBranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x060063AD RID: 25517 RVA: 0x002E8C40 File Offset: 0x002E6E40
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._sharedData.FleetController.HasFleetFiredThisCombat || this._sharedData.OpposingFleetController.HasFleetFiredThisCombat || GameControl.spaceCombat.setup == CombatSetup.Fleet0ChaseFleet1 || GameControl.spaceCombat.setup == CombatSetup.Fleet1ChaseFleet0)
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
	}
}
