# Changelog

All notable project changes will be documented here.

## \[Unreleased]



\### Added



\- First explorable world prototype, World\_Frontier.

\- Physical mass-based environmental mechanisms.

\- Reusable sliding door and discovery components.

\- Event-driven encounter management.

\- Independent combat encounters with completion events.

\- Character experience, leveling and stat progression.

\- Discovery and encounter-based experience rewards.

\- Upgrade Points and learned ability collection.

\- Runtime power learning and loadout customization.

\- Power Station interaction and customization menu.



\## \[0.0.4] - 2026-12-18



\### Added



\- Modular ScriptableObject-based power architecture.

\- Power casting, energy management and ability cooldowns.

\- Directional and targeted force abilities.

\- Temporary movement and knockback modifiers.

\- Physical projectiles with ownership transfer.

\- Environmental physics interactions and momentum-based damage.

\- Enemy power usage, evasion and defensive counterplay.

\- Power-specific visual effects, trails and original sound effects.

\- Power HUD with energy, cooldown and readiness indicators.

\- Dedicated Power Laboratory development scene.





\### Changed



\- Integrated projectile and environmental damage with

&#x20; the existing combat damage pipeline.

\- Extended character movement and knockback systems

&#x20; to support temporary modifiers.

\- Expanded enemy combat behavior to accommodate powers.

\- Organized power scripts by responsibility.

\- Updated desktop and mobile gameplay controls.



\### Known Limitations



\- Power abilities and balancing remain experimental.

\- Physical damage attribution requires further development.

\- Character models and environments remain temporary.

\- Persistent modifier effects require further visual refinement.

\- The Power Laboratory remains a development environment.



## \[0.0.3] - 2026-12-16

### Added

* Power Laboratory development scene.
* Reusable ScriptableObject-based ability foundation.
* Force Pulse experimental repulsion ability.
* Force Pull experimental targeted attraction ability.
* Two independently managed power slots.
* Keyboard, gamepad and mobile power activation bindings.
* Experimental power energy and regeneration system.
* Ability-specific resource costs and airborne restrictions.
* Player energy HUD.
* Data-driven temporary character modifier definitions.
* Independent modifier duration and refresh management.
* Movement speed and received-knockback multipliers.
* Reusable modifier application ability.
* Haste, Slow and Anchor experimental abilities.
* Shared directional power targeting utility.
* Separated player power input from ability execution.
* Physical environment testing objects with varied masses.
* Dedicated physics object and projectile layers.
* Reusable physical projectile and launching systems.
* Force Bolt experimental ability.
* Projectile spawn clearance and lifetime management.
* Mass-dependent attraction and repulsion.
* Projectile trajectory manipulation through external forces.
* Momentum-sensitive environmental and projectile impacts.
* Projectile ownership transfer and counterplay.
* Enemy power casting and predictive projectile defense.
* Data-driven power visual and audio feedback.
* Original power sound effects.
* Projectile trails and impact effects.



### Changed



* Introduced success-based ability activation and cooldowns.
* Extended existing external movement forces to support experimental power interactions.
* Integrated resource availability into ability activation.
* Extended CharacterMotor with optional modifier support.
* Refactored Force Pull to reuse shared directional targeting.
* Extended Force Pulse to affect physical objects and projectiles.
* Extended Force Pull to support character and Rigidbody targets.
* Generalized shared directional power targeting.
* Centralized physical impulse application.
* Improved Defender's projectile counter timing and strength.
* Separated successful ability execution from audiovisual feedback.





## \[0.0.2] - 2026-12-12

### Added

* Initial Unity project.
* Git ignore and line-ending configuration.



* Prototype player character and reusable prefab.
* Dedicated gameplay input configuration.
* CharacterController-based movement system.
* Keyboard and gamepad movement support.
* Smooth character rotation and basic gravity.
* Movement and collision testing environment.



* Independent third-person exploration camera.
* Mouse-based orbital camera controls.
* Desktop cursor management.
* Camera obstruction handling.
* Camera-relative character movement.



* Configurable jumping and sprinting.
* Coyote time and jump buffering.
* Ground acceleration and deceleration.
* Adjustable airborne movement control.
* Maximum falling speed.
* Ceiling collision handling.
* Jumping and traversal test objects.



* Virtual movement joystick.
* Touch-based third-person camera controls.
* Mobile jump and sprint controls.
* Responsive landscape control layout.
* Screen safe-area support.
* Automatic platform-specific control selection.
* Editor mobile-control simulation.



* Virtual analog movement joystick.
* Touch-based third-person camera controls.
* Mobile jump and sprint buttons.
* Responsive landscape control layout.
* Screen safe-area support.
* Automatic desktop and mobile control selection.
* Editor mobile-control simulation.



* Expanded traversal testing environment.
* Slope and staircase testing obstacles.
* Jumping gaps and narrow passage tests.
* Reusable character teleportation method.
* Automatic development respawn support.
* Cinemachine warp handling during respawning.



* Reusable development performance monitor.
* FPS and frame-time diagnostics.
* Runtime rendering configuration display.
* Android frame-rate comparison controls.
* Dedicated diagnostics interface.



### Planned

* Android project configuration.
* Development sandbox.
* Project documentation.
* Initial character movement and camera systems.



### Changed

* Standardized delta-time usage within CharacterMotor.



* Extended CharacterMotor movement architecture.
* Improved vertical displacement calculation.
* Expanded player input handling.
* Improved movement input lifecycle validation.

## \[Unreleased]

## \[0.0.3] - 2026-12-16

### Added

* Reusable combat architecture for player and AI characters.
* Health, damage, defeat, and health restoration systems.
* ScriptableObject-based attack configuration.
* Three-stage melee attack combos.
* Directional dodging and temporary dodge immunity.
* Directional blocking and damage reduction.
* Enemy AI with multiple behavioral archetypes.
* Target locking, target switching, and attack assistance.
* Knockback and hit reaction systems.
* Combat hitstop and camera impulse feedback.
* Player and enemy health indicators.
* Impact particles and audio feedback.
* Humanoid character models and animation retargeting.
* Directional locomotion and airborne animations.
* Data-driven attack animations.
* Dodge, block, hit reaction, and defeat animations.
* Mobile combat controls using existing Input System bindings.

### Changed

* Extended character movement to support combat actions.
* Improved character-facing behavior during targeting.
* Extended prefab organization with combat-specific
player configuration.
* Improved combat scene organization.
* Organized mobile controls into movement and action groups.
* Improved responsive mobile UI configuration.
* Established consistent prefab editing conventions.
* Refined the project's intended visual direction.

### Fixed

* Incorrect vertical displacement handling that allowed
characters to move without proper falling behavior.
* Animation configuration mismatches encountered during
locomotion and combat integration.
* Mobile UI configuration and input-interference issues
encountered during development.

### Validation

* Completed Combat Laboratory gameplay validation.
* Reviewed prefab consistency and scene organization.
* Tested Android touchscreen combat controls.
* Created Android and Windows development builds.
* Recorded platform performance measurements.

### Known Limitations

* Prototype animation alignment and foot sliding.
* Limited enemy navigation in complex environments.
* Simplified defeat and recovery behavior.
* Temporary character models and animation assets.

