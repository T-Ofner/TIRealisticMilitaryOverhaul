using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001CB RID: 459
	[RequiredByNativeCode]
	[StructLayout(LayoutKind.Sequential)]
	public class ResourceRequest : AsyncOperation
	{
		// Token: 0x06001485 RID: 5253 RVA: 0x00021460 File Offset: 0x0001F660
		protected virtual Object GetResult()
		{
			return Resources.Load(this.m_Path, this.m_Type);
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x00021484 File Offset: 0x0001F684
		public Object asset
		{
			get
			{
				return this.GetResult();
			}
		}

		// Token: 0x0400073C RID: 1852
		internal string m_Path;

		// Token: 0x0400073D RID: 1853
		internal Type m_Type;
	}
}
