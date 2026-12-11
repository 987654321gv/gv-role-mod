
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
public class Purist : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Purist");

    public Purist(Random _random) : base(_random) { }

    public Purist(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Purist(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Purist(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {  }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
	public override string english_name
	{
		get
		{
			return "Purist";
		}
	}

	// Token: 0x17000E30 RID: 3632
	// (get) Token: 0x06003CCD RID: 15565 RVA: 0x000C273C File Offset: 0x000C093C
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I make all ",
				TextHelper.roles,
				" ",
				Keywords.TRUTHFUL.toString(),
				".\n",
				TextHelper.ipretendNotInPlay,
				"."
			});
		}
	}

	// Token: 0x17000E31 RID: 3633
	// (get) Token: 0x06003CCE RID: 15566 RVA: 0x00022888 File Offset: 0x00020A88
	public override string credits
	{
		get
		{
			return "gv";
		}
	}

	// Token: 0x06003CCF RID: 15567 RVA: 0x0002288F File Offset: 0x00020A8F
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.NOT_IN_PLAY);
	}

	// Token: 0x17000E32 RID: 3634
	// (get) Token: 0x06003CD0 RID: 15568 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003CD1 RID: 15569 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003CD2 RID: 15570 RVA: 0x0003D75A File Offset: 0x0003B95A
	public override string getTruthString()
	{
		return base.checkTranslation(base.loc_default_truth_key, new Func<string>(this.getTruthEnglish)) + "\n" + base.getTruthString();
	}

	// Token: 0x06003CD3 RID: 15571 RVA: 0x0003D784 File Offset: 0x0003B984
	private string getTruthEnglish()
	{
		return "I made everyone truthful.";
	}

	// Token: 0x17000E33 RID: 3635
	// (get) Token: 0x06003CD4 RID: 15572 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool has_truth_hover_focus
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003CD5 RID: 15573 RVA: 0x000299AC File Offset: 0x00027BAC
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getVisualClassification() == RoleClassifications.MEDDLER;
	}

	// Token: 0x06003CD6 RID: 15574 RVA: 0x000C2790 File Offset: 0x000C0990
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		List<KeyValuePair<int, RoleData>> list = _snap.address_occupents.Where(delegate(KeyValuePair<int, RoleData> _kvp)
		{
			KeyValuePair<int, RoleData> keyValuePair = _kvp;
			return keyValuePair.Value.getVisualClassification() == RoleClassifications.MEDDLER;
		}).ToList<KeyValuePair<int, RoleData>>();
		if (list.Count == 0)
		{
			return base.getRevealLines(_snap);
		}
		return base.getRevealLineToTargets(RevealLineColour.RED, _snap, list.Select(delegate(KeyValuePair<int, RoleData> _m)
		{
			KeyValuePair<int, RoleData> keyValuePair = _m;
			return keyValuePair.Key;
		}).ToList<int>());
	}

	// Token: 0x06003CD7 RID: 15575 RVA: 0x0001691C File Offset: 0x00014B1C
	protected override Alignments getStartingAlignment()
	{
		return Alignments.EVIL;
	}

	// Token: 0x06003CD8 RID: 15576 RVA: 0x0001667F File Offset: 0x0001487F
	protected override RoleClassifications getStartingClassification()
	{
		return RoleClassifications.TRAITOR;
	}

	// Token: 0x06003CD9 RID: 15577 RVA: 0x000C2810 File Offset: 0x000C0A10
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.tainted)
		{
			return _board;
		}
		(from _r in _board.getRolesInPlay().Values
		select _r).ToList<RoleData>().ForEach(delegate(RoleData _r)
		{
			_r.forceTruth();
		});
		return _board;
	}

	// Token: 0x06003CDA RID: 15578 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x06003CDB RID: 15579 RVA: 0x000C2880 File Offset: 0x000C0A80
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new SuspectRequireRoleGC(RoleClassifications.TRAITOR, 2, true, true),
			new AvoidSuspectRoleGC(new Roles[]
			{
				Roles.MATHEMATICIAN,
				Roles.HOT_SHOT,
				Roles.NYMPH
			})
		});
	}





}
public class PuristFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Purist(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Purist(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Purist(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Purist(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
