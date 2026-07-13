using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zenject
{
	// Token: 0x020000CB RID: 203
	public interface IInstantiator
	{
		// Token: 0x06000531 RID: 1329
		T Instantiate<T>();

		// Token: 0x06000532 RID: 1330
		T Instantiate<T>(IEnumerable<object> extraArgs);

		// Token: 0x06000533 RID: 1331
		object Instantiate(Type concreteType);

		// Token: 0x06000534 RID: 1332
		object Instantiate(Type concreteType, IEnumerable<object> extraArgs);

		// Token: 0x06000535 RID: 1333
		TContract InstantiateComponent<TContract>(GameObject gameObject) where TContract : Component;

		// Token: 0x06000536 RID: 1334
		TContract InstantiateComponent<TContract>(GameObject gameObject, IEnumerable<object> extraArgs) where TContract : Component;

		// Token: 0x06000537 RID: 1335
		Component InstantiateComponent(Type componentType, GameObject gameObject);

		// Token: 0x06000538 RID: 1336
		Component InstantiateComponent(Type componentType, GameObject gameObject, IEnumerable<object> extraArgs);

		// Token: 0x06000539 RID: 1337
		T InstantiateComponentOnNewGameObject<T>() where T : Component;

		// Token: 0x0600053A RID: 1338
		T InstantiateComponentOnNewGameObject<T>(string gameObjectName) where T : Component;

		// Token: 0x0600053B RID: 1339
		T InstantiateComponentOnNewGameObject<T>(IEnumerable<object> extraArgs) where T : Component;

		// Token: 0x0600053C RID: 1340
		T InstantiateComponentOnNewGameObject<T>(string gameObjectName, IEnumerable<object> extraArgs) where T : Component;

		// Token: 0x0600053D RID: 1341
		GameObject InstantiatePrefab(global::UnityEngine.Object prefab);

		// Token: 0x0600053E RID: 1342
		GameObject InstantiatePrefab(global::UnityEngine.Object prefab, Transform parentTransform);

		// Token: 0x0600053F RID: 1343
		GameObject InstantiatePrefabResource(string resourcePath);

		// Token: 0x06000540 RID: 1344
		GameObject InstantiatePrefabResource(string resourcePath, Transform parentTransform);

		// Token: 0x06000541 RID: 1345
		T InstantiatePrefabForComponent<T>(global::UnityEngine.Object prefab);

		// Token: 0x06000542 RID: 1346
		T InstantiatePrefabForComponent<T>(global::UnityEngine.Object prefab, IEnumerable<object> extraArgs);

		// Token: 0x06000543 RID: 1347
		T InstantiatePrefabForComponent<T>(global::UnityEngine.Object prefab, Transform parentTransform);

		// Token: 0x06000544 RID: 1348
		T InstantiatePrefabForComponent<T>(global::UnityEngine.Object prefab, Transform parentTransform, IEnumerable<object> extraArgs);

		// Token: 0x06000545 RID: 1349
		object InstantiatePrefabForComponent(Type concreteType, global::UnityEngine.Object prefab, Transform parentTransform, IEnumerable<object> extraArgs);

		// Token: 0x06000546 RID: 1350
		T InstantiatePrefabResourceForComponent<T>(string resourcePath);

		// Token: 0x06000547 RID: 1351
		T InstantiatePrefabResourceForComponent<T>(string resourcePath, IEnumerable<object> extraArgs);

		// Token: 0x06000548 RID: 1352
		T InstantiatePrefabResourceForComponent<T>(string resourcePath, Transform parentTransform);

		// Token: 0x06000549 RID: 1353
		T InstantiatePrefabResourceForComponent<T>(string resourcePath, Transform parentTransform, IEnumerable<object> extraArgs);

		// Token: 0x0600054A RID: 1354
		object InstantiatePrefabResourceForComponent(Type concreteType, string resourcePath, Transform parentTransform, IEnumerable<object> extraArgs);

		// Token: 0x0600054B RID: 1355
		T InstantiateScriptableObjectResource<T>(string resourcePath) where T : ScriptableObject;

		// Token: 0x0600054C RID: 1356
		T InstantiateScriptableObjectResource<T>(string resourcePath, IEnumerable<object> extraArgs) where T : ScriptableObject;

		// Token: 0x0600054D RID: 1357
		object InstantiateScriptableObjectResource(Type scriptableObjectType, string resourcePath);

		// Token: 0x0600054E RID: 1358
		object InstantiateScriptableObjectResource(Type scriptableObjectType, string resourcePath, IEnumerable<object> extraArgs);

		// Token: 0x0600054F RID: 1359
		GameObject CreateEmptyGameObject(string name);
	}
}
