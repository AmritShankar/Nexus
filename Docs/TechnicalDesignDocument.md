
# Technical Design Document

## Technology Stack

- Unity 6000.3.24f1 LTS
- C#
- Universal Render Pipeline
- Unity Input System
- Cinemachine

## Architecture Principles

- Single responsibility where practical.
- Composition over unnecessary inheritance.
- Clear separation between input and gameplay behavior.
- Reusable components and systems.
- Data-driven content where beneficial.
- Minimal unnecessary dependencies.
- Avoid premature abstraction and optimization.

## Project Organization

Assets/_Project contains original project content.
External assets are separated where safe.

Documentation is stored outside Unity's Assets directory.

## Planned Systems

- Character movement
- Camera and input
- Combat and abilities
- Enemy and creature AI
- Environmental interactions
- Progression and persistence
- UI and audio
- Scene and region management

## Initial Performance Targets

- Stable 30 FPS Android baseline.
- Optional 60 FPS on suitable devices.
- Lightweight rendering configuration.
- Responsive landscape layouts.
- Regular physical-device profiling.

Performance targets are provisional until validated.

## Version Control

- Git with GitHub.
- Unity Force Text serialization.
- Asset metadata tracked in Git.
- Generated files excluded.
- LF line endings for relevant text files.
- Meaningful commits at development milestones.

## Testing Strategy

Validate core systems independently in development scenes.
Perform regular integration tests and Android build tests.

## Character Animation Architecture

### Overview

Character animation is a presentation layer driven by
the underlying gameplay state.

The animation system does not determine damage,
movement authority, or defensive availability.

### Components

| Component | Responsibility |
| --- | --- |
| CharacterMotor | Movement, rotation, gravity, dodge, and external forces |
| MeleeAttack | Attack execution, hit detection, and combo progression |
| CombatDefense | Blocking, dodge availability, and damage reduction |
| Health | Health state, damage events, and defeat |
| CharacterAnimator | Interpretation of gameplay state into animations |
| Animator | Animation playback and blending |

### Locomotion

Ground locomotion uses a directional blend tree driven
by local character velocity.

Animator parameters:

- MoveX
- MoveY
- VerticalSpeed
- Grounded
- AttackSpeed

Airborne animations are selected using grounding state
and vertical velocity.

Character movement remains controlled by CharacterMotor.

Animator root motion is disabled.

### Attack Animations

AttackData assets contain gameplay configuration and
animation references.

Each attack defines:

- Damage.
- Attack range.
- Attack angle.
- Wind-up duration.
- Recovery duration.
- Knockback strength.
- Hitstop duration.
- Animation state.
- Animation clip.

MeleeAttack exposes an attack sequence identifier to
distinguish individual attack executions.

CharacterAnimator uses the sequence identifier to start
each animation once.

Animation playback speed is calculated from the ratio
between animation clip length and gameplay attack duration.

Damage timing remains controlled by MeleeAttack rather
than animation events.

### Animation Priority

Visual states are evaluated in the following order:

1. Defeated.
2. Dodging.
3. Attacking.
4. Blocking.
5. Hit reaction.
6. Locomotion or airborne movement.

Higher-priority states take precedence over lower-priority
states.

Visual hit reactions do not interrupt mechanically active
attacks unless gameplay interruption is explicitly supported.

### Directional Dodge Animations

The gameplay dodge direction is converted into character-local
space.

The closest available cardinal animation is selected:

- Forward.
- Backward.
- Left.
- Right.

Gameplay movement retains its actual direction even when the
visual animation uses a simplified directional representation.

### Current Limitations

- Full-body attack animations may conflict visually with
  unrestricted movement.
- Blocking currently uses a stationary defensive stance.
- Animation contact points require manual timing refinement.
- Animation state names require accurate configuration.
- Prototype clips are not representative of final art direction.


## Cross-Platform Input Architecture

### Input Flow

Input Device
    -> Unity Input System
    -> Gameplay Input Actions
    -> Player Input Components
    -> Gameplay Systems

Supported input sources:

- Keyboard and mouse.
- Physical gamepad bindings.
- Touchscreen controls.

### Mobile Input

Touchscreen gameplay buttons use Unity Input System
On-Screen Controls.

On-screen controls simulate existing gamepad inputs,
allowing mobile and desktop platforms to share the same
gameplay logic.

| Gameplay Action | Virtual Gamepad Control |
| --- | --- |
| Move | leftStick |
| Sprint | leftStickPress |
| Jump | buttonSouth |
| Attack | rightShoulder |
| Dodge | buttonEast |
| Block | leftShoulder |
| LockOn | rightStickPress |
| SwitchTarget | dpad/right |

Touchscreen camera movement is handled separately through
the existing touch-look implementation.

### Responsive Layout

Mobile controls are organized under a safe-area-aware
UI hierarchy.

- Full-stretch containers define the available UI region.
- Corner-relative anchors position individual controls.
- Canvas scaling maintains appropriate control dimensions.
- Decorative graphics do not intercept gameplay input.

### Design Benefits

- Shared gameplay implementation across platforms.
- Reduced duplicated code.
- Independent UI and gameplay responsibilities.
- Easier control customization in future versions.


## Prefab Architecture

### Player

Base prefab containing the shared player traversal
foundation.

### Player_Combat

Prefab variant extending Player with combat-specific
components, models, animations, targeting, and feedback.

### Enemy

Shared enemy prefab containing reusable movement,
health, combat, AI, animation, and presentation systems.

### Scene Instances

Scene instances retain encounter-specific configuration,
including:

- Spawn positions.
- Scene object references.
- Enemy personalities.
- Individual balancing overrides.

Permanent shared changes belong to the appropriate prefab
asset.

Intentional scene overrides should remain local to their
respective instances.


## Architectural Principles

- Gameplay systems own authoritative gameplay state.
- Presentation systems consume gameplay state and events.
- Input sources remain independent of gameplay execution.
- Shared functionality should be reusable across characters.
- Components should have clearly defined responsibilities.
- Optimization should be guided by measured bottlenecks.
- Architectural complexity should grow with actual requirements.
