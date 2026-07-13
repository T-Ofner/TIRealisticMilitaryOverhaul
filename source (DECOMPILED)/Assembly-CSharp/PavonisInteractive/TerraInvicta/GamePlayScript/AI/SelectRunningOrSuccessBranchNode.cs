using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A07 RID: 2567
	public class SelectRunningOrSuccessBranchNode : BranchNode
	{
		// Token: 0x06006398 RID: 25496 RVA: 0x002E8774 File Offset: 0x002E6974
		protected SelectRunningOrSuccessBranchNode()
		{
		}

		// Token: 0x06006399 RID: 25497 RVA: 0x002E877C File Offset: 0x002E697C
		public SelectRunningOrSuccessBranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x0600639A RID: 25498 RVA: 0x002E8788 File Offset: 0x002E6988
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			CombatShipBehaviourTree.ConditionResponse conditionResponse = CombatShipBehaviourTree.ConditionResponse.Failed;
			ITreeNode[] childNodes = this._childNodes;
			for (int i = 0; i < childNodes.Length; i++)
			{
				conditionResponse = childNodes[i].Execute();
				if (conditionResponse - CombatShipBehaviourTree.ConditionResponse.Running <= 1)
				{
					return CombatShipBehaviourTree.ConditionResponse.Success;
				}
			}
			return conditionResponse;
		}
	}
}
