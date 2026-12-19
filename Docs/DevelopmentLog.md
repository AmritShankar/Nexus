
# Development Log

## 2026-12-11 — Project Initialization

### Objectives

Establish the foundation of Project 002.

### Creative Decisions

- Original expandable universe.
- Third-person 3D gameplay prototype.
- Android-first development.
- Exploration, combat, progression and discovery.
- Predominantly environmental storytelling.
- Incremental adventure-arc content releases.

### Technical Decisions

- Unity 6000.3.24f1 LTS.
- Universal Render Pipeline.
- Git and GitHub.
- Input System and Cinemachine.
- Modular project organization.

### Next Milestone

Third-person sandbox implementation.


## Milestone 01 — Character Movement Foundation

### Implemented

- Prototype player character and prefab.
- CharacterController-based movement.
- Dedicated Input Actions asset.
- Keyboard and gamepad movement bindings.
- Separate player input and character motor components.
- Smooth directional rotation.
- Basic gravity and grounded movement.
- Collision-aware movement.
- Temporary movement testing environment.

### Technical Decisions

- CharacterController selected for responsive,
  controlled character movement.
- Input separated from movement execution.
- Namespaces introduced for code organization.
- Analog input magnitude preserved while preventing
  excessive diagonal movement speed.
- Placeholder visuals used for gameplay validation.

### Current Limitations

- Movement is world-relative.
- Camera is temporarily stationary.
- Jumping and sprinting are not implemented.
- Mobile touch controls are pending.
- Grounding and traversal require further testing.

### Next Steps

- Third-person Cinemachine camera.
- Camera-relative character movement.
- Advanced movement and traversal mechanics.

## Milestone 01 — Third-Person Camera

### Implemented

- Independent orbital third-person camera.
- Cinemachine-based camera tracking.
- Mouse-controlled camera rotation.
- Configurable camera sensitivity and pitch limits.
- Desktop cursor locking and release.
- Camera obstruction handling.
- Camera-relative character movement.
- Improved consistency of movement time handling.

### Technical Decisions

- Cinemachine Orbital Follow selected for independent
  exploration camera control.
- World Space binding prevents character rotation
  from influencing camera orbit.
- Mouse delta used for desktop camera input.
- Camera-relative movement uses horizontal camera
  orientation while preserving analog input magnitude.
- Player layer excluded from camera obstruction checks.

### Current Limitations

- Touch-based camera rotation is pending.
- Camera sensitivity settings are not player-configurable.
- Combat camera and targeting are not implemented.
- Camera obstruction requires further traversal testing.

### Next Steps

- Jumping and gravity refinement.
- Grounding and airborne movement.
- Sprinting and movement polish.

## Milestone 01 — Advanced Character Movement

### Implemented

- Configurable character jumping.
- Gravity and maximum fall speed.
- Coyote time and jump buffering.
- Ceiling collision handling.
- Sprinting.
- Ground acceleration and deceleration.
- Adjustable airborne movement control.
- Jumping and collision test environments.

### Technical Decisions

- Horizontal and vertical velocities managed separately.
- Jump velocity calculated from desired jump height
  and gravity strength.
- Averaged vertical velocity used for displacement
  integration.
- CharacterController collision flags used for
  vertical collision resolution.
- Input press events distinguished from held input.
- Movement responsibilities remain separated between
  player input and character motor.

### Current Limitations

- Mobile touch controls are pending.
- Advanced slope and stair handling require testing.
- Moving platforms and respawning are not implemented.
- Character movement animations are pending.
- Movement values remain provisional.

### Next Steps

- Android virtual joystick and touch camera controls.
- Mobile jump and sprint controls.
- Traversal testing environment.
- Android build and performance evaluation.


## Milestone 01 — Mobile Input Support

### Implemented

- Virtual analog movement joystick.
- Touch-based orbital camera rotation.
- Mobile jump and sprint buttons.
- Independent camera pointer tracking.
- Responsive landscape control layout.
- Screen safe-area handling.
- Automatic desktop and mobile control selection.
- Editor mobile-control simulation.

### Technical Decisions

- Built-in Input System on-screen controls used
  to simulate gamepad input.
- Existing CharacterMotor and movement input
  architecture reused without duplication.
- Touch camera directly controls Cinemachine
  orbital axes.
- Touch sensitivity normalized using screen height.
- Mobile and desktop camera input kept separate.
- Safe-area layout updated only when required.

### Current Limitations

- Mobile controls use prototype artwork.
- Joystick uses a fixed origin.
- Sprinting requires holding a button.
- Runtime control-mode switching is not implemented.
- Mobile browser controls are not implemented.
- Final combat control layout remains undecided.

### Next Steps

- Expand traversal testing environment.
- Add development respawn support.
- Validate movement across slopes and stairs.
- Conduct Android performance profiling.
- Complete Milestone 01.

## Milestone 01 — Mobile Input Support

### Implemented

- Virtual analog movement joystick.
- Touch-based orbital camera rotation.
- Mobile jump and sprint buttons.
- Independent camera pointer tracking.
- Responsive landscape control layout.
- Screen safe-area support.
- Automatic desktop and mobile control selection.
- Editor mobile-control simulation.

### Technical Decisions

- Input System on-screen controls simulate gamepad input.
- Existing character movement architecture reused.
- Touch camera directly controls Cinemachine orbital axes.
- Touch sensitivity normalized using screen height.
- Desktop and mobile camera input kept separate.
- Safe-area layout updated only when necessary.

### Android Testing

- Successfully built and installed the Android APK.
- Game launches and operates correctly.
- Mobile movement and camera controls function correctly.
- Jumping and sprinting function correctly.
- Button placement and sizes require future refinement.
- Significant lag observed during the initial test.
- Subsequent testing of the same build was smooth.
- Root cause of the initial lag remains unconfirmed.

### Current Limitations

- Prototype mobile control artwork and layout.
- Fixed-origin movement joystick.
- Hold-to-sprint mobile interaction.
- Android performance baseline not yet recorded.
- Final combat control layout remains undecided.

### Next Steps

- Expand traversal testing environment.
- Implement development respawn support.
- Validate slope and stair traversal.
- Implement performance monitoring utility.
- Conduct Android performance profiling.
- Complete Milestone 01.

## Milestone 01 — Traversal Laboratory

### Implemented

- Gentle and steep slope testing environments.
- Staircases and oversized step obstacles.
- Elevated platforms and jumping gaps.
- Narrow passage collision tests.
- Expanded camera obstruction testing environment.
- Reusable character teleportation method.
- Automatic development respawn system.
- Cinemachine target warp notification.

### Technical Decisions

- Traversal geometry constructed using simple primitives.
- CharacterController slope and step behavior evaluated.
- Teleportation clears stored movement and jump state.
- Respawn logic separated from character movement.
- Scene-specific world boundary used for development.
- Camera tracking state adjusted after teleportation.

### Current Limitations

- Advanced ground snapping is not implemented.
- Moving platforms are not supported explicitly.
- Teleportation destination validation is pending.
- Respawning uses a single fixed development spawn point.
- Traversal environment uses placeholder geometry.

### Next Steps

- Establish reusable performance monitoring.
- Conduct CPU, rendering and memory profiling.
- Test Android sustained performance.
- Finalize Milestone 01 and version 0.0.2.

## Milestone 01 — Performance Engineering

### Implemented

- Reusable development performance monitor.
- Average FPS and frame-time measurements.
- Worst-frame and slow-frame tracking.
- Runtime rendering configuration display.
- Android frame-rate target switching.
- Independent diagnostics Canvas.
- Automatic diagnostics disabling in release builds.

### Technical Decisions

- Performance sampled using unscaled frame time.
- Diagnostic text refreshed at fixed intervals.
- Diagnostics separated from gameplay UI.
- Performance changes evaluated using measured data.
- Steep slope jumping retained as a deferred issue.

### Testing

Performance baseline measurements in progress.

### Next Steps

- Evaluate Android and Windows performance results.
- Investigate confirmed bottlenecks if necessary.
- Finalize version 0.0.2.
- Begin Combat Laboratory.

## 2026-12-12 — Milestone 01 Completion

### Implemented

- Reusable development performance monitoring.
- FPS and frame-time diagnostics.
- Runtime rendering configuration reporting.
- Android FPS target comparison.
- Independent diagnostics interface.
- Development-only diagnostic visibility.

### Validation

- Third-person character movement validated.
- Orbital camera and obstruction handling validated.
- Jumping, sprinting and traversal tested.
- Android touch controls tested successfully.
- Development respawning implemented.
- Android and Windows development builds tested.
- Initial performance baseline established.

### Performance Results

- Android: Stable 30 FPS and 60 FPS.
- Windows: Typical 70-80 FPS.
- Sampled GC allocation: 0 B on both platforms.
- Android APK: 51 MB.
- Windows development build: 164 MB.

### Decisions

- Retain current rendering settings.
- Continue monitoring intermittent Android lag.
- Defer final mobile control layout until combat development.
- Defer steep-slope traversal restrictions.
- Use measured performance data to guide future optimization.

### Milestone Status

Milestone 01 - Third-Person Sandbox: Complete.

### Next Milestone

Milestone 02 - Combat Laboratory.

## Milestone 02 — Combat Foundation

- Created the dedicated Dev_Combat scene.
- Implemented reusable health and damage systems.
- Added damage and defeat events.
- Introduced data-driven melee attacks.
- Implemented attack timing and three-hit combos.
- Added directional and multi-target hit detection.
- Prevented duplicate damage from multiple colliders.
- Added environmental obstruction checks.
- Separated combat logic from player input.

Combat animations, defense, targeting and enemy AI
remain pending.
## Milestone 02 — Defense and Enemy AI

- Implemented directional dodging and temporary damage immunity.
- Added directional blocking and chip damage.
- Introduced attack and defense action restrictions.
- Added independent movement and facing control.
- Implemented standalone attack selection.
- Introduced autonomous enemy detection and pursuit.
- Added Aggressive, Guarded and Skirmisher personalities.
- Implemented enemy reaction delays and recovery behavior.
- Added temporary visual combat cues.
- Created a reusable enemy prefab.

Advanced navigation, faction relationships and coordinated
group combat remain pending.
## Milestone 02 — Targeting and Combat Feedback

- Added optional target lock-on and target switching.
- Implemented target-relative combat movement.
- Added limited free-combat aim assistance.
- Created the Player_Combat prefab variant.
- Introduced configurable knockback and hitstop.
- Added damage outcome information and hit reactions.
- Implemented player and enemy health indicators.
- Added impact particles, audio and camera impulses.
- Fixed missing vertical displacement in CharacterMotor.

Character animations and final combat presentation
remain pending.
## Milestone 02 — Character Animation

- Integrated humanoid character models using Mixamo.
- Implemented shared locomotion and airborne blend trees.
- Added directional combat movement animations.
- Integrated data-driven attack animations.
- Added directional dodge and blocking animations.
- Implemented hit reactions and defeat animations.
- Established animation priority rules.
- Preserved code-driven movement and combat timing.
- Established consistent prefab editing conventions.

Animation alignment, foot sliding and combat movement
blending remain areas for further refinement.
## 2026-12-16 — Mobile Combat Controls and Milestone 02 Completion

### Milestone

Milestone 02 — Combat Laboratory

### Objectives

- Extend the existing combat systems to touchscreen devices.
- Validate complete combat functionality across Android and Windows.
- Improve project organization and prefab consistency.
- Establish a stable foundation for future power systems.
- Complete the v0.0.3 milestone checkpoint.

### Mobile Combat Controls

Implemented touchscreen controls for:

- Melee attacks and combo execution.
- Directional dodging.
- Defensive blocking.
- Target locking.
- Target switching.

Retained the existing movement joystick, sprint, jump,
and touchscreen camera controls.

The controls use Unity Input System On-Screen Controls
and existing virtual gamepad bindings.

No separate mobile combat logic was introduced.

This allows keyboard, physical gamepad, and touchscreen
inputs to interact with the same gameplay systems.

### Responsive UI

- Organized movement and action controls into separate
  RectTransform containers.
- Maintained corner-relative positioning for mobile controls.
- Retained safe-area support for device-specific screen insets.
- Reviewed UI raycasting to prevent input interference.
- Tested standard, ultrawide, and extreme aspect ratios.

Reference test resolutions included:

- 1920 x 1080
- 2412 x 1080
- Extreme 32:9 aspect ratio

### Project Organization

- Reviewed project folders and asset naming.
- Organized training dummies and active enemies into
  separate Hierarchy groups.
- Reviewed character component organization.
- Retained feature-specific scripts with clear responsibilities.
- Reviewed prefab inheritance and intentional overrides.
- Preserved the original traversal sandbox.

### Prefab Conventions

Established the following editing conventions:

- Player: Shared traversal foundation.
- Player_Combat: Combat-specific player configuration.
- Enemy: Shared enemy functionality.
- Scene instances: Encounter-specific references, personalities,
  balancing values, and placement.

Permanent prefab changes should preferably be made directly
in Prefab Mode.

Scene-specific overrides should not be applied indiscriminately
to shared prefab assets.

### Gameplay Validation

Reviewed the integrated behavior of:

- Character movement and airborne states.
- Melee attacks and attack combinations.
- Blocking and dodge immunity.
- Enemy behavior and targeting.
- Health, damage, defeat, and health restoration.
- Hit reactions, knockback, and hitstop.
- Combat animations and audiovisual feedback.
- Mobile controls and responsive layout.

The original movement-only sandbox was retained for
compatibility and future isolated testing.

### Platform Validation

Completed development-build testing on:

- Android
- Windows

Performance measurements were recorded separately in
PerformanceLog.md.

Manual Profiler connections were used where automatic
player discovery was unavailable.

### Design Decisions

- Preserve gameplay-authoritative combat timing.
- Keep animation and presentation separate from damage logic.
- Reuse gameplay systems across input platforms.
- Prefer targeted optimization based on measured performance.
- Avoid unnecessary architectural complexity.
- Retain Mixamo humanoids as temporary prototype assets.
- Pursue a minimalist, stylized, low-complexity visual direction.

### Remaining Limitations

- Full-body combat animations may produce foot sliding.
- Directional strafing requires further visual refinement.
- Enemy navigation is currently suitable for simple arenas.
- Enemy personalities require further behavioral refinement.
- Defeat and recovery remain prototype-level systems.

These limitations will be addressed according to future
gameplay requirements.

### Outcome

Milestone 02 establishes a reusable third-person combat
foundation with shared player and enemy systems,
directional movement, defensive mechanics, targeting,
animation, audiovisual feedback, and mobile input.

The project is ready to proceed to Milestone 03 —
Power Laboratory, following final release verification.

## 2026-12-16 — Power Laboratory: Ability Foundation

### Milestone

Milestone 03 — Power Laboratory

### Completed Steps

- 3.1 — Ability Foundation and Force Pulse.
- 3.2 — Directional and Targeted Powers.

### Implementation

Created Dev_Power as an isolated experimentation scene
derived from Dev_Combat.

Introduced a reusable ability foundation using
ScriptableObject-based power definitions.

Implemented two experimental abilities:

| Ability | Behavior | Range | Cooldown |
| --- | --- | --- | --- |
| Force Pulse | Radial outward displacement | 4 m | 2 s |
| Force Pull | Directional single-target attraction | 8 m | 3 s |

Both abilities reuse CharacterMotor's external movement
and knockback functionality without duplicating movement
or damage systems.

Neither ability directly deals damage.

### Architecture

- PowerAbility defines the shared ability contract.
- ForcePulse implements radial repulsion.
- ForcePull implements directional target selection
  and attraction.
- PowerCaster manages activation and independent
  cooldowns for two equipped power slots.
- PlayerPowerInput handles player activation requests.

Ability execution reports whether activation succeeded.

Cooldowns are applied only after successful execution.
Force Pulse may activate without nearby targets, while
Force Pull requires a valid target.

Runtime cooldown state belongs to the character rather
than the shared ability asset.

### Input Integration

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Primary Power | R | Button West |
| Secondary Power | T | Button North |

Mobile controls reuse existing virtual gamepad bindings.

### Design Decisions

- Preserve gameplay-authoritative movement.
- Separate input from ability execution.
- Reuse established combat functionality.
- Introduce powers that provide utility beyond damage.
- Keep experimental abilities independent of canonical
  power-system classifications.
- Preserve Dev_Combat as a stable testing environment.

### Current Limitations

- Force effects use existing horizontal knockback.
- Force Pull selects the nearest eligible target
  within a directional cone.
- Exact locked-target prioritization is not yet integrated.
- External forces do not yet respect force-specific
  resistance or defensive properties.
- Power-specific visual and audio feedback is pending.
- Power components remain experimental scene overrides.

### Next

Introduce power resources, activation costs, configurable
restrictions, and cooldown management refinements.


## 2026-12-16 — Power Resources and Temporary Character Modifiers

### Milestone

Milestone 03 — Power Laboratory

### Completed Steps

- 3.3 — Power Resources and Activation Rules.
- 3.4 — Temporary Effects and Character Modifiers.

### Power Resources

Introduced PowerEnergy as an experimental shared resource
for equipped abilities.

Initial configuration:

| Property | Value |
| --- | --- |
| Maximum Energy | 100 |
| Regeneration Rate | 15 per second |
| Regeneration Delay | 2.5 seconds |
| Force Pulse Cost | 25 |
| Force Pull Cost | 35 |

Ability activation now checks resource availability,
cooldowns, character state, and airborne restrictions.

Energy is consumed only after successful execution.

Regeneration and cooldowns use scaled gameplay time.
Repeated energy consumption postpones regeneration.

Added PowerEnergyBar to display the current resource
through a responsive, non-interactive HUD element.

Energy remains an experimental resource model rather
than a mandatory rule for every canonical power system.

### Temporary Character Modifiers

Introduced data-driven temporary character effects.

CharacterModifier assets define duration and stat
multipliers without storing individual runtime state.

CharacterModifiers manages active effects, independent
expiration times, refresh behavior, and cached combined
multipliers for individual characters.

Initial modifier types affect:

- Effective locomotion speed.
- Incoming knockback strength.

Base character properties remain unchanged.

### Stacking Rules

- Reapplying the same modifier refreshes its duration.
- Different modifier assets can coexist.
- Compatible multipliers combine multiplicatively.
- Expiration removes only the relevant effect.
- Defeat and component disabling clear temporary effects.
- Prototype safety limits constrain combined multipliers.

### Experimental Abilities

| Ability | Effect | Duration | Cost | Cooldown |
| --- | --- | --- | --- | --- |
| Haste | 1.5x movement speed | 5 s | 20 | 8 s |
| Slow | 0.5x target movement speed | 4 s | 25 | 6 s |
| Anchor | 0.35x received knockback | 6 s | 25 | 9 s |

All three abilities use the same ApplyModifier
implementation with different data configurations.

Haste and Anchor target the caster.
Slow targets an eligible character within a forward cone.

Anchor currently requires grounded activation.

### Architecture

- PowerEnergy manages resource capacity and recovery.
- PowerEnergyBar displays the current energy reserve.
- CharacterModifier defines reusable effect configuration.
- CharacterModifiers manages per-character runtime effects.
- ApplyModifier applies effects through the ability system.
- PowerTargeting provides reusable directional targeting.
- CharacterMotor consumes effective movement and
  received-knockback multipliers.

Refactored ForcePull to reuse PowerTargeting.

Preserved the existing movement, dodge, gravity,
combat damage, and ability input systems.

Modifier support remains optional for characters.

### Design Decisions

- Separate effects from the abilities that apply them.
- Avoid permanently modifying original character stats.
- Keep runtime effect state independent of shared assets.
- Reuse ability implementations through data configuration.
- Preserve opportunities for environmental and biological
  effects outside conventional combat.
- Retain two experimental power slots.
- Keep canonical power-system identities independent
  of the current experimental energy model.

### Current Limitations

- Effects currently have no dedicated visual indicators.
- Only movement and received-knockback modifiers exist.
- Effect stacking uses simplified multiplicative rules.
- Runtime loadout management is not implemented.
- Directional targeting does not prioritize the exact
  locked-on target.
- Locomotion animations may require refinement when
  character speed is significantly modified.
- Experimental character components remain scene overrides.

### Next

Introduce projectiles, movable environmental objects,
and broader force interactions.


## 2026-12-17 — Projectiles and Environmental Force Interactions

### Milestone

Milestone 03 — Power Laboratory

### Completed

- 3.5A — Physical Objects and Projectiles.
- 3.5B — Expanded Force Interactions.

### Physical Environment

Introduced PhysicsObject and Projectile layers with
appropriate physics collision configuration.

Added experimental movable crates and a ball with
different masses and physical characteristics.

Extended Force Pulse and Force Pull to affect dynamic
Rigidbody objects using mass-dependent impulses.

Character forces continue to use CharacterMotor,
preserving existing movement and modifier behavior.

### Projectile System

Introduced ForceProjectile and LaunchProjectile.

Created a reusable ForceBolt prefab and ability asset.

Initial Force Bolt configuration:

| Property | Value |
| --- | --- |
| Speed | 10 m/s |
| Lifetime | 4 seconds |
| Impact Knockback | 8 m/s |
| Energy Cost | 20 |
| Cooldown | 1.5 seconds |
| Mass | 0.25 kg |

Projectiles support physical collisions, owner collision
filtering, spawn clearance checks, lifetime cleanup,
character knockback and external force redirection.

Projectile impacts currently do not inflict direct damage.

### Shared Targeting

Extended PowerTargeting to support character and
Rigidbody targets through a shared directional search.

Force Pull selects the closest eligible target within
its range and targeting cone.

Preserved character-only targeting for existing
modifier abilities.

### Design Decisions

- Physical objects retain mass-dependent responses.
- Projectile velocity is initialized once, allowing
  subsequent external forces to modify its trajectory.
- Force Pulse remains an area-based ability.
- Force Pull remains a single-target ability.
- Static geometry obstructs force interactions.
- Experimental powers continue using two existing slots.
- No changes to shared character prefabs.

### Current Limitations

- Projectile and environmental damage are not implemented.
- Projectile reflection does not transfer ownership.
- Directional targeting does not prioritize locked targets.
- Force interactions remain horizontal.

### Next

Develop emergent interactions between powers,
projectiles, characters and environmental objects.


## 2026-12-17 — Emergent Interactions, Enemy Powers and Feedback

### Completed Systems

- Momentum-dependent environmental knockback.
- Velocity-dependent projectile impacts.
- Projectile ownership transfer through force manipulation.
- Shared physical impulse application.
- Enemy power activation using existing resource rules.
- Ranged power behavior for Skirmisher.
- Predictive projectile counterplay for Defender.
- Enemy casting preparation indicators.
- Successful power activation events.
- Configurable power particle patterns and audio.
- Original synthesized power sound effects.
- Projectile trails and self-cleaning impact effects.

### Design Decisions

- Preserve shared activation rules for players and enemies.
- Keep environmental interactions mass-dependent.
- Separate audiovisual feedback from gameplay execution.
- Use lightweight Particle Systems for mobile compatibility.
- Configure feedback through existing ability assets.
- Retain experimental character additions as scene overrides.

### Refinements

- Improved Defender's projectile counter timing and impulse.
- Excluded already impacted projectiles from threat detection.

### Pending

- Projectile and environmental HP damage integration.
- Persistent modifier and target-specific visual effects.
- Power cooldown and availability indicators.
- Final milestone validation and performance review.


## 2026-12-18 — Power Laboratory Completion

### Completed Systems

- Modular ability architecture
- Energy management and activation rules
- Temporary character modifiers
- Physical projectiles and environmental interactions
- Enemy power usage and counterplay
- Power visual effects and audio feedback
- Power HUD and cooldown indicators
- Projectile and environmental damage integration

### Design Decisions

- Powers share reusable systems for activation,
  targeting, resources and feedback.
- Physical interactions support emergent combat
  opportunities through velocity and momentum.
- Enemy power configurations use the same underlying
  ability architecture as the player.
- Experimental abilities remain separate from final
  canonical power classifications.

### Refinements

- Improved organization of power-related scripts.
- Integrated physical damage with the existing
  health and combat feedback systems.
- Established baseline ability configurations.

### Next Milestone

Milestone 04 — Vertical Slice.

Combine exploration, combat, powers, progression
and environmental discovery into a cohesive
playable experience.


## 2026-12-18 — World Interaction and Encounters

### Completed Systems

- Frontier world blockout.
- Mass-based environmental puzzles.
- Reusable discovery points and sliding doors.
- Encounter activation and completion.
- Independent enemy groups and reward locations.

### Design Decisions

- World interactions reuse existing combat and power systems.
- Encounters support activation through multiple sources.
- Exploration remains independent of optional combat encounters.
- Physical mechanisms can gain further interactions
  through future power and destruction systems.


## 2026-12-18 — Progression and Power Customization

### Completed Systems

- Character experience and level progression.
- Health and energy capacity growth.
- Discovery and encounter rewards.
- Learned ability collection and Upgrade Points.
- Runtime power loadout customization.
- Power Station and associated interface.

### Design Decisions

- Exploration and combat both contribute to progression.
- Learned abilities remain available for future equipment.
- Ability swapping respects existing cooldowns.
- Current acquisition rules are experimental and expandable.

