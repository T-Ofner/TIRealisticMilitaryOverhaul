using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A3B RID: 2619
	public class StructureTestRootNode : RootNode
	{
		// Token: 0x0600644A RID: 25674 RVA: 0x002ED26D File Offset: 0x002EB46D
		protected StructureTestRootNode()
		{
		}

		// Token: 0x0600644B RID: 25675 RVA: 0x002ED275 File Offset: 0x002EB475
		public StructureTestRootNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x0600644C RID: 25676 RVA: 0x002ED280 File Offset: 0x002EB480
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if (!this._sharedData.ShipController.isDestroyed && !this._sharedData.ShipController.destructionTriggered && this._sharedData.ShipController.ShipState.combatAIControl)
			{
				for (int i = 0; i < this._childNodes.Length; i++)
				{
					if (this._childNodes[i].Execute() == CombatShipBehaviourTree.ConditionResponse.Failed)
					{
						return CombatShipBehaviourTree.ConditionResponse.Failed;
					}
				}
				return CombatShipBehaviourTree.ConditionResponse.Success;
			}
			return CombatShipBehaviourTree.ConditionResponse.Failed;
		}
	}
}
