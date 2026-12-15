
# Game Design Document

## Status

Early concept and prototyping.
All unvalidated gameplay decisions remain provisional.

## Game Overview

- Codename: NEXUS
- Genre: 3D action-adventure sandbox RPG
- Primary platform: Android
- Initial mode: Offline single-player
- Perspective: Third-person 3D
- Orientation: Landscape

## Core Player Experience

Explore extraordinary environments, encounter creatures
and characters, discover powers, engage in satisfying combat,
experiment with abilities and progressively uncover the world.

## Core Gameplay Pillars

- Exploration
- Combat
- Experimentation
- Progression
- Discovery
- Environmental interaction

## Initial Gameplay Prototype

- Third-person character movement
- Camera-relative controls
- Rotatable third-person camera
- Jumping and basic traversal
- Mobile-compatible input
- Basic combat and defensive actions
- Enemy encounters
- Initial ability mechanics

## Open Design Decisions

- Character ownership and roster structure
- Final combat and targeting model
- Progression and equipment systems
- Regional world structure
- First adventure arc
- Final art direction
- Monetization and distribution

## Scope Policy

New features must support the current gameplay milestone
or provide a justified improvement to the project.

## Prototype Combat Experience

### Combat Philosophy

Combat should reward timing, positioning, observation,
adaptation, and experimentation.

The system should remain accessible to new players while
allowing increasingly complex interactions as additional
mechanics are introduced.

### Basic Attack Sequence

The current melee prototype uses a three-stage combo:

| Attack | Damage | Intended Role |
| --- | --- | --- |
| Quick | 20 | Fast opening attack |
| Sweep | 25 | Wider offensive coverage |
| Heavy | 35 | Powerful finishing attack |

The player can queue the next attack during the current
attack's execution.

Attack values remain subject to future balancing.

### Defensive Mechanics

The current prototype supports:

- Directional evasive movement.
- Temporary dodge immunity.
- Directional blocking.
- Reduced damage from successful blocks.
- Defensive movement.
- Knockback resistance when blocking.

Defense requires correct positioning and timing rather
than unrestricted protection.

### Enemy Archetypes

| Archetype | Intended Behavior |
| --- | --- |
| Brawler | Aggressive offensive pressure |
| Defender | Reactive protection and counter-opportunities |
| Skirmisher | Evasion, retreat, and opportunistic attacks |

These archetypes provide the initial behavioral foundation
for more advanced creatures and opponents.

### Targeting

The player can:

- Lock onto eligible opponents.
- Switch between available targets.
- Move relative to a selected target.
- Automatically release invalid targets.

Targeting assists combat without replacing player movement
or decision-making.

### Combat Feedback

Combat communicates actions and outcomes through:

- Character animations.
- Health indicators.
- Impact particles.
- Audio feedback.
- Knockback.
- Hitstop.
- Camera impulses.
- Prototype combat cues.

### Defeat

Health depletion currently produces a defeated state.

Defeat does not necessarily represent permanent death.

Future outcomes may depend on the opponent, encounter,
world rules, and narrative context.

### Mobile Experience

Mobile controls prioritize:

- Landscape orientation.
- Comfortable two-thumb interaction.
- Clear access to frequently used combat actions.
- Independent movement and camera input.
- Consistency with desktop gameplay rules.

The current interface is a functional prototype and will
evolve alongside the game's power systems.
