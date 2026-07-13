using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007EA RID: 2026
	public static class ArrayExtensions
	{
		// Token: 0x0600497C RID: 18812 RVA: 0x001ECA5B File Offset: 0x001EAC5B
		public static bool IsNullOrEmpty(this Array array)
		{
			return array == null || array.Length == 0;
		}

		// Token: 0x0600497D RID: 18813 RVA: 0x001ECA6B File Offset: 0x001EAC6B
		public static bool IsNotNullOrEmpty(this Array array)
		{
			return array != null && array.Length > 0;
		}
	}
}
