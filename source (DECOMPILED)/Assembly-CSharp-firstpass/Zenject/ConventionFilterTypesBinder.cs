using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ModestTree;

namespace Zenject
{
	// Token: 0x0200002B RID: 43
	public class ConventionFilterTypesBinder : ConventionAssemblySelectionBinder
	{
		// Token: 0x06000163 RID: 355 RVA: 0x000045AF File Offset: 0x000027AF
		public ConventionFilterTypesBinder(ConventionBindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000045B8 File Offset: 0x000027B8
		public ConventionFilterTypesBinder DerivingFromOrEqual<T>()
		{
			return this.DerivingFromOrEqual(typeof(T));
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000045CC File Offset: 0x000027CC
		public ConventionFilterTypesBinder DerivingFromOrEqual(Type parentType)
		{
			base.BindInfo.AddTypeFilter((Type type) => type.DerivesFromOrEqual(parentType));
			return this;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000045FE File Offset: 0x000027FE
		public ConventionFilterTypesBinder DerivingFrom<T>()
		{
			return this.DerivingFrom(typeof(T));
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00004610 File Offset: 0x00002810
		public ConventionFilterTypesBinder DerivingFrom(Type parentType)
		{
			base.BindInfo.AddTypeFilter((Type type) => type.DerivesFrom(parentType));
			return this;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00004642 File Offset: 0x00002842
		public ConventionFilterTypesBinder WithAttribute<T>() where T : Attribute
		{
			return this.WithAttribute(typeof(T));
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00004654 File Offset: 0x00002854
		public ConventionFilterTypesBinder WithAttribute(Type attribute)
		{
			Assert.That(attribute.DerivesFrom<Attribute>());
			base.BindInfo.AddTypeFilter((Type t) => t.HasAttribute(new Type[] { attribute }));
			return this;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00004696 File Offset: 0x00002896
		public ConventionFilterTypesBinder WithoutAttribute<T>() where T : Attribute
		{
			return this.WithoutAttribute(typeof(T));
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000046A8 File Offset: 0x000028A8
		public ConventionFilterTypesBinder WithoutAttribute(Type attribute)
		{
			Assert.That(attribute.DerivesFrom<Attribute>());
			base.BindInfo.AddTypeFilter((Type t) => !t.HasAttribute(new Type[] { attribute }));
			return this;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000046EC File Offset: 0x000028EC
		public ConventionFilterTypesBinder WithAttributeWhere<T>(Func<T, bool> predicate) where T : Attribute
		{
			base.BindInfo.AddTypeFilter((Type t) => t.HasAttribute<T>() && t.AllAttributes<T>().All<T>(predicate));
			return this;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000471E File Offset: 0x0000291E
		public ConventionFilterTypesBinder Where(Func<Type, bool> predicate)
		{
			base.BindInfo.AddTypeFilter(predicate);
			return this;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000472D File Offset: 0x0000292D
		public ConventionFilterTypesBinder InNamespace(string ns)
		{
			return this.InNamespaces(new string[] { ns });
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000473F File Offset: 0x0000293F
		public ConventionFilterTypesBinder InNamespaces(params string[] namespaces)
		{
			return this.InNamespaces(namespaces);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00004748 File Offset: 0x00002948
		public ConventionFilterTypesBinder InNamespaces(IEnumerable<string> namespaces)
		{
			base.BindInfo.AddTypeFilter((Type t) => namespaces.Any<string>((string n) => ConventionFilterTypesBinder.IsInNamespace(t, n)));
			return this;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000477C File Offset: 0x0000297C
		public ConventionFilterTypesBinder WithSuffix(string suffix)
		{
			base.BindInfo.AddTypeFilter((Type t) => t.Name.EndsWith(suffix));
			return this;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000047B0 File Offset: 0x000029B0
		public ConventionFilterTypesBinder WithPrefix(string prefix)
		{
			base.BindInfo.AddTypeFilter((Type t) => t.Name.StartsWith(prefix));
			return this;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000047E2 File Offset: 0x000029E2
		public ConventionFilterTypesBinder MatchingRegex(string pattern)
		{
			return this.MatchingRegex(pattern, RegexOptions.None);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000047EC File Offset: 0x000029EC
		public ConventionFilterTypesBinder MatchingRegex(string pattern, RegexOptions options)
		{
			return this.MatchingRegex(new Regex(pattern, options));
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000047FC File Offset: 0x000029FC
		public ConventionFilterTypesBinder MatchingRegex(Regex regex)
		{
			base.BindInfo.AddTypeFilter((Type t) => regex.IsMatch(t.Name));
			return this;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00004830 File Offset: 0x00002A30
		private static bool IsInNamespace(Type type, string requiredNs)
		{
			string text = type.Namespace ?? "";
			return requiredNs.Length <= text.Length && text.StartsWith(requiredNs) && (text.Length == requiredNs.Length || text[requiredNs.Length] == '.');
		}
	}
}
