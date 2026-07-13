using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ModestTree.Util
{
	// Token: 0x02000019 RID: 25
	public static class UnityUtil
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000038D5 File Offset: 0x00001AD5
		public static IEnumerable<Scene> AllScenes
		{
			get
			{
				int num;
				for (int i = 0; i < SceneManager.sceneCount; i = num + 1)
				{
					yield return SceneManager.GetSceneAt(i);
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000038DE File Offset: 0x00001ADE
		public static IEnumerable<Scene> AllLoadedScenes
		{
			get
			{
				return UnityUtil.AllScenes.Where<Scene>((Scene scene) => scene.isLoaded);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00003909 File Offset: 0x00001B09
		public static bool IsAltKeyDown
		{
			get
			{
				return Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00003923 File Offset: 0x00001B23
		public static bool IsControlKeyDown
		{
			get
			{
				return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000DA RID: 218 RVA: 0x0000393D File Offset: 0x00001B3D
		public static bool IsShiftKeyDown
		{
			get
			{
				return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00003957 File Offset: 0x00001B57
		public static bool WasShiftKeyJustPressed
		{
			get
			{
				return Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00003971 File Offset: 0x00001B71
		public static bool WasAltKeyJustPressed
		{
			get
			{
				return Input.GetKeyDown(KeyCode.LeftAlt) || Input.GetKeyDown(KeyCode.RightAlt);
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000398B File Offset: 0x00001B8B
		public static int GetDepthLevel(Transform transform)
		{
			if (transform == null)
			{
				return 0;
			}
			return 1 + UnityUtil.GetDepthLevel(transform.parent);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000039A5 File Offset: 0x00001BA5
		public static GameObject GetRootParentOrSelf(GameObject gameObject)
		{
			return (from x in UnityUtil.GetParentsAndSelf(gameObject.transform)
				select x.gameObject).LastOrDefault<GameObject>();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000039DB File Offset: 0x00001BDB
		public static IEnumerable<Transform> GetParents(Transform transform)
		{
			if (transform == null)
			{
				yield break;
			}
			foreach (Transform transform2 in UnityUtil.GetParentsAndSelf(transform.parent))
			{
				yield return transform2;
			}
			IEnumerator<Transform> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000039EB File Offset: 0x00001BEB
		public static IEnumerable<Transform> GetParentsAndSelf(Transform transform)
		{
			if (transform == null)
			{
				yield break;
			}
			yield return transform;
			foreach (Transform transform2 in UnityUtil.GetParentsAndSelf(transform.parent))
			{
				yield return transform2;
			}
			IEnumerator<Transform> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000039FB File Offset: 0x00001BFB
		public static IEnumerable<Component> GetComponentsInChildrenTopDown(GameObject gameObject, bool includeInactive)
		{
			return gameObject.GetComponentsInChildren<Component>(includeInactive).OrderBy<Component, int>(delegate(Component x)
			{
				if (!(x == null))
				{
					return UnityUtil.GetDepthLevel(x.transform);
				}
				return int.MinValue;
			});
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003A28 File Offset: 0x00001C28
		public static IEnumerable<Component> GetComponentsInChildrenBottomUp(GameObject gameObject, bool includeInactive)
		{
			return gameObject.GetComponentsInChildren<Component>(includeInactive).OrderByDescending<Component, int>(delegate(Component x)
			{
				if (!(x == null))
				{
					return UnityUtil.GetDepthLevel(x.transform);
				}
				return int.MinValue;
			});
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003A55 File Offset: 0x00001C55
		public static IEnumerable<GameObject> GetDirectChildrenAndSelf(GameObject obj)
		{
			yield return obj;
			foreach (object obj2 in obj.transform)
			{
				Transform transform = (Transform)obj2;
				yield return transform.gameObject;
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003A65 File Offset: 0x00001C65
		public static IEnumerable<GameObject> GetDirectChildren(GameObject obj)
		{
			foreach (object obj2 in obj.transform)
			{
				Transform transform = (Transform)obj2;
				yield return transform.gameObject;
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00003A75 File Offset: 0x00001C75
		public static IEnumerable<GameObject> GetAllGameObjects()
		{
			return from x in global::UnityEngine.Object.FindObjectsOfType<Transform>()
				select x.gameObject;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00003AA0 File Offset: 0x00001CA0
		public static List<GameObject> GetAllRootGameObjects()
		{
			return (from x in UnityUtil.GetAllGameObjects()
				where x.transform.parent == null
				select x).ToList<GameObject>();
		}
	}
}
