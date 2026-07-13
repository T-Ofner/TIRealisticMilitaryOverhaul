using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001F0 RID: 496
	[RequiredByNativeCode]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public class RuntimeInitializeOnLoadMethodAttribute : PreserveAttribute
	{
		// Token: 0x060015AC RID: 5548 RVA: 0x00022DB8 File Offset: 0x00020FB8
		public RuntimeInitializeOnLoadMethodAttribute()
		{
			this.loadType = RuntimeInitializeLoadType.AfterSceneLoad;
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x00022DCA File Offset: 0x00020FCA
		public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType loadType)
		{
			this.loadType = loadType;
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x00022DDC File Offset: 0x00020FDC
		// (set) Token: 0x060015AF RID: 5551 RVA: 0x00022DF4 File Offset: 0x00020FF4
		public RuntimeInitializeLoadType loadType
		{
			get
			{
				return this.m_LoadType;
			}
			private set
			{
				this.m_LoadType = value;
			}
		}

		// Token: 0x04000763 RID: 1891
		private RuntimeInitializeLoadType m_LoadType;
	}
}
