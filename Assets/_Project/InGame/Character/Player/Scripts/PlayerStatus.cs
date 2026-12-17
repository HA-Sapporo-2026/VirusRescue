using UnityEngine;

namespace VirusRescue
{
    public class PlayerStatus : MonoBehaviour
    {
        // 最大レベル
        const int MaxLevel = 99;

        // 移動倍率
        public float MoveMultiplier { get; private set; } = 1.0f;
        // 攻撃倍率
        public float AttackMultiplier { get; private set; } = 1.0f;
        // クリティカル
        public int Critical { get; private set; } = 2;
        // チャージ
        // 強チャージ秒数
        public float MaxChargeTime { get; private set; } = 3.0f;
        // 中チャージ秒数
        public float MediumChargeTime { get; private set; } = 1.8f;
        // 弱チャージ秒数
        public float SmallChargeTime { get; private set; } = 0.6f;
        // 血清所持数
        public int Serums { get; private set; } = 1;
        // ウイルスを受ける間隔(秒数)
        public float VirusDamageTime { get; private set; } = 2.0f;
        // 血清使用時の回復量
        public int SerumRecovery { get; private set; } = 40;
        // 感染率
        public float Infection { get; private set; } = 0.0f;
        // レベル
        public int Level { get; private set; } = 1;
        // 経験値
        public int Experience { get; private set; } = 0;

        /// <summary>
        /// 経験値を加算する関数
        /// </summary>
        /// <param name="experience"></param>
        public void IncreaseExperience(int experience)
        {
            if (Level >= MaxLevel)
                return;

            Experience += Mathf.Max(0, experience);
            OnExperienceChanged();
        }

        void OnExperienceChanged()
        {
            // 今のレベルに応じた必要経験値数を取得する
            int mustExperience = GetMustExperience();

            if (Experience >= mustExperience)
            {
                Experience -= mustExperience;

                // 必要経験値数に達しているので、レベルを上げる
                IncreaseLevel();
            }
        }

        int GetMustExperience()
        {
            // 次のレベルに上がるために必要な経験値数
            return Level switch
            {
                // 現在のレベルが 1 ～ 3 または 5 ～ 8 だったら、
                (>= 1 and <= 3) or (>= 5 and <= 8) => 500,

                // 現在のレベルが 4 だったら、
                4 => 800,

                // 現在のレベルが 9 または 10～13 または 15～18 だったら、
                9 or (>= 10 and <= 13) or (>= 15 and <= 18) => 1000,

                // 現在のレベルが 14 だったら、
                14 => 1300,

                // 現在のレベルが 19 または 20～23 または 25～28 だったら、
                19 or (>= 20 and <= 23) or (>= 25 and <= 28) => 1500,

                // 現在のレベルが 24 だったら、
                24 => 1800,

                // 現在のレベルが 29 または 30～33 または 35～38 だったら、
                29 or (>= 30 and <= 33) or (>= 35 and <= 38) => 2000,

                // 現在のレベルが 34 だったら、
                34 => 2300,

                // 現在のレベルが 39 または 40～43 または 45～48 だったら、
                39 or (>= 40 and <= 43) or (>= 45 and <= 48) => 2500,

                // 現在のレベルが 44 だったら、
                44 => 2800,

                // 現在のレベルが 49 または 50～53 または 55～58 だったら、
                49 or (>= 50 and <= 53) or (>= 55 and <= 58) => 3000,

                // 現在のレベルが 54 だったら、
                54 => 3300,

                // 現在のレベルが 59 または 60～63 または 65～68 だったら、
                59 or (>= 60 and <= 63) or (>= 65 and <= 68) => 3500,

                // 現在のレベルが 64 だったら、
                64 => 3800,

                // 現在のレベルが 69 または 70～73 または 75～78 だったら、
                69 or (>= 70 and <= 73) or (>= 75 and <= 78) => 4000,

                // 現在のレベルが 74 だったら、
                74 => 4300,

                // 現在のレベルが 79 または 80～83 または 85～88 だったら、
                79 or (>= 80 and <= 83) or (>= 85 and <= 88) => 4500,

                // 現在のレベルが 84 だったら、
                84 => 4800,

                // 現在のレベルが 89 または 90～93 または 95～97 だったら、
                89 or (>= 90 and <= 93) or (>= 95 and <= 97) => 5000,

                // 現在のレベルが 94 だったら、
                94 => 5300,

                // 現在のレベルが 98 だったら、
                98 => 5500,

                // 該当しなかった場合は -1 を返す
                _ => -1
            };
        }

        // レベルを増やす関数
        void IncreaseLevel()
        {
            Level = Mathf.Min(Level + 1, MaxLevel);
            Debug.Log($"レベルが{Level}に上昇");

            OnLevelChanged();
        }

        // レベルの上昇に伴うボーナス
        void OnLevelChanged()
        {
            switch (Level)
            {
                case 3:
                    GameManager.Instance.IncreaseUnLockCount();
                    break;

                case 5:
                    // 攻撃力10%上昇
                    AttackMultiplier = 1.1f;
                    GameManager.Instance.IncreaseUnLockCount();
                    break;

                case 7:
                    GameManager.Instance.IncreaseUnLockCount();
                    break;

                case 9:
                    GameManager.Instance.IncreaseUnLockCount();
                    break;

                case 10:
                    // 血清所持数が4個に増加
                    Serums = 4;
                    break;

                case 11:
                    GameManager.Instance.IncreaseUnLockCount();
                    break;

                case 15:
                    // 移動速度5%上昇
                    MoveMultiplier = 1.05f;
                    break;

                case 20:
                    // 攻撃力10%上昇
                    AttackMultiplier = 1.2f;
                    break;

                case 25:
                    // クリティカル率1%上昇
                    Critical += 1;
                    break;

                case 30:
                    // 毎秒受けるウイルスが2秒から4秒に変わる
                    VirusDamageTime = 4.0f;
                    break;

                case 35:
                    // クリティカル率が2%上昇
                    Critical += 2;
                    break;

                case 40:
                    // 血清の回復量が10上昇
                    SerumRecovery += 10;
                    break;

                case 45:
                    // クリティカル率が1%上昇
                    Critical += 1;
                    break;

                case 50:
                    // 移動速度が5%上昇
                    MoveMultiplier = 1.1f;
                    break;

                case 55:
                    // 血清の回復量が5上昇
                    SerumRecovery += 5;
                    break;

                case 60:
                    // 移動速度が5%上昇
                    MoveMultiplier = 1.15f;
                    break;

                case 65:
                    // チャージ時間の短縮
                    MaxChargeTime = 2.0f;
                    MediumChargeTime = 1.2f;
                    break;

                case 70:
                    // 攻撃力10%上昇
                    AttackMultiplier = 1.3f;
                    break;

                case 75:
                    // 移動速度が5%上昇
                    MoveMultiplier = 1.2f;
                    break;

                case 80:
                    // 血清所持数が5個に増加
                    Serums = 5;
                    break;

                case 85:
                    // 攻撃力10%上昇
                    AttackMultiplier = 1.4f;
                    break;

                case 90:
                    // 攻撃力10%上昇
                    AttackMultiplier = 1.5f;
                    break;

                case 95:
                    // 攻撃力10%上昇
                    AttackMultiplier = 1.6f;
                    break;

                case 99:
                    // ウイルスによるダメージ無効
                    // ？？？
                    // クリティカル率が100%になる
                    Critical = 100;
                    break;

                // 該当しない場合は何も無し
                default:
                    break;
            }
        }
    }
}