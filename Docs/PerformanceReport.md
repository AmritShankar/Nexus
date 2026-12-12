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

