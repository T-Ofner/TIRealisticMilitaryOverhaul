using System;

namespace UnityModManagerNet
{
	/// <summary>
	/// Provides the Draw method for rendering fields. [0.18.0]
	/// </summary>
	// Token: 0x02000013 RID: 19
	public interface IDrawable
	{
		/// <summary>
		/// Called when values change. For sliders it is called too often.
		/// </summary>
		// Token: 0x06000074 RID: 116
		void OnChange();
	}
}
