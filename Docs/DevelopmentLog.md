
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
