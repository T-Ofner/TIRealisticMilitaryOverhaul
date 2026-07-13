using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000913 RID: 2323
	[ComVisible(true)]
	public sealed class ExtensibleClassFactory
	{
		// Token: 0x060055DA RID: 21978 RVA: 0x00002111 File Offset: 0x00000311
		private ExtensibleClassFactory()
		{
		}

		// Token: 0x060055DB RID: 21979 RVA: 0x00129672 File Offset: 0x00127872
		internal static ObjectCreationDelegate GetObjectCreationCallback(Type t)
		{
			return ExtensibleClassFactory.hashtable[t] as ObjectCreationDelegate;
		}

		// Token: 0x060055DC RID: 21980 RVA: 0x00129684 File Offset: 0x00127884
		public static void RegisterObjectCreationCallback(ObjectCreationDelegate callback)
		{
			int i = 1;
			StackTrace stackTrace = new StackTrace(false);
			while (i < stackTrace.FrameCount)
			{
				MethodBase method = stackTrace.GetFrame(i).GetMethod();
				if (method.MemberType == MemberTypes.Constructor && method.IsStatic)
				{
					ExtensibleClassFactory.hashtable.Add(method.DeclaringType, callback);
					return;
				}
				i++;
			}
			throw new InvalidOperationException("RegisterObjectCreationCallback must be called from .cctor of class derived from ComImport type.");
		}

		// Token: 0x04002D9D RID: 11677
		private static readonly Hashtable hashtable = new Hashtable();
	}
}
