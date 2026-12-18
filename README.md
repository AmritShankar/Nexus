# NEXUS — Project 002

> An evolving universe of adventure, combat, discovery and extraordinary possibilities.

## Overview

NEXUS is an original 3D action-adventure sandbox RPG focused on exploration, combat, progression, discovery and creative gameplay interactions within an expandable universe.

The project aims to develop a diverse interconnected world containing unique regions, civilizations, characters, creatures, power systems, mysteries and extraordinary phenomena.

Rather than developing the entire universe at once, NEXUS will grow incrementally through manageable development milestones, playable versions and adventure arcs.

The long-term vision is to create a world that encourages curiosity, experimentation, meaningful progression and memorable experiences, while allowing unexpected possibilities to emerge through interacting gameplay systems.

---

## Project Status

| Property | Details |
| --- | --- |
| Project | Project 002 |
| Current Version | v0.0.3 |
| Development Status | Early Development Prototype |
| Genre | Action-Adventure Sandbox RPG |
| Perspective | Third-Person 3D |
| Initial Game Mode | Offline Single-Player |
| Completed Milestone | 02 — Combat Laboratory |
| Next Milestone | 03 — Power Laboratory |
| Primary Platform | Android |
| Secondary Platform | Windows |
| Potential Platform | Web |

Current development focuses on establishing reusable gameplay systems before expanding into larger environments, extraordinary abilities, worldbuilding and adventure content.

- Current Version: v0.0.4
- Current Stage: Gameplay Prototype
- Completed Milestone: 03 — Power Laboratory
- Next Milestone: 04 — Vertical Slice
- Development Status: Active
---

## Vision

NEXUS is built around three complementary world concepts:

### Endless Frontier

An expandable universe filled with unexplored regions, civilizations, creatures, cultures, mysteries and opportunities for adventure.

### Shattered Realities

Different realities, dimensions and extraordinary environments that may operate according to distinct rules and introduce unusual gameplay possibilities.

### Living World

A world that feels alive beyond the player's immediate actions, containing independent creatures, characters, events, relationships and evolving situations.

Together, these concepts establish a foundation for a universe capable of continuous growth, discovery and meaningful interactions.

---

## Gameplay Philosophy

NEXUS aims to emphasize:

- Immersive third-person exploration.
- Responsive and expressive action combat.
- Distinct power systems with meaningful interactions.
- Creative approaches to challenges and encounters.
- Character progression and mastery.
- Environmental exploration and experimentation.
- Memorable creatures, characters and civilizations.
- Mystery, discovery, humor and unexpected experiences.
- Storytelling through gameplay, environments and meaningful encounters.
- Emergent gameplay through interconnected systems.

Gameplay systems should encourage experimentation rather than restrict players to predetermined solutions.

Simple mechanics should be capable of producing increasingly complex possibilities when combined with other mechanics.

The long-term objective is to create experiences that feel rewarding, surprising and worth discovering.

---

## World and Story Direction

The universe of NEXUS is intended to develop through interconnected regions, civilizations, creatures, characters, power systems and adventure arcs.

Worldbuilding may explore:

- Different cultures and societies.
- Unique ecosystems and extraordinary creatures.
- Ancient histories and unexplained phenomena.
- Conflicting philosophies and perspectives.
- Hidden connections and long-term mysteries.
- Humorous and unexpected situations.
- Powerful individuals and legendary beings.
- Distinct realities and unusual environmental rules.

Storytelling should primarily emerge through exploration, gameplay, character behavior, environmental details and memorable encounters.

The world should gradually reveal its scale, history and possibilities without overwhelming the player with unnecessary exposition.

Future regions, realities and adventure arcs will expand upon the established foundation.

---

## Power Systems

NEXUS is intended to feature multiple distinct power systems, each offering its own identity, rules, progression and gameplay possibilities.

The development of these systems will prioritize:

- Individual mechanical identities.
- Meaningful strengths and limitations.
- Multiple approaches to progression and mastery.
- Creative interactions between abilities.
- Environmental and creature interactions.
- Strategic experimentation.
- Opportunities for emergent gameplay.
- Gradual discovery of origins and mysteries.

Power systems should not simply function as interchangeable collections of attacks.

Their underlying rules should create meaningful differences in how characters interact with combat, exploration, environments and other beings.

Detailed power-system development begins with Milestone 03 — Power Laboratory.

---

## Current Features

### Character Movement

- Camera-relative third-person movement.
- Smooth character rotation.
- Acceleration and deceleration.
- Walking, running and sprinting.
- Jumping and gravity.
- Airborne movement control.
- Coyote time and jump buffering.
- Directional dodging.
- Target-relative movement.
- External movement forces and knockback.

### Camera System

- Third-person camera follow.
- Player-controlled camera rotation.
- Mouse-based camera input.
- Touchscreen camera controls.
- Combat camera impulse feedback.

### Combat

- Reusable combat architecture.
- Data-driven attack configuration.
- Three-stage melee attack combinations.
- Attack wind-up and recovery.
- Directional attack hit detection.
- Health and damage handling.
- Directional blocking.
- Damage reduction.
- Temporary dodge immunity.
- Knockback and hit reactions.
- Defeat and health restoration.
- Combat hitstop.

### Enemy AI

- Target detection and pursuit.
- Distance-based combat decisions.
- Line-of-sight checks.
- Attack selection and recovery behavior.
- Configurable enemy personalities.

Current enemy archetypes:

| Archetype | Behavior |
| --- | --- |
| Brawler | Aggressive offensive pressure |
| Defender | Reactive guarding and defensive behavior |
| Skirmisher | Evasion, retreat and opportunistic attacks |

### Combat Targeting

- Target locking.
- Target switching.
- Target-relative character movement.
- Attack-facing assistance.
- Automatic release of invalid targets.
- Visual targeting indicators.

### Character Animation

- Humanoid animation retargeting.
- Directional locomotion blend trees.
- Jumping and falling animations.
- Data-driven attack animations.
- Directional dodge animations.
- Blocking animations.
- Hit reactions.
- Defeat animations.
- Gameplay-driven animation priority.

Character movement and combat timing remain controlled by gameplay systems rather than animation root motion or damage events.

### Audiovisual Feedback

- Player and enemy health indicators.
- Combat impact particles.
- Impact sound effects.
- Damage and defensive cues.
- Camera impulses.
- Hitstop feedback.

### Mobile Controls

- Virtual movement joystick.
- Touchscreen camera movement.
- Sprint and jump controls.
- Melee attack button.
- Directional dodge button.
- Hold-to-block control.
- Target locking and switching.
- Responsive landscape UI.
- Safe-area-aware layout.

### Development Tools

- Traversal testing environment.
- Combat testing environment.
- Stationary training targets.
- Configurable enemy encounters.
- Health testing utilities.
- Runtime performance diagnostics.
- Frame-rate target controls.

---

## Controls

| Action | Keyboard / Mouse | Gamepad | Mobile |
| --- | --- | --- | --- |
| Move | WASD | Left Stick | Movement Joystick |
| Look | Mouse | — | Camera Drag |
| Sprint | Left Shift | Left Stick Press | Sprint |
| Jump | Space | South Button | Jump |
| Attack | F | Right Shoulder | Attack |
| Dodge | Left Ctrl | East Button | Dodge |
| Block | Q | Left Shoulder | Block |
| Lock On | Tab | Right Stick Press | Lock |
| Switch Target | E | D-Pad Right | Next |

Input is implemented using Unity Input System.

Mobile controls reuse existing gameplay actions through virtual gamepad bindings.

Physical gamepad bindings are configured but may require additional device-specific validation.

---

### Power Systems

- Modular, data-driven ability architecture
- Configurable ability slots, energy costs and cooldowns
- Directional and targeted abilities
- Temporary character modifiers
- Physical projectiles and environmental interactions
- Projectile redirection and ownership transfer
- Momentum-based environmental damage
- Enemy power usage and counterplay
- Power-specific visual and audio feedback
- Responsive power HUD and mobile controls

---

## Visual Direction

NEXUS aims to develop an original minimalist and stylized artistic identity.

The intended visual direction emphasizes:

- Simple geometric forms.
- Low-complexity character models.
- Distinct and recognizable silhouettes.
- Carefully selected visual details.
- Expressive colors and markings.
- Atmospheric environments.
- Readable and satisfying animations.
- Creative visual effects.
- Gameplay-driven visual transformations.

Visual quality should emerge from intentional artistic choices rather than excessive geometric complexity.

Characters and creatures are not restricted to conventional humanoid anatomy.

Current capsule characters, humanoid models, animations and interface elements are temporary development assets used to validate gameplay and technical systems.

They do not represent the final artistic direction.

---

## Technology Stack

| Technology | Purpose |
| --- | --- |
| Unity 6000.3.24f1 LTS | Game Engine |
| C# | Gameplay Programming |
| Universal Render Pipeline | Rendering |
| Unity Input System | Cross-Platform Input |
| Cinemachine | Camera Systems |
| TextMesh Pro | UI and Text Rendering |
| Mixamo | Prototype Models and Animations |
| Visual Studio 2022 | Development Environment |
| Git | Version Control |
| GitHub | Repository and Version Management |

---

## Technical Philosophy

Development prioritizes:

- Clean and readable code.
- Clearly defined component responsibilities.
- Reusable gameplay systems.
- Data-driven configuration.
- Maintainable project organization.
- Separation of input, gameplay and presentation.
- Consistent prefab management.
- Performance-conscious implementation.
- Cross-platform compatibility.
- Incremental development and meaningful testing.

Technical complexity should grow according to actual gameplay requirements rather than unnecessary abstraction.

Optimization decisions should be guided by profiling and measured performance.

---

## Project Structure

```text
NEXUS/
├── Assets/
│   ├── _Project/
│   │   ├── Art/
│   │   ├── Audio/
│   │   ├── Data/
│   │   ├── Input/
│   │   ├── Prefabs/
│   │   ├── Scenes/
│   │   ├── Scripts/
│   │   └── UI/
│   ├── ThirdParty/
│   ├── Settings/
│   └── TextMesh Pro/
├── Docs/
├── Packages/
├── ProjectSettings/
├── .gitattributes
├── .gitignore
├── CHANGELOG.md
└── README.md
```

Project-specific assets are maintained within `Assets/_Project`.

External assets and Unity-generated resources are organized separately.

---

## Development Scenes

| Scene | Purpose |
| --- | --- |
| Dev_Sandbox | Character movement, camera and traversal testing |
| Dev_Combat | Combat, enemy AI, targeting, animation and mobile combat testing |

Development scenes provide isolated environments for experimenting with gameplay mechanics before integrating them into larger playable areas.

---

## Getting Started

### Requirements

- Unity Hub.
- Unity 6000.3.24f1 LTS.
- Visual Studio 2022 or another compatible C# development environment.
- Git.

For Android development:

- Android Build Support.
- Android SDK and NDK Tools.
- OpenJDK.

The Android modules can be installed through Unity Hub.

### Installation

1. Clone the repository or download the required source version from GitHub.
2. Open Unity Hub.
3. Select **Add Project from Disk**.
4. Select the downloaded or cloned project directory.
5. Open the project using the specified Unity version.
6. Allow Unity to import assets and resolve package dependencies.

### Running the Project

1. Open the project in Unity.
2. Navigate to:

   `Assets/_Project/Scenes/Development/`

3. Open `Dev_Combat` to test the current combat prototype.
4. Enter Play Mode.

Alternatively, open `Dev_Sandbox` to test the original traversal foundation.

### Building

Use Unity's Build Profiles window to configure the target platform and included scenes.

Currently validated build platforms:

- Android.
- Windows.

Web support remains subject to technical feasibility and future validation.

---

## Development Roadmap

| Milestone | Description | Status |
| --- | --- | --- |
| 00 | Project Foundation | Completed |
| 01 | Third-Person Sandbox | Completed |
| 02 | Combat Laboratory | Completed |
| 03 | Power Laboratory | Next |
| 04 | Vertical Slice | Planned |
| 05 | First Adventure Arc | Planned |
| 06 | Initial Release | Planned |
| 07+ | World Expansion | Planned |

Future milestones are subject to refinement based on gameplay experimentation, technical feasibility and creative development.

The project will grow incrementally without compromising its original creative foundation.

---

## Version History

| Version | Milestone | Description |
| --- | --- | --- |
| v0.0.1 | Project Foundation | Initial project setup, documentation and development workflow |
| v0.0.2 | Third-Person Sandbox | Character movement, camera, traversal and mobile foundation |
| v0.0.3 | Combat Laboratory | Combat, enemy AI, targeting, animations, feedback and mobile combat controls |

Detailed version changes are available in [CHANGELOG.md](CHANGELOG.md).

---

## Performance

NEXUS is developed with particular consideration for mobile devices and lower-specification hardware.

Performance validation includes:

- Frame-rate stability.
- CPU and GPU frame times.
- Rendering workload.
- Memory consumption.
- Garbage collection allocations.
- Build sizes.
- Sustained gameplay behavior.
- Mobile thermal considerations.
- Cross-platform input responsiveness.

Android performance targets:

- 30 FPS — baseline target.
- 60 FPS — preferred target.

Windows performance target:

- 60 FPS or higher, where hardware permits.

These are development targets rather than guaranteed performance across all devices.

Recorded measurements and platform-specific observations are available in [PerformanceLog.md](Docs/PerformanceLog.md).

---

## Current Limitations

NEXUS is currently an early development prototype.

Current limitations include:

- Temporary character models and animations.
- Animation alignment and foot sliding.
- Basic enemy navigation.
- Limited enemy behavioral complexity.
- Simplified defeat and recovery systems.
- Prototype combat balancing.
- Temporary mobile interface design.
- Limited development environments.

The current implementation establishes foundational systems rather than representing the final gameplay experience.

Known issues and development limitations are documented in [KnownIssues.md](Docs/KnownIssues.md).

---

## Documentation

| Document | Purpose |
| --- | --- |
| [CreativeFoundation.md](Docs/CreativeFoundation.md) | Original creative vision, worldbuilding and artistic direction |
| [GameDesignDocument.md](Docs/GameDesignDocument.md) | Gameplay mechanics and design decisions |
| [TechnicalDesignDocument.md](Docs/TechnicalDesignDocument.md) | Architecture and technical implementation |
| [DevelopmentLog.md](Docs/DevelopmentLog.md) | Development progress and implementation history |
| [Roadmap.md](Docs/Roadmap.md) | Development milestones and planned direction |
| [PerformanceLog.md](Docs/PerformanceLog.md) | Performance measurements and optimization observations |
| [KnownIssues.md](Docs/KnownIssues.md) | Known bugs, fixes and prototype limitations |
| [AssetCredits.md](Docs/AssetCredits.md) | External assets and source acknowledgements |
| [CHANGELOG.md](CHANGELOG.md) | Version history and significant changes |

---

## Releases

Major development milestones are preserved using Git version tags.

Previous source versions can be retrieved through the repository's Tags or Releases sections.

Playable Android and Windows builds may be attached to corresponding GitHub Releases when available.

Current development releases are prototypes and do not represent finished commercial versions.

---

## Developer

**Amrit Shankar**

Project 002 — NEXUS

Independent Game Development Project

---

## License

All rights reserved.

Third-party assets and packages remain subject to their respective licenses and usage terms.