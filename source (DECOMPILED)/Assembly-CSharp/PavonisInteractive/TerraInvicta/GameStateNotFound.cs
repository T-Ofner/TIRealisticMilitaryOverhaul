using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000714 RID: 1812
	public class GameStateNotFound : Exception
	{
		// Token: 0x06002BB3 RID: 11187 RVA: 0x000EF17D File Offset: 0x000ED37D
		public GameStateNotFound(GameStateID ID, Type type)
			: base(string.Format("Could not find game state: {0}({1}) [{2}]", type.Name, ID, GameStateManager.FindType(ID).Name))
		{
		}

		// Token: 0x040020F8 RID: 8440
		private const string ExceptionMessage = "Could not find game state: {0}({1}) [{2}]";
	}
}
