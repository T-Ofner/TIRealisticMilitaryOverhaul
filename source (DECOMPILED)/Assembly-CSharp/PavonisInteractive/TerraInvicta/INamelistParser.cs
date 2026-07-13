using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006F5 RID: 1781
	public interface INamelistParser<out TKey> where TKey : INamelistKey
	{
		// Token: 0x06002A3E RID: 10814
		TKey ParseKey(string[] values);

		// Token: 0x06002A3F RID: 10815
		NamelistEntry ParseEntry(string[] values);
	}
}
