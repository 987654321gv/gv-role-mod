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


namespace gvRolesMod;

public class Instigator : RoleData
{
    public static ID ID { get; } = new ID("gvRolesMod", "Instigator");

    public Instigator(Random _random) : base(_random) { }

    public Instigator(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Instigator(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Instigator(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save)
	{
		string[] array = _save.unique_data.Split(",", StringSplitOptions.None);
		this.target_meddler = int.Parse(array[0]);
		this.target_underling = int.Parse(array[1]);
		this.target_traitor = int.Parse(array[2]);
	}

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Instigator";
		}
	}

    
    public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I make up to 3 ",
				Keywords.CARDINALLY_ADJACENT.toString(),
				" ",
				TextHelper.innocentRoles,
				" be percieved as other ",
				"classifications".asKeyword(Keywords.CLASSIFICATION),
				".\n",
				TextHelper.iLieAndPretendSuspected,
				"."
			});
		}
	}


 protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
	}

	// Token: 0x17000E21 RID: 3617
	// (get) Token: 0x06003CA5 RID: 15525 RVA: 0x0003D5F2 File Offset: 0x0003B7F2
	public override bool hasInfo
	{
		get
		{
			return base.arrested && !base.dead;
		}
	}

	// Token: 0x06003CA6 RID: 15526 RVA: 0x000C21D8 File Offset: 0x000C03D8
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (this.target_traitor != -1)
		{
			return string.Format("I made #{0} be seen as a Meddler, #{1} be seen as an Underling and #{2} be seen as a Traitor. ", this.target_meddler, this.target_underling, this.target_traitor);
		}
		if (this.target_underling != -1)
		{
			return string.Format("I made #{0} be seen as a Meddler and #{1} be seen as an Underling. ", this.target_meddler, this.target_underling);
		}
		if (this.target_meddler != -1)
		{
			return string.Format("I made #{0} be seen as a Meddler. ", this.target_meddler);
		}
		return "I have no Innocent Neighbors.";
	}

	// Token: 0x06003CA7 RID: 15527 RVA: 0x000C2268 File Offset: 0x000C0468
	public override string getTruthString()
	{
		if (this.target_traitor != -1)
		{
			return string.Format("I made #{0} be seen as a Meddler, #{1} be seen as an Underling and #{2} be seen as a Traitor. ", this.target_meddler, this.target_underling, this.target_traitor) + base.getTruthString();
		}
		if (this.target_underling != -1)
		{
			return string.Format("I made #{0} be seen as a Meddler and #{1} be seen as an Underling. ", this.target_meddler, this.target_underling) + base.getTruthString();
		}
		if (this.target_meddler != -1)
		{
			return string.Format("I made #{0} be seen as a Meddler. ", this.target_meddler) + base.getTruthString();
		}
		return base.getTruthString();
	}

	// Token: 0x17000E22 RID: 3618
	// (get) Token: 0x06003CA8 RID: 15528 RVA: 0x0003D607 File Offset: 0x0003B807
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_meddler != -1;
		}
	}

	// Token: 0x06003CA9 RID: 15529 RVA: 0x000C231C File Offset: 0x000C051C
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && (_occupent.maybe_a.value.getAddress() == this.target_meddler || _occupent.maybe_a.value.getAddress() == this.target_underling || _occupent.maybe_a.value.getAddress() == this.target_traitor);
	}

	// Token: 0x06003CAA RID: 15530 RVA: 0x000C2380 File Offset: 0x000C0580
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		if (this.target_traitor != -1)
		{
			return base.getRevealLineToTargets(RevealLineColour.PURPLE, _snap, new int[]
			{
				this.target_meddler,
				this.target_underling,
				this.target_traitor
			});
		}
		if (this.target_underling != -1)
		{
			return base.getRevealLineToTargets(RevealLineColour.RED, _snap, new int[]
			{
				this.target_meddler,
				this.target_underling
			});
		}
		if (this.target_meddler != -1)
		{
			return base.getRevealLineToTargets(RevealLineColour.YELLOW, _snap, new int[]
			{
				this.target_meddler
			});
		}
		return new List<RevealLineSettings>();
	}

	// Token: 0x06003CAB RID: 15531 RVA: 0x000C2410 File Offset: 0x000C0610
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.tainted)
		{
			return _board;
		}
		List<RoleData> list = (from _e in _board.getAdjacentRolesFromGridPos(base.board_position, base.case_ref.board_size)
		where _e.getVisualClassification() == RoleClassifications.INNOCENT
		select _e).ToList<RoleData>();
		if (list.Count > 0)
		{
			RoleData randomElementFromList = list.getRandomElementFromList(this.random);
			randomElementFromList.setVisualClassification(RoleClassifications.MEDDLER);
			list.Remove(randomElementFromList);
			this.target_meddler = randomElementFromList.getAddress();
			if (list.Count > 0)
			{
				RoleData randomElementFromList2 = list.getRandomElementFromList(this.random);
				randomElementFromList2.setVisualClassification(RoleClassifications.UNDERLING);
				list.Remove(randomElementFromList2);
				this.target_underling = randomElementFromList2.getAddress();
				if (list.Count > 0)
				{
					RoleData randomElementFromList3 = list.getRandomElementFromList(this.random);
					randomElementFromList3.setVisualClassification(RoleClassifications.TRAITOR);
					list.Remove(randomElementFromList3);
					this.target_traitor = randomElementFromList3.getAddress();
				}
			}
		}
		return _board;
	}
	public override string getUniqueSaveData()
	{
		return string.Format("{0},{1},{2}", this.target_meddler, this.target_underling, this.target_traitor);
	}

    

public override string credits
	{
		get
		{
			return "Vinnie The Gamer";
		}
	}

	// Token: 0x06003CAE RID: 15534 RVA: 0x0003D649 File Offset: 0x0003B849
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onArrestAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _arrested_address)
	{
		if (base.dead || base.tainted)
		{
			return _board;
		}
		if (_arrested_address == base.address)
		{
			this.override_reveal_role = new Maybe<Roles>();
			base.setDisguise(new Maybe<RoleData>(), false);
			base.resetInfo();
			return _board;
		}
		return _board;
	}

	// Token: 0x04001F46 RID: 8006
	private int target_meddler = -1;

	// Token: 0x04001F47 RID: 8007
	private int target_underling = -1;

	// Token: 0x04001F48 RID: 8008
	private int target_traitor = -1;
}

public class InstigatorFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Instigator(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Instigator(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Instigator(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Instigator(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
