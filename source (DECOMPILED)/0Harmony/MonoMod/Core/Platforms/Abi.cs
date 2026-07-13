using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004D5 RID: 1237
	internal readonly struct Abi : IEquatable<Abi>
	{
		// Token: 0x06001B15 RID: 6933 RVA: 0x0005773A File Offset: 0x0005593A
		public Abi(global::System.ReadOnlyMemory<SpecialArgumentKind> ArgumentOrder, [Nullable(1)] Classifier Classifier, bool ReturnsReturnBuffer)
		{
			this.ArgumentOrder = ArgumentOrder;
			this.Classifier = Classifier;
			this.ReturnsReturnBuffer = ReturnsReturnBuffer;
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x00057751 File Offset: 0x00055951
		// (set) Token: 0x06001B17 RID: 6935 RVA: 0x00057759 File Offset: 0x00055959
		public global::System.ReadOnlyMemory<SpecialArgumentKind> ArgumentOrder { get; set; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001B18 RID: 6936 RVA: 0x00057762 File Offset: 0x00055962
		// (set) Token: 0x06001B19 RID: 6937 RVA: 0x0005776A File Offset: 0x0005596A
		[Nullable(1)]
		public Classifier Classifier
		{
			[NullableContext(1)]
			get;
			[NullableContext(1)]
			set;
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001B1A RID: 6938 RVA: 0x00057773 File Offset: 0x00055973
		// (set) Token: 0x06001B1B RID: 6939 RVA: 0x0005777B File Offset: 0x0005597B
		public bool ReturnsReturnBuffer { get; set; }

		// Token: 0x06001B1C RID: 6940 RVA: 0x00057784 File Offset: 0x00055984
		[NullableContext(1)]
		public TypeClassification Classify(Type type, bool isReturn)
		{
			Helpers.ThrowIfArgumentNull<Type>(type, "type");
			if (type == typeof(void))
			{
				return TypeClassification.InRegister;
			}
			if (!type.IsValueType)
			{
				return TypeClassification.InRegister;
			}
			if (type.IsPointer)
			{
				return TypeClassification.InRegister;
			}
			if (type.IsByRef)
			{
				return TypeClassification.InRegister;
			}
			return this.Classifier(type, isReturn);
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x000577DC File Offset: 0x000559DC
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Abi");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x00057828 File Offset: 0x00055A28
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("ArgumentOrder = ");
			builder.Append(this.ArgumentOrder.ToString());
			builder.Append(", Classifier = ");
			builder.Append(this.Classifier);
			builder.Append(", ReturnsReturnBuffer = ");
			builder.Append(this.ReturnsReturnBuffer.ToString());
			return true;
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x0005789D File Offset: 0x00055A9D
		[CompilerGenerated]
		public static bool operator !=(Abi left, Abi right)
		{
			return !(left == right);
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x000578A9 File Offset: 0x00055AA9
		[CompilerGenerated]
		public static bool operator ==(Abi left, Abi right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x000578B3 File Offset: 0x00055AB3
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<global::System.ReadOnlyMemory<SpecialArgumentKind>>.Default.GetHashCode(this.<ArgumentOrder>k__BackingField) * -1521134295 + EqualityComparer<Classifier>.Default.GetHashCode(this.<Classifier>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<ReturnsReturnBuffer>k__BackingField);
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x000578F3 File Offset: 0x00055AF3
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is Abi && this.Equals((Abi)obj);
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x0005790C File Offset: 0x00055B0C
		[CompilerGenerated]
		public bool Equals(Abi other)
		{
			return EqualityComparer<global::System.ReadOnlyMemory<SpecialArgumentKind>>.Default.Equals(this.<ArgumentOrder>k__BackingField, other.<ArgumentOrder>k__BackingField) && EqualityComparer<Classifier>.Default.Equals(this.<Classifier>k__BackingField, other.<Classifier>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<ReturnsReturnBuffer>k__BackingField, other.<ReturnsReturnBuffer>k__BackingField);
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x00057961 File Offset: 0x00055B61
		[CompilerGenerated]
		public void Deconstruct(out global::System.ReadOnlyMemory<SpecialArgumentKind> ArgumentOrder, [Nullable(1)] out Classifier Classifier, out bool ReturnsReturnBuffer)
		{
			ArgumentOrder = this.ArgumentOrder;
			Classifier = this.Classifier;
			ReturnsReturnBuffer = this.ReturnsReturnBuffer;
		}
	}
}
