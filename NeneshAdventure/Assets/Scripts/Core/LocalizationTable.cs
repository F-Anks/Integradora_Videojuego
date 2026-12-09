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
            ["menu_play_l2"] = new[] { "JUGAR NIVEL 2", "PLAY LEVEL 2", "レベル2をプレイ", "LEVEL 2 SPIELEN" },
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
            ["biome_2_desc"] = new[] { "Jefe: Rey Rana\nDisponible", "Boss: Frog King\nPlayable", "ボス: カエル王\nプレイ可能", "Boss: Froschkönig\nSpielbar" },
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
            ["tip_5"] = new[] { "CONSEJO: En el Pantano, no te quedes quieto sobre el lodo o te hundirás. ¡Salta a los nenúfares!", "TIP: In the Swamp, keep moving on bog mud or you'll sink! Jump onto lily pads!", "ヒント: 沼地の泥の上で立ち止まると沈みます！ハスの葉へ飛び乗ろう！", "TIPP: Im Sumpf nicht im Schlamm stehenbleiben! Springe auf Seerosenblätter!" },

            // Gameplay Banners & HUD
            ["banner_level1"] = new[] { "NIVEL 1: EL BOSQUE DE TUPU", "LEVEL 1: THE FOREST OF TUPU", "レベル1: トゥプの森", "LEVEL 1: WALD VON TUPU" },
            ["banner_level2"] = new[] { "NIVEL 2: ALDEA 1 Y EL PANTANO", "LEVEL 2: VILLAGE 1 & THE SWAMP", "レベル2: 第1の村と沼地", "LEVEL 2: DORF 1 & DER SUMPF" },
            ["banner_cave"] = new[] { "CUEVA DEL BOSQUE — VETAS DE MINERAL", "FOREST CAVE — MINERAL VEINS", "森の洞窟 — 鉱脈", "WALDHÖHLE — ERZADERN" },
            ["banner_swamp_cave"] = new[] { "CUEVA DEL PANTANO — MINERALES", "SWAMP CAVE — MINERAL VEINS", "沼地の洞窟 — 鉱脈", "SUMPFHÖHLE — ERZADERN" },
            ["banner_boss"] = new[] { "JEFE: ¡EL GRAN LOBO!", "BOSS: THE GREAT WOLF!", "ボス: 大狼！", "BOSS: DER GROSSE WOLF!" },
            ["boss_name"] = new[] { "GRAN LOBO — LÍDER DE LA MANADA", "GREAT WOLF — PACK LEADER", "大狼 — 群れの長", "GROSSER WOLF — RUDELFÜHRER" },
            ["boss_splash_sub"] = new[] { "GUARDIÁN SALVAJE DEL BOSQUE", "WILD GUARDIAN OF THE FOREST", "森の荒ぶる守護者", "WILDER WÄCHTER DES WALDES" },
            ["boss2_name"] = new[] { "REY RANA — SEÑOR DEL PANTANO", "FROG KING — LORD OF THE BOG", "カエル王 — 沼地の覇者", "FROSCHKÖNIG — HERR DES SUMPFES" },
            ["boss2_splash_sub"] = new[] { "MONARCA ANFIBIO DE LA CIÉNAGA", "AMPHIBIAN MONARCH OF THE MARSH", "暗き沼の巨大王", "AMPHIBIENMONARCH DES MOORS" },
            ["hud_swamp_sink"] = new[] { "¡LODO! MUÉVETE", "SINKING! MOVE", "泥沈下！動け", "VERSINKEN! LAUF" },
            ["hud_sinking_pop"] = new[] { "¡TE HUNDES!", "SINKING!", "沈む！", "DU SINKST!" },
            ["hud_frog_stole"] = new[] { "-{0} Oro robado!", "-{0} Gold stolen!", "-{0} 金貨奪われた!", "-{0} Gold gestohlen!" },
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
            ["npc_merchant_name"] = new[] { "MERCADER DE ALDEA 1", "VILLAGE 1 MERCHANT", "第1の村の商人", "HÄNDLER VON DORF 1" },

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
            ["prompt_swamp_cave_exit"] = new[] { "[E] Salir al pantano", "[E] Exit to swamp", "[E] 沼地へ戻る", "[E] Zum Sumpf zurück" },
            ["prompt_victory"] = new[] { "[E] Camino a Aldea 1", "[E] Road to Village 1", "[E] 村1への道", "[E] Weg nach Dorf 1" },
            ["prompt_victory_l2"] = new[] { "[E] Camino a Aldea 2 (Desierto)", "[E] Road to Village 2 (Desert)", "[E] 村2（砂漠）への道", "[E] Weg zu Dorf 2 (Wüste)" },
            ["prompt_npc_smith"] = new[] { "[E] Hablar con el Herrero", "[E] Talk to Blacksmith", "[E] 鍛冶屋と話す", "[E] Mit Schmied sprechen" },
            ["prompt_npc_smith_forge"] = new[] { "[E] Forjar mejora con el Herrero", "[E] Forge upgrade with Blacksmith", "[E] 鍛冶屋で装備強化", "[E] Beim Schmied verbessern" },
            ["prompt_npc_chef"] = new[] { "[E] Asar carne con el Cocinero", "[E] Cook meat with Chef", "[E] 料理人と肉を焼く", "[E] Mit Koch braten" },
            ["prompt_npc_merchant"] = new[] { "[E] Comprar Poción (20 Oro)", "[E] Buy Potion (20 Gold)", "[E] ポーション購入 (20金貨)", "[E] Trank kaufen (20 Gold)" },
            ["npc_smith_forged_sword"] = new[] { "Herrero: ¡Forjé la Espada Corta de Hierro! (Ataque 35-45).", "Blacksmith: Forged Iron Short Sword! (Attack 35-45).", "鍛冶屋: 鉄のショートソードを鍛えたぞ！(攻撃 35-45)。", "Schmied: Eisenschwert geschmiedet! (Angriff 35-45)." },
            ["npc_smith_forged_shield"] = new[] { "Herrero: ¡Forjé la Rodela Reforzada! (+35 Guardia de Escudo).", "Blacksmith: Forged Reinforced Buckler! (+35 Shield Guard).", "鍛冶屋: 強化バックラーが完成だ！(盾耐久 +35)。", "Schmied: Verstärkter Buckler geschmiedet! (+35 Schild)." },
            ["npc_smith_forged_armor"] = new[] { "Herrero: ¡Cosí tu Gambesón Reforzado! (+25 Salud Máxima).", "Blacksmith: Crafted Reinforced Gambeson! (+25 Max HP).", "鍛冶屋: 強化ギャンベゾンを作ったぞ！(最大HP +25)。", "Schmied: Gambeson gefertigt! (+25 Max LP)." },
            ["npc_smith_all_forged"] = new[] { "Herrero: Ya llevas el mejor equipo de Aldea 1. ¡Ten cuidado con el lodo y el Rey Rana!", "Blacksmith: Your Aldea 1 gear is maxed! Watch out for bog mud and Frog King!", "鍛冶屋: 第1の村の最高装備だ！泥沼とカエル王に気をつけろ！", "Schmied: Deine Ausrüstung ist maximal! Achte auf den Schlamm!" },
            ["npc_smith_need_sword"] = new[] { "Herrero: Para la Espada de Hierro (+10 ATQ) necesito 30 Oro, 3 Madera y 2 Piedra.", "Blacksmith: Iron Short Sword (+10 ATK) costs 30 Gold, 3 Wood, and 2 Stone.", "鍛冶屋: 鉄の剣(+10攻撃)には金貨30・木材3・石材2が必要だ。", "Schmied: Eisenschwert (+10 ANG) kostet 30 Gold, 3 Holz, 2 Stein." },
            ["npc_smith_need_shield"] = new[] { "Herrero: Para la Rodela Reforzada necesito 25 Oro y 3 Madera.", "Blacksmith: Reinforced Buckler costs 25 Gold and 3 Wood.", "鍛冶屋: 強化バックラーには金貨25・木材3が必要だ。", "Schmied: Verstärkter Buckler kostet 25 Gold und 3 Holz." },
            ["npc_smith_need_armor"] = new[] { "Herrero: Para el Gambesón (+25 PV máx) necesito 35 Oro y 3 Cuero.", "Blacksmith: Gambeson (+25 Max HP) costs 35 Gold and 3 Leather.", "鍛冶屋: ギャンベゾン(+25最大HP)には金貨35・革3が必要だ。", "Schmied: Gambeson (+25 Max LP) kostet 35 Gold und 3 Leder." },
            ["npc_merchant_bought"] = new[] { "Mercader: ¡Excelente compra! +1 Poción curativa (+60 PV con [Q] o [TAB]).", "Merchant: Fine trade! +1 Healing Potion (+60 HP via [Q] or [TAB]).", "商人: まいど！回復ポーション +1 (+60 HP)。", "Händler: Guter Handel! +1 Heiltrank (+60 LP)." },
            ["npc_merchant_tip"] = new[] { "Mercader: Vendo Pociones (+60 PV) a 20 Oro. ¡Úsalas si las Ranas Gigantes te alcanzan!", "Merchant: Potions (+60 HP) cost 20 Gold. Stock up before the Swamp!", "商人: ポーション(+60 HP)は金貨20だ。沼の巨大ガエルに備えよう！", "Händler: Tränke (+60 LP) kosten 20 Gold. Rüste dich für den Sumpf!" },
            ["forge_done_short"] = new[] { "¡FORJADO!", "FORGED!", "鍛造完了！", "GESCHMIEDED!" },
            ["buy_done_short"] = new[] { "+1 Poción!", "+1 Potion!", "+1 ポーション!", "+1 Trank!" },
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
            ["inv_stats_fmt_dyn"] = new[] { "PV: {0}/{1}   ·   Ataque: {2}-{3}   ·   Oro: {4}", "HP: {0}/{1}   ·   Attack: {2}-{3}   ·   Gold: {4}", "HP: {0}/{1}   ·   攻撃: {2}-{3}   ·   金貨: {4}", "LP: {0}/{1}   ·   Angriff: {2}-{3}   ·   Gold: {4}" },
            ["inv_btn_use"] = new[] { "CONSUMIR (+PV)", "CONSUME (+HP)", "使う (+HP)", "VERWENDEN (+LP)" },
            ["inv_btn_cook"] = new[] { "ASAR CARNE (1 Cruda + 1 Carbón)", "ROAST MEAT (1 Raw + 1 Coal)", "肉を焼く (生肉1+石炭1)", "BRATEN (1 Roh + 1 Kohle)" },
            ["inv_cook_recipe"] = new[] { "Receta de campaña: 1 Comida Cruda + 1 Carbón → 1 Comida Preparada (+35 PV).", "Field Recipe: 1 Raw Meat + 1 Coal → 1 Cooked Meat (+35 HP).", "調理レシピ: 生肉1 + 石炭1 → 調理済み肉1 (+35 HP)。", "Rezept: 1 Rohes Fleisch + 1 Kohle → 1 Gebratenes Fleisch (+35 LP)." },
            ["inv_cooked_toast"] = new[] { "¡Asaste +1 Comida Preparada!", "Roasted +1 Cooked Meat!", "調理済み肉を1つ作った！", "+1 Gebratenes Fleisch hergestellt!" },
            ["inv_no_ingredients"] = new[] { "Necesitas 1 Comida Cruda y 1 Carbón para asar.", "Requires 1 Raw Meat and 1 Coal to roast.", "焼くには生肉1つと石炭1つが必要です。", "Benötigt 1 Rohes Fleisch und 1 Kohle." },
            ["inv_full_hp"] = new[] { "Tu salud ya está al máximo.", "Health is already full.", "体力はすでに満タンです。", "Gesundheit ist bereits voll." },
            ["inv_eq_weapon"] = new[] { "Palo del Bosque (25-32 daño)", "Forest Stick (25-32 dmg)", "森の棒 (25-32ダメージ)", "Waldstock (25-32 Schaden)" },
            ["inv_eq_weapon_iron"] = new[] { "Espada Corta de Hierro (35-45 daño)", "Iron Short Sword (35-45 dmg)", "鉄のショートソード (35-45)", "Eisenschwert (35-45 Schaden)" },
            ["inv_eq_shield"] = new[] { "Tapa de Barril (Bloqueo / Parry)", "Barrel Lid (Block / Parry)", "樽の蓋 (防御 / パリィ)", "Fassdeckel (Block / Parry)" },
            ["inv_eq_shield_buckler"] = new[] { "Rodela Reforzada (+35 Guardia)", "Reinforced Buckler (+35 Guard)", "強化バックラー (+35 盾耐久)", "Verstärkter Buckler (+35 Schutz)" },
            ["inv_eq_armor"] = new[] { "Ropa de Aldeano (Defensa básica)", "Villager Tunic (Base defense)", "村人の服 (基本防御)", "Dorfkleidung (Basis-Schutz)" },
            ["inv_eq_armor_gambeson"] = new[] { "Gambesón Reforzado (125 PV máx)", "Reinforced Gambeson (125 Max HP)", "強化ギャンベゾン (125 最大HP)", "Verstärkter Gambeson (125 Max LP)" },
            ["inv_eq_tool"] = new[] { "Pico Básico (Mina Carbón y Oro)", "Basic Pickaxe (Mines Coal & Gold)", "基本のつるはし (採掘用)", "Spitzhacke (Erzabbau)" },
            ["hud_gear_iron"] = new[] { "Espada Hierro", "Iron Sword", "鉄の剣", "Eisenschwert" },
            ["hud_gear_buckler"] = new[] { "Rodela Reforzada", "Reinforced Buckler", "強化バックラー", "Verst. Buckler" },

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
            ["defeat_title_l2"] = new[] { "HAS CAÍDO EN EL PANTANO", "YOU FELL IN THE SWAMP", "沼地で倒れてしまった", "IM SUMPF GEFALLEN" },
            ["defeat_lost_gold"] = new[] { "Oro perdido (25%): {0}  |  Oro restante: {1}", "Gold lost (25%): {0}  |  Remaining Gold: {1}", "失ったゴールド (25%): {0}  |  残り: {1}", "Verlorenes Gold (25%): {0}  |  Rest: {1}" },
            ["defeat_respawn"] = new[] { "REAPARECER EN CHECKPOINT", "RESPAWN AT CHECKPOINT", "チェックポイントから復活", "AM CHECKPOINT NEUSTARTEN" },
            ["victory_title"] = new[] { "¡VICTORIA! EL BOSQUE ES SEGURO", "VICTORY! THE FOREST IS SAFE", "勝利！森は守られた", "SIEG! DER WALD IST SICHER" },
            ["victory_title_l2"] = new[] { "¡VICTORIA! EL PANTANO ES SEGURO", "VICTORY! THE SWAMP IS SAFE", "勝利！沼地は守られた", "SIEG! DER SUMPF IST SICHER" },
            ["victory_stats"] = new[] { "Tiempo: {0}  |  Enemigos derrotados: {1}  |  Oro total: {2}\nJefe Gran Lobo derrotado — Camino a la Aldea 1 desbloqueado", "Time: {0}  |  Enemies defeated: {1}  |  Total Gold: {2}\nGreat Wolf defeated — Road to Village 1 unlocked", "クリア時間: {0}  |  撃破数: {1}  |  合計ゴールド: {2}\n大狼を撃破 — 村1への道が開通", "Zeit: {0}  |  Besiegte Gegner: {1}  |  Gold: {2}\nGroßer Wolf besiegt — Weg zu Dorf 1 frei" },
            ["victory_stats_l2"] = new[] { "Tiempo: {0}  |  Enemigos derrotados: {1}  |  Oro total: {2}\nJefe Rey Rana derrotado — Camino al Desierto desbloqueado", "Time: {0}  |  Enemies defeated: {1}  |  Total Gold: {2}\nFrog King defeated — Road to Desert unlocked", "クリア時間: {0}  |  撃破数: {1}  |  合計ゴールド: {2}\nカエル王を撃破 — 砂漠への道が開通", "Zeit: {0}  |  Besiegte Gegner: {1}  |  Gold: {2}\nFroschkönig besiegt — Weg zur Wüste frei" },
            ["victory_replay"] = new[] { "REJUGAR NIVEL 1", "REPLAY LEVEL 1", "もう一度プレイ", "LEVEL 1 WIEDERHOLEN" },
            ["victory_replay_l2"] = new[] { "REJUGAR NIVEL 2", "REPLAY LEVEL 2", "レベル2を再プレイ", "LEVEL 2 WIEDERHOLEN" },
            ["victory_next_l2"] = new[] { "CONTINUAR A NIVEL 2: EL PANTANO >>", "CONTINUE TO LEVEL 2: SWAMP >>", "レベル2: 沼地へ進む >>", "WEITER ZU LEVEL 2: SUMPF >>" },

            // ===== Level 5: La Caldera =====
            ["menu_play_l5"] = new[] { "JUGAR NIVEL 5", "PLAY LEVEL 5", "レベル5をプレイ", "LEVEL 5 SPIELEN" },
            ["biome_5_desc"] = new[] { "Jefe: Dragón\nDisponible", "Boss: Dragon\nPlayable", "ボス: ドラゴン\nプレイ可能", "Boss: Drache\nSpielbar" },
            ["banner_level5"] = new[] { "NIVEL 5: EL CAMPAMENTO Y LA CALDERA", "LEVEL 5: THE CAMP & THE CALDERA", "レベル5: 野営地と火口", "LEVEL 5: DAS LAGER & DIE CALDERA" },
            ["banner_magma_cave"] = new[] { "CÁMARA DE MAGMA — TESORO", "MAGMA CHAMBER — TREASURE", "溶岩の間 — 宝", "MAGMAKAMMER — SCHATZ" },
            ["prompt_magma_cave_exit"] = new[] { "[E] Salir a la caldera", "[E] Exit to the caldera", "[E] 火口へ戻る", "[E] Zur Caldera zurück" },
            ["boss5_name"] = new[] { "DRAGÓN — SEÑOR DE LA CALDERA", "DRAGON — LORD OF THE CALDERA", "ドラゴン — 火口の支配者", "DRACHE — HERR DER CALDERA" },
            ["boss5_splash_sub"] = new[] { "FUEGO ANTIGUO Y ALAS DE CENIZA", "ANCIENT FIRE, WINGS OF ASH", "古の炎と灰の翼", "URALTES FEUER, FLÜGEL AUS ASCHE" },
            ["hud_dragon_rage"] = new[] { "¡FURIA DEL DRAGÓN!", "DRAGON'S FURY!", "ドラゴンの怒り！", "ZORN DES DRACHEN!" },
            ["tip_volcano_1"] = new[] { "CONSEJO: No toques la lava. Las grietas que humean anuncian un chorro de fuego.", "TIP: Don't touch the lava. Smoking vents warn of a fire jet.", "ヒント: 溶岩に触れるな。煙を吹く噴出口は火柱の合図！", "TIPP: Lava nicht berühren. Rauchende Schlote kündigen Feuer an." },
            ["tip_volcano_2"] = new[] { "CONSEJO: La bola de fuego DORADA se puede regresar con Parry.", "TIP: The GOLD fireball can be parried back.", "ヒント: 金色の火球はパリィで跳ね返せる！", "TIPP: Den GOLDENEN Feuerball kannst du parieren." },
            ["defeat_title_l5"] = new[] { "TE CONSUMIÓ LA CALDERA", "THE CALDERA CONSUMED YOU", "火口に呑まれた", "DIE CALDERA HAT DICH VERSCHLUNGEN" },
            ["victory_title_l5"] = new[] { "¡VICTORIA! EL DRAGÓN HA CAÍDO", "VICTORY! THE DRAGON HAS FALLEN", "勝利！ドラゴンは倒れた", "SIEG! DER DRACHE IST GEFALLEN" },
            ["victory_stats_l5"] = new[] { "Tiempo: {0}  |  Enemigos derrotados: {1}  |  Oro total: {2}\nDragón derrotado — Camino a la Fortaleza desbloqueado", "Time: {0}  |  Enemies defeated: {1}  |  Total Gold: {2}\nDragon defeated — Road to the Fortress unlocked", "クリア時間: {0}  |  撃破数: {1}  |  合計ゴールド: {2}\nドラゴンを撃破 — 要塞への道が開通", "Zeit: {0}  |  Besiegte Gegner: {1}  |  Gold: {2}\nDrache besiegt — Weg zur Festung frei" },
            ["victory_replay_l5"] = new[] { "REJUGAR NIVEL 5", "REPLAY LEVEL 5", "レベル5を再プレイ", "LEVEL 5 WIEDERHOLEN" },
            ["victory_next_l5"] = new[] { "CONTINUAR A NIVEL 5: LA CALDERA >>", "CONTINUE TO LEVEL 5: CALDERA >>", "レベル5: 火口へ進む >>", "WEITER ZU LEVEL 5: CALDERA >>" },
            ["prompt_victory_l5"] = new[] { "[E] Camino a la Fortaleza", "[E] Road to the Fortress", "[E] 要塞への道", "[E] Weg zur Festung" },

            // ===== Level 4: La Montaña =====
            ["menu_play_l4"] = new[] { "JUGAR NIVEL 4", "PLAY LEVEL 4", "レベル4をプレイ", "LEVEL 4 SPIELEN" },
            ["biome_4_desc"] = new[] { "Jefe: Yeti Gigante\nDisponible", "Boss: Giant Yeti\nPlayable", "ボス: 巨大イエティ\nプレイ可能", "Boss: Riesen-Yeti\nSpielbar" },
            ["banner_level4"] = new[] { "NIVEL 4: EL REFUGIO Y LA MONTAÑA", "LEVEL 4: THE LODGE & THE MOUNTAIN", "レベル4: 山小屋と雪山", "LEVEL 4: DIE HÜTTE & DAS GEBIRGE" },
            ["banner_ice_cave"] = new[] { "GRUTA DE HIELO — CRISTALES", "ICE GROTTO — CRYSTALS", "氷の洞窟 — 水晶", "EISGROTTE — KRISTALLE" },
            ["prompt_ice_cave_exit"] = new[] { "[E] Salir a la montaña", "[E] Exit to the mountain", "[E] 雪山へ戻る", "[E] Zum Gebirge zurück" },
            ["boss4_name"] = new[] { "YETI GIGANTE — TERROR DE LAS CUMBRES", "GIANT YETI — TERROR OF THE PEAKS", "巨大イエティ — 山頂の恐怖", "RIESEN-YETI — SCHRECKEN DER GIPFEL" },
            ["boss4_splash_sub"] = new[] { "LA FURIA DEL INVIERNO ETERNO", "FURY OF THE ENDLESS WINTER", "終わらぬ冬の怒り", "ZORN DES EWIGEN WINTERS" },
            ["hud_avalanche"] = new[] { "¡AVALANCHA!", "AVALANCHE!", "雪崩だ！", "LAWINE!" },
            ["tip_snow_1"] = new[] { "CONSEJO: En el lago congelado resbalas. ¡Frena antes del borde o salta!", "TIP: You slide on the frozen lake. Brake early or jump!", "ヒント: 凍った湖では滑る！早めに止まるかジャンプ！", "TIPP: Auf dem gefrorenen See rutschst du. Früh bremsen oder springen!" },
            ["tip_snow_2"] = new[] { "CONSEJO: Si un carámbano tiembla sobre ti, ¡aléjate! Cae en un instante.", "TIP: If an icicle shakes above you, move! It drops in an instant.", "ヒント: 頭上のつららが揺れたら離れて！すぐに落ちる！", "TIPP: Wackelt ein Eiszapfen über dir, weg da! Er fällt sofort." },
            ["defeat_title_l4"] = new[] { "TE CONGELASTE EN LA MONTAÑA", "YOU FROZE ON THE MOUNTAIN", "雪山で凍えてしまった", "AM BERG ERFROREN" },
            ["victory_title_l4"] = new[] { "¡VICTORIA! LA MONTAÑA ES LIBRE", "VICTORY! THE MOUNTAIN IS FREE", "勝利！雪山は解放された", "SIEG! DER BERG IST FREI" },
            ["victory_stats_l4"] = new[] { "Tiempo: {0}  |  Enemigos derrotados: {1}  |  Oro total: {2}\nYeti Gigante derrotado — Camino a la Caldera desbloqueado", "Time: {0}  |  Enemies defeated: {1}  |  Total Gold: {2}\nGiant Yeti defeated — Road to the Caldera unlocked", "クリア時間: {0}  |  撃破数: {1}  |  合計ゴールド: {2}\n巨大イエティを撃破 — 火口への道が開通", "Zeit: {0}  |  Besiegte Gegner: {1}  |  Gold: {2}\nRiesen-Yeti besiegt — Weg zur Caldera frei" },
            ["victory_replay_l4"] = new[] { "REJUGAR NIVEL 4", "REPLAY LEVEL 4", "レベル4を再プレイ", "LEVEL 4 WIEDERHOLEN" },
            ["victory_next_l4"] = new[] { "CONTINUAR A NIVEL 4: LA MONTAÑA >>", "CONTINUE TO LEVEL 4: MOUNTAIN >>", "レベル4: 雪山へ進む >>", "WEITER ZU LEVEL 4: GEBIRGE >>" },
            ["prompt_victory_l4"] = new[] { "[E] Camino a la Caldera", "[E] Road to the Caldera", "[E] 火口への道", "[E] Weg zur Caldera" },

            // ===== Level 3: El Desierto =====
            ["menu_play_l3"] = new[] { "JUGAR NIVEL 3", "PLAY LEVEL 3", "レベル3をプレイ", "LEVEL 3 SPIELEN" },
            ["biome_3_desc"] = new[] { "Jefe: Hombre Arena\nDisponible", "Boss: Sand Man\nPlayable", "ボス: 砂の巨人\nプレイ可能", "Boss: Sandmann\nSpielbar" },
            ["banner_level3"] = new[] { "NIVEL 3: ALDEA 2 Y EL DESIERTO", "LEVEL 3: VILLAGE 2 & THE DESERT", "レベル3: 第2の村と砂漠", "LEVEL 3: DORF 2 & DIE WÜSTE" },
            ["banner_desert_cave"] = new[] { "TUMBA BAJO LAS DUNAS — CRISTALES", "TOMB BENEATH THE DUNES — CRYSTALS", "砂丘の下の墓 — 水晶", "GRAB UNTER DEN DÜNEN — KRISTALLE" },
            ["prompt_desert_cave_exit"] = new[] { "[E] Salir al desierto", "[E] Exit to desert", "[E] 砂漠へ戻る", "[E] Zur Wüste zurück" },
            ["boss3_name"] = new[] { "HOMBRE ARENA — SEÑOR DE LAS DUNAS", "SAND MAN — LORD OF THE DUNES", "砂の巨人 — 砂丘の覇者", "SANDMANN — HERR DER DÜNEN" },
            ["boss3_splash_sub"] = new[] { "TORMENTA VIVIENTE DEL DESIERTO", "LIVING STORM OF THE DESERT", "砂漠に生きる嵐", "LEBENDER STURM DER WÜSTE" },
            ["hud_quicksand_sink"] = new[] { "¡ARENAS MOVEDIZAS! MUÉVETE", "QUICKSAND! MOVE", "流砂！動け", "TREIBSAND! LAUF" },
            ["hud_sandstorm"] = new[] { "¡TORMENTA DE ARENA!", "SANDSTORM!", "砂嵐！", "SANDSTURM!" },
            ["tip_desert_1"] = new[] { "CONSEJO: En el Desierto, las arenas movedizas te hunden si te quedas quieto. ¡Pisa la piedra!", "TIP: In the Desert, quicksand swallows you if you stand still. Step on stone!", "ヒント: 砂漠の流砂で止まると沈みます！石の上へ！", "TIPP: In der Wüste verschlingt dich Treibsand, wenn du stehst. Geh auf Stein!" },
            ["tip_desert_2"] = new[] { "CONSEJO: Las ráfagas de la tormenta de arena te empujan. ¡Bloquea o espera a que pasen!", "TIP: Sandstorm gusts push you back. Brace or wait them out!", "ヒント: 砂嵐の突風に押し戻される！耐えるか待とう！", "TIPP: Sandsturmböen drücken dich zurück. Warte sie ab!" },
            ["defeat_title_l3"] = new[] { "HAS CAÍDO EN EL DESIERTO", "YOU FELL IN THE DESERT", "砂漠で倒れてしまった", "IN DER WÜSTE GEFALLEN" },
            ["victory_title_l3"] = new[] { "¡VICTORIA! EL DESIERTO ES SEGURO", "VICTORY! THE DESERT IS SAFE", "勝利！砂漠は守られた", "SIEG! DIE WÜSTE IST SICHER" },
            ["victory_stats_l3"] = new[] { "Tiempo: {0}  |  Enemigos derrotados: {1}  |  Oro total: {2}\nJefe Hombre Arena derrotado — Camino a la Montaña desbloqueado", "Time: {0}  |  Enemies defeated: {1}  |  Total Gold: {2}\nSand Man defeated — Road to the Mountain unlocked", "クリア時間: {0}  |  撃破数: {1}  |  合計ゴールド: {2}\n砂の巨人を撃破 — 雪山への道が開通", "Zeit: {0}  |  Besiegte Gegner: {1}  |  Gold: {2}\nSandmann besiegt — Weg zum Gebirge frei" },
            ["victory_replay_l3"] = new[] { "REJUGAR NIVEL 3", "REPLAY LEVEL 3", "レベル3を再プレイ", "LEVEL 3 WIEDERHOLEN" },
            ["victory_next_l3"] = new[] { "CONTINUAR A NIVEL 3: EL DESIERTO >>", "CONTINUE TO LEVEL 3: DESERT >>", "レベル3: 砂漠へ進む >>", "WEITER ZU LEVEL 3: WÜSTE >>" },
            ["prompt_victory_l3"] = new[] { "[E] Camino a la Montaña", "[E] Road to the Mountain", "[E] 雪山への道", "[E] Weg zum Gebirge" },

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
