using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A11 RID: 2577
	public class InverseResultDecoratorNode : BranchNode
	{
		// Token: 0x060063B8 RID: 25528 RVA: 0x002E8EC3 File Offset: 0x002E70C3
		protected InverseResultDecoratorNode()
		{
		}

		// Token: 0x060063B9 RID: 25529 RVA: 0x002E8ECB File Offset: 0x002E70CB
		public InverseResultDecoratorNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x060063BA RID: 25530 RVA: 0x002E8ED8 File Offset: 0x002E70D8
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (this._childNodes.Length < 1)
			{
				Debug.LogError("Too many children. Decorator Nodes can only have one child");
			}
			CombatShipBehaviourTree.ConditionResponse conditionResponse = this._childNodes[0].Execute();
			switch (conditionResponse)
			{
			case CombatShipBehaviourTree.ConditionResponse.Failed:
				return CombatShipBehaviourTree.ConditionResponse.Success;
			case CombatShipBehaviourTree.ConditionResponse.Running:
				return CombatShipBehaviourTree.ConditionResponse.Running;
			case CombatShipBehaviourTree.ConditionResponse.Success:
				return CombatShipBehaviourTree.ConditionResponse.Failed;
			default:
				return conditionResponse;
			}
		}
	}
}
