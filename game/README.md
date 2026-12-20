# Railstar Simulator — Native Godot 4.8 Android project

This is a native 3D Godot project. It is not a WebView and does not load the RailTrack website.

## Current scene
- WAP-7-inspired electric locomotive with a secondary mechanical-detail pass: Co-Co bogie frames, axle-box hardware, traction-motor housings, side grilles, handrails, roof cooling fins, insulators, pantograph frame, buffers and coupler details.
- Nine passenger coaches with additional underframe and bogie geometry.
- Track, sleepers, overhead electrification, rural scenery, a signal and a station platform.
- Driver desk, cabin and exterior camera views, touch throttle/brake, reset and speed display.
- Landscape orientation and Android minimum SDK 29 (Android 10+), ARM64 export target.

## Build
The GitHub Actions workflow **Build Railstar Android APK** exports a debug APK and uploads it as the artifact `RailstarSimulator-Android-APK`.

## Important status
The current train body and scenery are still procedurally generated Godot meshes. The detail pass improves the mechanical silhouette and visible railway hardware, but it is not a scanned or manufacturer-grade WAP-7 model. Authentic reference-based exterior modelling, cab instrumentation, sounds, route geometry, signalling logic, performance profiling and on-device testing remain in development. No successful APK export or Android device test is claimed until the workflow and phone test complete.
