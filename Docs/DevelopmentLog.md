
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

