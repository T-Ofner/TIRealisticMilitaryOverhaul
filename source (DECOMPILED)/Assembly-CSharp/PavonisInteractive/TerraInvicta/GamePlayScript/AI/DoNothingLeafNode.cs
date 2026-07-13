using System;

namespace PavonisInteractive.TerraInvicta.GamePlayScript.AI
{
	// Token: 0x02000A3A RID: 2618
	public class DoNothingLeafNode : LeafNode
	{
		// Token: 0x06006447 RID: 25671 RVA: 0x002ED258 File Offset: 0x002EB458
		protected DoNothingLeafNode()
		{
		}

		// Token: 0x06006448 RID: 25672 RVA: 0x002ED260 File Offset: 0x002EB460
		public DoNothingLeafNode(CombatShipBehaviourTree.SharedBehaviourData shared, CombatShipBehaviourTree.LocalBehaviourData local)
			: base(shared, local)
		{
		}

		// Token: 0x06006449 RID: 25673 RVA: 0x002ED26A File Offset: 0x002EB46A
		public override CombatShipBehaviourTree.ConditionResponse Execute()
		{
			return CombatShipBehaviourTree.ConditionResponse.Success;
		}
	}
}
