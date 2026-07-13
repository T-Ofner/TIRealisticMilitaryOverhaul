using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A05 RID: 2565
	public class SequenceBranchNode : BranchNode
	{
		// Token: 0x06006392 RID: 25490 RVA: 0x002E86E6 File Offset: 0x002E68E6
		protected SequenceBranchNode()
		{
		}

		// Token: 0x06006393 RID: 25491 RVA: 0x002E86EE File Offset: 0x002E68EE
		public SequenceBranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x06006394 RID: 25492 RVA: 0x002E86FC File Offset: 0x002E68FC
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			ITreeNode[] childNodes = this._childNodes;
			for (int i = 0; i < childNodes.Length; i++)
			{
				if (childNodes[i].Execute() == CombatShipBehaviourTree.ConditionResponse.Failed)
				{
					return CombatShipBehaviourTree.ConditionResponse.Failed;
				}
			}
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}
	}
}
