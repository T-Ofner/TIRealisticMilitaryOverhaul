using System;
using System.Collections.Generic;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000780 RID: 1920
	public struct Prompt : IEquatable<Prompt>
	{
		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06003CF9 RID: 15609 RVA: 0x0017E39C File Offset: 0x0017C59C
		// (set) Token: 0x06003CFA RID: 15610 RVA: 0x0017E3A4 File Offset: 0x0017C5A4
		public TIGameState actingState { readonly get; private set; }

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06003CFB RID: 15611 RVA: 0x0017E3AD File Offset: 0x0017C5AD
		// (set) Token: 0x06003CFC RID: 15612 RVA: 0x0017E3B5 File Offset: 0x0017C5B5
		public TIGameState promptingGameState { readonly get; private set; }

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06003CFD RID: 15613 RVA: 0x0017E3BE File Offset: 0x0017C5BE
		// (set) Token: 0x06003CFE RID: 15614 RVA: 0x0017E3C6 File Offset: 0x0017C5C6
		public TIGameState relatedGameState { readonly get; private set; }

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06003CFF RID: 15615 RVA: 0x0017E3CF File Offset: 0x0017C5CF
		// (set) Token: 0x06003D00 RID: 15616 RVA: 0x0017E3D7 File Offset: 0x0017C5D7
		public string name { readonly get; private set; }

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06003D01 RID: 15617 RVA: 0x0017E3E0 File Offset: 0x0017C5E0
		// (set) Token: 0x06003D02 RID: 15618 RVA: 0x0017E3E8 File Offset: 0x0017C5E8
		public int value { readonly get; private set; }

		// Token: 0x06003D03 RID: 15619 RVA: 0x0017E3F1 File Offset: 0x0017C5F1
		public Prompt(TIGameState actingState, TIGameState promptingGameState, TIGameState relatedGameState, string name, int value)
		{
			this.actingState = actingState;
			this.promptingGameState = promptingGameState;
			this.relatedGameState = relatedGameState;
			this.name = name;
			this.value = value;
		}

		// Token: 0x06003D04 RID: 15620 RVA: 0x0017E418 File Offset: 0x0017C618
		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = this.name;
			array[1] = ": ";
			int num = 2;
			TIGameState actingState = this.actingState;
			array[num] = ((actingState != null) ? actingState.displayName : null) ?? "NoAS";
			array[3] = " ";
			int num2 = 4;
			TIGameState promptingGameState = this.promptingGameState;
			array[num2] = ((promptingGameState != null) ? promptingGameState.displayName : null) ?? "NoPGS";
			array[5] = " ";
			int num3 = 6;
			TIGameState relatedGameState = this.relatedGameState;
			array[num3] = ((relatedGameState != null) ? relatedGameState.displayName : null) ?? "NoRGS";
			array[7] = " ";
			array[8] = this.value.ToString();
			return string.Concat(array);
		}

		// Token: 0x06003D05 RID: 15621 RVA: 0x0017E4C8 File Offset: 0x0017C6C8
		public bool Equals(Prompt other)
		{
			return EqualityComparer<TIGameState>.Default.Equals(this.actingState, other.actingState) && string.Equals(this.name, other.name) && EqualityComparer<TIGameState>.Default.Equals(this.promptingGameState, other.promptingGameState) && EqualityComparer<TIGameState>.Default.Equals(this.relatedGameState, other.relatedGameState) && this.value == other.value;
		}

		// Token: 0x06003D06 RID: 15622 RVA: 0x0017E548 File Offset: 0x0017C748
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj is Prompt)
			{
				Prompt prompt = (Prompt)obj;
				return this.Equals(prompt);
			}
			return false;
		}

		// Token: 0x06003D07 RID: 15623 RVA: 0x0017E572 File Offset: 0x0017C772
		public override int GetHashCode()
		{
			return (EqualityComparer<TIGameState>.Default.GetHashCode(this.actingState) * 397) ^ ((this.name != null) ? this.name.GetHashCode() : 0);
		}

		// Token: 0x06003D08 RID: 15624 RVA: 0x0017E5A1 File Offset: 0x0017C7A1
		public static bool operator ==(Prompt left, Prompt right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003D09 RID: 15625 RVA: 0x0017E5AB File Offset: 0x0017C7AB
		public static bool operator !=(Prompt left, Prompt right)
		{
			return !left.Equals(right);
		}
	}
}
