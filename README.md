# Burger Breaker
### SWE402 — Assignment 3: Improving Game Feel

- **Student:** Forkan Alsalman
- **Student ID:** 202278520
- **Unity version:** 6000.5.9f1

## Overview

Burger Breaker adds a playful burger theme and event-based feedback to
the supplied brick-breaker. Ingredient textures, ketchup splashes, grill
steam, animation, and audio improve the experience while preserving
the original gameplay.

## Play the Game

**[Play Burger Breaker](https://play.unity.com/api/v1/games/game/ca0c71a6-0860-4e40-90ba-6264827a1424/build/latest/frame)**
Link:
https://play.unity.com/en/games/ca0c71a6-0860-4e40-90ba-6264827a1424/moad

- Move the grill using the mouse, **A/D**, or **left/right arrow keys**.
- The ball launches automatically.
- Bounce the meatball to destroy ingredient bricks and earn points.

### Run in Unity

1. Add the project folder through Unity Hub.
2. Open either scene:
   - `Assets/_Project/Scenes/Before.unity`
   - `Assets/_Project/Scenes/After.unity`
3. Select a **16:9** Game view, press **Play**, and focus the Game view.
4. Stop and restart Play mode for a fresh board.

Losing the final life resets the score and lives but does not rebuild
the board.

## Intended Feel and Visual Design

The intended feel is **playful, bouncy, and responsive**.

- **Bricks:** meat, bread, cheese, and lettuce textures.
- **Ball:** meatball artwork.
- **Paddle:** grill artwork.
- **Background:** a blurred restaurant illustration to reduce distraction.
- **Gameplay:** original layout, ball speed, controls, colliders,
  scoring, and lives retained.

## Five Feedback Improvements

| Improvement | Trigger | Implementation file/object | Purpose |
|---|---|---|---|
| Ketchup particles | `BrickDestroyed` | `BurgerImpactFeedback.cs`, `KetchupBurst`, `KetchupParticleMat` | Emphasize brick destruction with a short red splash. |
| Grill squash/stretch | `BallHitPaddle` | `GrillReaction.cs`, Paddle visual child | Make contact feel responsive without changing physics. |
| Event-based audio | `BallHitPaddle`, `BrickDestroyed`, `BallLost` | `BurgerAudio.cs` | Distinguish events using steam, splat, and loss sounds. |
| Score pulse | `ScoreChanged` when points increase | `BurgerHUDFeedback.cs`, `ScoreText` | Highlight points gained, then restore the text's appearance. |
| Life-loss cue | `BallLost` | `BurgerHUDFeedback.cs`, `LivesText` | Emphasize ball loss through a brief scale pulse and red colour change. |

Brick destruction combines particles and sound. Grill contact combines
animation, steam particles, and sound.

## Implementation and Tuning

- Feedback components subscribe to `GameEvents` in `OnEnable` and
  unsubscribe in `OnDisable`.
- Gameplay animations affect visual children rather than physics objects.
- The original `HUD` controls the displayed score and lives values.
- Particle size, quantity, and lifetime were adjusted for visibility.
- A transparent droplet texture and a darker red material give the
  ketchup its appearance.
- Temporary particle effects are removed after completion.
- Animations return to their original scale after each response.

Scripts are located in `Assets/_Project/BurgerFeel/Scripts/`.

## Playtest and Revision

One other person tested both Before and After.

- **Observation:** The sound effects were too loud, and the background
  made it difficult to focus on the gameplay. The ball speed felt fast
  but suitable for the challenge. The ketchup particles were too large
  and did not clearly resemble ketchup.

- **Revision:** The ketchup, steam, and ball-loss sound volumes were
  reduced, and the background was blurred. A ketchup droplet texture
  generated with ChatGPT was added to the particle effect, and its
  colour was darkened. The ball speed remained unchanged.

- **Purpose of the revision:** Reduce audio and background distractions
  and make the ketchup effect more recognisable.

- **Result:** The revised version was clearer and more comfortable to
  play. Lower sound levels reduced distraction, the blurred background
  made the ball easier to follow, and the darker droplet texture made
  the ketchup effect more recognisable.

## Demonstration Video

**Video link: https://youtu.be/oWOeXyF8oM4 **


## AI Use

ChatGPT assisted with:

- Planning, C# feedback scripts, debugging, and README preparation.
- Generating the ketchup droplet texture and promotional poster.
- Producing a blurred version of the restaurant background.

The output was integrated and tested in Unity. Particle settings,
materials, audio levels, and visual presentation were revised during
development.

## Credits

### Starter

Course-supplied JuiceLab-Dead-Starter, adapted from
[JuiceLab](https://github.com/serkoceyhan/JuiceLab)
by Serkan Ceyhan. MIT license; see `LICENSE` and `SOURCE.md`.

### Audio

- **Ketchup:** [Cartoon Splat](https://freesound.org/people/Breviceps/sounds/445117/)
  by Breviceps — [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

- **Steam:** [steam_burst.wav](https://freesound.org/people/pengo_au/sounds/90143/)
  by pengo_au — [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

- **Ball loss:** [Fail Sound (Wa-Wa-Wah, with Staccato)](https://freesound.org/people/YoshikaMiyafuji/sounds/835112/)
  by YoshikaMiyafuji — [CC0](https://creativecommons.org/publicdomain/zero/1.0/).

- **Background music:** [Happy Quirky Loop](https://freesound.org/people/ispeakwaves/sounds/384933/)
  by ispeakwaves — [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
  Playback volume adjusted in Unity.

### Visual Assets

- **Ingredient textures, meatball, and grill artwork:** External images;
- **Restaurant background:** External image; 
- **Ketchup droplet texture and promotional poster:** Generated using
  ChatGPT image generation.
