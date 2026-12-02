using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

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

            table = "Summons"; SheetToSummonData(summons);
            table = "Shop"; SheetToShopData(shop);
            table = "Enemies"; SheetToEnemyData(enemies);
            table = "Relics"; SheetToRelicData(relics);
            table = "TimeData"; SheetToTimeData(time);
            table = "Ascension"; SheetToOtherData(ascension);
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

    void SheetToSummonData(string tsv)
    {
        string[] rows = tsv.Split('\n');
        string[] fieldNames = rows[0].Split('\t');

        if (rows.Length - 1 != Data.summonIndexCount) // 헤더를 무시한 나머지 행 수 검사
            Debug.LogError("Rows count does not match Data.summonIndexCount");

        // 헤더 이름을 기반으로 해당 데이터 필드에 값을 할당하는 딕셔너리
        var dataMappings = new Dictionary<string, Action<Data.SummonData, string>>
        {
            { "COST", (data, value) => data.star[0].cost = int.Parse(value) },
            { "TYPE", (data, value) => data.star[0].type = (Data.SummonType)int.Parse(value) },
            { "PRICE", (data, value) => data.star[0].price = int.Parse(value) },
            { "MULTI", (data, value) => data.star[0].statOrigin.multi = int.Parse(value) },
            { "MOVSPD", (data, value) => data.star[0].statOrigin.moveSpeed = float.Parse(value) },
            { "WEI", (data, value) => data.star[0].statOrigin.weight = float.Parse(value) },
            { "HP", (data, value) => data.star[0].statOrigin.hp = int.Parse(value) },
            { "REGEN", (data, value) => data.star[0].statOrigin.regen = float.Parse(value) },
            { "DEF", (data, value) => data.star[0].statOrigin.defense = int.Parse(value) },
            { "ATK", (data, value) => data.star[0].statOrigin.damage = int.Parse(value) },
            { "ATKSPD", (data, value) => data.star[0].statOrigin.attackSpeed = float.Parse(value) },
            { "POWER", (data, value) => data.star[0].statOrigin.power = float.Parse(value) },
            { "CRIT", (data, value) => data.star[0].statOrigin.crit = int.Parse(value) },
            { "LIFESTL", (data, value) => data.star[0].statOrigin.lifesteal = int.Parse(value) },
            { "RANGE", (data, value) => data.star[0].statOrigin.range = float.Parse(value) },
            { "SIGHT", (data, value) => data.star[0].statOrigin.sight = float.Parse(value) },
            { "PNUM", (data, value) => data.star[0].projectileNum = int.Parse(value) },
            { "PEXPL", (data, value) => data.star[0].projectileExplosion = float.Parse(value) },
            { "PSPEED", (data, value) => data.star[0].projectileSpeed = float.Parse(value) },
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
                if (dataMappings.TryGetValue(fieldName.TrimEnd(), out var setData))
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
            { "MULTI", (data, value) => data.multi = int.Parse(value) },
            { "MOVMULT", (data, value) => data.moveSpeedOrigin = float.Parse(value) },
            { "WEI", (data, value) => data.weightM = float.Parse(value) },
            { "HP", (data, value) => data.originHp = int.Parse(value) } ,
            { "DEF", (data, value) => data.defense = int.Parse(value) },
            { "ATK", (data, value) => data.damage = float.Parse(value) },
            { "ATKSPD", (data, value) => data.attackSpeedO = float.Parse(value) },
            { "POWER", (data, value) => data.power = float.Parse(value) },
            { "GOLD", (data, value) => data.gold = float.Parse(value) },
            { "ATKMULT", (data, value) => data.damageM = float.Parse(value) },
            { "HPMULT", (data, value) => data.hpM = float.Parse(value) },
            { "DEFMULT", (data, value) => data.defenseM = float.Parse(value) },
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
                if (dataMappings.TryGetValue(fieldName.TrimEnd(), out var setData))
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
            { "MAXSUMMON", (data, value) => data.maxSummonO = int.Parse(value) },
            { "LEVELUPCOST", (data, value) => data.levelUpCostO = int.Parse(value) },
            { "PCOST10", (data, value) => data.pCost10 = int.Parse(value) },
            { "PCOST30", (data, value) => data.pCost30 = int.Parse(value) } ,
            { "PCOST100", (data, value) => data.pCost100 = int.Parse(value) },
            { "PCOST300", (data, value) => data.pCost300 = int.Parse(value) },
            { "PRELIC", (data, value) => data.pRelic = int.Parse(value) },
            { "SUMOFPERCENT", (data, value) => data.sumOfPercent = int.Parse(value) },
            { "REROLLCOST", (data, value) => data.rerollCostO = int.Parse(value) },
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
                if (dataMappings.TryGetValue(fieldName.TrimEnd(), out var setData))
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
        switch (str)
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
        return Data.RelicGrade.common;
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
            param.Add(float.Parse(splits[i]));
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
            { "DROPNUM", (data, value) => data.dropNum = int.Parse(value)},
            { "N", (data, value) => data.n = int.Parse(value) },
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
                if (dataMappings.TryGetValue(fieldName.TrimEnd(), out var setData))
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
            { "PARAM", (data, value) => data.param = float.Parse(value) },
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
                if (dataMappings.TryGetValue(fieldName.TrimEnd(), out var setData))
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
        t.initGold = (int)double.Parse(rows[i++].Split('\t')[1]);
        t.gold0m = double.Parse(rows[i++].Split('\t')[1]);
        t.gold30m = double.Parse(rows[i++].Split('\t')[1]);
        t.goldToDPS0m = double.Parse(rows[i++].Split('\t')[1]);
        t.goldToDPS30m = double.Parse(rows[i++].Split('\t')[1]);
        t.spDelay0m = double.Parse(rows[i++].Split('\t')[1]);
        t.spDelay30m = double.Parse(rows[i++].Split('\t')[1]);
        t.damage0m = double.Parse(rows[i++].Split('\t')[1]);
        t.hpBouns0m = double.Parse(rows[i++].Split('\t')[1]);
        t.hpBouns30m = double.Parse(rows[i++].Split('\t')[1]);
        t.attackMult0m = double.Parse(rows[i++].Split('\t')[1]);
        t.attackMult30m = double.Parse(rows[i++].Split('\t')[1]);
        t.difficult = double.Parse(rows[i++].Split('\t')[1]);
        t.meleeRatio = double.Parse(rows[i++].Split('\t')[1]);
        t.earningSec = (int)double.Parse(rows[i++].Split('\t')[1]);
        t.baseDamage = double.Parse(rows[i++].Split('\t')[1]);
        p.hpM15 = float.Parse(rows[i++].Split('\t')[1]);
        p.hpM20 = float.Parse(rows[i++].Split('\t')[1]);
        p.moveSpeedM20 = float.Parse(rows[i++].Split('\t')[1]);
        t.relicDivide = double.Parse(rows[i++].Split('\t')[1]);
        t.toDPSRatio0m = double.Parse(rows[i++].Split('\t')[1]);
        t.toDPSRatio30m = double.Parse(rows[i++].Split('\t')[1]);
        t.attackSpdelayPow = double.Parse(rows[i++].Split('\t')[1]);
        t.bossBerserk = float.Parse(rows[i++].Split('\t')[1]);
        t.eliteBerserk = float.Parse(rows[i++].Split('\t')[1]);
        t.enemyBerserk = float.Parse(rows[i++].Split('\t')[1]);
        s.relicCountM = float.Parse(rows[i++].Split('\t')[1]);
        t.bossCombatTime = (int)double.Parse(rows[i++].Split('\t')[1]);
        t.eliteCombatTime = (int)double.Parse(rows[i++].Split('\t')[1]);
        t.bossPOW = double.Parse(rows[i++].Split('\t')[1]);
        p.hpOrigin = int.Parse(rows[i++].Split('\t')[1]);
    }
}

