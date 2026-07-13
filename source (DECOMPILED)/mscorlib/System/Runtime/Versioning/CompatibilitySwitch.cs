using System;

namespace System.Runtime.Versioning
{
	// Token: 0x020006C8 RID: 1736
	public static class CompatibilitySwitch
	{
		// Token: 0x06004995 RID: 18837 RVA: 0x00015ED5 File Offset: 0x000140D5
		public static bool IsEnabled(string compatibilitySwitchName)
		{
			return false;
		}

		// Token: 0x06004996 RID: 18838 RVA: 0x0000A42E File Offset: 0x0000862E
		public static string GetValue(string compatibilitySwitchName)
		{
			return null;
		}

		// Token: 0x06004997 RID: 18839 RVA: 0x0000A42E File Offset: 0x0000862E
		internal static string GetValueInternal(string compatibilitySwitchName)
		{
			return null;
		}
	}
}
