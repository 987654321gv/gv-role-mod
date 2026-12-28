
using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using Save;
using UnityEngine;
using Random = System.Random;
using GRGLib.Serializable;
using System.Linq;
using GRGLib.Extensions.Random;

// Token: 0x0200082A RID: 2090
public class Blackjack : ModdedCasinoRoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Blackjack");

    public Blackjack(Random _random) : base(_random) { }

    public Blackjack(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Blackjack(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Blackjack(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
        try
		{
			this.current_count = int.Parse(_save.unique_data);
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Failed to load {0}! '{1}' | Error: {2}", this.role, _save.unique_data, arg));
			this.current_count = 0;
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
public override string english_name
	{
		get
		{
			return "Blackjack";
		}
	}

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x060006EF RID: 1775
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"While the sum of all the discarded ",
				TextHelper.cardsValues,
				" since the start of the ",
				Keywords.CASE.toString(),
				" is less than 21 I ",
				Keywords.ANNOUNCE.toString(),
				" \"" + Blackjack.hit_announcement + "\", once it is above 21 I ",
				Keywords.ANNOUNCE.toString(),
				" \"" + Blackjack.bust_announcement + "\", if it reaches exactly 21 I ",
				Keywords.ANNOUNCE.toString(),
				string.Concat(new string[]
				{
					" \"",
					Blackjack.blackjack_announcement,
					"!\" and give you 21 ",
					TextHelper.chips_with_link,
					"."
				})
			});
		}
	}

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x060006F0 RID: 1776
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTaintIAnnounce,
					" \"",
					Blackjack.hit_announcement,
					"\" if if the sum of all discarded ",
					TextHelper.cardsValues,
					" since the start of the ",
					Keywords.CASE.toString(),
					" is above 21 and \"",
					Blackjack.bust_announcement,
					"\" otherwise."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, TextHelper.faceCards + " count as 10."),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, TextHelper.iAmSelfConfirm)
			};
		}
	}

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x060006F1 RID: 1777
	public override string credits
	{
		get
		{
			return "gv";
		}
	}

	// Token: 0x170001BD RID: 445
	// (get) Token: 0x060006F2 RID: 1778
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x060006F3 RID: 1779
	public override bool has_hover_focus
	{
		get
		{
			return false;
		}
	}
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(RoleGenerationMarkers.SELF_CONFIRM);
	}
	// Token: 0x060006F4 RID: 1780
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onCardDrawnAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload, List<CasinoCard> _discarded, List<CasinoCard> _new_cards)
	{
		if (base.tainted || base.dead || base.arrested || _discarded.Count == 0)
		{
			return _board;
		}
		_discarded.ForEach(delegate(CasinoCard card)
		{
			this.current_count += (card.is_face_card ? 10 : card.value);
			if (this.current_count == 21)
			{
				base.casino_case.gainChips(21);
			}
			base.resetInfo();
		});
		return base.onCardDrawnAction(_board, _payload, _discarded, _new_cards);
	}

	// Token: 0x060006F5 RID: 1781
	protected override string generateCasinoInfoString(CasinoCaseSnapshot _snap)
	{
		if (!base.has_bad_info)
		{
			if (this.current_count > 21)
			{
				return Blackjack.bust_announcement;
			}
			if (this.current_count != 21)
			{
				return Blackjack.hit_announcement;
			}
			return Blackjack.blackjack_announcement;
		}
		else
		{
			if (this.current_count <= 21)
			{
				return Blackjack.bust_announcement;
			}
			return Blackjack.hit_announcement;
		}
	}

	// Token: 0x060006F6 RID: 1782
	public override string getUniqueSaveData()
	{
		return this.current_count.ToString();
	}


	// Token: 0x040001B0 RID: 432
	private int current_count;

	// Token: 0x040001B1 RID: 433
	private static string hit_announcement = "Hit me!";

	// Token: 0x040001B2 RID: 434
	private static string bust_announcement = "I'm bust...";

	// Token: 0x040001B3 RID: 435
	private static string blackjack_announcement = "Blackjack!!";
}
public class BlackjackFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Blackjack(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Blackjack(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Blackjack(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Blackjack(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
