using System;
using Unity.Entities;
using UnityEngine;
using Zenject;

namespace PavonisInteractive.TerraInvicta.Systems
{
	// Token: 0x0200098E RID: 2446
	public class EntityHelper : IInitializable
	{
		// Token: 0x06005C5D RID: 23645 RVA: 0x002B85D7 File Offset: 0x002B67D7
		public void Initialize()
		{
			this.entityContainer = GameObject.Find("Entities");
			this.entityManager = World.Active.GetOrCreateManager<EntityManager>();
		}

		// Token: 0x06005C5E RID: 23646 RVA: 0x002B85F9 File Offset: 0x002B67F9
		public T CreateEntity<T>(GameObject prefab) where T : MonoBehaviour
		{
			return global::UnityEngine.Object.Instantiate<GameObject>(prefab).GetComponent<T>();
		}

		// Token: 0x06005C5F RID: 23647 RVA: 0x002B8608 File Offset: 0x002B6808
		public T CreateEntity<T>() where T : MonoBehaviour
		{
			Entity entity = this.entityManager.Instantiate(this.entitySettings.entityPrefab);
			this.entityManager.AddComponent(entity, typeof(T));
			return this.entityManager.GetComponentObject<T>(entity);
		}

		// Token: 0x040041C5 RID: 16837
		private GameObject entityContainer;

		// Token: 0x040041C6 RID: 16838
		private EntityManager entityManager;

		// Token: 0x040041C7 RID: 16839
		[global::Zenject.Inject]
		private TestSettings.EntitySettings entitySettings;
	}
}
