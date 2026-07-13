using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000556 RID: 1366
	public interface IGamestateInitializedVisualizer<T> : IGamestateInitializedVisualizer where T : TIGameState
	{
		// Token: 0x06002421 RID: 9249
		void Initialize(T state);
	}
}
