using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A15 RID: 2581
	public class BranchNode : RootNode
	{
		// Token: 0x060063C7 RID: 25543 RVA: 0x002E9026 File Offset: 0x002E7226
		protected BranchNode()
		{
		}

		// Token: 0x060063C8 RID: 25544 RVA: 0x002E902E File Offset: 0x002E722E
		public BranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
			this._parentNode = null;
		}

		// Token: 0x04004629 RID: 17961
		protected ITreeNode _parentNode;
	}
}
