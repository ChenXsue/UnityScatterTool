# 🌿 Unity Scatter Tool

A Unity Editor tool for procedurally scattering prefabs across surfaces with natural variation, weighted selection, and terrain alignment.

Built as a technical art / level design workflow tool to speed up environment dressing.

---

## 🎬 Demo

👉 **Video Demo:**  
![Scatter Tool Demo](preview.gif)

---

## ✨ Features

### Placement Modes
- 🎲 **Random Scatter**
  - Controlled by seed
  - Deterministic preview
  - Count-based placement

- 🔲 **Grid Placement**
  - Uniform distribution
  - Spacing-controlled layout

---

### Natural Variation
- Random Y-axis rotation (Yaw range)
- Random scale range
- Surface normal alignment (slope-aware placement)

---

### Multi-Prefab Support
- Weighted prefab selection
- Probability-based distribution
- Ideal for vegetation scattering

---

### Editor Workflow
- Real-time SceneView preview
- Seed-based reproducibility
- Undo support
- One-click generation & cleanup

---

## 🧠 How It Works

1. Select a **Surface** (any object with Collider)
2. Add prefabs with weights
3. Choose placement mode:
   - Random (count driven)
   - Grid (spacing driven)
4. Adjust variation settings
5. Click **Generate**

The tool raycasts onto the surface and automatically snaps objects to ground while optionally aligning to surface normals.

---

## 🛠 Tech Details

- Unity EditorWindow API
- SceneView Handles preview rendering
- Raycasting-based surface detection
- Deterministic random generation using seed control
- Weighted random sampling
- Undo system integration

---

## 📦 Installation

1. Clone repository:

```bash
git clone https://github.com/ChenXsue/UnityScatterTool.git
```
2.	Open project in Unity.
3.	Open tool: Tools → Scatter Tool