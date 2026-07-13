using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000623 RID: 1571
	public class ObjectiveComplete : GameEvent
	{
		// Token: 0x0600281B RID: 10267 RVA: 0x000D91AF File Offset: 0x000D73AF
		public ObjectiveComplete(TIObjectiveTemplate template, TIFactionState faction)
		{
			this.template = template;
			this.faction = faction;
		}

		// Token: 0x04001DF2 RID: 7666
		public TIObjectiveTemplate template;

		// Token: 0x04001DF3 RID: 7667
		public TIFactionState faction;
	}
}
