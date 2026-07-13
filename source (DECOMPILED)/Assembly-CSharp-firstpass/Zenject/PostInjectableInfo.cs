using System;
using System.Collections.Generic;
using System.Reflection;

namespace Zenject
{
	// Token: 0x02000178 RID: 376
	public class PostInjectableInfo
	{
		// Token: 0x060007A4 RID: 1956 RVA: 0x00014767 File Offset: 0x00012967
		public PostInjectableInfo(MethodInfo methodInfo, List<InjectableInfo> injectableInfo)
		{
			this._methodInfo = methodInfo;
			this._injectableInfo = injectableInfo;
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0001477D File Offset: 0x0001297D
		public MethodInfo MethodInfo
		{
			get
			{
				return this._methodInfo;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x00014785 File Offset: 0x00012985
		public IEnumerable<InjectableInfo> InjectableInfo
		{
			get
			{
				return this._injectableInfo;
			}
		}

		// Token: 0x040001F5 RID: 501
		private readonly MethodInfo _methodInfo;

		// Token: 0x040001F6 RID: 502
		private readonly List<InjectableInfo> _injectableInfo;
	}
}
