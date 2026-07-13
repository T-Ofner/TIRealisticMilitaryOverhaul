using System;
using System.Collections.Generic;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x0200096C RID: 2412
	public interface IHull
	{
		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06005BB5 RID: 23477
		IList<IHullSection> sections { get; }

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06005BB6 RID: 23478
		float length { get; }

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06005BB7 RID: 23479
		float width { get; }

		// Token: 0x06005BB8 RID: 23480
		bool AddComponentMap<T>(string name = "") where T : IComponent;

		// Token: 0x06005BB9 RID: 23481
		bool AddComponentMap<T>(ComponentMap map, string name = "") where T : IComponent;

		// Token: 0x06005BBA RID: 23482
		bool Attach<T>(T component, string name = "", params IHullSection[] sections) where T : IComponent;

		// Token: 0x06005BBB RID: 23483
		bool Attach<T>(T component, int heightOffset, int widthOffset, string name = "", params IHullSection[] sections) where T : IComponent;

		// Token: 0x06005BBC RID: 23484
		IEnumerable<T> IterateByClass<T>() where T : IComponent;

		// Token: 0x06005BBD RID: 23485
		float ApplyDamage(DamageSource source, Transform transform);

		// Token: 0x06005BBE RID: 23486
		bool IsDestroyed();
	}
}
