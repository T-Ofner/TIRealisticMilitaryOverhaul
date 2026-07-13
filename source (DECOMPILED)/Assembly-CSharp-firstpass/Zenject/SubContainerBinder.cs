using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x0200005F RID: 95
	public class SubContainerBinder
	{
		// Token: 0x06000293 RID: 659 RVA: 0x000070A8 File Offset: 0x000052A8
		public SubContainerBinder(BindInfo bindInfo, BindFinalizerWrapper finalizerWrapper, object subIdentifier)
		{
			this._bindInfo = bindInfo;
			this._finalizerWrapper = finalizerWrapper;
			this._subIdentifier = subIdentifier;
			finalizerWrapper.SubFinalizer = null;
		}

		// Token: 0x17000037 RID: 55
		// (set) Token: 0x06000294 RID: 660 RVA: 0x000070CC File Offset: 0x000052CC
		protected IBindingFinalizer SubFinalizer
		{
			set
			{
				this._finalizerWrapper.SubFinalizer = value;
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x000070DA File Offset: 0x000052DA
		public ScopeConditionCopyNonLazyBinder ByInstaller<TInstaller>() where TInstaller : InstallerBase
		{
			return this.ByInstaller(typeof(TInstaller));
		}

		// Token: 0x06000296 RID: 662 RVA: 0x000070EC File Offset: 0x000052EC
		public ScopeConditionCopyNonLazyBinder ByInstaller(Type installerType)
		{
			Assert.That(installerType.DerivesFrom<InstallerBase>(), "Invalid installer type given during bind command.  Expected type '{0}' to derive from 'Installer<>'", installerType);
			this.SubFinalizer = new SubContainerInstallerBindingFinalizer(this._bindInfo, installerType, this._subIdentifier);
			return new ScopeConditionCopyNonLazyBinder(this._bindInfo);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00007122 File Offset: 0x00005322
		public ScopeConditionCopyNonLazyBinder ByMethod(Action<DiContainer> installerMethod)
		{
			this.SubFinalizer = new SubContainerMethodBindingFinalizer(this._bindInfo, installerMethod, this._subIdentifier);
			return new ScopeConditionCopyNonLazyBinder(this._bindInfo);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00007148 File Offset: 0x00005348
		public NameTransformScopeConditionCopyNonLazyBinder ByNewPrefab(global::UnityEngine.Object prefab)
		{
			BindingUtil.AssertIsValidPrefab(prefab);
			GameObjectCreationParameters gameObjectCreationParameters = new GameObjectCreationParameters();
			this.SubFinalizer = new SubContainerPrefabBindingFinalizer(this._bindInfo, gameObjectCreationParameters, prefab, this._subIdentifier);
			return new NameTransformScopeConditionCopyNonLazyBinder(this._bindInfo, gameObjectCreationParameters);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00007188 File Offset: 0x00005388
		public NameTransformScopeConditionCopyNonLazyBinder ByNewPrefabResource(string resourcePath)
		{
			BindingUtil.AssertIsValidResourcePath(resourcePath);
			GameObjectCreationParameters gameObjectCreationParameters = new GameObjectCreationParameters();
			this.SubFinalizer = new SubContainerPrefabResourceBindingFinalizer(this._bindInfo, gameObjectCreationParameters, resourcePath, this._subIdentifier);
			return new NameTransformScopeConditionCopyNonLazyBinder(this._bindInfo, gameObjectCreationParameters);
		}

		// Token: 0x0400004C RID: 76
		private readonly BindInfo _bindInfo;

		// Token: 0x0400004D RID: 77
		private readonly BindFinalizerWrapper _finalizerWrapper;

		// Token: 0x0400004E RID: 78
		private readonly object _subIdentifier;
	}
}
