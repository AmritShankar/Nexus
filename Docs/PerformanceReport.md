## Milestone 01 — Initial Performance Baseline

### Test Configuration

* Version: 0.0.2 development
* Scene: Dev\_Sandbox
* Unity: 6000.3.24f1 LTS
* Render Pipeline: URP
* Build Type: Development
* Date:

### Android Device

* Device model: Realme 9 pro RMX3471
* Processor: Snapdragon 650
* RAM: 6 GB
* Android version: 14
* Screen resolution: 2412 x 1080
* Display refresh rate: 60 hz
* Graphics API: vulkan
* Quality level: mobile
* Render scale: 1.0

### Android Performance

|Test|Target FPS|Observed FPS|Worst Frame|
|-|-|-|-|
|Idle|Default|60|16.8|
|Movement|Default|60|16.9|
|Camera rotation|Default|60|16.9|
|Traversal|Default|60|16.9|
|Normal gameplay|30|30|34|
|Normal gameplay|60|60|16.9|
|Sustained gameplay|60|60|17|

### Android Profiler

* CPU frame time: 24.31 ms
* GPU frame time: --
* PlayerLoop: 16.37 ms
* GC Alloc: 0
* Draw calls: 34
* Batches: 34
* SetPass calls: 8
* Triangles: 4.6k
* Tracked memory in use: 221.8
* Tracked memory reserved: 309.3
* Texture memory: 30.7
* APK size: 51 mb

### Windows Performance

* Device: Vostro 15 3510
* Resolution: 1920 x 1080
* Graphics API: Direct3D11
* Quality level: PC
* Average FPS: 70 to 80
* Worst frame rate: 15
* CPU frame time: 18.13
* GPU frame time: 17.06
* PlayerLoop: 17.93
* GC Alloc: 0
* Draw calls: 42
* Batches: 42
* SetPass calls: 15
* Tracked memory in use: 244.4
* Tracked memory reserved: 343.3
* Texture memory: 108.6mb
* Total build size: 164 mb

### Observations

* Android control responsiveness: good
* Frame pacing: good
* Sustained performance: good
* Thermal behavior: good
* Known performance issues: none

### Conclusion

To be determined from measured results.


## Milestone 01 — Initial Performance Baseline

### Test Configuration

- Date: 2026-12-12
- Version: 0.0.2 development
- Scene: Dev_Sandbox
- Unity: 6000.3.24f1 LTS
- Render Pipeline: URP
- Build Type: Development

### Android Device

- Device: Realme 9 Pro (RMX3471)
- Resolution: 2412 x 1080
- Active display refresh rate: 60 Hz
- Graphics API: Vulkan
- Quality Level: Mobile
- Render Scale: 1.0

### Android Performance

| Metric | Result |
| --- | --- |
| Target 30 FPS | 30 FPS |
| Target 60 FPS | 60 FPS |
| Typical worst frame at 30 FPS | 33.7 ms |
| Typical worst frame at 60 FPS | 16.9 ms |
| Sustained 30 FPS test | 30 FPS |
| Sustained 60 FPS test | 60 FPS |
| Sustained test duration | 10 minutes |
| CPU frame time | 24.31 ms |
| GPU frame time | N/A |
| PlayerLoop | 16.37 ms |
| Sampled GC Alloc | 0 B |
| Draw Calls | 34 |
| Batches | 34 |
| SetPass Calls | 8 |
| Triangles | 4.6K |
| Tracked Memory In Use | 221.8 MB |
| Tracked Memory Reserved | 309.3 MB |
| Texture Memory | 30.7 MB |
| Development APK Size | 51 MB |

### Windows Device

- Device: Dell Vostro 15 3510
- Resolution: 1920 x 1080
- Graphics API: Direct3D11
- Quality Level: PC

### Windows Performance

| Metric | Result |
| --- | --- |
| Typical Average FPS | 70-80 FPS |
| Representative FPS Reading | 78 FPS |
| Representative Frame Time | 12.7 ms |
| CPU Frame Time | 18.13 ms |
| GPU Frame Time | 17.06 ms |
| PlayerLoop | 17.93 ms |
| Sampled GC Alloc | 0 B |
| Draw Calls | 42 |
| Batches | 42 |
| SetPass Calls | 15 |
| Tracked Memory In Use | 244.4 MB |
| Tracked Memory Reserved | 343.3 MB |
| Texture Memory | 108.6 MB |
| Development Build Size | 164 MB |

### Observations

- Android maintained both 30 FPS and 60 FPS.
- Android performance remained stable during sustained testing.
- Previously reported Android lag was not reproduced.
- Windows FPS fluctuated, usually between 60 and 80,
  with occasional readings in the 50s and 110s.
- A Windows worst-frame reading of 15 was reported,
  but its unit requires clarification.
- Mobile controls remain functional.
- Mobile button placement and sizing require refinement.
- No persistent performance bottleneck was confirmed.

### Measurement Limitations

- Android GPU frame time was unavailable.
- Profiler readings represent sampled frames.
- Active FPS target during Android profiling was not recorded.
- FPS monitor and Profiler measurements may represent
  different sampling windows.
- Zero sampled GC allocation does not establish that
  every frame is allocation-free.
- Remaining CPU and GPU headroom has not been quantified.

### Conclusion

The initial third-person sandbox meets its provisional
Android performance targets on the tested device.

Windows performance is acceptable for continued development.

Existing graphics settings will be retained.
Further optimization will be driven by measured bottlenecks
as gameplay complexity increases.

This record establishes the initial performance baseline
for future NEXUS milestones.

