using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A06 RID: 2566
	public class SelectBranchNode : BranchNode
	{
		// Token: 0x06006395 RID: 25493 RVA: 0x002E872B File Offset: 0x002E692B
		protected SelectBranchNode()
		{
		}

		// Token: 0x06006396 RID: 25494 RVA: 0x002E8733 File Offset: 0x002E6933
		public SelectBranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x06006397 RID: 25495 RVA: 0x002E8740 File Offset: 0x002E6940
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			CombatShipBehaviourTree.ConditionResponse conditionResponse = CombatShipBehaviourTree.ConditionResponse.Failed;
			ITreeNode[] childNodes = this._childNodes;
			for (int i = 0; i < childNodes.Length; i++)
			{
				conditionResponse = childNodes[i].Execute();
				if (conditionResponse == CombatShipBehaviourTree.ConditionResponse.Success)
				{
					return CombatShipBehaviourTree.ConditionResponse.Success;
				}
			}
			return conditionResponse;
		}
	}
}
