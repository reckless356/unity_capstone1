using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using System.Globalization;

public class GoogleSheetManager : MonoBehaviour
{

    GameManager GM;

    public Data data;
    ShopManager shopManager;

    // Keep this component and its serialized references compatible with Main.unity.
    // The sequel consumes versioned local data, never the original team's live sheets.
    const string DataRoot = "Summonsters2/Data/";

    IEnumerator Start()
    {
        // Let every active scene component finish its Start before refreshing data/UI.
        yield return null;
        GM = GameManager.instance;
        data = GM.data;
        shopManager = GM.shopManager;

        if (!TryLoadLocalData())
        {
            Debug.LogError("[Summonsters2] Startup stopped. Restore the six local balance tables and restart the scene.", this);
            yield break;
        }

        GM.spawnSeedManager.StartCoroutine(GM.spawnSeedManager.PlayGame());
        shopManager.RandomizeShop();
        StartCoroutine(GM.mainScreen.FadeOut1());
    }

    bool TryLoadLocalData()
    {
        string table = "Summons";
        try
        {
            // Read and structurally validate every snapshot before mutating game data.
            string summons = ReadTable(table, Data.summonIndexCount + 1, Data.summonIndexCount + 1, true);
            table = "Shop";
            string shop = ReadTable(table, data.levelDatas.Length, data.levelDatas.Length, true);
            table = "Enemies";
            string enemies = ReadTable(table, Data.enemyIndexCount + 1, Data.enemyIndexCount + 1, true);
            table = "Relics";
            string relics = ReadTable(table, Data.relicIndexCount - 2, Data.relicIndexCount - 2, true);
            table = "TimeData";
            string time = ReadTable(table, 31, 31, false);
            table = "Ascension";
            string ascension = ReadTable(table, 7, data.acsensionDatas.Length, true);

            ValidateHeaders(summons, "COST TYPE PRICE MULTI MOVSPD WEI HP REGEN DEF ATK ATKSPD POWER CRIT LIFESTL RANGE SIGHT PNUM PEXPL PSPEED KORNAME INFO STARBONUS PARAM STARBONUS2", "Summons");
            ValidateHeaders(shop, "MAXSUMMON LEVELUPCOST PCOST10 PCOST30 PCOST100 PCOST300 PRELIC SUMOFPERCENT REROLLCOST", "Shop");
            ValidateHeaders(enemies, "MULTI MOVMULT WEI HP DEF ATK ATKSPD POWER GOLD ATKMULT HPMULT DEFMULT RELIC", "Enemies");
            ValidateHeaders(relics, "NAME INFO EFFINFO GRADE COMBINE DROPNUM N PARAM", "Relics");
            ValidateHeaders(ascension, "KORINFO PARAM", "Ascension");

            table = "Summons"; SheetToSummonData(summons);
            table = "Shop"; SheetToShopData(shop);
            table = "Enemies"; SheetToEnemyData(enemies);
            table = "Relics"; SheetToRelicData(relics);
            table = "TimeData"; SheetToTimeData(time);
            table = "Ascension"; SheetToOtherData(ascension);
            table = "Cross-table checks"; ValidateLoadedValues();
            data.LoadedAscensionMax = ascension.Split('\n').Length - 1;
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"[Summonsters2] Invalid or missing balance table '{table}': {exception.Message}", this);
            return false;
        }
    }

    static string ReadTable(string name, int minRows, int maxRows, bool hasHeader)
    {
        TextAsset asset = Resources.Load<TextAsset>(DataRoot + name);
        if (asset == null)
            throw new InvalidOperationException("Missing Resources/" + DataRoot + name + ".txt");

        string content = asset.text.TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n').TrimEnd('\n');
        if (string.IsNullOrWhiteSpace(content))
            throw new FormatException("Empty table.");

        string[] rows = content.Split('\n');
        if (rows.Length < minRows || rows.Length > maxRows)
            throw new FormatException($"Expected {minRows}–{maxRows} rows; got {rows.Length}.");

        int columnCount = hasHeader ? rows[0].Split('\t').Length : 2;
        if (columnCount < 2)
            throw new FormatException("Expected tab-separated columns.");

        for (int i = 0; i < rows.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(rows[i]))
                throw new FormatException($"Blank row {i + 1}.");
            if (rows[i].Split('\t').Length != columnCount)
                throw new FormatException($"Unexpected column count on row {i + 1}.");
        }
        return content;
    }

    static void ValidateHeaders(string tsv, string required, string table)
    {
        var headers = new HashSet<string>(StringComparer.Ordinal);
        foreach (string raw in tsv.Split('\n')[0].Split('\t'))
        {
            string header = raw.Trim();
            if (header.Length != 0 && !headers.Add(header))
                throw new FormatException(table + ": duplicate header " + header);
        }
        foreach (string header in required.Split(' '))
            if (!headers.Contains(header))
                throw new FormatException(table + ": missing header " + header);
    }

    static int ParseInt(string value)
    {
        return int.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture);
    }

    static float ParseFloat(string value)
    {
        float parsed = float.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
        if (float.IsNaN(parsed) || float.IsInfinity(parsed))
            throw new FormatException("Non-finite float: " + value);
        return parsed;
    }

    static double ParseDouble(string value)
    {
        double parsed = double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
        if (double.IsNaN(parsed) || double.IsInfinity(parsed))
            throw new FormatException("Non-finite double: " + value);
        return parsed;
    }

    void ValidateLoadedValues()
    {
        for (int i = 0; i < data.summonDatas.Length; i++)
        {
            var unit = data.summonDatas[i].star[0];
            if (unit.cost < 1 || unit.cost > 4 || !Enum.IsDefined(typeof(Data.SummonType), unit.type)
                || unit.price <= 0 || unit.statOrigin.hp <= 0 || unit.statOrigin.attackSpeed <= 0
                || string.IsNullOrWhiteSpace(unit.name))
                throw new FormatException("Summons: invalid cost/type/price/HP/attack interval/name at index " + i);
            int expectedCost = i < 6 ? 1 : i < 12 ? 2 : i < 18 ? 3 : 4;
            if (unit.cost != expectedCost)
                throw new FormatException("Summons: cost does not match legacy shop index group at index " + i);
        }
        for (int i = 1; i < data.levelDatas.Length; i++)
        {
            var level = data.levelDatas[i];
            if (level.maxSummonO <= 0 || level.levelUpCostO < 0 || level.rerollCostO < 0
                || level.pCost10 < 0 || level.pCost30 < 0 || level.pCost100 < 0
                || level.pCost300 < 0 || level.pRelic < 0
                || (long)level.pCost10 + level.pCost30 + level.pCost100 + level.pCost300 + level.pRelic <= 0)
                throw new FormatException("Shop: invalid capacity, costs or selection weights at level " + i);
        }
        var t = GM.timeDataManager;
        if (t.gold0m <= 0 || t.gold30m <= 0 || t.gold0m == t.gold30m
            || t.goldToDPS0m <= 0 || t.goldToDPS30m <= 0 || t.spDelay0m <= 0 || t.spDelay30m <= 0
            || t.hpBouns0m <= 0 || t.hpBouns30m <= 0 || t.attackMult0m <= 0 || t.attackMult30m <= 0
            || t.toDPSRatio0m <= 0 || t.toDPSRatio30m <= 0 || t.relicDivide <= 0)
            throw new FormatException("TimeData: invalid base/divisor for legacy growth equations.");
    }

    void SheetToSummonData(string tsv)
    {
        string[] rows = tsv.Split('\n');
        string[] fieldNames = rows[0].Split('\t');

        if (rows.Length - 1 != Data.summonIndexCount) // 헤더를 무시한 나머지 행 수 검사
            Debug.LogError("Rows count does not match Data.summonIndexCount");

        // 헤더 이름을 기반으로 해당 데이터 필드에 값을 할당하는 딕셔너리
        var dataMappings = new Dictionary<string, Action<Data.SummonData, string>>
        {
            { "COST", (data, value) => data.star[0].cost = ParseInt(value) },
            { "TYPE", (data, value) => data.star[0].type = (Data.SummonType)ParseInt(value) },
            { "PRICE", (data, value) => data.star[0].price = ParseInt(value) },
            { "MULTI", (data, value) => data.star[0].statOrigin.multi = ParseInt(value) },
            { "MOVSPD", (data, value) => data.star[0].statOrigin.moveSpeed = ParseFloat(value) },
            { "WEI", (data, value) => data.star[0].statOrigin.weight = ParseFloat(value) },
            { "HP", (data, value) => data.star[0].statOrigin.hp = ParseInt(value) },
            { "REGEN", (data, value) => data.star[0].statOrigin.regen = ParseFloat(value) },
            { "DEF", (data, value) => data.star[0].statOrigin.defense = ParseInt(value) },
            { "ATK", (data, value) => data.star[0].statOrigin.damage = ParseInt(value) },
            { "ATKSPD", (data, value) => data.star[0].statOrigin.attackSpeed = ParseFloat(value) },
            { "POWER", (data, value) => data.star[0].statOrigin.power = ParseFloat(value) },
            { "CRIT", (data, value) => data.star[0].statOrigin.crit = ParseInt(value) },
            { "LIFESTL", (data, value) => data.star[0].statOrigin.lifesteal = ParseInt(value) },
            { "RANGE", (data, value) => data.star[0].statOrigin.range = ParseFloat(value) },
            { "SIGHT", (data, value) => data.star[0].statOrigin.sight = ParseFloat(value) },
            { "PNUM", (data, value) => data.star[0].projectileNum = ParseInt(value) },
            { "PEXPL", (data, value) => data.star[0].projectileExplosion = ParseFloat(value) },
            { "PSPEED", (data, value) => data.star[0].projectileSpeed = ParseFloat(value) },
            { "KORNAME", (data, value) => data.star[0].name = value },
            { "INFO", (data, value) => data.star[0].info = value },
            { "STARBONUS", (data, value) => data.star[0].starBonus = value },
            { "PARAM", (data, value) => data.star[0].param = StringToParam(value) },
            { "STARBONUS2", (data, value) => data.star[0].starBonus2 = value },
        };

        // 모든 행과 첫 열을 제외한 모든 열에 대해 반복
        for (int i = 1; i < rows.Length; i++)
        {
            string[] columns = rows[i].Split('\t');
            Data.SummonData rowData = data.summonDatas[i - 1]; // 현재 행에 대한 SummonData 참조

            // 첫 번째 열은 필드 이름이므로 데이터 매핑 시작은 두 번째 열(인덱스 1)부터
            for (int j = 0; j < columns.Length; j++)
            {
                string fieldName = fieldNames[j]; // 현재 열에 해당하는 필드 이름
                string value = columns[j]; // 현재 셀의 값

                // fieldName을 키로 사용하여 데이터 매핑 딕셔너리에서 매핑 함수를 찾고 실행
                if (dataMappings.TryGetValue(fieldName.Trim(), out var setData))
                {
                    setData(rowData, value);
                }
                else
                {
                    //Debug.LogWarning($"Unrecognized field name '{fieldName}' in TSV data");
                }
            }

            // Origin 스탯을 적용
            rowData.star[0].ReFreshStat();
        }

        // 다른 초기화 함수를 호출합니다.
        SetNextStar(1);
        SetNextStar(2);
    }

    List<string> StringToReward(string str)
    {
        List<string> reward = new List<string>();

        string[] splits = str.TrimEnd().Split(',');
        for (int i = 0; i < splits.Length; i++)
        {
            reward.Add(splits[i]);
        }

        return reward;
    }

    void SheetToEnemyData(string tsv)
    {
        string[] rows = tsv.Split('\n');
        string[] fieldNames = rows[0].Split('\t');

        // if (rows.Length - 1 != Data.enemyIndexCount) // 헤더를 무시한 나머지 행 수 검사
        //     Debug.LogError("Rows count does not match Data.summonIndexCount");

        // 헤더 이름을 기반으로 해당 데이터 필드에 값을 할당하는 딕셔너리
        var dataMappings = new Dictionary<string, Action<Data.EnemyStat, string>>
        {
            { "MULTI", (data, value) => data.multi = ParseInt(value) },
            { "MOVMULT", (data, value) => data.moveSpeedOrigin = ParseFloat(value) },
            { "WEI", (data, value) => data.weightM = ParseFloat(value) },
            { "HP", (data, value) => data.originHp = ParseInt(value) } ,
            { "DEF", (data, value) => data.defense = ParseInt(value) },
            { "ATK", (data, value) => data.damage = ParseFloat(value) },
            { "ATKSPD", (data, value) => data.attackSpeedO = ParseFloat(value) },
            { "POWER", (data, value) => data.power = ParseFloat(value) },
            { "GOLD", (data, value) => data.gold = ParseFloat(value) },
            { "ATKMULT", (data, value) => data.damageM = ParseFloat(value) },
            { "HPMULT", (data, value) => data.hpM = ParseFloat(value) },
            { "DEFMULT", (data, value) => data.defenseM = ParseFloat(value) },
            { "RELIC", (data, value) => data.reward = StringToReward(value) }
        };

        // 모든 행과 첫 열을 제외한 모든 열에 대해 반복
        for (int i = 1; i < rows.Length; i++)
        {
            string[] columns = rows[i].Split('\t');
            Data.EnemyStat rowData = data.enemyStats[i - 1]; // 현재 행에 대한 SummonData 참조
            rowData.index = i - 1;

            // 첫 번째 열은 필드 이름이므로 데이터 매핑 시작은 두 번째 열(인덱스 1)부터
            for (int j = 0; j < columns.Length; j++)
            {
                string fieldName = fieldNames[j]; // 현재 열에 해당하는 필드 이름
                string value = columns[j]; // 현재 셀의 값

                // fieldName을 키로 사용하여 데이터 매핑 딕셔너리에서 매핑 함수를 찾고 실행
                if (dataMappings.TryGetValue(fieldName.Trim(), out var setData))
                {
                    setData(rowData, value);
                }
                else
                {
                    Debug.LogWarning($"Unrecognized field name '{fieldName}' in TSV data");
                }
            }
        }
    }


    /// <summary> (nextStar)성 유닛의 정보를 설정 </summary>
    void SetNextStar(int nextStar)
    {
        for (int i = 0; i < Data.summonIndexCount; i++)
        {
            Data.SummonData rowData = data.summonDatas[i];

            rowData.star[nextStar].cost = rowData.star[nextStar - 1].cost;
            rowData.star[nextStar].type = rowData.star[nextStar - 1].type;
            rowData.star[nextStar].price = rowData.star[nextStar - 1].price * 3;
            rowData.star[nextStar].statOrigin.multi = rowData.star[nextStar - 1].statOrigin.multi;
            rowData.star[nextStar].statOrigin.moveSpeed = rowData.star[nextStar - 1].statOrigin.moveSpeed * 1.1f;
            rowData.star[nextStar].statOrigin.sight = rowData.star[nextStar - 1].statOrigin.sight * 1.05f;
            rowData.star[nextStar].statOrigin.weight = rowData.star[nextStar - 1].statOrigin.weight * 2.5f;
            rowData.star[nextStar].statOrigin.hp = Mathf.RoundToInt(rowData.star[nextStar - 1].statOrigin.hp * (nextStar == 1 ? 2f : 1.5f));
            rowData.star[nextStar].statOrigin.regen = rowData.star[nextStar - 1].statOrigin.regen;
            rowData.star[nextStar].statOrigin.defense = rowData.star[nextStar - 1].statOrigin.defense + 2;
            rowData.star[nextStar].statOrigin.damage = Mathf.RoundToInt(rowData.star[nextStar - 1].statOrigin.damage * (nextStar == 1 ? 3.5f : 4f));
            rowData.star[nextStar].statOrigin.attackSpeed = rowData.star[nextStar - 1].statOrigin.attackSpeed / (nextStar == 1 ? 1.05f : 1.1f);
            rowData.star[nextStar].statOrigin.power = rowData.star[nextStar - 1].statOrigin.power * 1.5f;
            rowData.star[nextStar].statOrigin.crit = rowData.star[nextStar - 1].statOrigin.crit;
            rowData.star[nextStar].statOrigin.lifesteal = rowData.star[nextStar - 1].statOrigin.lifesteal;
            rowData.star[nextStar].statOrigin.range = rowData.star[nextStar - 1].statOrigin.range * 1.05f;
            rowData.star[nextStar].projectileNum = rowData.star[nextStar - 1].projectileNum;
            rowData.star[nextStar].projectileSpeed = rowData.star[nextStar - 1].projectileSpeed;
            rowData.star[nextStar].projectileExplosion = rowData.star[nextStar - 1].projectileExplosion;
            rowData.star[nextStar].name = rowData.star[nextStar - 1].name;
            rowData.star[nextStar].info = rowData.star[nextStar - 1].info;
            rowData.star[nextStar].starBonus = rowData.star[nextStar - 1].starBonus;
            rowData.star[nextStar].star = nextStar;
            rowData.star[nextStar].ReFreshStat();
        }
    }

    void SheetToShopData(string tsv)
    {
        string[] rows = tsv.Split('\n');
        string[] fieldNames = rows[0].Split('\t');
        // 헤더 이름을 기반으로 해당 데이터 필드에 값을 할당하는 딕셔너리
        var dataMappings = new Dictionary<string, Action<Data.LevelData, string>>
        {
            { "MAXSUMMON", (data, value) => data.maxSummonO = ParseInt(value) },
            { "LEVELUPCOST", (data, value) => data.levelUpCostO = ParseInt(value) },
            { "PCOST10", (data, value) => data.pCost10 = ParseInt(value) },
            { "PCOST30", (data, value) => data.pCost30 = ParseInt(value) } ,
            { "PCOST100", (data, value) => data.pCost100 = ParseInt(value) },
            { "PCOST300", (data, value) => data.pCost300 = ParseInt(value) },
            { "PRELIC", (data, value) => data.pRelic = ParseInt(value) },
            { "SUMOFPERCENT", (data, value) => data.sumOfPercent = ParseInt(value) },
            { "REROLLCOST", (data, value) => data.rerollCostO = ParseInt(value) },
        };
        // 모든 행과 첫 열을 제외한 모든 열에 대해 반복
        for (int i = 1; i < rows.Length; i++)
        {
            string[] columns = rows[i].Split('\t');
            Data.LevelData rowData = data.levelDatas[i];
            // 첫 번째 열은 필드 이름이므로 데이터 매핑 시작은 두 번째 열(인덱스 1)부터
            for (int j = 0; j < columns.Length; j++)
            {
                string fieldName = fieldNames[j]; // 현재 열에 해당하는 필드 이름
                string value = columns[j]; // 현재 셀의 값
                // fieldName을 키로 사용하여 데이터 매핑 딕셔너리에서 매핑 함수를 찾고 실행
                if (dataMappings.TryGetValue(fieldName.Trim(), out var setData))
                {
                    setData(rowData, value);
                }
                else
                {
                    Debug.LogWarning($"Unrecognized field name '{fieldName}' in TSV data");
                }
            }
            rowData.RefreshBonus();
        }
    }

    Data.RelicGrade StringToGrade(string str)
    {
        switch (str.Trim())
        {
            case "일반":
                return Data.RelicGrade.common;
            case "고급":
                return Data.RelicGrade.uncommon;
            case "레어":
                return Data.RelicGrade.rare;
            case "영웅":
                return Data.RelicGrade.epic;
            case "전설":
                return Data.RelicGrade.legendary;
        }
        throw new FormatException("Unknown relic grade: " + str);
    }

    List<int> StringToCombineFormula(string str, int index)
    {
        List<int> list = new List<int>();

        for (int i = 0; i < str.Length; i += 2)
        {
            if (i + 1 < str.Length)
            {
                if (str[i + 1] == '=')
                {
                    list.Add(index - (int)char.GetNumericValue(str[i]));
                    // 리스트 마지막은 조합 결과 인덱스
                    list.Add(index + (int)char.GetNumericValue(str[i + 2]));
                    break;
                }
                else if (str[i + 1] == '+')
                {
                    // 리스트의 앞부분은 조합 재료 인덱스
                    list.Add(index - (int)char.GetNumericValue(str[i]));
                }
            }
            // Count가 1인 리스트는 조합식의 정보 인덱스
            else list.Add(index + (int)char.GetNumericValue(str[i]));
        }

        return list;
    }

    List<float> StringToParam(string str)
    {
        List<float> param = new List<float>();

        string[] splits = str.Split(',');
        for (int i = 0; i < splits.Length; i++)
        {
            param.Add(ParseFloat(splits[i]));
        }

        return param;
    }

    void SheetToRelicData(string tsv)
    {
        string[] rows = tsv.Split('\n');
        string[] fieldNames = rows[0].Split('\t');

        // if (rows.Length - 1 != Data.enemyIndexCount) // 헤더를 무시한 나머지 행 수 검사
        //     Debug.LogError("Rows count does not match Data.summonIndexCount");

        // 헤더 이름을 기반으로 해당 데이터 필드에 값을 할당하는 딕셔너리
        var dataMappings = new Dictionary<string, Action<Data.RelicData, string>>
        {
            { "NAME", (data, value) => data.Name = value },
            { "INFO", (data, value) => data.info = value },
            { "EFFINFO", (data, value) => data.effectInfo = value },
            { "GRADE", (data, value) => data.grade = StringToGrade(value) },
            { "COMBINE", (data, value) => data.combines = StringToCombineFormula(value, data.index) },
            { "DROPNUM", (data, value) => data.dropNum = ParseInt(value)},
            { "N", (data, value) => data.n = ParseInt(value) },
            { "PARAM", (data, value) => data.param = StringToParam(value) },
        };

        // 모든 행과 첫 열을 제외한 모든 열에 대해 반복
        for (int i = 1; i < rows.Length; i++)
        {
            string[] columns = rows[i].Split('\t');
            Data.RelicData rowData = data.relicDatas[i + 2]; // 현재 행에 대한 SummonData 참조
            rowData.index = i + 2;

            // 첫 번째 열은 필드 이름이므로 데이터 매핑 시작은 두 번째 열(인덱스 1)부터
            for (int j = 0; j < columns.Length; j++)
            {
                string fieldName = fieldNames[j]; // 현재 열에 해당하는 필드 이름
                string value = columns[j]; // 현재 셀의 값

                // fieldName을 키로 사용하여 데이터 매핑 딕셔너리에서 매핑 함수를 찾고 실행
                if (dataMappings.TryGetValue(fieldName.Trim(), out var setData))
                {
                    setData(rowData, value);
                }
                else
                {
                    // 없는 헤더도 무시
                    //Debug.LogWarning($"Unrecognized field name '{fieldName}' in TSV data");
                }
            }
        }
    }

    void SheetToOtherData(string tsv)
    {
        string[] rows = tsv.Split('\n');
        string[] fieldNames = rows[0].Split('\t');

        // if (rows.Length - 1 != Data.enemyIndexCount) // 헤더를 무시한 나머지 행 수 검사
        //     Debug.LogError("Rows count does not match Data.summonIndexCount");

        // 헤더 이름을 기반으로 해당 데이터 필드에 값을 할당하는 딕셔너리
        var dataMappings = new Dictionary<string, Action<Data.AcsensionData, string>>
        {
            { "KORINFO", (data, value) => data.info = value },
            { "PARAM", (data, value) => data.param = ParseFloat(value) },
        };

        // 모든 행과 첫 열을 제외한 모든 열에 대해 반복
        for (int i = 1; i < rows.Length; i++)
        {
            string[] columns = rows[i].Split('\t');
            Data.AcsensionData rowData = data.acsensionDatas[i]; // 현재 행에 대한 SummonData 참조

            // 첫 번째 열은 필드 이름이므로 데이터 매핑 시작은 두 번째 열(인덱스 1)부터
            for (int j = 0; j < columns.Length; j++)
            {
                string fieldName = fieldNames[j]; // 현재 열에 해당하는 필드 이름
                string value = columns[j]; // 현재 셀의 값

                // fieldName을 키로 사용하여 데이터 매핑 딕셔너리에서 매핑 함수를 찾고 실행
                if (dataMappings.TryGetValue(fieldName.Trim(), out var setData))
                {
                    setData(rowData, value);
                }
                else
                {
                    // 없는 헤더도 무시
                    //Debug.LogWarning($"Unrecognized field name '{fieldName}' in TSV data");
                }
            }
        }
    }

    void SheetToTimeData(string tsv)
    {
        TimeDataManager t = GM.timeDataManager;
        PlayerData p = GM.playerData;
        ShopManager s = GM.shopManager;
        string[] rows = tsv.Split('\n');

        int i = 0;
        t.initGold = (int)ParseDouble(rows[i++].Split('\t')[1]);
        t.gold0m = ParseDouble(rows[i++].Split('\t')[1]);
        t.gold30m = ParseDouble(rows[i++].Split('\t')[1]);
        t.goldToDPS0m = ParseDouble(rows[i++].Split('\t')[1]);
        t.goldToDPS30m = ParseDouble(rows[i++].Split('\t')[1]);
        t.spDelay0m = ParseDouble(rows[i++].Split('\t')[1]);
        t.spDelay30m = ParseDouble(rows[i++].Split('\t')[1]);
        t.damage0m = ParseDouble(rows[i++].Split('\t')[1]);
        t.hpBouns0m = ParseDouble(rows[i++].Split('\t')[1]);
        t.hpBouns30m = ParseDouble(rows[i++].Split('\t')[1]);
        t.attackMult0m = ParseDouble(rows[i++].Split('\t')[1]);
        t.attackMult30m = ParseDouble(rows[i++].Split('\t')[1]);
        t.difficult = ParseDouble(rows[i++].Split('\t')[1]);
        t.meleeRatio = ParseDouble(rows[i++].Split('\t')[1]);
        t.earningSec = (int)ParseDouble(rows[i++].Split('\t')[1]);
        t.baseDamage = ParseDouble(rows[i++].Split('\t')[1]);
        p.hpM15 = ParseFloat(rows[i++].Split('\t')[1]);
        p.hpM20 = ParseFloat(rows[i++].Split('\t')[1]);
        p.moveSpeedM20 = ParseFloat(rows[i++].Split('\t')[1]);
        t.relicDivide = ParseDouble(rows[i++].Split('\t')[1]);
        t.toDPSRatio0m = ParseDouble(rows[i++].Split('\t')[1]);
        t.toDPSRatio30m = ParseDouble(rows[i++].Split('\t')[1]);
        t.attackSpdelayPow = ParseDouble(rows[i++].Split('\t')[1]);
        t.bossBerserk = ParseFloat(rows[i++].Split('\t')[1]);
        t.eliteBerserk = ParseFloat(rows[i++].Split('\t')[1]);
        t.enemyBerserk = ParseFloat(rows[i++].Split('\t')[1]);
        s.relicCountM = ParseFloat(rows[i++].Split('\t')[1]);
        t.bossCombatTime = (int)ParseDouble(rows[i++].Split('\t')[1]);
        t.eliteCombatTime = (int)ParseDouble(rows[i++].Split('\t')[1]);
        t.bossPOW = ParseDouble(rows[i++].Split('\t')[1]);
        p.hpOrigin = ParseInt(rows[i++].Split('\t')[1]);
    }
}

