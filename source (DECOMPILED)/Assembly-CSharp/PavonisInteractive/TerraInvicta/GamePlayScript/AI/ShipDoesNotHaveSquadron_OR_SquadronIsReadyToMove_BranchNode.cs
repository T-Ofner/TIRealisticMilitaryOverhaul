using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A0B RID: 2571
	public class ShipDoesNotHaveSquadron_OR_SquadronIsReadyToMove_BranchNode : BranchNode
	{
		// Token: 0x060063A5 RID: 25509 RVA: 0x002E8B5A File Offset: 0x002E6D5A
		protected ShipDoesNotHaveSquadron_OR_SquadronIsReadyToMove_BranchNode()
		{
		}

		// Token: 0x060063A6 RID: 25510 RVA: 0x002E8B62 File Offset: 0x002E6D62
		public ShipDoesNotHaveSquadron_OR_SquadronIsReadyToMove_BranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x060063A7 RID: 25511 RVA: 0x002E8B70 File Offset: 0x002E6D70
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._localData.SquadronController == null || (this._localData.SquadronController != null && this._localData.SquadronController.SquadronReadyToManeuver))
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
