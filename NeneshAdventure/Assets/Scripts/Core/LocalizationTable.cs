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
    /// Centralized localization dictionary (ES / EN / JA / DE) for all UI, HUD, Inventory, NPCs, and prompts.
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
                "• Moverse: A / D o Flechas\n• Saltar / Doble Salto: ESPACIO\n• Combo Cuerpo a Cuerpo: X (x2)\n• Bloquear / Parry: C\n• Dash (Invulnerable): SHIFT\n• Curar Rápido: Q\n• Interactuar / Picar / Cocinar: E\n• Inventario RPG: TAB   |   Pausa: ESC",
                "• Move: A / D or Arrow Keys\n• Jump / Double Jump: SPACE\n• Melee Combo: X (x2)\n• Block / Parry: C\n• Dash (i-frames): SHIFT\n• Quick Heal: Q\n• Interact / Mine / Cook: E\n• RPG Inventory: TAB   |   Pause: ESC",
                "• 移動: A / D または 矢印キー\n• ジャンプ / 二段ジャンプ: SPACE\n• 連続攻撃: X (x2)\n• 防御 / パリィ: C\n• ダッシュ: SHIFT\n• クイック回復: Q\n• 調べる / 採掘 / 料理: E\n• インベントリ: TAB   |   ポーズ: ESC",
                "• Bewegen: A / D oder Pfeiltasten\n• Springen / Doppelsprung: LEERTASTE\n• Nahkampf-Kombo: X (x2)\n• Block / Parry: C\n• Dash (i-Frames): SHIFT\n• Schnellheilung: Q\n• Interagieren / Kochen: E\n• Inventar: TAB   |   Pause: ESC"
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
            ["tip_1"] = new[] { "CONSEJO: Pulsa [C] justo antes de un golpe o flecha para hacer PARRY y reflejarla.", "TIP: Tap [C] right before a strike or arrow to PARRY and reflect it.", "ヒント: 攻撃や矢の直前に [C] でパリィ・反射ができます。", "TIPP: Drücke [C] kurz vor dem Treffer für PARRY & Reflexion." },
            ["tip_2"] = new[] { "CONSEJO: Pulsa [ESPACIO] dos veces para realizar un doble salto sobre obstáculos altos.", "TIP: Press [SPACE] twice to double-jump over tall obstacles.", "ヒント: [SPACE] を2回押すと二段ジャンプができます。", "TIPP: Drücke zweimal [LEERTASTE] für einen Doppelsprung." },
            ["tip_3"] = new[] { "CONSEJO: Presiona [SHIFT] para esquivar ataques con invulnerabilidad y estela.", "TIP: Press [SHIFT] to dash through danger with brief invulnerability.", "ヒント: [SHIFT] で無敵ダッシュ回避ができます。", "TIPP: Drücke [SHIFT] für einen Dash mit Unverwundbarkeit." },
            ["tip_4"] = new[] { "CONSEJO: Abre el inventario [TAB] para asar Carne Cruda + Carbón y curarte con [Q].", "TIP: Open [TAB] inventory to roast Raw Meat + Coal and heal with [Q].", "ヒント: [TAB] で生肉と石炭を調理し、[Q] で回復できます。", "TIPP: Öffne [TAB] zum Braten (Fleisch + Kohle) und heile mit [Q]." },

            // Gameplay Banners & HUD
            ["banner_level1"] = new[] { "NIVEL 1: EL BOSQUE DE TUPU", "LEVEL 1: THE FOREST OF TUPU", "レベル1: トゥプの森", "LEVEL 1: WALD VON TUPU" },
            ["banner_cave"] = new[] { "CUEVA DEL BOSQUE — VETAS DE MINERAL", "FOREST CAVE — MINERAL VEINS", "森の洞窟 — 鉱脈", "WALDHÖHLE — ERZADERN" },
            ["banner_boss"] = new[] { "JEFE: ¡EL GRAN LOBO!", "BOSS: THE GREAT WOLF!", "ボス: 大狼！", "BOSS: DER GROSSE WOLF!" },
            ["boss_name"] = new[] { "GRAN LOBO — LÍDER DE LA MANADA", "GREAT WOLF — PACK LEADER", "大狼 — 群れの長", "GROSSER WOLF — RUDELFÜHRER" },
            ["boss_splash_sub"] = new[] { "GUARDIÁN SALVAJE DEL BOSQUE", "WILD GUARDIAN OF THE FOREST", "森の荒ぶる守護者", "WILDER WÄCHTER DES WALDES" },
            ["hud_dash_ready"] = new[] { "DASH LISTO", "DASH READY", "ダッシュ準備完了", "DASH BEREIT" },
            ["hud_dash_cd"] = new[] { "RECARGANDO", "COOLDOWN", "クールダウン", "ABKLINGZEIT" },
            ["hud_gear"] = new[] { "Palo + Tapa de barril", "Stick + Barrel Lid", "棒 + 樽の蓋", "Stock + Fassdeckel" },
            ["hud_heal_hint"] = new[] { "[Q] Curar", "[Q] Heal", "[Q] 回復", "[Q] Heilen" },
            ["hud_checkpoint_saved"] = new[] { "¡Hoguera encendida! Punto de control guardado.", "Campfire lit! Checkpoint saved.", "焚き火を灯した！チェックポイント保存。", "Lagerfeuer entzündet! Speicherpunkt aktiv." },
            ["hud_parry_nice"] = new[] { "¡PARRY PERFECTO!", "PERFECT PARRY!", "パーフェクトパリィ！", "PERFEKTER PARRY!" },
            ["hud_parry_short"] = new[] { "¡PARRY!", "PARRY!", "パリィ！", "PARRY!" },
            ["hud_block_short"] = new[] { "¡BLOQUEO!", "BLOCKED!", "ガード！", "GEBLOCKT!" },
            ["hud_guard_break"] = new[] { "¡GUARDIA ROTA!", "GUARD BROKEN!", "ガードブレイク！", "DECKUNG GEBROCHEN!" },
            ["hud_guard_lbl"] = new[] { "ESCUDO", "SHIELD", "盾耐久", "SCHILD" },
            ["npc_smith_name"] = new[] { "HERRERO DE TUPU", "TUPU BLACKSMITH", "トゥプの鍛冶屋", "SCHMIED VON TUPU" },
            ["npc_chef_name"] = new[] { "COCINERO DE CAMPAÑA", "CAMP CHEF", "野営の料理人", "LAGERKOCH" },

            // Custom Control Rebinding
            ["bind_header"] = new[] { "PERSONALIZAR CONTROLES", "CUSTOMIZE CONTROLS", "キー設定", "STEUERUNG ANPASSEN" },
            ["bind_hint"] = new[] { "Haz clic en una tecla para cambiarla ([ESC] cancela)", "Click any keycap to rebind ([ESC] cancels)", "キーをクリックして変更 ([ESC]でキャンセル)", "Taste anklicken zum Ändern ([ESC] bricht ab)" },
            ["bind_press_key"] = new[] { "PULSA TECLA...", "PRESS KEY...", "キー入力...", "TASTE DRÜCKEN..." },
            ["bind_reset"] = new[] { "RESTABLECER CONTROLES", "RESET DEFAULTS", "初期設定に戻す", "ZURÜCKSETZEN" },
            ["act_move_left"] = new[] { "Mover Izquierda", "Move Left", "左へ移動", "Links bewegen" },
            ["act_move_right"] = new[] { "Mover Derecha", "Move Right", "右へ移動", "Rechts bewegen" },
            ["act_jump"] = new[] { "Saltar / Doble Salto", "Jump / Double Jump", "ジャンプ / 二段", "Springen / Doppelsprung" },
            ["act_attack"] = new[] { "Atacar (Combo)", "Melee Attack", "近接攻撃", "Nahkampfangriff" },
            ["act_block"] = new[] { "Defender / Parry", "Block / Parry", "防御 / パリィ", "Blocken / Parieren" },
            ["act_dash"] = new[] { "Dash (Invulnerable)", "Dash (i-Frames)", "ダッシュ回避", "Dash (Unverwundbar)" },
            ["act_interact"] = new[] { "Interactuar / Picar", "Interact / Mine", "調べる / 採掘", "Interagieren / Abbau" },
            ["act_heal"] = new[] { "Curar Rápido", "Quick Heal", "クイック回復", "Schnellheilung" },
            ["act_inventory"] = new[] { "Mochila RPG", "RPG Inventory", "バッグ / 装備", "RPG-Inventar" },

            // Prompts & NPCs
            ["prompt_checkpoint"] = new[] { "[E] Encender hoguera (Checkpoint)", "[E] Light campfire (Checkpoint)", "[E] 焚き火を灯す", "[E] Lagerfeuer entzünden" },
            ["prompt_mine"] = new[] { "[E] Picar veta con pico", "[E] Mine vein with pickaxe", "[E] つるはしで採掘", "[E] Erz abbauen" },
            ["prompt_chop"] = new[] { "[E] Recolectar madera", "[E] Gather wood", "[E] 木材を採取", "[E] Holz sammeln" },
            ["prompt_cave_enter"] = new[] { "[E] Entrar a la cueva", "[E] Enter forest cave", "[E] 洞窟に入る", "[E] Höhle betreten" },
            ["prompt_cave_exit"] = new[] { "[E] Salir al bosque", "[E] Exit to forest", "[E] 森へ戻る", "[E] Zum Wald zurück" },
            ["prompt_victory"] = new[] { "[E] Camino a Aldea 1", "[E] Road to Village 1", "[E] 村1への道", "[E] Weg nach Dorf 1" },
            ["prompt_npc_smith"] = new[] { "[E] Hablar con el Herrero", "[E] Talk to Blacksmith", "[E] 鍛冶屋と話す", "[E] Mit Schmied sprechen" },
            ["prompt_npc_chef"] = new[] { "[E] Asar carne con el Cocinero", "[E] Cook meat with Chef", "[E] 料理人と肉を焼く", "[E] Mit Koch braten" },
            ["npc_smith_tip1"] = new[] { "Herrero: Pulsa [X] dos veces para encadenar golpes y [C] para devolver flechas o garras.", "Blacksmith: Double-tap [X] for a combo and time [C] to parry arrows and claws!", "鍛冶屋: [X] 2回で連続攻撃、[C] で矢や爪をパリィできるぞ！", "Schmied: [X] zweimal für Kombo und [C] für Parry gegen Pfeile!" },
            ["npc_smith_tip2"] = new[] { "Herrero: Entra a la cueva del bosque con [E] para minar Carbón y Oro.", "Blacksmith: Enter the forest cave with [E] to mine Coal and Gold!", "鍛冶屋: 森の洞窟に入って石炭や金を採掘しよう！", "Schmied: Gehe in die Höhle mit [E] für Kohle und Gold!" },
            ["npc_chef_cooked"] = new[] { "Cocinero: ¡Listo! +1 Comida Preparada (+35 PV con [Q]).", "Chef: Fresh off the fire! +1 Cooked Meat (+35 HP with [Q]).", "料理人: 焼けただぞ！調理済み肉 +1 ([Q] で +35 HP)。", "Koch: Frisch gebraten! +1 Gebratenes Fleisch (+35 LP)." },
            ["npc_chef_tip"] = new[] { "Cocinero: Tráeme 1 Carne Cruda + 1 Carbón (o asa desde [TAB]) para preparar comida.", "Chef: Bring me 1 Raw Meat + 1 Coal (or cook from [TAB])!", "料理人: 生肉1つ＋石炭1つで焼いてやるぞ ([TAB] でも調理可能)。", "Koch: Bring mir 1 Rohes Fleisch + 1 Kohle (oder brate in [TAB])!" },
            ["cook_done_short"] = new[] { "+1 Asada!", "+1 Cooked!", "+1 調理!", "+1 Gebraten!" },

            // Pause
            ["pause_title"] = new[] { "JUEGO EN PAUSA", "GAME PAUSED", "ポーズ中", "SPIEL PAUSIERT" },
            ["pause_resume"] = new[] { "REANUDAR", "RESUME", "再開", "FORTSETZEN" },
            ["pause_checkpoint"] = new[] { "VOLVER AL CHECKPOINT", "RESTART AT CHECKPOINT", "チェックポイントへ", "ZUM CHECKPOINT" },
            ["pause_restart"] = new[] { "REINICIAR NIVEL", "RESTART LEVEL", "レベルをやり直す", "LEVEL NEUSTARTEN" },
            ["pause_menu"] = new[] { "MENÚ PRINCIPAL", "MAIN MENU", "メインメニュー", "HAUPTMENÜ" },

            // Custom RPG Inventory
            ["inv_title"] = new[] { "MOCHILA Y EQUIPO DE NENESH", "NENESH'S PACK & GEAR", "ネネッシュの装備とバッグ", "NENESHS RUCKSACK & AUSRÜSTUNG" },
            ["inv_gear_hdr"] = new[] { "EQUIPO EQUIPADO", "EQUIPPED GEAR", "装備品", "AUSRÜSTUNG" },
            ["inv_bag_hdr"] = new[] { "MOCHILA (4×3)", "BACKPACK (4×3)", "バッグ (4×3)", "RUCKSACK (4×3)" },
            ["inv_inspector_hdr"] = new[] { "INSPECTOR Y FOGÓN", "INSPECTOR & CAMPFIRE", "詳細・焚き火調理", "INSPEKTOR & FEUER" },
            ["inv_stats_fmt"] = new[] { "PV: {0}/{1}   ·   Ataque: 25-32   ·   Oro: {2}", "HP: {0}/{1}   ·   Attack: 25-32   ·   Gold: {2}", "HP: {0}/{1}   ·   攻撃: 25-32   ·   金貨: {2}", "LP: {0}/{1}   ·   Angriff: 25-32   ·   Gold: {2}" },
            ["inv_btn_use"] = new[] { "CONSUMIR (+PV)", "CONSUME (+HP)", "使う (+HP)", "VERWENDEN (+LP)" },
            ["inv_btn_cook"] = new[] { "ASAR CARNE (1 Cruda + 1 Carbón)", "ROAST MEAT (1 Raw + 1 Coal)", "肉を焼く (生肉1+石炭1)", "BRATEN (1 Roh + 1 Kohle)" },
            ["inv_cook_recipe"] = new[] { "Receta de campaña: 1 Comida Cruda + 1 Carbón → 1 Comida Preparada (+35 PV).", "Field Recipe: 1 Raw Meat + 1 Coal → 1 Cooked Meat (+35 HP).", "調理レシピ: 生肉1 + 石炭1 → 調理済み肉1 (+35 HP)。", "Rezept: 1 Rohes Fleisch + 1 Kohle → 1 Gebratenes Fleisch (+35 LP)." },
            ["inv_cooked_toast"] = new[] { "¡Asaste +1 Comida Preparada!", "Roasted +1 Cooked Meat!", "調理済み肉を1つ作った！", "+1 Gebratenes Fleisch hergestellt!" },
            ["inv_no_ingredients"] = new[] { "Necesitas 1 Comida Cruda y 1 Carbón para asar.", "Requires 1 Raw Meat and 1 Coal to roast.", "焼くには生肉1つと石炭1つが必要です。", "Benötigt 1 Rohes Fleisch und 1 Kohle." },
            ["inv_full_hp"] = new[] { "Tu salud ya está al máximo.", "Health is already full.", "体力はすでに満タンです。", "Gesundheit ist bereits voll." },
            ["inv_eq_weapon"] = new[] { "Palo del Bosque (25-32 daño)", "Forest Stick (25-32 dmg)", "森の棒 (25-32ダメージ)", "Waldstock (25-32 Schaden)" },
            ["inv_eq_shield"] = new[] { "Tapa de Barril (Bloqueo / Parry)", "Barrel Lid (Block / Parry)", "樽の蓋 (防御 / パリィ)", "Fassdeckel (Block / Parry)" },
            ["inv_eq_armor"] = new[] { "Ropa de Aldeano (Defensa básica)", "Villager Tunic (Base defense)", "村人の服 (基本防御)", "Dorfkleidung (Basis-Schutz)" },
            ["inv_eq_tool"] = new[] { "Pico Básico (Mina Carbón y Oro)", "Basic Pickaxe (Mines Coal & Gold)", "基本のつるはし (採掘用)", "Spitzhacke (Erzabbau)" },

            // Item Descriptions
            ["desc_gold"] = new[] { "Monedas doradas de Tupu. Al caer en combate pierdes el 25%. Úsalo con mercaderes en aldeas.", "Golden coins of Tupu. 25% is dropped upon defeat. Spent with village merchants.", "トゥプの金貨。倒れると25%失います。", "Goldmünzen aus Tupu. Bei Niederlage verlierst du 25%." },
            ["desc_wood"] = new[] { "Troncos firmes del bosque recogidos con [E]. Útiles para mejorar armas y reforzar la aldea.", "Sturdy forest timber gathered with [E]. Used for gear upgrades.", "森の木材。装備の強化に使います。", "Stabiles Waldholz für Ausrüstungs-Upgrades." },
            ["desc_coal"] = new[] { "Carbón mineral extraído en vetas o cuevas. Necesario junto con Carne Cruda para cocinar.", "Mineral coal mined from veins. Combined with Raw Meat to roast food.", "洞窟や鉱脈で採掘した石炭。肉を焼くのに必須。", "Steinkohle aus Höhlen. Zum Braten benötigt." },
            ["desc_stone"] = new[] { "Piedra tallada para forja y herramientas pesadas.", "Cut stone for smithing and heavy tools.", "鍛冶や道具作りに使う石材。", "Behauener Stein für Werkzeuge." },
            ["desc_rope"] = new[] { "Soga trenzada que sueltan los saqueadores del bosque.", "Braided rope dropped by forest raiders.", "盗賊が落とす丈夫なロープ。", "Geflochtenes Seil von Plünderern." },
            ["desc_flint"] = new[] { "Pedernal afilado ideal para encender hogueras o puntas de flecha.", "Sharp flint ideal for campfires and arrowheads.", "火打ち石。焚き火や矢じりに使う。", "Scharfer Feuerstein." },
            ["desc_leather"] = new[] { "Cuero curtible de lobos y jabalíes. Material clave para armaduras de montaña.", "Tough hide from wolves and boars. Key for armor upgrades.", "狼や猪から取れる革。防具強化に使う。", "Leder von Wölfen und Wildschweinen." },
            ["desc_rawmeat"] = new[] { "Carne fresca (+12 PV cruda). Ásala con Carbón para obtener +35 PV.", "Fresh raw meat (+12 HP raw). Roast with Coal for +35 HP!", "生肉 (そのまま+12 HP / 石炭で焼くと+35 HP)。", "Rohes Fleisch (+12 LP roh, gebraten +35 LP)." },
            ["desc_cookedmeat"] = new[] { "Carne asada jugosa. Restaura +35 PV al instante (o pulsa [Q]).", "Juicy roasted meat. Restores +35 HP instantly (or press [Q]).", "焼き上がった肉。即座にHPを35回復 ([Q])。", "Saftiges gebratenes Fleisch (+35 LP mit [Q])." },
            ["desc_potion"] = new[] { "Elixir curativo de hierbas del bosque. Restaura +60 PV al instante.", "Forest herbal elixir. Restores +60 HP instantly.", "森の薬草エリクサー。HPを60回復。", "Heilelixier (+60 LP sofort)." },

            // Resources
            ["res_gold"] = new[] { "Oro", "Gold", "ゴールド", "Gold" },
            ["res_wood"] = new[] { "Madera", "Wood", "木材", "Holz" },
            ["res_coal"] = new[] { "Carbón", "Coal", "石炭", "Kohle" },
            ["res_stone"] = new[] { "Piedra", "Stone", "石材", "Stein" },
            ["res_rope"] = new[] { "Soga", "Rope", "ロープ", "Seil" },
            ["res_flint"] = new[] { "Pedernal", "Flint", "火打石", "Feuerstein" },
            ["res_leather"] = new[] { "Cuero", "Leather", "革", "Leder" },
            ["res_rawmeat"] = new[] { "Comida Cruda", "Raw Meat", "生肉", "Rohes Fleisch" },
            ["res_cookedmeat"] = new[] { "Comida Preparada", "Cooked Meat", "調理済み肉", "Gebratenes Fleisch" },
            ["res_potion"] = new[] { "Poción", "Potion", "ポーション", "Trank" },

            // Defeat & Victory
            ["defeat_title"] = new[] { "HAS CAÍDO EN EL BOSQUE", "YOU FELL IN THE FOREST", "森で倒れてしまった", "IM WALD GEFALLEN" },
            ["defeat_lost_gold"] = new[] { "Oro perdido (25%): {0}  |  Oro restante: {1}", "Gold lost (25%): {0}  |  Remaining Gold: {1}", "失ったゴールド (25%): {0}  |  残り: {1}", "Verlorenes Gold (25%): {0}  |  Rest: {1}" },
            ["defeat_respawn"] = new[] { "REAPARECER EN CHECKPOINT", "RESPAWN AT CHECKPOINT", "チェックポイントから復活", "AM CHECKPOINT NEUSTARTEN" },
            ["victory_title"] = new[] { "¡VICTORIA! EL BOSQUE ES SEGURO", "VICTORY! THE FOREST IS SAFE", "勝利！森は守られた", "SIEG! DER WALD IST SICHER" },
            ["victory_stats"] = new[] { "Tiempo: {0}  |  Enemigos derrotados: {1}  |  Oro total: {2}\nJefe Gran Lobo derrotado — Camino a la Aldea 1 desbloqueado", "Time: {0}  |  Enemies defeated: {1}  |  Total Gold: {2}\nGreat Wolf defeated — Road to Village 1 unlocked", "クリア時間: {0}  |  撃破数: {1}  |  合計ゴールド: {2}\n大狼を撃破 — 村1への道が開通", "Zeit: {0}  |  Besiegte Gegner: {1}  |  Gold: {2}\nGroßer Wolf besiegt — Weg zu Dorf 1 frei" },
            ["victory_replay"] = new[] { "REJUGAR NIVEL 1", "REPLAY LEVEL 1", "もう一度プレイ", "LEVEL 1 WIEDERHOLEN" },

            // C1 Bridge
            ["c1_skip"] = new[] { "[ESPACIO / ESC] SALTAR INTRO >>", "[SPACE / ESC] SKIP INTRO >>", "[SPACE / ESC] スキップ >>", "[LEERTASTE / ESC] ÜBERSPRINGEN >>" }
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
