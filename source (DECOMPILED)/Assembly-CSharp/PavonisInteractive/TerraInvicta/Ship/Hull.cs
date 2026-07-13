using System;
using System.Collections.Generic;
using System.Linq;
using PavonisInteractive.TerraInvicta.SpaceCombat;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x0200096D RID: 2413
	public class Hull : IHull
	{
		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06005BBF RID: 23487 RVA: 0x002B509F File Offset: 0x002B329F
		// (set) Token: 0x06005BC0 RID: 23488 RVA: 0x002B50A7 File Offset: 0x002B32A7
		public IList<IHullSection> sections { get; private set; }

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06005BC1 RID: 23489 RVA: 0x002B50B0 File Offset: 0x002B32B0
		// (set) Token: 0x06005BC2 RID: 23490 RVA: 0x002B50B8 File Offset: 0x002B32B8
		public TISpaceShipState shipState { get; private set; }

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06005BC3 RID: 23491 RVA: 0x002B50C1 File Offset: 0x002B32C1
		public float length
		{
			get
			{
				return this.shipState.hull.length_m;
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06005BC4 RID: 23492 RVA: 0x002B50D3 File Offset: 0x002B32D3
		public float width
		{
			get
			{
				return this.shipState.hull.width_m;
			}
		}

		// Token: 0x06005BC5 RID: 23493 RVA: 0x002B50E5 File Offset: 0x002B32E5
		public Hull(IList<IHullSection> sections, CombatShipController shipController)
		{
			this.sections = sections;
			this.shipState = shipController.ShipState;
			this.mountKeys = new Dictionary<Type, IList<Hull.MapKey>>();
			this.mountMaps = new Dictionary<Hull.MapKey, ComponentMap>();
			this.components = new Dictionary<Hull.MapKey, List<IComponent>>();
		}

		// Token: 0x06005BC6 RID: 23494 RVA: 0x002B5121 File Offset: 0x002B3321
		public Hull(IList<IHullSection> sections, TISpaceShipState state)
		{
			this.sections = sections;
			this.shipState = state;
			this.mountKeys = new Dictionary<Type, IList<Hull.MapKey>>();
			this.mountMaps = new Dictionary<Hull.MapKey, ComponentMap>();
			this.components = new Dictionary<Hull.MapKey, List<IComponent>>();
		}

		// Token: 0x06005BC7 RID: 23495 RVA: 0x002B5158 File Offset: 0x002B3358
		public bool AddComponentMap<T>(ComponentMap map, string name = "") where T : IComponent
		{
			Hull.MapKey mapKey = new Hull.MapKey(typeof(T), name);
			if (this.mountMaps.ContainsKey(mapKey))
			{
				return false;
			}
			this.mountMaps[mapKey] = map;
			this.components[mapKey] = new List<IComponent>();
			IList<Hull.MapKey> list;
			if (!this.mountKeys.TryGetValue(typeof(T), out list))
			{
				list = new List<Hull.MapKey>();
				this.mountKeys[typeof(T)] = list;
			}
			list.Add(mapKey);
			return true;
		}

		// Token: 0x06005BC8 RID: 23496 RVA: 0x002B51E2 File Offset: 0x002B33E2
		public bool AddComponentMap<T>(string name = "") where T : IComponent
		{
			return this.AddComponentMap<T>(ComponentMap.single, name);
		}

		// Token: 0x06005BC9 RID: 23497 RVA: 0x002B51F0 File Offset: 0x002B33F0
		public bool Attach<T>(T component, int heightOffset, int widthOffset, string name = "", params IHullSection[] sections) where T : IComponent
		{
			Hull.MapKey mapKey = new Hull.MapKey(typeof(T), name);
			ComponentMap componentMap;
			if (this.mountMaps.TryGetValue(mapKey, out componentMap) && componentMap.Attach(component.map, heightOffset, widthOffset))
			{
				this.components[mapKey].Add(component);
				return true;
			}
			return false;
		}

		// Token: 0x06005BCA RID: 23498 RVA: 0x002B5251 File Offset: 0x002B3451
		public bool Attach<T>(T component, string name = "", params IHullSection[] sections) where T : IComponent
		{
			return this.Attach<T>(component, 0, 0, name, Array.Empty<IHullSection>());
		}

		// Token: 0x06005BCB RID: 23499 RVA: 0x002B5262 File Offset: 0x002B3462
		public IEnumerable<T> IterateByClass<T>() where T : IComponent
		{
			IList<Hull.MapKey> list;
			if (this.mountKeys.TryGetValue(typeof(T), out list))
			{
				foreach (Hull.MapKey mapKey in list)
				{
					List<IComponent> list2 = this.components[mapKey];
					foreach (IComponent component in list2)
					{
						yield return (T)((object)component);
					}
					List<IComponent>.Enumerator enumerator2 = default(List<IComponent>.Enumerator);
				}
				IEnumerator<Hull.MapKey> enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x06005BCC RID: 23500 RVA: 0x002B5274 File Offset: 0x002B3474
		public ArmorFacing BearingFacing(Transform shooter, Transform target, out float struckAngle)
		{
			Vector3 normalized = (shooter.position - target.position).normalized;
			float angle = Vector3.SignedAngle(target.forward, normalized, Vector3.up);
			struckAngle = angle;
			Func<Facing, bool> <>9__0;
			foreach (IHullSection hullSection in this.sections)
			{
				HullSection hullSection2 = (HullSection)hullSection;
				if (hullSection2.Contains(angle))
				{
					IEnumerable<Facing> facings = hullSection2.facings;
					Func<Facing, bool> func;
					if ((func = <>9__0) == null)
					{
						func = (<>9__0 = (Facing x) => x.Contains(angle));
					}
					return facings.First<Facing>(func).armorFacing;
				}
			}
			return ArmorFacing.Core;
		}

		// Token: 0x06005BCD RID: 23501 RVA: 0x002B534C File Offset: 0x002B354C
		public ArmorFacing StruckFacing(DamageSource source, Vector3 position, Vector3 forward, out float struckAngle)
		{
			Vector3 normalized = (source.hitPosition - position).normalized;
			float angle = Vector3.SignedAngle(forward, normalized, Vector3.up);
			struckAngle = angle;
			Func<Facing, bool> <>9__0;
			foreach (IHullSection hullSection in this.sections)
			{
				HullSection hullSection2 = (HullSection)hullSection;
				if (hullSection2.Contains(angle))
				{
					IEnumerable<Facing> facings = hullSection2.facings;
					Func<Facing, bool> func;
					if ((func = <>9__0) == null)
					{
						func = (<>9__0 = (Facing x) => x.Contains(angle));
					}
					return facings.First<Facing>(func).armorFacing;
				}
			}
			return ArmorFacing.Core;
		}

		// Token: 0x06005BCE RID: 23502 RVA: 0x002B541C File Offset: 0x002B361C
		public float ApplyDamage(DamageSource source, Transform transform)
		{
			Vector3 normalized = (source.hitPosition - transform.position).normalized;
			float num = Vector3.SignedAngle(transform.forward, normalized, Vector3.up);
			float num2 = 0f;
			foreach (IHullSection hullSection in this.sections)
			{
				if (hullSection.Contains(num))
				{
					Damage damage = source.damage;
					if ((damage.amount > 0f || damage.chippingAmount > 0f || (float)damage.shreddingAmount > 0f) && !this.IsDestroyed())
					{
						float num3;
						damage = hullSection.ApplyDamage(damage, num, out num3);
						num2 += num3;
						break;
					}
					break;
				}
			}
			return num2;
		}

		// Token: 0x06005BCF RID: 23503 RVA: 0x002B54F8 File Offset: 0x002B36F8
		public bool IsDestroyed()
		{
			return this.shipState.ShipDestroyed();
		}

		// Token: 0x04004137 RID: 16695
		private IDictionary<Type, IList<Hull.MapKey>> mountKeys;

		// Token: 0x04004138 RID: 16696
		private IDictionary<Hull.MapKey, ComponentMap> mountMaps;

		// Token: 0x04004139 RID: 16697
		private readonly IDictionary<Hull.MapKey, List<IComponent>> components;

		// Token: 0x0200130B RID: 4875
		private struct MapKey : IEquatable<Hull.MapKey>
		{
			// Token: 0x06008F39 RID: 36665 RVA: 0x0033D05D File Offset: 0x0033B25D
			public MapKey(Type type, string name)
			{
				this.type = type;
				this.name = name;
			}

			// Token: 0x06008F3A RID: 36666 RVA: 0x0033D06D File Offset: 0x0033B26D
			public bool Equals(Hull.MapKey key)
			{
				return this.type == key.type && this.name == key.name;
			}

			// Token: 0x06008F3B RID: 36667 RVA: 0x0033D095 File Offset: 0x0033B295
			public override int GetHashCode()
			{
				return HashCode.Combine<Type, string>(this.type, this.name);
			}

			// Token: 0x06008F3C RID: 36668 RVA: 0x0033D0A8 File Offset: 0x0033B2A8
			public override bool Equals(object obj)
			{
				return obj != null && !(obj.GetType() != typeof(Hull.MapKey)) && this.Equals((Hull.MapKey)obj);
			}

			// Token: 0x04006E1F RID: 28191
			public string name;

			// Token: 0x04006E20 RID: 28192
			public Type type;
		}
	}
}
