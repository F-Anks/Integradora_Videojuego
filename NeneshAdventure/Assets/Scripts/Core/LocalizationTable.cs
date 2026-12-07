using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeneshAdventure.Core
{
    public enum GameLanguage
    {
        ES = 0,
        EN = 1,
        JA = 2,
        DE = 3
    }

    /// <summary>
    /// Centralized localization dictionary (ES / EN / JA / DE) for all UI, HUD, and prompts.
    /// Zero text is ever baked into sprites.
    /// </summary>
    public static class LocalizationTable
    {
        public static GameLanguage CurrentLanguage { get; private set; } = GameLanguage.ES;
        public static event Action<GameLanguage> OnLanguageChanged;

        static readonly Dictionary<string, string[]> Entries = new Dictionary<string, string[]>
        {
            // Order: [ES, EN, JA, DE]
            ["game_title"] = new[] { "NENESH ADVENTURE", "NENESH ADVENTURE", "ネネッシュ・アドベンチャー", "NENESH ADVENTURE" },
            ["game_subtitle"] = new[] { "El Bosque de Tupu", "The Forest of Tupu", "トゥプの森", "Der Wald von Tupu" },
            ["menu_play"] = new[] { "JUGAR NIVEL 1", "PLAY LEVEL 1", "レベル1をプレイ", "LEVEL 1 SPIELEN" },
            ["menu_levels"] = new[] { "MAPA DE NIVELES", "LEVEL SELECT", "レベル選択", "LEVELAUSWAHL" },
            ["menu_intro"] = new[] { "VER INTRO (C1)", "WATCH INTRO (C1)", "イントロを見る (C1)", "INTRO ANSEHEN (C1)" },
            ["menu_options"] = new[] { "OPCIONES Y CONTROLES", "OPTIONS & CONTROLS", "設定・操作方法", "OPTIONEN & STEUERUNG" },
            ["menu_credits"] = new[] { "CRÉDITOS", "CREDITS", "クレジット", "CREDITS" },
            ["menu_quit"] = new[] { "SALIR", "QUIT", "終了", "BEENDEN" },
            ["btn_back"] = new[] { "VOLVER", "BACK", "戻る", "ZURÜCK" },

            // Level Select & Biomes
            ["levels_title"] = new[] { "MAPA DEL REINO", "KINGDOM MAP", "王国マップ", "KÖNIGREICHSKARTE" },
            ["biome_1_name"] = new[] { "1. EL BOSQUE", "1. THE FOREST", "1. 森", "1. DER WALD" },
            ["biome_1_desc"] = new[] { "Jefe: Gran Lobo\nDisponible", "Boss: Great Wolf\nPlayable", "ボス: 大狼\nプレイ可能", "Boss: Großer Wolf\nSpielbar" },
            ["biome_2_name"] = new[] { "2. PANTANO", "2. SWAMP", "2. 沼地", "2. SUMPF" },
            ["biome_3_name"] = new[] { "3. DESIERTO", "3. DESERT", "3. 砂漠", "3. WÜSTE" },
            ["biome_4_name"] = new[] { "4. MONTAÑA", "4. MOUNTAIN", "4. 雪山", "4. GEBIRGE" },
            ["biome_5_name"] = new[] { "5. CALDERA", "5. CALDERA", "5. カルデラ", "5. KALDERA" },
            ["biome_6_name"] = new[] { "6. FORTALEZA DE MALIK", "6. MALIK'S FORTRESS", "6. マリクの要塞", "6. MALIKS FESTUNG" },
            ["coming_soon"] = new[] { "PRÓXIMAMENTE", "COMING SOON", "近日公開", "BALD VERFÜGBAR" },

            // Options & Controls (Jump strictly SPACE)
            ["opt_title"] = new[] { "OPCIONES Y CONTROLES", "OPTIONS & CONTROLS", "設定と操作", "OPTIONEN & STEUERUNG" },
            ["opt_master"] = new[] { "Volumen General", "Master Volume", "マスター音量", "Gesamtlautstärke" },
            ["opt_music"] = new[] { "Volumen Música", "Music Volume", "音楽音量", "Musiklautstärke" },
            ["opt_sfx"] = new[] { "Volumen Efectos", "SFX Volume", "効果音音量", "Effektlautstärke" },
            ["opt_lang"] = new[] { "Idioma", "Language", "言語", "Sprache" },
            ["ctrl_header"] = new[] { "CONTROLES PC", "PC CONTROLS", "PC操作方法", "PC-STEUERUNG" },
            ["ctrl_list"] = new[] {
                "• Moverse: A / D o Flechas\n• Saltar / Doble Salto: ESPACIO\n• Atacar (Palo): X\n• Bloquear / Parry (Tapa de barril): C\n• Dash (Invulnerable): SHIFT\n• Interactuar (Hogueras / Recursos / Cueva): E\n• Inventario: TAB   |   Pausa: ESC",
                "• Move: A / D or Arrow Keys\n• Jump / Double Jump: SPACE\n• Attack (Stick): X\n• Block / Parry (Barrel Lid): C\n• Dash (i-frames): SHIFT\n• Interact (Campfires / Resources / Cave): E\n• Inventory: TAB   |   Pause: ESC",
                "• 移動: A / D または 矢印キー\n• ジャンプ / 二段ジャンプ: SPACE\n• 攻撃 (棒): X\n• 防御 / パリィ (樽の蓋): C\n• ダッシュ: SHIFT\n• 調べる / 採掘: E\n• インベントリ: TAB   |   ポーズ: ESC",
                "• Bewegen: A / D oder Pfeiltasten\n• Springen / Doppelsprung: LEERTASTE\n• Angriff (Stock): X\n• Block / Parry (Fassdeckel): C\n• Dash (i-Frames): SHIFT\n• Interagieren: E\n• Inventar: TAB   |   Pause: ESC"
            },

            // Credits
            ["credits_title"] = new[] { "CRÉDITOS", "CREDITS", "クレジット", "CREDITS" },
            ["credits_body"] = new[] {
                "NENESH ADVENTURE\nProyecto Integrador — Creación de Videojuegos\n\nDocente: MTI Ricardo Luna Santos\n\nIntegrantes:\n• José Francisco Flores Amador\n• Francisco García García\n• Obed Guzmán Flores",
                "NENESH ADVENTURE\nCapstone Project — Video Game Creation\n\nInstructor: MTI Ricardo Luna Santos\n\nTeam:\n• José Francisco Flores Amador\n• Francisco García García\n• Obed Guzmán Flores",
                "NENESH ADVENTURE\nゲーム制作プロジェクト\n\n担当教員: MTI Ricardo Luna Santos\n\n開発メンバー:\n• José Francisco Flores Amador\n• Francisco García García\n• Obed Guzmán Flores",
                "NENESH ADVENTURE\nIntegratives Spielprojekt\n\nDozent: MTI Ricardo Luna Santos\n\nTeam:\n• José Francisco Flores Amador\n• Francisco García García\n• Obed Guzmán Flores"
            },

            // Loading Screen
            ["loading_title"] = new[] { "CARGANDO...", "LOADING...", "読み込み中...", "LÄDT..." },
            ["tip_1"] = new[] { "CONSEJO: Pulsa [C] justo antes de un golpe enemigo para hacer PARRY y aturdirlo.", "TIP: Tap [C] right before an enemy strike to PARRY and stun them.", "ヒント: 敵の攻撃直前に [C] でパリィすると敵を怯ませられます。", "TIPP: Drücke [C] kurz vor dem Treffer für einen PARRY." },
            ["tip_2"] = new[] { "CONSEJO: Usa [ESPACIO] dos veces para realizar un doble salto sobre obstáculos altos.", "TIP: Press [SPACE] twice to double-jump over tall obstacles.", "ヒント: [SPACE] を2回押すと二段ジャンプができます。", "TIPP: Drücke zweimal [LEERTASTE] für einen Doppelsprung." },
            ["tip_3"] = new[] { "CONSEJO: Presiona [SHIFT] para esquivar ataques con invulnerabilidad temporal.", "TIP: Press [SHIFT] to dash through danger with brief invulnerability.", "ヒント: [SHIFT] で無敵時間付きのダッシュ回避ができます。", "TIPP: Drücke [SHIFT] für einen Dash mit Unverwundbarkeit." },

            // Gameplay Banners & HUD
            ["banner_level1"] = new[] { "NIVEL 1: EL BOSQUE DE TUPU", "LEVEL 1: THE FOREST OF TUPU", "レベル1: トゥプの森", "LEVEL 1: WALD VON TUPU" },
            ["banner_cave"] = new[] { "CUEVA DEL BOSQUE — VETAS DE MINERAL", "FOREST CAVE — MINERAL VEINS", "森の洞窟 — 鉱脈", "WALDHÖHLE — ERZADERN" },
            ["banner_boss"] = new[] { "JEFE: ¡EL GRAN LOBO!", "BOSS: THE GREAT WOLF!", "ボス: 大狼！", "BOSS: DER GROSSE WOLF!" },
            ["boss_name"] = new[] { "GRAN LOBO — LÍDER DE LA MANADA", "GREAT WOLF — PACK LEADER", "大狼 — 群れの長", "GROSSER WOLF — RUDELFÜHRER" },
            ["hud_dash_ready"] = new[] { "DASH LISTO", "DASH READY", "ダッシュ準備完了", "DASH BEREIT" },
            ["hud_dash_cd"] = new[] { "RECARGANDO", "COOLDOWN", "クールダウン", "ABKLINGZEIT" },
            ["hud_gear"] = new[] { "Palo + Tapa de barril", "Stick + Barrel Lid", "棒 + 樽の蓋", "Stock + Fassdeckel" },
            ["hud_checkpoint_saved"] = new[] { "¡Hoguera encendida! Punto de control guardado.", "Campfire lit! Checkpoint saved.", "焚き火を灯した！チェックポイント保存。", "Lagerfeuer entzündet! Speicherpunkt aktiv." },
            ["hud_parry_nice"] = new[] { "¡PARRY PERFECTO!", "PERFECT PARRY!", "パーフェクトパリィ！", "PERFEKTER PARRY!" },

            // Prompts
            ["prompt_checkpoint"] = new[] { "[E] Encender hoguera (Checkpoint)", "[E] Light campfire (Checkpoint)", "[E] 焚き火を灯す", "[E] Lagerfeuer entzünden" },
            ["prompt_mine"] = new[] { "[E] Picar veta con pico", "[E] Mine vein with pickaxe", "[E] つるはしで採掘", "[E] Erz abbauen" },
            ["prompt_chop"] = new[] { "[E] Recolectar madera", "[E] Gather wood", "[E] 木材を採取", "[E] Holz sammeln" },
            ["prompt_cave_enter"] = new[] { "[E] Entrar a la cueva", "[E] Enter forest cave", "[E] 洞窟に入る", "[E] Höhle betreten" },
            ["prompt_cave_exit"] = new[] { "[E] Salir al bosque", "[E] Exit to forest", "[E] 森へ戻る", "[E] Zum Wald zurück" },
            ["prompt_victory"] = new[] { "[E] Camino a Aldea 1", "[E] Road to Village 1", "[E] 村1への道", "[E] Weg nach Dorf 1" },

            // Pause
            ["pause_title"] = new[] { "JUEGO EN PAUSA", "GAME PAUSED", "ポーズ中", "SPIEL PAUSIERT" },
            ["pause_resume"] = new[] { "REANUDAR", "RESUME", "再開", "FORTSETZEN" },
            ["pause_checkpoint"] = new[] { "VOLVER AL CHECKPOINT", "RESTART AT CHECKPOINT", "チェックポイントへ", "ZUM CHECKPOINT" },
            ["pause_restart"] = new[] { "REINICIAR NIVEL", "RESTART LEVEL", "レベルをやり直す", "LEVEL NEUSTARTEN" },
            ["pause_menu"] = new[] { "MENÚ PRINCIPAL", "MAIN MENU", "メインメニュー", "HAUPTMENÜ" },

            // Inventory
            ["inv_title"] = new[] { "INVENTARIO Y EQUIPO", "INVENTORY & GEAR", "インベントリ＆装備", "INVENTAR & AUSRÜSTUNG" },
            ["inv_gear_summary"] = new[] {
                "Arma: Palo del Bosque  |  Escudo: Tapa de Barril  |  Armadura: Ropa de Aldeano  |  Herramienta: Pico Básico",
                "Weapon: Forest Stick  |  Shield: Barrel Lid  |  Armor: Villager Clothes  |  Tool: Basic Pickaxe",
                "武器: 森の棒  |  盾: 樽の蓋  |  防具: 村人の服  |  道具: 基本のつるはし",
                "Waffe: Waldstock  |  Schild: Fassdeckel  |  Rüstung: Dorfkleidung  |  Werkzeug: Spitzhacke"
            },

            // Resources
            ["res_gold"] = new[] { "Oro", "Gold", "ゴールド", "Gold" },
            ["res_wood"] = new[] { "Madera", "Wood", "木材", "Holz" },
            ["res_coal"] = new[] { "Carbón", "Coal", "石炭", "Kohle" },
            ["res_stone"] = new[] { "Piedra", "Stone", "石材", "Stein" },
            ["res_rope"] = new[] { "Soga", "Rope", "ロープ", "Seil" },
            ["res_flint"] = new[] { "Pedernal", "Flint", "火打石", "Feuerstein" },
            ["res_leather"] = new[] { "Cuero", "Leather", "革", "Leder" },
            ["res_rawmeat"] = new[] { "Comida Cruda", "Raw Meat", "生肉", "Rohes Fleisch" },
            ["res_cookedmeat"] = new[] { "Comida Cocinada", "Cooked Meat", "調理済み肉", "Gebratenes Fleisch" },
            ["res_potion"] = new[] { "Poción", "Potion", "ポーション", "Trank" },

            // Defeat & Victory
            ["defeat_title"] = new[] { "HAS CAÍDO EN EL BOSQUE", "YOU FELL IN THE FOREST", "森で倒れてしまった", "IM WALD GEFALLEN" },
            ["defeat_lost_gold"] = new[] { "Oro perdido (25%): {0}  |  Oro restante: {1}", "Gold lost (25%): {0}  |  Remaining Gold: {1}", "失ったゴールド (25%): {0}  |  残り: {1}", "Verlorenes Gold (25%): {0}  |  Rest: {1}" },
            ["defeat_respawn"] = new[] { "REAPARECER EN CHECKPOINT", "RESPAWN AT CHECKPOINT", "チェックポイントから復活", "AM CHECKPOINT NEUSTARTEN" },
            ["victory_title"] = new[] { "¡VICTORIA! EL BOSQUE ES SEGURO", "VICTORY! THE FOREST IS SAFE", "勝利！森は守られた", "SIEG! DER WALD IST SICHER" },
            ["victory_stats"] = new[] { "Tiempo: {0}  |  Enemigos derrotados: {1}  |  Oro total: {2}\nJefe Gran Lobo derrotado — Camino a la Aldea 1 desbloqueado", "Time: {0}  |  Enemies defeated: {1}  |  Total Gold: {2}\nGreat Wolf defeated — Road to Village 1 unlocked", "クリア時間: {0}  |  撃破数: {1}  |  合計ゴールド: {2}\n大狼を撃破 — 村1への道が開通", "Zeit: {0}  |  Besiegte Gegner: {1}  |  Gold: {2}\nGroßer Wolf besiegt — Weg zu Dorf 1 frei" },
            ["victory_replay"] = new[] { "REJUGAR NIVEL 1", "REPLAY LEVEL 1", "もう一度プレイ", "LEVEL 1 WIEDERHOLEN" },

            // C1 Bridge
            ["c1_skip"] = new[] { "[ESPACIO / ESC] Saltar Intro → Nivel 1", "[SPACE / ESC] Skip Intro → Level 1", "[SPACE / ESC] スキップ → レベル1", "[LEERTASTE / ESC] Überspringen → Level 1" }
        };

        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            if (Entries.TryGetValue(key, out var arr))
            {
                int idx = (int)CurrentLanguage;
                if (idx >= 0 && idx < arr.Length)
                    return arr[idx];
            }
            return key;
        }

        public static void SetLanguage(GameLanguage lang)
        {
            if (CurrentLanguage == lang) return;
            CurrentLanguage = lang;
            PlayerPrefs.SetInt("nenesh_lang", (int)lang);
            PlayerPrefs.Save();
            OnLanguageChanged?.Invoke(lang);
        }

        public static void LoadSavedLanguage()
        {
            int saved = PlayerPrefs.GetInt("nenesh_lang", 0);
            CurrentLanguage = (GameLanguage)Mathf.Clamp(saved, 0, 3);
        }
    }
}
