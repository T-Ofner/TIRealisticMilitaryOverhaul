using System;
using System.Collections.Generic;
using System.Text;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000712 RID: 1810
	public static class Throw
	{
		// Token: 0x06002BAE RID: 11182 RVA: 0x000EF0A9 File Offset: 0x000ED2A9
		public static void CollectionItemMissing<T>(TIGameState target, T source, ICollection<T> collection, string collectionName) where T : TIGameState
		{
			Throw.builder.Clear();
			Throw.builder.AppendLine(string.Format("{0} does not contain {1} in {2}", target, source, collectionName));
			Throw.BuildCollectionStrings<T>(collection);
			throw new CollectionItemMissing(Throw.builder.ToString());
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x000EF0E8 File Offset: 0x000ED2E8
		public static void Null<T>(string name)
		{
			throw new ArgumentNullException(name, typeof(T).Name);
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x000EF100 File Offset: 0x000ED300
		private static void BuildCollectionStrings<T>(ICollection<T> collection) where T : TIGameState
		{
			int num = 0;
			foreach (T t in collection)
			{
				Throw.builder.AppendLine(string.Format("{0}: {1}", num++, t));
			}
		}

		// Token: 0x040020F7 RID: 8439
		private static readonly StringBuilder builder = new StringBuilder();
	}
}
