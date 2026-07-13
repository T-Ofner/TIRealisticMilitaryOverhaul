using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000111 RID: 273
	// (Invoke) Token: 0x060009D1 RID: 2513
	[TypeForwardedFrom("System.Core, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=b77a5c561934e089")]
	public delegate TResult Func<in T, out TResult>(T arg);
}
