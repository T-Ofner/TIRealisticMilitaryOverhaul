using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200011F RID: 287
	public class AnimatorIkHandlerManager : MonoBehaviour
	{
		// Token: 0x06000653 RID: 1619 RVA: 0x00010DE1 File Offset: 0x0000EFE1
		[Inject]
		public void Construct([Inject(Source = InjectSources.Local)] List<IAnimatorIkHandler> handlers)
		{
			this._handlers = handlers;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00010DEC File Offset: 0x0000EFEC
		public void OnAnimatorIk()
		{
			foreach (IAnimatorIkHandler animatorIkHandler in this._handlers)
			{
				animatorIkHandler.OnAnimatorIk();
			}
		}

		// Token: 0x04000186 RID: 390
		private List<IAnimatorIkHandler> _handlers;
	}
}
