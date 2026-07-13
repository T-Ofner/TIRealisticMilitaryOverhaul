using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007ED RID: 2029
	public static class IntExtensions
	{
		// Token: 0x06004984 RID: 18820 RVA: 0x001ECB9E File Offset: 0x001EAD9E
		public static int EuclidianModulo(int i, int i_max)
		{
			return (i % i_max + i_max) % i_max;
		}
	}
}
