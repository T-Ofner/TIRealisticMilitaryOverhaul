using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001D9 RID: 473
	[UsedByNativeCode]
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class HelpURLAttribute : Attribute
	{
		// Token: 0x060014D6 RID: 5334 RVA: 0x00021C43 File Offset: 0x0001FE43
		public HelpURLAttribute(string url)
		{
			this.m_Url = url;
			this.m_DispatchingFieldName = "";
			this.m_Dispatcher = false;
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x00021C66 File Offset: 0x0001FE66
		internal HelpURLAttribute(string defaultURL, string dispatchingFieldName)
		{
			this.m_Url = defaultURL;
			this.m_DispatchingFieldName = dispatchingFieldName;
			this.m_Dispatcher = !string.IsNullOrEmpty(dispatchingFieldName);
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x00021C8D File Offset: 0x0001FE8D
		public string URL
		{
			get
			{
				return this.m_Url;
			}
		}

		// Token: 0x0400074D RID: 1869
		internal readonly string m_Url;

		// Token: 0x0400074E RID: 1870
		internal readonly bool m_Dispatcher;

		// Token: 0x0400074F RID: 1871
		internal readonly string m_DispatchingFieldName;
	}
}
