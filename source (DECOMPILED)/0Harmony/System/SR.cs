using System;
using System.Resources;
using System.Runtime.CompilerServices;
using FxResources.System.ValueTuple;

namespace System
{
	// Token: 0x020008E5 RID: 2277
	internal static class SR
	{
		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06002F15 RID: 12053 RVA: 0x000A2960 File Offset: 0x000A0B60
		private static ResourceManager ResourceManager
		{
			get
			{
				ResourceManager resourceManager;
				if ((resourceManager = global::System.SR.s_resourceManager) == null)
				{
					resourceManager = (global::System.SR.s_resourceManager = new ResourceManager(global::System.SR.ResourceType));
				}
				return resourceManager;
			}
		}

		// Token: 0x06002F16 RID: 12054 RVA: 0x0001908C File Offset: 0x0001728C
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool UsingResourceKeys()
		{
			return false;
		}

		// Token: 0x06002F17 RID: 12055 RVA: 0x000A297C File Offset: 0x000A0B7C
		internal static string GetResourceString(string resourceKey, string defaultString)
		{
			string text = null;
			try
			{
				text = global::System.SR.ResourceManager.GetString(resourceKey);
			}
			catch (MissingManifestResourceException)
			{
			}
			if (defaultString != null && resourceKey.Equals(text, StringComparison.Ordinal))
			{
				return defaultString;
			}
			return text;
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x000A29BC File Offset: 0x000A0BBC
		internal static string Format(string resourceFormat, params object[] args)
		{
			if (args == null)
			{
				return resourceFormat;
			}
			if (global::System.SR.UsingResourceKeys())
			{
				return resourceFormat + string.Join(", ", args);
			}
			return string.Format(resourceFormat, args);
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x000A29E3 File Offset: 0x000A0BE3
		internal static string Format(string resourceFormat, object p1)
		{
			if (global::System.SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[] { resourceFormat, p1 });
			}
			return string.Format(resourceFormat, p1);
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x000A2A0C File Offset: 0x000A0C0C
		internal static string Format(string resourceFormat, object p1, object p2)
		{
			if (global::System.SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[] { resourceFormat, p1, p2 });
			}
			return string.Format(resourceFormat, p1, p2);
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x000A2A3A File Offset: 0x000A0C3A
		internal static string Format(string resourceFormat, object p1, object p2, object p3)
		{
			if (global::System.SR.UsingResourceKeys())
			{
				return string.Join(", ", new object[] { resourceFormat, p1, p2, p3 });
			}
			return string.Format(resourceFormat, p1, p2, p3);
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06002F1C RID: 12060 RVA: 0x000A2A6D File Offset: 0x000A0C6D
		internal static Type ResourceType { get; } = typeof(FxResources.System.ValueTuple.SR);

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06002F1D RID: 12061 RVA: 0x000A2A74 File Offset: 0x000A0C74
		internal static string ArgumentException_ValueTupleIncorrectType
		{
			get
			{
				return global::System.SR.GetResourceString("ArgumentException_ValueTupleIncorrectType", null);
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002F1E RID: 12062 RVA: 0x000A2A81 File Offset: 0x000A0C81
		internal static string ArgumentException_ValueTupleLastArgumentNotAValueTuple
		{
			get
			{
				return global::System.SR.GetResourceString("ArgumentException_ValueTupleLastArgumentNotAValueTuple", null);
			}
		}

		// Token: 0x04003B3F RID: 15167
		private static ResourceManager s_resourceManager;
	}
}
