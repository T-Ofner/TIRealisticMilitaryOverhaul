using System;
using System.Collections.Generic;
using System.Linq;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000935 RID: 2357
	public class NotADecision : HabSchematicDecision
	{
		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06005A17 RID: 23063 RVA: 0x002A7D6A File Offset: 0x002A5F6A
		// (set) Token: 0x06005A18 RID: 23064 RVA: 0x002A7D72 File Offset: 0x002A5F72
		public TIHabModuleTemplate HabModuleTemplate { get; private set; }

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06005A19 RID: 23065 RVA: 0x002A7D7B File Offset: 0x002A5F7B
		// (set) Token: 0x06005A1A RID: 23066 RVA: 0x002A7D83 File Offset: 0x002A5F83
		public bool CheckForValidity { get; private set; }

		// Token: 0x06005A1B RID: 23067 RVA: 0x002A7D8C File Offset: 0x002A5F8C
		public NotADecision(TIHabModuleTemplate habModuleTemplate, bool checkForValidity)
		{
			this.HabModuleTemplate = habModuleTemplate;
			this.CheckForValidity = checkForValidity;
		}

		// Token: 0x06005A1C RID: 23068 RVA: 0x002A7DA4 File Offset: 0x002A5FA4
		public override IEnumerable<TIHabModuleTemplate> Decide(TIFactionState faction, TIGameState location, HabSchematicOrder order)
		{
			IEnumerable<TIHabModuleTemplate> enumerable = Enumerable.Empty<TIHabModuleTemplate>().Append(this.HabModuleTemplate);
			if (this.CheckForValidity)
			{
				enumerable = enumerable.Where<TIHabModuleTemplate>((TIHabModuleTemplate x) => HabSchematicDecision.IsValidModule(faction, location, x, order));
			}
			return enumerable;
		}
	}
}
