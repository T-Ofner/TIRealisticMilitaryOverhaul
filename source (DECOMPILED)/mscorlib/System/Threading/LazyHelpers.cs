using System;

namespace System.Threading
{
	// Token: 0x02000459 RID: 1113
	internal static class LazyHelpers<T>
	{
		// Token: 0x06003530 RID: 13616 RVA: 0x000C4AF4 File Offset: 0x000C2CF4
		private static T ActivatorFactorySelector()
		{
			T t;
			try
			{
				t = (T)((object)Activator.CreateInstance(typeof(T)));
			}
			catch (MissingMethodException)
			{
				throw new MissingMemberException(Environment.GetResourceString("The lazily-initialized type does not have a public, parameterless constructor."));
			}
			return t;
		}

		// Token: 0x04001C57 RID: 7255
		internal static Func<T> s_activatorFactorySelector = new Func<T>(LazyHelpers<T>.ActivatorFactorySelector);
	}
}
