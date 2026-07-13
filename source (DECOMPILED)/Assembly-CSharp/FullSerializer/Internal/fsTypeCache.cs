using System;
using System.Collections.Generic;
using System.Reflection;

namespace FullSerializer.Internal
{
	// Token: 0x02000481 RID: 1153
	public static class fsTypeCache
	{
		// Token: 0x060018B4 RID: 6324 RVA: 0x0007F7B0 File Offset: 0x0007D9B0
		static fsTypeCache()
		{
			Type typeFromHandle = typeof(fsTypeCache);
			lock (typeFromHandle)
			{
				fsTypeCache._assembliesByName = new Dictionary<string, Assembly>();
				fsTypeCache._assembliesByIndex = new List<Assembly>();
				foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
				{
					fsTypeCache._assembliesByName[assembly.FullName] = assembly;
					fsTypeCache._assembliesByIndex.Add(assembly);
				}
				fsTypeCache._cachedTypes = new Dictionary<string, Type>();
				AppDomain.CurrentDomain.AssemblyLoad += fsTypeCache.OnAssemblyLoaded;
			}
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x0007F86C File Offset: 0x0007DA6C
		private static void OnAssemblyLoaded(object sender, AssemblyLoadEventArgs args)
		{
			Type typeFromHandle = typeof(fsTypeCache);
			lock (typeFromHandle)
			{
				fsTypeCache._assembliesByName[args.LoadedAssembly.FullName] = args.LoadedAssembly;
				fsTypeCache._assembliesByIndex.Add(args.LoadedAssembly);
				fsTypeCache._cachedTypes = new Dictionary<string, Type>();
			}
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x0007F8E0 File Offset: 0x0007DAE0
		private static bool TryDirectTypeLookup(string assemblyName, string typeName, out Type type)
		{
			Assembly assembly;
			if (assemblyName != null && fsTypeCache._assembliesByName.TryGetValue(assemblyName, out assembly))
			{
				type = assembly.GetType(typeName, false);
				return type != null;
			}
			type = null;
			return false;
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x0007F918 File Offset: 0x0007DB18
		private static bool TryIndirectTypeLookup(string typeName, out Type type)
		{
			for (int i = 0; i < fsTypeCache._assembliesByIndex.Count; i++)
			{
				Assembly assembly = fsTypeCache._assembliesByIndex[i];
				type = assembly.GetType(typeName);
				if (type != null)
				{
					return true;
				}
			}
			for (int i = 0; i < fsTypeCache._assembliesByIndex.Count; i++)
			{
				foreach (Type type2 in fsTypeCache._assembliesByIndex[i].GetTypes())
				{
					if (type2.FullName == typeName)
					{
						type = type2;
						return true;
					}
				}
			}
			type = null;
			return false;
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x0007F9AD File Offset: 0x0007DBAD
		public static void Reset()
		{
			fsTypeCache._cachedTypes = new Dictionary<string, Type>();
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x0007F9B9 File Offset: 0x0007DBB9
		public static Type GetType(string name)
		{
			return fsTypeCache.GetType(name, null);
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x0007F9C4 File Offset: 0x0007DBC4
		public static Type GetType(string name, string assemblyHint)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			Type typeFromHandle = typeof(fsTypeCache);
			Type type2;
			lock (typeFromHandle)
			{
				Type type;
				if (!fsTypeCache._cachedTypes.TryGetValue(name, out type))
				{
					if (!fsTypeCache.TryDirectTypeLookup(assemblyHint, name, out type))
					{
						fsTypeCache.TryIndirectTypeLookup(name, out type);
					}
					fsTypeCache._cachedTypes[name] = type;
				}
				type2 = type;
			}
			return type2;
		}

		// Token: 0x040015BA RID: 5562
		private static Dictionary<string, Type> _cachedTypes = new Dictionary<string, Type>();

		// Token: 0x040015BB RID: 5563
		private static Dictionary<string, Assembly> _assembliesByName;

		// Token: 0x040015BC RID: 5564
		private static List<Assembly> _assembliesByIndex;
	}
}
