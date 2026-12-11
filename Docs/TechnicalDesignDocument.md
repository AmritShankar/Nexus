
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

