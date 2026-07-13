using System;
using UnityEngine;

namespace UnityModManagerNet
{
	/// <summary>
	/// [0.29.0]
	/// </summary>
	// Token: 0x02000017 RID: 23
	[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
	public abstract class DrawPropertyAttribute : PropertyAttribute
	{
		// Token: 0x0600007B RID: 123 RVA: 0x00006F88 File Offset: 0x00005188
		public virtual void Draw()
		{
			throw new NotImplementedException();
		}
	}
}
