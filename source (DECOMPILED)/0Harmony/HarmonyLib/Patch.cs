using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace HarmonyLib
{
	// Token: 0x02000080 RID: 128
	[Serializable]
	public class Patch : IComparable
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000DCE4 File Offset: 0x0000BEE4
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000DD7C File Offset: 0x0000BF7C
		public MethodInfo PatchMethod
		{
			get
			{
				if (this.patchMethod == null)
				{
					Module module = (from a in AppDomain.CurrentDomain.GetAssemblies()
						where !a.FullName.StartsWith("Microsoft.VisualStudio")
						select a).SelectMany<Assembly, Module>((Assembly a) => a.GetLoadedModules()).First<Module>((Module m) => m.ModuleVersionId.ToString() == this.moduleGUID);
					this.patchMethod = (MethodInfo)module.ResolveMethod(this.methodToken);
				}
				return this.patchMethod;
			}
			set
			{
				this.patchMethod = value;
				this.methodToken = this.patchMethod.MetadataToken;
				this.moduleGUID = this.patchMethod.Module.ModuleVersionId.ToString();
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000DDC8 File Offset: 0x0000BFC8
		public Patch(MethodInfo patch, int index, string owner, int priority, string[] before, string[] after, bool debug)
		{
			if (patch is DynamicMethod)
			{
				throw new Exception("Cannot directly reference dynamic method \"" + patch.FullDescription() + "\" in Harmony. Use a factory method instead that will return the dynamic method.");
			}
			this.index = index;
			this.owner = owner;
			this.priority = ((priority == -1) ? 400 : priority);
			this.before = before ?? Array.Empty<string>();
			this.after = after ?? Array.Empty<string>();
			this.debug = debug;
			this.PatchMethod = patch;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000DE51 File Offset: 0x0000C051
		public Patch(HarmonyMethod method, int index, string owner)
			: this(method.method, index, owner, method.priority, method.before, method.after, method.debug.GetValueOrDefault())
		{
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000DE80 File Offset: 0x0000C080
		internal Patch(int index, string owner, int priority, string[] before, string[] after, bool debug, int methodToken, string moduleGUID)
		{
			this.index = index;
			this.owner = owner;
			this.priority = ((priority == -1) ? 400 : priority);
			this.before = before ?? Array.Empty<string>();
			this.after = after ?? Array.Empty<string>();
			this.debug = debug;
			this.methodToken = methodToken;
			this.moduleGUID = moduleGUID;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000DEF0 File Offset: 0x0000C0F0
		public MethodInfo GetMethod(MethodBase original)
		{
			MethodInfo methodInfo = this.PatchMethod;
			if (methodInfo.ReturnType != typeof(DynamicMethod) && methodInfo.ReturnType != typeof(MethodInfo))
			{
				return methodInfo;
			}
			if (!methodInfo.IsStatic)
			{
				return methodInfo;
			}
			ParameterInfo[] parameters = methodInfo.GetParameters();
			if (parameters.Length != 1)
			{
				return methodInfo;
			}
			if (parameters[0].ParameterType != typeof(MethodBase))
			{
				return methodInfo;
			}
			return methodInfo.Invoke(null, new object[] { original }) as MethodInfo;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000DF7E File Offset: 0x0000C17E
		public override bool Equals(object obj)
		{
			return obj != null && obj is Patch && this.PatchMethod == ((Patch)obj).PatchMethod;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000DFA3 File Offset: 0x0000C1A3
		public int CompareTo(object obj)
		{
			return PatchInfoSerialization.PriorityComparer(obj, this.index, this.priority);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000DFB7 File Offset: 0x0000C1B7
		public override int GetHashCode()
		{
			return this.PatchMethod.GetHashCode();
		}

		// Token: 0x04000165 RID: 357
		public readonly int index;

		// Token: 0x04000166 RID: 358
		public readonly string owner;

		// Token: 0x04000167 RID: 359
		public readonly int priority;

		// Token: 0x04000168 RID: 360
		public readonly string[] before;

		// Token: 0x04000169 RID: 361
		public readonly string[] after;

		// Token: 0x0400016A RID: 362
		public readonly bool debug;

		// Token: 0x0400016B RID: 363
		[NonSerialized]
		private MethodInfo patchMethod;

		// Token: 0x0400016C RID: 364
		private int methodToken;

		// Token: 0x0400016D RID: 365
		private string moduleGUID;
	}
}
