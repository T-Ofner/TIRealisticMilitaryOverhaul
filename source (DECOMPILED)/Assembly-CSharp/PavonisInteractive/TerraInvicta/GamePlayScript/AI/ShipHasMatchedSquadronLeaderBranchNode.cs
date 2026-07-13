using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A0C RID: 2572
	public class ShipHasMatchedSquadronLeaderBranchNode : BranchNode
	{
		// Token: 0x060063A8 RID: 25512 RVA: 0x002E8BCA File Offset: 0x002E6DCA
		protected ShipHasMatchedSquadronLeaderBranchNode()
		{
		}

		// Token: 0x060063A9 RID: 25513 RVA: 0x002E8BD2 File Offset: 0x002E6DD2
		public ShipHasMatchedSquadronLeaderBranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x060063AA RID: 25514 RVA: 0x002E8BE0 File Offset: 0x002E6DE0
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._localData.SquadronController.ShipIsTrajectoryMatched(this._sharedData.ShipController))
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
