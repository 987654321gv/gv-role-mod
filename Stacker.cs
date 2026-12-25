using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;

// Token: 0x020000F1 RID: 241
public class Stacker : ModdedCasinoRoleData
{
	// Token: 0x1700017B RID: 379
	// (get) Token: 0x060005FA RID: 1530 RVA: 0x0000403A File Offset: 0x0000223A
	public static ID ID { get; } = new ID("gvRolesMod", "Stacker");

	// Token: 0x060005FB RID: 1531 RVA: 0x00003F47 File Offset: 0x00002147
	public Stacker(global::System.Random _random)
		: base(_random)
	{
	}

	// Token: 0x060005FC RID: 1532 RVA: 0x00003F50 File Offset: 0x00002150
	public Stacker(global::System.Random _random, RoleData _true_self)
		: base(_random, _true_self)
	{
	}

	// Token: 0x060005FD RID: 1533 RVA: 0x00003F5A File Offset: 0x0000215A
	public Stacker(int _address, Vector2Int _board_position, global::System.Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
		: base(_address, _board_position, _random, _true_self, _special_flags)
	{
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x00004041 File Offset: 0x00002241
	public Stacker(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, global::System.Random _random, Func<RoleDataSave, RoleData> _from_save)
		: base(_save, _info, _disguise, _random, _from_save)
	{
	}

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x060005FF RID: 1535 RVA: 0x00004050 File Offset: 0x00002250
	public override Roles role
	{
		get
		{
			return Stacker.roleValue;
		}
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06000600 RID: 1536 RVA: 0x00004057 File Offset: 0x00002257
	public override string english_name
	{
		get
		{
			return "Stacker";
		}
	}

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x06000601 RID: 1537 RVA: 0x00012E50 File Offset: 0x00011050
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"When a ",
				Keywords.CARD.toString(),
				" is drawn, I might replace it with a ",
				Keywords.JOKER.toString(),
				". ",
				TextHelper.iLieAndPretendNotInPlay,
				"."
			});
		}
	}

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x06000602 RID: 1538 RVA: 0x00012EAC File Offset: 0x000110AC
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I have a 50% chance to replace your ",
					Keywords.CARD.toString(),
					" with a ",
					Keywords.JOKER.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06000603 RID: 1539 RVA: 0x00003CCE File Offset: 0x00001ECE
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000604 RID: 1540 RVA: 0x00003CD1 File Offset: 0x00001ED1
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000605 RID: 1541 RVA: 0x0000405E File Offset: 0x0000225E
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x06000606 RID: 1542 RVA: 0x00012DA8 File Offset: 0x00010FA8
	protected override string defaultFillDescription(string _description)
	{
		return _description.Replace(RoleData.loc_marker_1, 4.ToString());
	}

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06000607 RID: 1543 RVA: 0x00004065 File Offset: 0x00002265
	public override string credits
	{
		get
		{
			return "Snakie [+] Code by 5KBird";
		}
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x00004082 File Offset: 0x00002282
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.NOT_IN_PLAY);
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x00012F0C File Offset: 0x0001110C
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onCardDrawnAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload, List<CasinoCard> _discarded, List<CasinoCard> _new_cards)
	{
		if (_discarded.Count == 0 || base.dead || base.arrested || base.tainted)
		{
			return _board;
		}
		foreach (CasinoCard casinoCard in _new_cards)
		{
			if (this.random.Next(0, 2) == 1)
			{
				if (_payload.left_card == casinoCard)
				{
					_payload.left_card.smudged = true;
				}
				else
				{
					_payload.right_card.smudged = true;
				}
			}
		}
		return base.onCardDrawnAction(_board, _payload, _discarded, _new_cards);
	}

	// Token: 0x0400017E RID: 382
	public static Roles roleValue;

	// Token: 0x0400017F RID: 383
	private const int royalty_card = 20;
}
public class StackerFactory : IRoleDataFactory
{
	// Token: 0x0600060B RID: 1547 RVA: 0x0000408A File Offset: 0x0000228A
	public RoleData CreateEmpty()
	{
		return new Stacker(new global::System.Random());
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x00004096 File Offset: 0x00002296
	public RoleData CreateSetRole(int address, ValueTuple<int, int> boardPos, global::System.Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
	{
		return new Stacker(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x00012FBC File Offset: 0x000111BC
	public RoleData disguiseFromSave(RoleDataSave _save, global::System.Random _rand)
	{
		return new Stacker(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}

	// Token: 0x0600060E RID: 1550 RVA: 0x00012FF8 File Offset: 0x000111F8
	public RoleData fromSave(RoleSave _save, global::System.Random _rand)
	{
		return new Stacker(_save.data, _save.info.maybe<RoleInfoSave>(), _save.disguise, _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}
}
