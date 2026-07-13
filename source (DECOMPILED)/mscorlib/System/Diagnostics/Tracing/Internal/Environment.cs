using System;
using System.Resources;
using Microsoft.Reflection;

namespace System.Diagnostics.Tracing.Internal
{
	// Token: 0x02000B1E RID: 2846
	internal static class Environment
	{
		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x060065F3 RID: 26099 RVA: 0x000C651F File Offset: 0x000C471F
		public static int TickCount
		{
			get
			{
				return Environment.TickCount;
			}
		}

		// Token: 0x060065F4 RID: 26100 RVA: 0x0014FFC8 File Offset: 0x0014E1C8
		public static string GetResourceString(string key, params object[] args)
		{
			string @string = Environment.rm.GetString(key);
			if (@string != null)
			{
				return string.Format(@string, args);
			}
			string text = string.Empty;
			foreach (object obj in args)
			{
				if (text != string.Empty)
				{
					text += ", ";
				}
				text += obj.ToString();
			}
			return key + " (" + text + ")";
		}

		// Token: 0x060065F5 RID: 26101 RVA: 0x0015003F File Offset: 0x0014E23F
		public static string GetRuntimeResourceString(string key, params object[] args)
		{
			return Environment.GetResourceString(key, args);
		}

		// Token: 0x04003301 RID: 13057
		public static readonly string NewLine = Environment.NewLine;

		// Token: 0x04003302 RID: 13058
		private static ResourceManager rm = new ResourceManager("Microsoft.Diagnostics.Tracing.Messages", typeof(Environment).Assembly());
	}
}
