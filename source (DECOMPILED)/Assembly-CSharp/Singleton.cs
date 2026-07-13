using System;
using UnityEngine;

// Token: 0x0200044E RID: 1102
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	// Token: 0x17000336 RID: 822
	// (get) Token: 0x06001743 RID: 5955 RVA: 0x00078E1C File Offset: 0x0007701C
	public static T Instance
	{
		get
		{
			T t;
			if (Singleton<T>.m_ShuttingDown)
			{
				string text = "[Singleton] Instance '";
				Type typeFromHandle = typeof(T);
				Debug.LogWarning(text + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + "' already destroyed. Returning null.");
				t = default(T);
				return t;
			}
			object @lock = Singleton<T>.m_Lock;
			lock (@lock)
			{
				if (Singleton<T>.m_Instance == null)
				{
					Singleton<T>.m_Instance = (T)((object)global::UnityEngine.Object.FindObjectOfType(typeof(T)));
					if (Singleton<T>.m_Instance == null)
					{
						GameObject gameObject = new GameObject();
						Singleton<T>.m_Instance = gameObject.AddComponent<T>();
						gameObject.name = typeof(T).ToString() + " (Singleton)";
						global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
					}
				}
				t = Singleton<T>.m_Instance;
			}
			return t;
		}
	}

	// Token: 0x06001744 RID: 5956 RVA: 0x00078F08 File Offset: 0x00077108
	private void OnApplicationQuit()
	{
		Singleton<T>.m_ShuttingDown = true;
	}

	// Token: 0x06001745 RID: 5957 RVA: 0x00078F10 File Offset: 0x00077110
	private void OnDestroy()
	{
		Singleton<T>.m_ShuttingDown = true;
	}

	// Token: 0x0400154A RID: 5450
	private static bool m_ShuttingDown = false;

	// Token: 0x0400154B RID: 5451
	private static object m_Lock = new object();

	// Token: 0x0400154C RID: 5452
	private static T m_Instance;
}
