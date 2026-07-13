using System;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x0200098D RID: 2445
	public static class ECSUtils
	{
		// Token: 0x06005C5C RID: 23644 RVA: 0x002B858C File Offset: 0x002B678C
		public static GameObject CreateEntity(string type, string name)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/" + type));
			GameObject gameObject2 = GameObject.Find("Entities/" + type);
			gameObject.transform.SetParent(gameObject2.transform);
			gameObject.name = name;
			return gameObject;
		}
	}
}
