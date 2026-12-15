
# Performance Log

## Performance Targets

- Android: Stable 30 FPS baseline.
- Higher-end devices: Optional 60 FPS.
- Optimize frame pacing, memory and build size.

## Measurements

No performance baseline has been recorded yet.

## Test Record Format

- Date:
- Build version:
- Device:
- Platform:
- Quality settings:
- Average FPS:
- CPU frame time:
- GPU frame time:
- Memory usage:
- Build size:
- Observations:

### Workload Description

The Milestone 02 combat laboratory introduces additional
runtime workload compared with the Milestone 01 traversal
sandbox.

Major additions include:

- Animated humanoid characters.
- Multiple active enemy agents.
- Combat physics queries.
- Damage and defensive calculations.
- Character targeting.
- World-space health indicators.
- Combat particles and audio.
- Camera impulse feedback.
- Additional mobile UI controls.

### Validation Method

- Android and Windows development builds.
- Standalone gameplay testing.
- Unity Profiler captures from running player builds.
- Mobile touch-input validation.
- Frame-rate and frame-time observation.
- Rendering and memory measurements.
- Sustained gameplay observation.

Manual Profiler connections were used where automatic
player discovery was unavailable.

Profiler measurements include development-build and
profiling overhead.

### Optimization Direction

Optimization decisions should prioritize measured
bottlenecks rather than assumed performance problems.

Future profiling areas include:

- Skeletal animation workload.
- Material and texture complexity.
- Shadows and rendering cost.
- Enemy sensing and decision frequency.
- UI rendering and rebuilds.
- Physics queries.
- Memory allocation.
- Sustained mobile thermal behavior.

The planned minimalist character art direction may provide
additional performance headroom, subject to future
measurement.

### Milestone Conclusion

The recorded measurements establish the performance
baseline for the Combat Laboratory.

Future milestones should compare their runtime cost
against this baseline under reasonably comparable
testing conditions.
