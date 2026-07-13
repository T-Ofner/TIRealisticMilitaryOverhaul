using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace HarmonyLib
{
	// Token: 0x02000085 RID: 133
	public class Patches
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000EE80 File Offset: 0x0000D080
		public ReadOnlyCollection<string> Owners
		{
			get
			{
				HashSet<string> hashSet = new HashSet<string>();
				hashSet.UnionWith(this.Prefixes.Select<Patch, string>((Patch p) => p.owner));
				hashSet.UnionWith(this.Postfixes.Select<Patch, string>((Patch p) => p.owner));
				hashSet.UnionWith(this.Transpilers.Select<Patch, string>((Patch p) => p.owner));
				hashSet.UnionWith(this.Finalizers.Select<Patch, string>((Patch p) => p.owner));
				return hashSet.ToList<string>().AsReadOnly();
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000EF60 File Offset: 0x0000D160
		public Patches(Patch[] prefixes, Patch[] postfixes, Patch[] transpilers, Patch[] finalizers)
		{
			if (prefixes == null)
			{
				prefixes = Array.Empty<Patch>();
			}
			if (postfixes == null)
			{
				postfixes = Array.Empty<Patch>();
			}
			if (transpilers == null)
			{
				transpilers = Array.Empty<Patch>();
			}
			if (finalizers == null)
			{
				finalizers = Array.Empty<Patch>();
			}
			this.Prefixes = prefixes.ToList<Patch>().AsReadOnly();
			this.Postfixes = postfixes.ToList<Patch>().AsReadOnly();
			this.Transpilers = transpilers.ToList<Patch>().AsReadOnly();
			this.Finalizers = finalizers.ToList<Patch>().AsReadOnly();
		}

		// Token: 0x04000182 RID: 386
		public readonly ReadOnlyCollection<Patch> Prefixes;

		// Token: 0x04000183 RID: 387
		public readonly ReadOnlyCollection<Patch> Postfixes;

		// Token: 0x04000184 RID: 388
		public readonly ReadOnlyCollection<Patch> Transpilers;

		// Token: 0x04000185 RID: 389
		public readonly ReadOnlyCollection<Patch> Finalizers;
	}
}
