using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A0A RID: 2570
	public class ShipDoesNotHaveSquadron_OR_ShipIsSquadronLeader_BranchNode : BranchNode
	{
		// Token: 0x060063A2 RID: 25506 RVA: 0x002E8ADC File Offset: 0x002E6CDC
		protected ShipDoesNotHaveSquadron_OR_ShipIsSquadronLeader_BranchNode()
		{
		}

		// Token: 0x060063A3 RID: 25507 RVA: 0x002E8AE4 File Offset: 0x002E6CE4
		public ShipDoesNotHaveSquadron_OR_ShipIsSquadronLeader_BranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x060063A4 RID: 25508 RVA: 0x002E8AF0 File Offset: 0x002E6CF0
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._localData.SquadronController == null || (this._localData.SquadronController != null && this._localData.SquadronController.SquadLeader == this._sharedData.ShipController))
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
