using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A10 RID: 2576
	public class ShipManeuverabilityIsSignificantlyDimishedBranchNode : BranchNode
	{
		// Token: 0x060063B5 RID: 25525 RVA: 0x002E8E5E File Offset: 0x002E705E
		protected ShipManeuverabilityIsSignificantlyDimishedBranchNode()
		{
		}

		// Token: 0x060063B6 RID: 25526 RVA: 0x002E8E66 File Offset: 0x002E7066
		public ShipManeuverabilityIsSignificantlyDimishedBranchNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local, params ITreeNode[] children)
			: base(shared, local, children)
		{
		}

		// Token: 0x060063B7 RID: 25527 RVA: 0x002E8E74 File Offset: 0x002E7074
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			if ((double)this._sharedData.ShipController.ShipState.ManeuverEffectivenessRatio < 0.5)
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
