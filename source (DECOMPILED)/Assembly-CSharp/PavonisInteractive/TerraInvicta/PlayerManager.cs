using System;
using PavonisInteractive.TerraInvicta.Entities;
using UnityEngine;
using Zenject;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020006E3 RID: 1763
	public class PlayerManager : MonoBehaviour
	{
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06002903 RID: 10499 RVA: 0x000DACA3 File Offset: 0x000D8EA3
		private GameObjectDictionary<GameStateID> container
		{
			get
			{
				if (this._container == null)
				{
					this._container = new GameObjectDictionary<GameStateID>("Player Container");
				}
				return this._container;
			}
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x000DACC3 File Offset: 0x000D8EC3
		[Inject]
		public void Construct(Player.Factory playerFactory)
		{
			this.factory = playerFactory;
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x000DACCC File Offset: 0x000D8ECC
		public GameObject FindPlayer(GameStateID playerID)
		{
			return this.container[playerID];
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x000DACDC File Offset: 0x000D8EDC
		public Player FindPlayerComponent(TIFactionState faction)
		{
			GameObject gameObject = this.FindPlayer(faction.player.ID);
			if (gameObject != null)
			{
				return gameObject.GetComponent<Player>();
			}
			return null;
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x000DAD0C File Offset: 0x000D8F0C
		public bool TryFindPlayer(GameStateID ID, out GameObject gameObject)
		{
			return this.container.TryFind(ID, out gameObject);
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x000DAD1C File Offset: 0x000D8F1C
		public void RemovePlayer(GameStateID playerID)
		{
			if (!this.container.Remove(playerID, true))
			{
				Debug.LogWarning("Attempting to remove player for PlayerID: " + ((int)playerID).ToString() + " does not exist.");
				return;
			}
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x000DAD5B File Offset: 0x000D8F5B
		public void Initialize()
		{
			Log.Time("<color=#00cc00>LoadTime:</color> Load Players", delegate
			{
				this.container.Clear(true);
				foreach (TIPlayerState tiplayerState in GameStateManager.IterateByClass<TIPlayerState>(false))
				{
					TIFactionState faction = tiplayerState.faction;
					Player player = this.factory.Create(tiplayerState);
					player.gameObject.name = tiplayerState.name;
					if (!this.container.Add(tiplayerState.ID, player.gameObject, false, false))
					{
						Debug.LogWarning("Attempting to add player for PlayerID: " + ((int)tiplayerState.ID).ToString() + " that has already been created.");
					}
				}
			}, true, true);
		}

		// Token: 0x04001F1C RID: 7964
		private Player.Factory factory;

		// Token: 0x04001F1D RID: 7965
		private GameObjectDictionary<GameStateID> _container;
	}
}
