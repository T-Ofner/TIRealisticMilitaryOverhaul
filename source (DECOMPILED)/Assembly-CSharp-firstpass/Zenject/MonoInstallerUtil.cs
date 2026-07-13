using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000BC RID: 188
	public static class MonoInstallerUtil
	{
		// Token: 0x06000434 RID: 1076 RVA: 0x0000B756 File Offset: 0x00009956
		public static string GetDefaultResourcePath<TInstaller>() where TInstaller : MonoInstallerBase
		{
			return "Installers/" + typeof(TInstaller).Name();
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000B774 File Offset: 0x00009974
		public static TInstaller CreateInstaller<TInstaller>(string resourcePath, DiContainer container) where TInstaller : MonoInstallerBase
		{
			bool flag;
			GameObject gameObject = container.CreateAndParentPrefabResource(resourcePath, GameObjectCreationParameters.Default, null, out flag);
			if (flag)
			{
				gameObject.SetActive(true);
			}
			TInstaller[] componentsInChildren = gameObject.GetComponentsInChildren<TInstaller>();
			Assert.That(componentsInChildren.Length == 1, "Could not find unique MonoInstaller with type '{0}' on prefab '{1}'", typeof(TInstaller), gameObject.name);
			return componentsInChildren[0];
		}
	}
}
