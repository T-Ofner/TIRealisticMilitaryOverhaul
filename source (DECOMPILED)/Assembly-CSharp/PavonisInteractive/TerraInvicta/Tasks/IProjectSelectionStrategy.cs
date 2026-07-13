using System;

namespace PavonisInteractive.TerraInvicta.Tasks
{
	// Token: 0x02000943 RID: 2371
	public interface IProjectSelectionStrategy
	{
		// Token: 0x06005A5F RID: 23135
		TIProjectTemplate SelectProject(TIFactionState faction, int slot = -1);
	}
}
