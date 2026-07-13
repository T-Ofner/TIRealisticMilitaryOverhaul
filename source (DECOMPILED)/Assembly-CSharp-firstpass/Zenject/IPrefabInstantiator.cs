using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000F2 RID: 242
	public interface IPrefabInstantiator
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060005CE RID: 1486
		Type ArgumentTarget { get; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060005CF RID: 1487
		List<TypeValuePair> ExtraArguments { get; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060005D0 RID: 1488
		GameObjectCreationParameters GameObjectCreationParameters { get; }

		// Token: 0x060005D1 RID: 1489
		IEnumerator<GameObject> Instantiate(List<TypeValuePair> args);

		// Token: 0x060005D2 RID: 1490
		global::UnityEngine.Object GetPrefab();
	}
}
