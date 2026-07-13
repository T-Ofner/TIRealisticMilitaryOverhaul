using System;
using System.Collections.Generic;
using FullSerializer;
using FullSerializer.Internal;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007CE RID: 1998
	public class TIGameStateConverter : fsReflectedConverter
	{
		// Token: 0x0600480E RID: 18446 RVA: 0x001D96B2 File Offset: 0x001D78B2
		public static void Reset()
		{
			TIGameStateConverter.gamestates.Clear();
			TIGameStateConverter.gameStateDepth = 0;
		}

		// Token: 0x0600480F RID: 18447 RVA: 0x001D96C4 File Offset: 0x001D78C4
		public override object CreateInstance(fsData data, Type storageType)
		{
			return Activator.CreateInstance(storageType);
		}

		// Token: 0x06004810 RID: 18448 RVA: 0x001D96CC File Offset: 0x001D78CC
		public override bool RequestCycleSupport(Type storageType)
		{
			return false;
		}

		// Token: 0x06004811 RID: 18449 RVA: 0x001D96CF File Offset: 0x001D78CF
		public override bool CanProcess(Type type)
		{
			return typeof(TIGameState).IsAssignableFrom(type);
		}

		// Token: 0x06004812 RID: 18450 RVA: 0x001D96E4 File Offset: 0x001D78E4
		public fsResult DeserializeGameStateFromID(fsData data, ref object instance)
		{
			fsResult fsResult = fsResult.Success;
			object obj = null;
			fsResult fsResult2 = this.Serializer.TryDeserialize(data, typeof(GameStateID), ref obj);
			fsResult fsResult3;
			fsResult = (fsResult3 = fsResult + fsResult2);
			if (fsResult3.Failed)
			{
				return fsResult;
			}
			GameStateID gameStateID = (GameStateID)obj;
			TIGameState tigameState;
			if (!TIGameStateConverter.gamestates.TryGetValue(gameStateID, out tigameState))
			{
				TIGameState tigameState2 = (TIGameState)instance;
				tigameState2.ID = gameStateID;
				TIGameStateConverter.gamestates[gameStateID] = tigameState2;
			}
			else
			{
				instance = tigameState;
			}
			return fsResult;
		}

		// Token: 0x06004813 RID: 18451 RVA: 0x001D9764 File Offset: 0x001D7964
		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			Dictionary<string, fsData> asDictionary = data.AsDictionary;
			fsData fsData;
			if (!asDictionary.TryGetValue("ID", out fsData) || !fsData.IsDictionary)
			{
				if (!asDictionary.ContainsKey("value"))
				{
					return fsResult.Fail("Invalid GameState reference. No GameStateID found");
				}
				fsData = data;
			}
			fsResult fsResult = this.DeserializeGameStateFromID(fsData, ref instance);
			if (data == fsData)
			{
				return fsResult;
			}
			return fsResult + base.TryDeserialize(data, ref instance, storageType);
		}

		// Token: 0x06004814 RID: 18452 RVA: 0x001D97D0 File Offset: 0x001D79D0
		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			fsResult fsResult;
			try
			{
				TIGameStateConverter.gameStateDepth++;
				if (TIGameStateConverter.gameStateDepth > 1)
				{
					fsResult = this.Serializer.TrySerialize(typeof(GameStateID), ((TIGameState)instance).ID, out serialized);
				}
				else
				{
					fsResult = base.TrySerialize(instance, out serialized, storageType);
				}
			}
			finally
			{
				TIGameStateConverter.gameStateDepth--;
			}
			return fsResult;
		}

		// Token: 0x0400292D RID: 10541
		private static Dictionary<GameStateID, TIGameState> gamestates = new Dictionary<GameStateID, TIGameState>();

		// Token: 0x0400292E RID: 10542
		private static int gameStateDepth = 0;
	}
}
