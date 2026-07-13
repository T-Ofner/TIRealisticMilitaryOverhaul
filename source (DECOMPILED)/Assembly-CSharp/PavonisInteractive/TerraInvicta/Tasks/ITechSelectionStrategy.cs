using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000944 RID: 2372
	public interface ITechSelectionStrategy
	{
		// Token: 0x06005A60 RID: 23136
		TITechTemplate SelectTech(TIFactionState council);
	}
}
