# VR Garage Assembly

A VR simulation built with Unity and the **XR Interaction Toolkit**, where the player assembles mechanical parts on four different workbenches inside a garage. Once all parts on a table are correctly assembled, the finished object comes to life with an animation and a matching sound effect.

## 🎮 Concept

The player is placed in a virtual garage containing **4 tables**, each holding a disassembled set of parts belonging to a different mechanical object (e.g. an engine, a wheel assembly, etc.).

The objective on each table is to:
1. Pick up the scattered parts using VR controllers.
2. Place/snap each part into its correct position.
3. Once the whole object is fully assembled, trigger a **reward**:
   - A **movement/animation** (e.g. wheels spin, an engine fan rotates).
   - A matching **sound effect** (e.g. engine start-up, engine acceleration).

## 🖼️ Screenshots

| Table Overview | Assembly in progress |
|---|---|
| ![Screenshot 1](Screenshots/s1.jpg) | ![Screenshot 2](Screenshots/s2.jpg) |

> Place your screenshot files in a `Screenshots/` folder at the project root and name them `s1.png` and `s2.png` (or update the paths above to match your actual files).

## 🛠️ Built With

- **Unity** 6000.3.5f1
- **XR Interaction Toolkit** 3.3.1
  - Starter Assets sample
  - XR Interaction Simulator sample (for testing without a headset)
- **Universal Render Pipeline (URP)**
- **Unity Input System**
- **TextMesh Pro**

## 🚀 Getting Started

### Prerequisites
- Unity Hub with **Unity 6000.3.5f1** (or a compatible 6000.x version) installed
- A compatible VR headset + runtime (e.g. Meta Quest via Link/Air Link, or any OpenXR-compatible headset), or use the built-in XR Device Simulator to test without hardware

### Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/mohamedaminesaidane/VR-Garage-Assembly.git
   ```
2. Open the project folder with **Unity Hub** using the matching Unity version.
3. Let Unity import all packages (this may take a few minutes on first open).
4. Open the main scene from `Assets/Scenes/`.
5. Press **Play** to test:
   - With a headset connected, you can interact directly.
   - Without a headset, use the **XR Interaction Simulator** (mouse + keyboard) to simulate controllers and headset movement.

## 🧩 How It Works (Gameplay Loop)

1. Each table has a set of "slot" positions representing the correct final location of a part.
2. Each grabbable part has a corresponding target slot.
3. When a part is placed close enough to (and correctly oriented with) its slot, it snaps into place and is marked as "assembled."
4. Once every part on a table is marked as assembled, the table's object is considered complete, which triggers:
   - An **animation/movement** on the object (e.g. rotating wheels, spinning fan).
   - An **audio cue** (e.g. engine start, acceleration sound) via an `AudioSource`.

## 📁 Project Structure (high-level)

```
Assets/
├── Scenes/                # Main garage scene(s)
├── Scripts/                # Assembly logic, snapping, table/part managers
├── Samples/
│   └── XR Interaction Toolkit/3.3.1/
│       ├── Starter Assets/
│       └── XR Interaction Simulator/
├── Prefabs/                # Tables, parts, interactable objects
├── Audio/                  # Sound effects (engine start, acceleration, etc.)
└── Animations/             # Wheel/fan/engine movement animations
```

## 🗺️ Roadmap / Possible Improvements
- [ ] Add visual/audio feedback for incorrect part placement
- [ ] Add a progress UI (e.g. X/4 tables completed)
- [ ] Add haptic feedback on successful snap
- [ ] Support for multiple assembly paths per table
- [ ] Add a tutorial/onboarding table

## 📄 License
Add your license of choice here (e.g. MIT).

## 🙏 Credits
- Unity Technologies — XR Interaction Toolkit & sample assets
- (Add any third-party assets, sound packs, or models used, with attribution as required by their license)
