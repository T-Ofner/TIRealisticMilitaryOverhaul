using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A16 RID: 2582
	public class LeafNode : ITreeNode
	{
		// Token: 0x060063C9 RID: 25545 RVA: 0x002E9040 File Offset: 0x002E7240
		protected LeafNode()
		{
		}

		// Token: 0x060063CA RID: 25546 RVA: 0x002E9048 File Offset: 0x002E7248
		public LeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
		{
			this._sharedData = shared;
			this._localData = local;
			this._parentNode = null;
		}

		// Token: 0x060063CB RID: 25547 RVA: 0x002E9065 File Offset: 0x002E7265
		public virtual void SetParent(ITreeNode parent)
		{
			this._parentNode = parent;
		}

		// Token: 0x060063CC RID: 25548 RVA: 0x002E906E File Offset: 0x002E726E
		public virtual CombatShipBehaviourTree.ConditionResponse Execute()
		{
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x0400462A RID: 17962
		protected ITreeNode _parentNode;

		// Token: 0x0400462B RID: 17963
		protected CombatShipBehaviourTree.SharedBehaviourData _sharedData;

		// Token: 0x0400462C RID: 17964
		protected CombatShipBehaviourTree.LocalBehaviourData _localData;
	}
}
