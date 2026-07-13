using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;
using ModestTree.Util;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zenject.Internal
{
	// Token: 0x0200017C RID: 380
	public class ZenUtilInternal
	{
		// Token: 0x060007B6 RID: 1974 RVA: 0x0001488E File Offset: 0x00012A8E
		public static bool IsNull(object obj)
		{
			return obj == null || obj.Equals(null);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x0001489C File Offset: 0x00012A9C
		public static bool AreFunctionsEqual(Delegate left, Delegate right)
		{
			return left.Target == right.Target && left.Method() == right.Method();
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x000148C0 File Offset: 0x00012AC0
		public static int GetInheritanceDelta(Type derived, Type parent)
		{
			Assert.That(derived.DerivesFromOrEqual(parent));
			if (parent.IsInterface())
			{
				return 1;
			}
			if (derived == parent)
			{
				return 0;
			}
			int num = 1;
			Type type = derived;
			while ((type = type.BaseType()) != parent)
			{
				num++;
			}
			return num;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00014909 File Offset: 0x00012B09
		public static IEnumerable<SceneContext> GetAllSceneContexts()
		{
			foreach (Scene scene in UnityUtil.AllLoadedScenes)
			{
				List<SceneContext> list = scene.GetRootGameObjects().SelectMany<GameObject, SceneContext>((GameObject root) => root.GetComponentsInChildren<SceneContext>()).ToList<SceneContext>();
				if (!list.IsEmpty<SceneContext>())
				{
					Assert.That(list.Count == 1, "Found multiple scene contexts in scene '{0}'", scene.name);
					yield return list[0];
				}
			}
			IEnumerator<Scene> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00014914 File Offset: 0x00012B14
		public static void GetInjectableMonoBehaviours(Scene scene, List<MonoBehaviour> monoBehaviours)
		{
			foreach (GameObject gameObject in ZenUtilInternal.GetRootGameObjects(scene))
			{
				if (gameObject != null)
				{
					ZenUtilInternal.GetInjectableMonoBehaviours(gameObject, monoBehaviours);
				}
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001496C File Offset: 0x00012B6C
		public static void GetInjectableMonoBehaviours(GameObject gameObject, List<MonoBehaviour> injectableComponents)
		{
			if (gameObject == null)
			{
				return;
			}
			foreach (MonoBehaviour monoBehaviour in gameObject.GetComponents<MonoBehaviour>())
			{
				if (monoBehaviour != null && monoBehaviour.GetType().DerivesFromOrEqual<GameObjectContext>())
				{
					injectableComponents.Add(monoBehaviour);
					return;
				}
			}
			for (int j = 0; j < gameObject.transform.childCount; j++)
			{
				Transform child = gameObject.transform.GetChild(j);
				if (child != null)
				{
					ZenUtilInternal.GetInjectableMonoBehaviours(child.gameObject, injectableComponents);
				}
			}
			MonoBehaviour[] components;
			foreach (MonoBehaviour monoBehaviour2 in components)
			{
				if (monoBehaviour2 != null && ZenUtilInternal.IsInjectableMonoBehaviourType(monoBehaviour2.GetType()))
				{
					injectableComponents.Add(monoBehaviour2);
				}
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00014A2D File Offset: 0x00012C2D
		public static bool IsInjectableMonoBehaviourType(Type type)
		{
			return type != null && !type.DerivesFrom<MonoInstaller>() && (type.Namespace == null || !type.Namespace.StartsWith("UnityEngine."));
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00014A60 File Offset: 0x00012C60
		public static IEnumerable<GameObject> GetRootGameObjects(Scene scene)
		{
			if (scene.isLoaded)
			{
				return from x in scene.GetRootGameObjects()
					where x.GetComponent<ProjectContext>() == null
					select x;
			}
			return from x in Resources.FindObjectsOfTypeAll<GameObject>()
				where x.transform.parent == null && x.GetComponent<ProjectContext>() == null && x.scene == scene
				select x;
		}
	}
}
