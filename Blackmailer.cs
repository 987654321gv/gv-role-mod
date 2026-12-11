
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
public class Blackmailer : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Blackmailer");

    public Blackmailer(Random _random) : base(_random) { }

    public Blackmailer(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Blackmailer(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Blackmailer(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { this.target_address = RoleHelper.tryLoadSingleValueFromUniqueData(this.role, _save, -1); }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
public override string english_name
	{
		get
		{
			return "Blackmailer";
		}
	}

	// Token: 0x17000F1B RID: 3867
	// (get) Token: 0x06003F85 RID: 16261 RVA: 0x000C8014 File Offset: 0x000C6214
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"When I am ",
				Keywords.IN_PLAY.toString(),
				", a ",
				Keywords.SELF_CONFIRM.toString(),
				" ",
				TextHelper.innocentRole,
				" is ",
				Keywords.IN_PLAY.toString(),
				".\nI ",
				Keywords.TAINT.toString(),
				" the ",
				Keywords.SELF_CONFIRM.toString(),
				" ",
				TextHelper.innocentRole,
				".\n",
				TextHelper.iLieAndPretendSuspected,
				"."
			});
		}
	}

	// Token: 0x17000F1C RID: 3868
	// (get) Token: 0x06003F86 RID: 16262 RVA: 0x000C80D4 File Offset: 0x000C62D4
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
					Keywords.TAINT.toString(),
					" my ",
					Keywords.TARGET.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x06003F87 RID: 16263 RVA: 0x0003F100 File Offset: 0x0003D300
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(RoleGenerationMarkers.TAINTS, new List<AdvancedGenerationConstraint>
		{
			new InPlayRequireRoleGC(RoleGenerationMarkers.SELF_CONFIRM, 1, DisguiseConstraintType.NEVER_IGNORE, true),
			new LeadRequireGC(new List<RoleClassifications>
			{
				RoleClassifications.INNOCENT
			}, RoleGenerationMarkers.SELF_CONFIRM, 2, true)
		});
	}

	// Token: 0x06003F88 RID: 16264 RVA: 0x00020BAC File Offset: 0x0001EDAC
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
	}

	// Token: 0x17000F1D RID: 3869
	// (get) Token: 0x06003F89 RID: 16265 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003F8A RID: 16266 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003F8B RID: 16267 RVA: 0x0003F136 File Offset: 0x0003D336
	public override string getTruthString()
	{
		return ((this.target_address == -1) ? "" : (TextHelper.taintedOneLocalised(this.target_address) + "\n")) + base.getTruthString();
	}

	// Token: 0x17000F1E RID: 3870
	// (get) Token: 0x06003F8C RID: 16268 RVA: 0x0003F168 File Offset: 0x0003D368
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_address != -1;
		}
	}

	// Token: 0x06003F8D RID: 16269 RVA: 0x0003F176 File Offset: 0x0003D376
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target_address;
	}

	// Token: 0x06003F8E RID: 16270 RVA: 0x0003F19A File Offset: 0x0003D39A
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		if (this.target_address != -1)
		{
			return base.getRevealLineToTarget(this.target_address, RevealLineColour.PURPLE, _snap);
		}
		return new List<RevealLineSettings>();
	}

	// Token: 0x06003F8F RID: 16271 RVA: 0x000C813C File Offset: 0x000C633C
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.tainted)
		{
			return _board;
		}
		List<RoleData> list = (from _e in _board.getRolesInPlay().Values
		where _e.getVisualClassification() == RoleClassifications.INNOCENT && _e.getGenerationConstraints().isOfMarker(RoleGenerationMarkers.SELF_CONFIRM)
		select _e).ToList<RoleData>();
		if (list.Count != 0)
		{
			RoleData randomElementFromList = list.getRandomElementFromList(this.random);
			randomElementFromList.setTainted(true);
			this.target_address = randomElementFromList.getAddress();
		}
		return _board;
	}

	// Token: 0x06003F90 RID: 16272 RVA: 0x0003F1B9 File Offset: 0x0003D3B9
	public override string getUniqueSaveData()
	{
		return string.Format("{0}", this.target_address);
	}

	// Token: 0x17000F1F RID: 3871
	// (get) Token: 0x06003F91 RID: 16273 RVA: 0x00022888 File Offset: 0x00020A88
	public override string credits
	{
		get
		{
			return "gv";
		}
	}

	// Token: 0x04002008 RID: 8200
	private int target_address = -1;
}
public class BlackmailerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Blackmailer(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Blackmailer(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Blackmailer(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Blackmailer(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
