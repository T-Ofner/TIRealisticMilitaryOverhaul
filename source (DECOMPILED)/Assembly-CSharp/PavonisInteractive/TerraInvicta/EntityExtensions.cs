using System;
using Unity.Entities;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007EB RID: 2027
	public static class EntityExtensions
	{
		// Token: 0x0600497E RID: 18814 RVA: 0x001ECA7B File Offset: 0x001EAC7B
		public static T GetComponent<T>(this Entity entity) where T : Component
		{
			return World.Active.GetOrCreateManager<EntityManager>().GetComponentObject<T>(entity);
		}

		// Token: 0x0600497F RID: 18815 RVA: 0x001ECA8D File Offset: 0x001EAC8D
		public static bool HasComponent<T>(this Entity entity) where T : Component
		{
			return World.Active.GetOrCreateManager<EntityManager>().HasComponent<T>(entity);
		}
	}
}
