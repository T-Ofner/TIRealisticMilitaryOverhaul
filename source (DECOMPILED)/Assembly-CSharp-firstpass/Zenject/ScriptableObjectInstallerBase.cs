using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000C5 RID: 197
	public class ScriptableObjectInstallerBase : ScriptableObject, IInstaller
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000B9DB File Offset: 0x00009BDB
		protected DiContainer Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x0000B9E3 File Offset: 0x00009BE3
		bool IInstaller.IsEnabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0000B9E6 File Offset: 0x00009BE6
		public virtual void InstallBindings()
		{
			throw new NotImplementedException();
		}

		// Token: 0x040000B5 RID: 181
		[Inject]
		private DiContainer _container;
	}
}
