using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace HarmonyLib
{
	// Token: 0x0200007B RID: 123
	[Serializable]
	public class PatchInfo
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000D8D4 File Offset: 0x0000BAD4
		public bool Debugging
		{
			get
			{
				if (!this.prefixes.Any<Patch>((Patch p) => p.debug))
				{
					if (!this.postfixes.Any<Patch>((Patch p) => p.debug))
					{
						if (!this.transpilers.Any<Patch>((Patch p) => p.debug))
						{
							return this.finalizers.Any<Patch>((Patch p) => p.debug);
						}
					}
				}
				return true;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D994 File Offset: 0x0000BB94
		internal void AddPrefixes(string owner, params HarmonyMethod[] methods)
		{
			this.prefixes = PatchInfo.Add(owner, methods, this.prefixes);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000D9AC File Offset: 0x0000BBAC
		[Obsolete("This method only exists for backwards compatibility since the class is public.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddPrefix(MethodInfo patch, string owner, int priority, string[] before, string[] after, bool debug)
		{
			this.AddPrefixes(owner, new HarmonyMethod[]
			{
				new HarmonyMethod(patch, priority, before, after, new bool?(debug))
			});
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000D9DB File Offset: 0x0000BBDB
		public void RemovePrefix(string owner)
		{
			this.prefixes = PatchInfo.Remove(owner, this.prefixes);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000D9EF File Offset: 0x0000BBEF
		internal void AddPostfixes(string owner, params HarmonyMethod[] methods)
		{
			this.postfixes = PatchInfo.Add(owner, methods, this.postfixes);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000DA04 File Offset: 0x0000BC04
		[Obsolete("This method only exists for backwards compatibility since the class is public.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddPostfix(MethodInfo patch, string owner, int priority, string[] before, string[] after, bool debug)
		{
			this.AddPostfixes(owner, new HarmonyMethod[]
			{
				new HarmonyMethod(patch, priority, before, after, new bool?(debug))
			});
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000DA33 File Offset: 0x0000BC33
		public void RemovePostfix(string owner)
		{
			this.postfixes = PatchInfo.Remove(owner, this.postfixes);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000DA47 File Offset: 0x0000BC47
		internal void AddTranspilers(string owner, params HarmonyMethod[] methods)
		{
			this.transpilers = PatchInfo.Add(owner, methods, this.transpilers);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000DA5C File Offset: 0x0000BC5C
		[Obsolete("This method only exists for backwards compatibility since the class is public.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddTranspiler(MethodInfo patch, string owner, int priority, string[] before, string[] after, bool debug)
		{
			this.AddTranspilers(owner, new HarmonyMethod[]
			{
				new HarmonyMethod(patch, priority, before, after, new bool?(debug))
			});
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000DA8B File Offset: 0x0000BC8B
		public void RemoveTranspiler(string owner)
		{
			this.transpilers = PatchInfo.Remove(owner, this.transpilers);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000DA9F File Offset: 0x0000BC9F
		internal void AddFinalizers(string owner, params HarmonyMethod[] methods)
		{
			this.finalizers = PatchInfo.Add(owner, methods, this.finalizers);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000DAB4 File Offset: 0x0000BCB4
		[Obsolete("This method only exists for backwards compatibility since the class is public.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddFinalizer(MethodInfo patch, string owner, int priority, string[] before, string[] after, bool debug)
		{
			this.AddFinalizers(owner, new HarmonyMethod[]
			{
				new HarmonyMethod(patch, priority, before, after, new bool?(debug))
			});
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000DAE3 File Offset: 0x0000BCE3
		public void RemoveFinalizer(string owner)
		{
			this.finalizers = PatchInfo.Remove(owner, this.finalizers);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000DAF8 File Offset: 0x0000BCF8
		public void RemovePatch(MethodInfo patch)
		{
			this.prefixes = this.prefixes.Where<Patch>((Patch p) => p.PatchMethod != patch).ToArray<Patch>();
			this.postfixes = this.postfixes.Where<Patch>((Patch p) => p.PatchMethod != patch).ToArray<Patch>();
			this.transpilers = this.transpilers.Where<Patch>((Patch p) => p.PatchMethod != patch).ToArray<Patch>();
			this.finalizers = this.finalizers.Where<Patch>((Patch p) => p.PatchMethod != patch).ToArray<Patch>();
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000DB9C File Offset: 0x0000BD9C
		private static Patch[] Add(string owner, HarmonyMethod[] add, Patch[] current)
		{
			if (add.Length == 0)
			{
				return current;
			}
			int initialIndex = current.Length;
			List<Patch> list = new List<Patch>();
			list.AddRange(current);
			list.AddRange(add.Where<HarmonyMethod>((HarmonyMethod method) => method != null).Select<HarmonyMethod, Patch>((HarmonyMethod method, int i) => new Patch(method, i + initialIndex, owner)));
			return list.ToArray();
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000DC14 File Offset: 0x0000BE14
		private static Patch[] Remove(string owner, Patch[] current)
		{
			if (!(owner == "*"))
			{
				return current.Where<Patch>((Patch patch) => patch.owner != owner).ToArray<Patch>();
			}
			return Array.Empty<Patch>();
		}

		// Token: 0x04000157 RID: 343
		public Patch[] prefixes = Array.Empty<Patch>();

		// Token: 0x04000158 RID: 344
		public Patch[] postfixes = Array.Empty<Patch>();

		// Token: 0x04000159 RID: 345
		public Patch[] transpilers = Array.Empty<Patch>();

		// Token: 0x0400015A RID: 346
		public Patch[] finalizers = Array.Empty<Patch>();
	}
}
