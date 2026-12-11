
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
public class Apparition : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Apparition");

    public Apparition(Random _random) : base(_random) { }

    public Apparition(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Apparition(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Apparition(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { this.target_address = RoleHelper.tryLoadSingleValueFromUniqueData(this.role, _save, -1); }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Apparition";
		}
	}

	// Token: 0x17000EFC RID: 3836
	// (get) Token: 0x06003F36 RID: 16182 RVA: 0x000C7548 File Offset: 0x000C5748
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.KILL.toString(),
				" a random ",
				TextHelper.goodRole,
				". ",
				TextHelper.iLieAndPretend,
				" to be the ",
				TextHelper.killed,
				" ",
				TextHelper.goodRole,
				"'s ",
				Keywords.APPEARANCE.toString(),
				"."
			});
		}
	}

	// Token: 0x17000EFD RID: 3837
	// (get) Token: 0x06003F37 RID: 16183 RVA: 0x000C75D8 File Offset: 0x000C57D8
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					"When I am ",
					TextHelper.tainted,
					" I do not ",
					Keywords.KILL.toString(),
					" or ",
					Keywords.PRETEND.toString(),
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"If I ",
					Keywords.KILL.toString(),
					" a ",
					Keywords.ROLE.toString(),
					" that I am unable to ",
					Keywords.PRETEND.toString(),
					" as, I don't .",
					Keywords.PRETEND.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x17000EFE RID: 3838
	// (get) Token: 0x06003F38 RID: 16184 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003F39 RID: 16185 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003F3A RID: 16186 RVA: 0x0003EE40 File Offset: 0x0003D040
	public override string getTruthString()
	{
		return ((this.target_address == -1) ? "" : (TextHelper.killedOneLocalised(this.target_address) + "\n")) + base.getTruthString();
	}

	// Token: 0x17000EFF RID: 3839
	// (get) Token: 0x06003F3B RID: 16187 RVA: 0x0003EE72 File Offset: 0x0003D072
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_address != -1;
		}
	}

	// Token: 0x06003F3C RID: 16188 RVA: 0x0003EE80 File Offset: 0x0003D080
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target_address;
	}

	// Token: 0x06003F3D RID: 16189 RVA: 0x0003EEA4 File Offset: 0x0003D0A4
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		if (this.target_address != -1)
		{
			return base.getRevealLineToTarget(this.target_address, RevealLineColour.PURPLE, _snap);
		}
		return new List<RevealLineSettings>();
	}

	// Token: 0x06003F3E RID: 16190 RVA: 0x000C76AC File Offset: 0x000C58AC
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.tainted)
		{
			return _board;
		}
		List<RoleData> list = (from _e in _board.getRolesInPlay().Values
		where _e.getVisualAlignment() == Alignments.GOOD
		select _e).ToList<RoleData>();
		if (list.Count != 0)
		{
			RoleData randomElementFromList = list.getRandomElementFromList(this.random);
			base.case_ref.killAddress(randomElementFromList.getAddress(), this.maybe<RoleData>());
			this.target_address = randomElementFromList.getAddress();
			if (!randomElementFromList.getVisualRole().can_be_disguise)
			{
				return _board;
			}
			base.overrideWithNewDisguise(randomElementFromList.getVisualRole().role, true, false);
		}
		return _board;
	}

	// Token: 0x06003F3F RID: 16191 RVA: 0x0003EEC3 File Offset: 0x0003D0C3
	public override string getUniqueSaveData()
	{
		return string.Format("{0}", this.target_address);
	}

	// Token: 0x17000F00 RID: 3840
	// (get) Token: 0x06003F40 RID: 16192 RVA: 0x0003DC26 File Offset: 0x0003BE26
	public override string credits
	{
		get
		{
			return "5KBird";
		}
	}

	// Token: 0x04001FF8 RID: 8184
	private int target_address = -1;
}
public class ApparitionFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Apparition(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Apparition(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Apparition(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Apparition(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
