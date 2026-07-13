using System;
using System.Diagnostics;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000BD RID: 189
	[DebuggerStepThrough]
	public class MonoInstallerBase : MonoBehaviour, IInstaller
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x0000B7C7 File Offset: 0x000099C7
		protected DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000B7CF File Offset: 0x000099CF
		public virtual bool IsEnabled
		{
			get
			{
				return base.enabled;
			}
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x0000B7D7 File Offset: 0x000099D7
		public virtual void Start()
		{
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x0000B7D9 File Offset: 0x000099D9
		public virtual void InstallBindings()
		{
			throw new NotImplementedException();
		}

		// Token: 0x040000B4 RID: 180
		[Inject]
		private DiContainer _container;
	}
}
