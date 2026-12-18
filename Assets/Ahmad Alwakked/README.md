# Card Memory (Card TV)

Een pixel-art memoryspel in Unity 6000.3 (URP, nieuwe Input System).
**Made by Ahmad Alwakked**

## Overzicht

Je draait kaarten om en zoekt de paren. Elk level heeft meer kaarten en een tijdslimiet.
Je hebt harten (levens), verdient sterren en badges, en ziet aan het eind een win- of verliesscherm.
Het hoofdmenu heeft een oude-TV-stijl (CRT aan/uit-effect). De alles-in-één scene heet **Memory**.

## Hoe speel je

- Start Unity, open het project en wacht tot het compileren klaar is. Het inrichten gebeurt dan automatisch.
- Open `Assets/Scenes/Memory.unity` (of menu **Card Memory > Open Memory scene**) en druk op Play.
- **PLAY** in het hoofdmenu laadt de scene Memory (als je daar niet al in zit) en start meteen het startscherm en level 1.
- **SETTINGS**: muziek en geluid aan/uit en volume. **EXIT**: de TV gaat uit (klik of druk een toets om hem weer aan te zetten, anders sluit het spel na 3 seconden).
- Bediening: muis (klik op kaarten), of in het menu pijltjes omhoog/omlaag of W/S en Enter/Spatie.
- Draai twee kaarten om. Zijn ze gelijk, dan blijven ze open. Zo niet, dan draaien ze terug.
- Raak je tijd op of je levens kwijt, dan krijg je het game-over-scherm. Vind je alle paren, dan het win-scherm.

## Mapstructuur (Assets)

```
Assets/
  Ahmad Alwakked/
    Art/            Cards, Characters, MainMenu, UI (Badges, Frames, Icons, Screens), World
    Fonts/          CardMemoryPixel.ttf
    Data/           characters.txt, world.txt
    Prefabs/        Card, PixelButton, ConfettiPiece, FloatingText, RunningHeart
    Scripts/
      Core/         spellogica en data
      UI/           alle schermen en animaties
      Audio/        geluid en muziek
      Editor/       automatische inrichting (alleen in de editor)
    CardMemoryAssets.asset   verwijzingen naar alle art
  Scenes/
    Memory.unity
```

Oude bestanden worden bij de eerste setup naar deze mappen verplaatst.

## Scene-hiërarchie (Memory)

```
[Card Memory] Managers   GameManager, AudioManager, ScreenFlow, EventSystem
Main Camera
[Card Memory] Canvas (1920x1080, Scale With Screen Size)
  Stage
    GameScreen    HUD, Playfield (Sky, Wind, Board/Cards, Banner), Crypt, World
    StartScreen
    MainMenu
    Panels        Settings, Trophies, Win, GameOver, Toast
    ExitScreen
    Transition    Fade
```

Alles is gewone GameObjects, dus je kunt alles in de Hierarchy bekijken en aanpassen.

## Scripts en hun rol

**Core**
- `MemoryGame` – hoofdlogica: levels, paren, levens, winnen en verliezen.
- `BoardController`, `CardView` – bord en kaarten (omdraaien, schudden).
- `LevelRules` – aantal kaarten, kolommen en tijd per level.
- `BadgeCatalog`, `ProgressStore` – badges en opgeslagen voortgang (PlayerPrefs).
- `CharacterData`, `CardMemoryAssets`, `Palette` – data, art-verwijzingen en kleuren.

**UI**
- `MainMenuController`, `MenuButton`, `CrtEffect`, `MenuParticles`, `ExitScreen` – hoofdmenu en TV-effect.
- `ScreenFlow` – wisselen tussen schermen met fade.
- `StartScreen`, `HudView`, `BannerView`, `ToastView`, `FloatingText`, `HeartRunnerView`.
- `WinPanel`, `GameOverPanel`, `SettingsPanel`, `TrophyPanel`, `ModalPanel`, `Confetti`.
- `WorldController`, `SkyAnimator`, `CryptAnimator`, `WorldData` – de wereld op de achtergrond.
- `UiAnimations`, `UiMotion`, `TextGradient`, `SpriteFrameAnimator`, `PixelFont`, `PixelLayer`, `ClickFallback`, `InputModuleSetup` – hulpscripts.

**Audio**
- `AudioManager`, `Sfx`, `Synth` – alle geluiden worden in code gegenereerd.

**Editor**
- `CardMemorySetup` – start automatisch de inrichting en geeft menu-items onder **Card Memory**.
- `AssetMigrator`, `SetupFolders`, `PixelSpriteImporter` – bestanden sorteren en pixel-art-importinstellingen.
- `AssetsBuilder`, `PrefabBuilder`, `SceneBuilder`, `GameScreenBuilder`, `MenuBuilder`, `PanelBuilder`, `UiFactory`, `UiSprites`, `SceneWiring`, `BuildContext`, `CardMemoryPaths` – bouwen de scene en prefabs.

## Handmatig opnieuw bouwen

Menu **Card Memory**: *Alles inrichten…*, *Bestanden sorteren*, *Scene opnieuw opbouwen*, *Open Memory scene*.

## Tips

- Gebruik in de Game view resolutie 1920x1080 voor scherpe pixeltekst.
- Lettergroottes zijn veelvouden van 9 (18, 27, 36, 45…).

## Credits

Made by Ahmad Alwakked
