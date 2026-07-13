using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A0E RID: 2574
	public class FleetIsAttemptingToEscapeBranchNode : BranchNode
	{
		// Token: 0x060063AE RID: 25518 RVA: 0x002E8CAC File Offset: 0x002E6EAC
		protected FleetIsAttemptingToEscapeBranchNode()
		{
		}

		// Token: 0x060063AF RID: 25519 RVA: 0x002E8CB4 File Offset: 0x002E6EB4
		public FleetIsAttemptingToEscapeBranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x060063B0 RID: 25520 RVA: 0x002E8CC0 File Offset: 0x002E6EC0
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (GameControl.spaceCombat.combatState.stances[this._sharedData.FleetController.faction] == CombatStance.Evade)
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
