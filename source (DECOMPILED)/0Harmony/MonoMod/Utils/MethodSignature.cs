using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using MonoMod.Logs;

namespace MonoMod.Utils
{
	// Token: 0x020008A4 RID: 2212
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class MethodSignature : IEquatable<MethodSignature>, IDebugFormattable
	{
		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06002D61 RID: 11617 RVA: 0x0009CB1D File Offset: 0x0009AD1D
		public Type ReturnType { get; }

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x0009CB25 File Offset: 0x0009AD25
		public int ParameterCount
		{
			get
			{
				return this.parameters.Length;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06002D63 RID: 11619 RVA: 0x0009CB2F File Offset: 0x0009AD2F
		public IEnumerable<Type> Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x0009CB37 File Offset: 0x0009AD37
		[Nullable(2)]
		public Type FirstParameter
		{
			[NullableContext(2)]
			get
			{
				if (this.parameters.Length < 1)
				{
					return null;
				}
				return this.parameters[0];
			}
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x0009CB4E File Offset: 0x0009AD4E
		public MethodSignature(Type returnType, Type[] parameters)
		{
			this.ReturnType = returnType;
			this.parameters = parameters;
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x0009CB64 File Offset: 0x0009AD64
		public MethodSignature(Type returnType, IEnumerable<Type> parameters)
		{
			this.ReturnType = returnType;
			this.parameters = parameters.ToArray<Type>();
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x0009CB7F File Offset: 0x0009AD7F
		public MethodSignature(MethodBase method)
			: this(method, false)
		{
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x0009CB8C File Offset: 0x0009AD8C
		public MethodSignature(MethodBase method, bool ignoreThis)
		{
			MethodInfo methodInfo = method as MethodInfo;
			this.ReturnType = ((methodInfo != null) ? methodInfo.ReturnType : null) ?? typeof(void);
			int num = ((ignoreThis || method.IsStatic) ? 0 : 1);
			ParameterInfo[] array = method.GetParameters();
			this.parameters = new Type[array.Length + num];
			for (int i = num; i < this.parameters.Length; i++)
			{
				this.parameters[i] = array[i - num].ParameterType;
			}
			if (!ignoreThis && !method.IsStatic)
			{
				this.parameters[0] = method.GetThisParamType();
			}
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x0009CC2A File Offset: 0x0009AE2A
		public static MethodSignature ForMethod(MethodBase method)
		{
			return MethodSignature.ForMethod(method, false);
		}

		// Token: 0x06002D6A RID: 11626 RVA: 0x0009CC34 File Offset: 0x0009AE34
		public static MethodSignature ForMethod(MethodBase method, bool ignoreThis)
		{
			return (ignoreThis ? MethodSignature.noThisSigMap : MethodSignature.thisSigMap).GetValue(method, (MethodBase m) => new MethodSignature(m, ignoreThis));
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x0009CC74 File Offset: 0x0009AE74
		public bool IsCompatibleWith(MethodSignature other)
		{
			Helpers.ThrowIfArgumentNull<MethodSignature>(other, "other");
			return this == other || (this.ReturnType.IsCompatible(other.ReturnType) && this.parameters.SequenceEqual<Type>(other.Parameters, MethodSignature.CompatableComparer.Instance));
		}

		// Token: 0x06002D6C RID: 11628 RVA: 0x0009CCB2 File Offset: 0x0009AEB2
		public DynamicMethodDefinition CreateDmd(string name)
		{
			return new DynamicMethodDefinition(name, this.ReturnType, this.parameters);
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x0009CCC8 File Offset: 0x0009AEC8
		public override string ToString()
		{
			int num = 2 + this.parameters.Length - 1;
			int num2 = 1 + this.parameters.Length;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(num, num2);
			defaultInterpolatedStringHandler.AppendFormatted<Type>(this.ReturnType);
			defaultInterpolatedStringHandler.AppendLiteral(" (");
			for (int i = 0; i < this.parameters.Length; i++)
			{
				if (i != 0)
				{
					defaultInterpolatedStringHandler.AppendLiteral(", ");
				}
				defaultInterpolatedStringHandler.AppendFormatted<Type>(this.parameters[i]);
			}
			defaultInterpolatedStringHandler.AppendLiteral(")");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x06002D6E RID: 11630 RVA: 0x0009CD54 File Offset: 0x0009AF54
		[NullableContext(0)]
		unsafe bool IDebugFormattable.TryFormatInto(global::System.Span<char> span, out int wrote)
		{
			wrote = 0;
			global::System.Span<char> span2 = span;
			global::System.Span<char> span3 = span2;
			bool flag;
			FormatIntoInterpolatedStringHandler formatIntoInterpolatedStringHandler = new FormatIntoInterpolatedStringHandler(2, 1, span2, out flag);
			if (flag && formatIntoInterpolatedStringHandler.AppendFormatted<Type>(this.ReturnType))
			{
				formatIntoInterpolatedStringHandler.AppendLiteral(" (");
			}
			int num;
			if (!DebugFormatter.Into(span3, out num, ref formatIntoInterpolatedStringHandler))
			{
				return false;
			}
			wrote += num;
			for (int i = 0; i < this.parameters.Length; i++)
			{
				if (i != 0)
				{
					if (!", ".AsSpan().TryCopyTo(span.Slice(wrote)))
					{
						return false;
					}
					wrote += 2;
				}
				span2 = span;
				global::System.Span<char> span4 = span2;
				formatIntoInterpolatedStringHandler = new FormatIntoInterpolatedStringHandler(0, 1, span2, out flag);
				if (flag)
				{
					formatIntoInterpolatedStringHandler.AppendFormatted<Type>(this.parameters[i]);
				}
				if (!DebugFormatter.Into(span4, out num, ref formatIntoInterpolatedStringHandler))
				{
					return false;
				}
				wrote += num;
			}
			if (span.Slice(wrote).Length < 1)
			{
				return false;
			}
			int num2 = wrote;
			wrote = num2 + 1;
			*span[num2] = ')';
			return true;
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x0009CE4D File Offset: 0x0009B04D
		[NullableContext(2)]
		public bool Equals(MethodSignature other)
		{
			return other != null && (this == other || (this.ReturnType.Equals(other.ReturnType) && this.Parameters.SequenceEqual<Type>(other.Parameters)));
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x0009CE80 File Offset: 0x0009B080
		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			MethodSignature methodSignature = obj as MethodSignature;
			return methodSignature != null && this.Equals(methodSignature);
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x0009CEA0 File Offset: 0x0009B0A0
		public override int GetHashCode()
		{
			HashCode hashCode = default(HashCode);
			hashCode.Add<Type>(this.ReturnType);
			hashCode.Add<int>(this.parameters.Length);
			foreach (Type type in this.parameters)
			{
				hashCode.Add<Type>(type);
			}
			return hashCode.ToHashCode();
		}

		// Token: 0x04003A77 RID: 14967
		private readonly Type[] parameters;

		// Token: 0x04003A78 RID: 14968
		private static readonly ConditionalWeakTable<MethodBase, MethodSignature> thisSigMap = new ConditionalWeakTable<MethodBase, MethodSignature>();

		// Token: 0x04003A79 RID: 14969
		private static readonly ConditionalWeakTable<MethodBase, MethodSignature> noThisSigMap = new ConditionalWeakTable<MethodBase, MethodSignature>();

		// Token: 0x020008A5 RID: 2213
		[Nullable(0)]
		private sealed class CompatableComparer : IEqualityComparer<Type>
		{
			// Token: 0x06002D73 RID: 11635 RVA: 0x0009CF0F File Offset: 0x0009B10F
			[NullableContext(2)]
			public bool Equals(Type x, Type y)
			{
				return x == y || (x != null && y != null && x.IsCompatible(y));
			}

			// Token: 0x06002D74 RID: 11636 RVA: 0x00003BBE File Offset: 0x00001DBE
			public int GetHashCode([DisallowNull] Type obj)
			{
				throw new NotSupportedException();
			}

			// Token: 0x04003A7A RID: 14970
			public static readonly MethodSignature.CompatableComparer Instance = new MethodSignature.CompatableComparer();
		}
	}
}
