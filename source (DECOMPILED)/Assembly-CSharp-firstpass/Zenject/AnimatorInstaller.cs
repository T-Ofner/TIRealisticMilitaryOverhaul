using System;
using UnityEngine;

namespace Zenject
{
	// Token: 0x02000120 RID: 288
	public class AnimatorInstaller : Installer<Animator, AnimatorInstaller>
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x00010E44 File Offset: 0x0000F044
		public AnimatorInstaller(Animator animator)
		{
			this._animator = animator;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00010E53 File Offset: 0x0000F053
		public override void InstallBindings()
		{
			base.Container.Bind<AnimatorIkHandlerManager>().FromNewComponentOn(this._animator.gameObject);
			base.Container.Bind<AnimatorIkHandlerManager>().FromNewComponentOn(this._animator.gameObject);
		}

		// Token: 0x04000187 RID: 391
		private readonly Animator _animator;
	}
}
