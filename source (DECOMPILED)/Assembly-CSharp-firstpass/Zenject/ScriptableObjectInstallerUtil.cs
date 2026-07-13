using System;
using ModestTree;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000C4 RID: 196
	public static class ScriptableObjectInstallerUtil
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x0000B96C File Offset: 0x00009B6C
		public static string GetDefaultResourcePath<TInstaller>() where TInstaller : ScriptableObjectInstallerBase
		{
			return "Installers/" + typeof(TInstaller).Name();
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0000B988 File Offset: 0x00009B88
		public static TInstaller CreateInstaller<TInstaller>(string resourcePath, DiContainer container) where TInstaller : ScriptableObjectInstallerBase
		{
			global::UnityEngine.Object[] array = Resources.LoadAll(resourcePath);
			Assert.That(array.Length == 1, "Could not find unique ScriptableObjectInstaller with type '{0}' at resource path '{1}'", typeof(TInstaller), resourcePath);
			global::UnityEngine.Object @object = array[0];
			Assert.That(@object is TInstaller, "Expected to find installer with type '{0}' at resource path '{1}'", typeof(TInstaller), resourcePath);
			return (TInstaller)((object)@object);
		}
	}
}
