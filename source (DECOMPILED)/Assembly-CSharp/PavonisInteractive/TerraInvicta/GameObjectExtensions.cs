using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007EE RID: 2030
	public static class GameObjectExtensions
	{
		// Token: 0x06004985 RID: 18821 RVA: 0x001ECBA7 File Offset: 0x001EADA7
		public static T GetComponent<T>(this GameObject gameObject) where T : MonoBehaviour
		{
			return gameObject.GetComponent<T>();
		}

		// Token: 0x06004986 RID: 18822 RVA: 0x001ECBB0 File Offset: 0x001EADB0
		public static void GetComponentsInChildren<T>(this GameObject gameObject, bool includeInactive, int childDepth, ref List<T> components)
		{
			foreach (object obj in gameObject.transform)
			{
				Transform transform = (Transform)obj;
				T t;
				if ((transform.gameObject.activeSelf || includeInactive) && transform.TryGetComponent<T>(out t))
				{
					components.Add(t);
				}
				if (childDepth > 0)
				{
					gameObject.GetComponentsInChildren<T>(includeInactive, childDepth - 1, ref components);
				}
			}
		}

		// Token: 0x06004987 RID: 18823 RVA: 0x001ECC34 File Offset: 0x001EAE34
		public static T GetComponentOnChild<T>(this GameObject gameObject, string childName) where T : Component
		{
			Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].name == childName)
				{
					return componentsInChildren[i].gameObject.GetComponent<T>();
				}
			}
			return default(T);
		}

		// Token: 0x06004988 RID: 18824 RVA: 0x001ECC7E File Offset: 0x001EAE7E
		public static bool Has<T>(this GameObject gameObject) where T : MonoBehaviour
		{
			return gameObject.GetComponent<T>() != null;
		}

		// Token: 0x06004989 RID: 18825 RVA: 0x001ECC94 File Offset: 0x001EAE94
		public static T Add<T>(this GameObject gameObject) where T : MonoBehaviour
		{
			TIGameObjectEntity component = gameObject.GetComponent<TIGameObjectEntity>();
			if (component == null)
			{
				throw new Exception("Cannot add ComponentData without TIGameObjectEntity");
			}
			T t = gameObject.AddComponent<T>();
			component.enabled = false;
			component.enabled = true;
			return t;
		}

		// Token: 0x0600498A RID: 18826 RVA: 0x001ECCD0 File Offset: 0x001EAED0
		public static T GetOrAdd<T>(this GameObject gameObject) where T : MonoBehaviour
		{
			if (!gameObject.Has<T>())
			{
				return gameObject.Add<T>();
			}
			return gameObject.GetComponent<T>();
		}

		// Token: 0x0600498B RID: 18827 RVA: 0x001ECCE8 File Offset: 0x001EAEE8
		public static void Remove<T>(this GameObject gameObject, bool destroyImmediately = false) where T : MonoBehaviour
		{
			TIGameObjectEntity component = gameObject.GetComponent<TIGameObjectEntity>();
			if (component == null)
			{
				throw new Exception("Cannot remove ComponentData without TIGameObjectEntity");
			}
			if (destroyImmediately)
			{
				global::UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<T>());
			}
			else
			{
				global::UnityEngine.Object.Destroy(gameObject.GetComponent<T>());
			}
			component.enabled = false;
			component.enabled = true;
		}

		// Token: 0x0600498C RID: 18828 RVA: 0x001ECD41 File Offset: 0x001EAF41
		public static T GetComponentInParent<T>(this GameObject gameObject, bool includeInactive) where T : Component
		{
			return gameObject.transform.GetComponentInParent<T>(includeInactive);
		}

		// Token: 0x0600498D RID: 18829 RVA: 0x001ECD4F File Offset: 0x001EAF4F
		public static T GetComponentInParent<T>(this Component component, bool includeInactive) where T : Component
		{
			return component.transform.GetComponentInParent<T>(includeInactive);
		}

		// Token: 0x0600498E RID: 18830 RVA: 0x001ECD60 File Offset: 0x001EAF60
		public static T GetComponentInParent<T>(this Transform transform, bool includeInactive) where T : Component
		{
			if (!includeInactive)
			{
				return transform.GetComponentInParent<T>();
			}
			T component = transform.GetComponent<T>();
			if (component != null)
			{
				return component;
			}
			if (transform.parent == null)
			{
				return default(T);
			}
			return transform.parent.GetComponentInParent<T>(includeInactive);
		}

		// Token: 0x0600498F RID: 18831 RVA: 0x001ECDB4 File Offset: 0x001EAFB4
		public static void SortChildren(this Transform transform, Func<Transform, IComparable> Evaluate, bool smallestToLargest = true, Func<Transform, bool> Predicate = null)
		{
			if (Predicate == null)
			{
				Predicate = (Transform child) => true;
			}
			List<Transform> list = transform.GetChildren().Where<Transform>(Predicate).Sorted<Transform, IComparable>(Evaluate);
			if (smallestToLargest)
			{
				list.Reverse();
			}
			foreach (Transform transform2 in list)
			{
				transform2.SetAsFirstSibling();
			}
		}

		// Token: 0x06004990 RID: 18832 RVA: 0x001ECE40 File Offset: 0x001EB040
		public static void SortChildren<T>(this Transform transform, Func<T, IComparable> Evaluate, bool smallestToLargest = true) where T : MonoBehaviour
		{
			transform.SortChildren((Transform child) => Evaluate(child.GetComponent<T>()), smallestToLargest, (Transform child) => child.HasComponent<T>());
		}

		// Token: 0x06004991 RID: 18833 RVA: 0x001ECE8C File Offset: 0x001EB08C
		public static IEnumerable<Transform> Children(this Transform transform)
		{
			return from child in transform.GetComponentsInChildren<Transform>()
				where child != transform
				select child;
		}

		// Token: 0x06004992 RID: 18834 RVA: 0x001ECEC2 File Offset: 0x001EB0C2
		public static int ActiveChildCount(this Transform transform)
		{
			return (from child in transform.Children()
				where child.gameObject.activeSelf
				select child).Count<Transform>();
		}

		// Token: 0x06004993 RID: 18835 RVA: 0x001ECEF3 File Offset: 0x001EB0F3
		public static bool HasComponent<T>(this GameObject gameObject)
		{
			return gameObject.GetComponent<T>() != null;
		}

		// Token: 0x06004994 RID: 18836 RVA: 0x001ECF03 File Offset: 0x001EB103
		public static bool HasComponent<T>(this Component component)
		{
			return component.GetComponent<T>() != null;
		}
	}
}
