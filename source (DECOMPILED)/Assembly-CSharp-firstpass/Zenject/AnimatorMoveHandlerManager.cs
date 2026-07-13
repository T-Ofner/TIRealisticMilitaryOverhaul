using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000121 RID: 289
	public class AnimatorMoveHandlerManager : MonoBehaviour
	{
		// Token: 0x06000658 RID: 1624 RVA: 0x00010E8D File Offset: 0x0000F08D
		[Inject]
		public void Construct([Inject(Source = InjectSources.Local)] List<IAnimatorMoveHandler> handlers)
		{
			this._handlers = handlers;
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00010E98 File Offset: 0x0000F098
		public void OnAnimatorMove()
		{
			foreach (IAnimatorMoveHandler animatorMoveHandler in this._handlers)
			{
				animatorMoveHandler.OnAnimatorMove();
			}
		}

		// Token: 0x04000188 RID: 392
		private List<IAnimatorMoveHandler> _handlers;
	}
}
