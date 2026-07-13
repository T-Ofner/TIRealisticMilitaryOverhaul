using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A13 RID: 2579
	public interface ITreeNode
	{
		// Token: 0x060063C1 RID: 25537
		CombatShipBehaviourTree.ConditionResponse Execute();

		// Token: 0x060063C2 RID: 25538
		void SetParent(ITreeNode parent);
	}
}
