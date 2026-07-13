using System;

namespace PavonisInteractive.TerraInvicta.Ship
{
	// Token: 0x0200095F RID: 2399
	public struct Damage : IEquatable<Damage>
	{
		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06005B4D RID: 23373 RVA: 0x002B4374 File Offset: 0x002B2574
		// (set) Token: 0x06005B4E RID: 23374 RVA: 0x002B437C File Offset: 0x002B257C
		public TIFactionState applyingFaction { readonly get; private set; }

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06005B4F RID: 23375 RVA: 0x002B4385 File Offset: 0x002B2585
		// (set) Token: 0x06005B50 RID: 23376 RVA: 0x002B438D File Offset: 0x002B258D
		public TIShipWeaponTemplate weapon { readonly get; private set; }

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06005B51 RID: 23377 RVA: 0x002B4396 File Offset: 0x002B2596
		// (set) Token: 0x06005B52 RID: 23378 RVA: 0x002B439E File Offset: 0x002B259E
		public float range_km { readonly get; private set; }

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06005B53 RID: 23379 RVA: 0x002B43A7 File Offset: 0x002B25A7
		// (set) Token: 0x06005B54 RID: 23380 RVA: 0x002B43AF File Offset: 0x002B25AF
		public DamageType type { readonly get; private set; }

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06005B55 RID: 23381 RVA: 0x002B43B8 File Offset: 0x002B25B8
		// (set) Token: 0x06005B56 RID: 23382 RVA: 0x002B43C0 File Offset: 0x002B25C0
		public float amount { readonly get; private set; }

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06005B57 RID: 23383 RVA: 0x002B43C9 File Offset: 0x002B25C9
		// (set) Token: 0x06005B58 RID: 23384 RVA: 0x002B43D1 File Offset: 0x002B25D1
		public float chippingAmount { readonly get; private set; }

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06005B59 RID: 23385 RVA: 0x002B43DA File Offset: 0x002B25DA
		// (set) Token: 0x06005B5A RID: 23386 RVA: 0x002B43E2 File Offset: 0x002B25E2
		public int shreddingAmount { readonly get; private set; }

		// Token: 0x06005B5B RID: 23387 RVA: 0x002B43EB File Offset: 0x002B25EB
		private float RandomizedDamageAmount(float damageValue)
		{
			return damageValue * 0.8f + damageValue * TIUtilities.RandomRange(0f, 0.4f);
		}

		// Token: 0x06005B5C RID: 23388 RVA: 0x002B4408 File Offset: 0x002B2608
		public Damage(TIShipWeaponTemplate weapon, float range_km, DamageType type, float amount, float chippingAmount, int shreddingAmount, TIFactionState applyingFaction)
		{
			this.weapon = weapon;
			this.range_km = range_km;
			this.type = type;
			this.amount = amount;
			this.chippingAmount = chippingAmount;
			this.shreddingAmount = shreddingAmount;
			this.applyingFaction = applyingFaction;
			this.amount = this.RandomizedDamageAmount(this.amount);
			this.chippingAmount = this.RandomizedDamageAmount(this.chippingAmount);
		}

		// Token: 0x06005B5D RID: 23389 RVA: 0x002B446E File Offset: 0x002B266E
		public override bool Equals(object other)
		{
			return other != null && other is Damage && this.Equals((Damage)other);
		}

		// Token: 0x06005B5E RID: 23390 RVA: 0x002B448B File Offset: 0x002B268B
		public override int GetHashCode()
		{
			return HashCode.Combine<DamageType, float>(this.type, this.amount);
		}

		// Token: 0x06005B5F RID: 23391 RVA: 0x002B44A0 File Offset: 0x002B26A0
		public override string ToString()
		{
			return string.Format("{0}({1})", this.type.ToString(), this.amount);
		}

		// Token: 0x06005B60 RID: 23392 RVA: 0x002B44D6 File Offset: 0x002B26D6
		public bool Equals(Damage other)
		{
			return this.amount == other.amount && this.type == other.type;
		}

		// Token: 0x06005B61 RID: 23393 RVA: 0x002B44F8 File Offset: 0x002B26F8
		public static bool operator ==(Damage lhs, Damage rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x06005B62 RID: 23394 RVA: 0x002B4502 File Offset: 0x002B2702
		public static bool operator !=(Damage lhs, Damage rhs)
		{
			return !lhs.Equals(rhs);
		}

		// Token: 0x06005B63 RID: 23395 RVA: 0x002B450F File Offset: 0x002B270F
		public static bool operator <(Damage lhs, float rhs)
		{
			return lhs.amount < rhs;
		}

		// Token: 0x06005B64 RID: 23396 RVA: 0x002B451B File Offset: 0x002B271B
		public static bool operator >(Damage lhs, float rhs)
		{
			return lhs.amount > rhs;
		}

		// Token: 0x06005B65 RID: 23397 RVA: 0x002B4527 File Offset: 0x002B2727
		public static bool operator <=(Damage lhs, float rhs)
		{
			return lhs.amount <= rhs;
		}

		// Token: 0x06005B66 RID: 23398 RVA: 0x002B4536 File Offset: 0x002B2736
		public static bool operator >=(Damage lhs, float rhs)
		{
			return lhs.amount >= rhs;
		}

		// Token: 0x0400410B RID: 16651
		public const float randomizer = 0.2f;

		// Token: 0x0400410C RID: 16652
		public static readonly Damage None;
	}
}
