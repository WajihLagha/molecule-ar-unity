# MoleculeAR

Interactive Augmented Reality (AR) chemistry learning app built with **Unity (URP)** and **Vuforia Engine**. Point your camera at molecule image targets to visualize 3D molecular structures, listen to audio explanations, browse the molecule library, and test your knowledge with an interactive quiz.

## Features

- **AR Molecule Scanning**: Scan Vuforia image targets (`MoleculeDatabase`) to view and rotate 3D models for:
  - Water (`H₂O`)
  - Carbon Dioxide (`CO₂`)
  - Methane (`CH₄`)
  - GHB (`C₄H₈O₃`)
- **Audio Narration**: Built-in audio clips (`Assets/Audio/`) for each molecule.
- **Molecule Library** (`LibraryScene`): Browse molecule entries and details.
- **Interactive Quiz** (`QuizScene`): Test chemistry knowledge with `QuizQuestionDatabase`.
- **Android Build Support**: Configured with Universal Render Pipeline (URP) and Android build profile.

## Prerequisites

- **Unity**: Unity 6 / compatible Unity Editor with **Universal Render Pipeline (URP)** and **Android Build Support** (if building for mobile)
- **Vuforia Engine**: `Packages/com.ptc.vuforia.engine-11.4.4.tgz` is excluded from this repository because it exceeds GitHub's 100 MB file size limit.

## How to Clone & Run

1. **Clone the repository**:
   ```bash
   git clone https://github.com/WajihLagha/molecule-ar-unity.git
   cd molecule-ar-unity
   ```

2. **Add Vuforia Engine**:
   - Download **Vuforia Engine for Unity** (`com.ptc.vuforia.engine-11.4.4.tgz`) from the [Vuforia Developer Portal](https://developer.vuforia.com/downloads/sdk).
   - Place the `.tgz` file inside the `Packages/` folder (matching `Packages/manifest.json`), or import it via **Window → Package Manager → + → Add package from tarball...** in Unity.

3. **Open in Unity**:
   - Open **Unity Hub** → **Add** → **Add project from disk** and select the cloned `molecule-ar-unity` folder.
   - Open the project in the Unity Editor (Unity will regenerate `Library/` on first open).

4. **Configure Vuforia (if needed)**:
   - Open `Assets/Scenes/HomeScene.unity` (or `SampleScene.unity`, `LibraryScene.unity`, `QuizScene.unity`).
   - If you are using your own Vuforia license key, set it in `Assets/Resources/VuforiaConfiguration.asset`.

5. **Run or Build**:
   - Press **Play** in the Unity Editor (with webcam/emulator) or switch to **Android** in **File → Build Profiles** to build and deploy to an Android device.
