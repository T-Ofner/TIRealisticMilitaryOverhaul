using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A14 RID: 2580
	public class RootNode : ITreeNode
	{
		// Token: 0x060063C3 RID: 25539 RVA: 0x002E8FCF File Offset: 0x002E71CF
		protected RootNode()
		{
		}

		// Token: 0x060063C4 RID: 25540 RVA: 0x002E8FD8 File Offset: 0x002E71D8
		public RootNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
		{
			this._sharedData = shared;
			this._localData = local;
			this._childNodes = children;
			for (int i = 0; i < this._childNodes.Length; i++)
			{
				this._childNodes[i].SetParent(this);
			}
		}

		// Token: 0x060063C5 RID: 25541 RVA: 0x002E9021 File Offset: 0x002E7221
		public virtual void SetParent(ITreeNode parent)
		{
		}

		// Token: 0x060063C6 RID: 25542 RVA: 0x002E9023 File Offset: 0x002E7223
		public virtual CombatShipBehaviourTree.ConditionResponse Execute()
		{
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}

		// Token: 0x04004626 RID: 17958
		protected ITreeNode[] _childNodes;

		// Token: 0x04004627 RID: 17959
		protected CombatShipBehaviourTree.SharedBehaviourData _sharedData;

		// Token: 0x04004628 RID: 17960
		protected CombatShipBehaviourTree.LocalBehaviourData _localData;
	}
}
