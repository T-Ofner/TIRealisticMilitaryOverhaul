using System;
using System.Text;
using System.Threading;
using Mono.Cecil.Metadata;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x020001C7 RID: 455
	internal sealed class ArrayType : TypeSpecification
	{
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x0001B770 File Offset: 0x00019970
		public Collection<ArrayDimension> Dimensions
		{
			get
			{
				if (this.dimensions != null)
				{
					return this.dimensions;
				}
				Interlocked.CompareExchange<Collection<ArrayDimension>>(ref this.dimensions, new Collection<ArrayDimension> { default(ArrayDimension) }, null);
				return this.dimensions;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0001B7B5 File Offset: 0x000199B5
		public int Rank
		{
			get
			{
				if (this.dimensions != null)
				{
					return this.dimensions.Count;
				}
				return 1;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x0001B7CC File Offset: 0x000199CC
		public bool IsVector
		{
			get
			{
				return this.dimensions == null || (this.dimensions.Count <= 1 && !this.dimensions[0].IsSized);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x0001908C File Offset: 0x0001728C
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x00019722 File Offset: 0x00017922
		public override bool IsValueType
		{
			get
			{
				return false;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x0001B80A File Offset: 0x00019A0A
		public override string Name
		{
			get
			{
				return base.Name + this.Suffix;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x0001B81D File Offset: 0x00019A1D
		public override string FullName
		{
			get
			{
				return base.FullName + this.Suffix;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0001B830 File Offset: 0x00019A30
		private string Suffix
		{
			get
			{
				if (this.IsVector)
				{
					return "[]";
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("[");
				for (int i = 0; i < this.dimensions.Count; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(this.dimensions[i].ToString());
				}
				stringBuilder.Append("]");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x000196B5 File Offset: 0x000178B5
		public override bool IsArray
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0001B8B6 File Offset: 0x00019AB6
		public ArrayType(TypeReference type)
			: base(type)
		{
			Mixin.CheckType(type);
			this.etype = Mono.Cecil.Metadata.ElementType.Array;
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0001B8D0 File Offset: 0x00019AD0
		public ArrayType(TypeReference type, int rank)
			: this(type)
		{
			Mixin.CheckType(type);
			if (rank == 1)
			{
				return;
			}
			this.dimensions = new Collection<ArrayDimension>(rank);
			for (int i = 0; i < rank; i++)
			{
				this.dimensions.Add(default(ArrayDimension));
			}
			this.etype = Mono.Cecil.Metadata.ElementType.Array;
		}

		// Token: 0x04000286 RID: 646
		private Collection<ArrayDimension> dimensions;
	}
}
