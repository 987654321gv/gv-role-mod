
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
public class BingoCaller : ModdedCasinoRoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "BingoCaller");

    public BingoCaller(Random _random) : base(_random) { }

    public BingoCaller(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public BingoCaller(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public BingoCaller(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			this.target_addresses = _save.unique_data.fromStringCommaSeperate();
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Could not load {0}!\nSave: {1}\nError: {2}", this.role, _save.unique_data, arg));
			this.target_addresses = new List<int>();
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
	public override string english_name
	{
		get
		{
			return "Bingo Caller";
		}
	}

	// Token: 0x06003E37 RID: 15927 RVA: 0x00016890 File Offset: 0x00014A90
	protected override bool getEnglishNamePrefixOption()
	{
		return false;
	}

	// Token: 0x17000EA0 RID: 3744
	// (get) Token: 0x06003E38 RID: 15928 RVA: 0x000C5430 File Offset: 0x000C3630
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.OBSCURE.toString(),
				" a row, column or diagonal. Whenever 10 ",
				Keywords.CHIPS.toString(),
				" are spent, I ",
				Keywords.OBSCURE.toString(),
				" one more ",
				TextHelper.uninvestigatedRole,
				". ",
				TextHelper.iLieAndPretendNotInPlay,
				"."
			});
		}
	}

	// Token: 0x06003E39 RID: 15929 RVA: 0x00025D86 File Offset: 0x00023F86
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new RoleGenerationMarkers[]
		{
			RoleGenerationMarkers.OBSCURES
		});
	}

	// Token: 0x17000EA1 RID: 3745
	// (get) Token: 0x06003E3A RID: 15930 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003E3B RID: 15931 RVA: 0x0002288F File Offset: 0x00020A8F
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.NOT_IN_PLAY);
	}

	// Token: 0x06003E3C RID: 15932 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003E3D RID: 15933 RVA: 0x0003E3C5 File Offset: 0x0003C5C5
	public override string getTruthString()
	{
		return ((this.target_addresses.Count > 0) ? (TextHelper.obscuredManyLocalised(this.target_addresses) + "\n") : "") + base.getTruthString();
	}

	// Token: 0x17000EA2 RID: 3746
	// (get) Token: 0x06003E3E RID: 15934 RVA: 0x0003E3FC File Offset: 0x0003C5FC
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_addresses.Count > 0;
		}
	}

	// Token: 0x06003E3F RID: 15935 RVA: 0x0003E40C File Offset: 0x0003C60C
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && this.target_addresses.Contains(_occupent.maybe_a.value.getAddress());
	}

	// Token: 0x06003E40 RID: 15936 RVA: 0x0003E433 File Offset: 0x0003C633
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		if (this.target_addresses.Count != 0)
		{
			return base.getRevealLineToTargets(RevealLineColour.PURPLE, _snap, this.target_addresses);
		}
		return base.getRevealLines(_snap);
	}

	// Token: 0x06003E41 RID: 15937 RVA: 0x000C54B4 File Offset: 0x000C36B4
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.tainted)
		{
			return _board;
		}
		int num = this.random.Next(0, 3);
		int num2 = this.random.Next(0, base.case_ref.board_size.x);
		int num3 = this.random.Next(0, base.case_ref.board_size.y);
		int num4 = this.random.Next(0, 2);
		foreach (Vector2Int key in _board.Keys)
		{
			if (_board[key].is_some)
			{
				Maybe<RoleData> maybe_a = _board[key].value.maybe_a;
				if (maybe_a.is_some)
				{
					if (num == 0 && key.x == num2)
					{
						maybe_a.value.setObscured(true);
					}
					if (num == 1 && key.y == num3)
					{
						maybe_a.value.setObscured(true);
					}
					if (num == 2)
					{
						if (num4 == 0 && key.x == key.y)
						{
							maybe_a.value.setObscured(true);
						}
						if (num4 == 1 && 2 * (key.x + key.y + 1) == base.case_ref.board_size.x + base.case_ref.board_size.y)
						{
							maybe_a.value.setObscured(true);
						}
					}
				}
			}
		}
		return _board;
	}

	// Token: 0x06003E42 RID: 15938 RVA: 0x0003E458 File Offset: 0x0003C658
	public override string getUniqueSaveData()
	{
		return this.target_addresses.toStringCommaSeperated();
	}

	// Token: 0x06003E43 RID: 15939 RVA: 0x000C564C File Offset: 0x000C384C
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onMoneySpentAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload, int _money_diff)
	{
		if (_money_diff >= 0 || base.tainted || ((base.dead || base.arrested) && !base.case_ref.hasMarkerQuirk(CaseQuirks.HAUNTED)))
		{
			return _board;
		}
		this.next_obscuration += _money_diff;
		while (this.next_obscuration <= 0)
		{
			List<RoleData> list = (from _r in _board.getRolesInPlay().Values
			where !_r.getIsObscured() && !_r.getIsInvestigated()
			select _r).ToList<RoleData>();
			if (list.Count > 0)
			{
				list.getRandomElementFromList(this.random).setObscured(true);
			}
			this.next_obscuration += this.obscuration_interval;
		}
		return _board;
	}

	// Token: 0x17000EA3 RID: 3747
	// (get) Token: 0x06003E44 RID: 15940 RVA: 0x00023C51 File Offset: 0x00021E51
	public override string credits
	{
		get
		{
			return "NotSoDogNinja";
		}
	}

	// Token: 0x04001FC1 RID: 8129
	private List<int> target_addresses = new List<int>();

	// Token: 0x04001FC2 RID: 8130
	private int next_obscuration = 10;

	// Token: 0x04001FC3 RID: 8131
	private int obscuration_interval = 10;
}
public class BingoCallerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new BingoCaller(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new BingoCaller(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new BingoCaller(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new BingoCaller(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
