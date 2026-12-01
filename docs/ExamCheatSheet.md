# Unity 2D Exam Cheat Sheet

Quick reference for Effectors, Joints 2D, 2D Lights, the Particle System and VFX Graph.
Each section: what it is → setup checklist → code → gotchas.

---

## 1. Effectors 2D

An effector applies forces to **Dynamic** rigidbodies that touch a collider.

### Setup checklist (all effectors)
1. Add a **Collider 2D** to the same GameObject.
2. On that collider tick **Used By Effector**.
3. Tick **Is Trigger** for zone effectors (Area, Point, Buoyancy). Leave it **unticked** for surface effectors (Surface, Platform).
4. Optional: tick **Use Collider Mask** and pick the layers that get affected.

### Which one?

| Effector | Does | Collider | Key settings |
|---|---|---|---|
| **AreaEffector2D** | Pushes everything in one direction (wind, jet stream) | Trigger | Force Angle (degrees), Force Magnitude, Use Global Angle, Damping/Drag |
| **PointEffector2D** | Pushes away from / pulls toward a point (explosion, black hole) | Trigger | Force Magnitude (**+ repel, − attract**), Force Mode (Constant / Inverse Linear / Inverse Squared), Force Source |
| **SurfaceEffector2D** | Moves things along the surface (conveyor belt) | Solid | Speed, Speed Variation |
| **PlatformEffector2D** | One-way platforms (jump up through, land on top) | Solid | Use One Way, Surface Arc, Rotational Offset |
| **BuoyancyEffector2D** | Water: floating + drag | Trigger | Surface Level, Density, Flow Angle/Magnitude, Damping |

### Code
Effectors are usually toggled or spawned, not driven every frame.

```csharp
[SerializeField] private PointEffector2D _blastPrefab;
private const float BLAST_DURATION = 0.5f;

private void Blast() {
    var blast = Instantiate(_blastPrefab, transform.position, Quaternion.identity);
    Destroy(blast.gameObject, BLAST_DURATION); // .gameObject, otherwise only the component is destroyed
}
```

```csharp
_areaEffector.forceAngle = 90f;      // push up
_areaEffector.forceMagnitude = 20f;
_areaEffector.enabled = false;       // turn the zone off
```

### Gotchas
- **Nothing moves?** The target must be **Dynamic**. Kinematic and Static bodies ignore effectors.
- **Still nothing?** **Used By Effector** isn't ticked, or the target's layer isn't in the Collider Mask.
- **Don't put a trigger collider on a child of the player.** Trigger messages from child colliders go to the parent Rigidbody's scripts, so `OnTriggerEnter2D` fires on the player. Spawn the effector as its own object instead.
- Things drift forever after a push: raise **Linear Damping** on the target Rigidbody2D.

---

## 2. Joints 2D

A joint connects a Rigidbody2D to **another Rigidbody2D** (Connected Body) or, if Connected Body is empty, to a **fixed point in the world**.

### Common settings (all joints)
- **Connected Body**: the other rigidbody. Empty = attached to the world.
- **Anchor / Connected Anchor**: attachment point on each body (local space).
- **Auto Configure Connected Anchor**: keep it ticked unless you need exact placement.
- **Enable Collision**: whether the two connected bodies collide with each other.
- **Break Force / Break Torque**: the joint breaks above this. `Infinity` = never.

### Which one?

| Joint | Behaves like | Key settings |
|---|---|---|
| **DistanceJoint2D** | Rigid rod (or rope with *Max Distance Only*) | Distance, Max Distance Only |
| **SpringJoint2D** | Spring / elastic | Distance, Frequency (stiffness), Damping Ratio |
| **HingeJoint2D** | Pivot: door, pendulum, wheel on axle | Use Motor (Speed, Max Torque), Use Limits (angles) |
| **SliderJoint2D** | Moves along a line: elevator, piston | Angle, Use Motor, Use Limits (translation) |
| **WheelJoint2D** | Car wheel: suspension + motor | Suspension (Frequency, Damping), Motor |
| **FixedJoint2D** | Glued together (but can break) | Frequency (0 = fully rigid) |
| **RelativeJoint2D** | Keeps an offset, softly: follower/pet | Max Force, Max Torque, Linear Offset |
| **FrictionJoint2D** | Slows down movement/rotation: top-down friction | Max Force, Max Torque |
| **TargetJoint2D** | Pulls toward a point: mouse drag, grappling | Target, Frequency, Max Force (**no Connected Body**) |

### Code

```csharp
// Hinge motor: the motor is a struct, so copy → change → assign back
var motor = _hinge.motor;
motor.motorSpeed = 200f;      // degrees per second
motor.maxMotorTorque = 1000f;
_hinge.motor = motor;
_hinge.useMotor = true;
```

```csharp
// Attach / detach at runtime (grab, grapple, tow)
_joint.connectedBody = otherRigidbody;
_joint.enabled = true;
...
_joint.enabled = false;
```

```csharp
// Drag with mouse using TargetJoint2D (Input System)
using UnityEngine.InputSystem;

private void Update() {
    var mouseScreen = Mouse.current.position.ReadValue();
    _targetJoint.target = Camera.main.ScreenToWorldPoint(mouseScreen);
}
```

```csharp
// Called on the GameObject whose joint broke
private void OnJointBreak2D(Joint2D brokenJoint) {
    print($"{brokenJoint.GetType().Name} broke");
}
```

### Gotchas
- At least one of the two bodies must be **Dynamic** or the joint does nothing visible.
- Bodies explode apart on Play? The anchors are in the wrong place or the two colliders overlap. Untick **Enable Collision** or fix the anchors.
- Joint gizmos show in the Scene view when the object is selected. Use them to check the anchors.

---

## 3. 2D Lights (URP)

Requires **URP with the 2D Renderer** (Project Settings → Graphics → the URP asset uses `Renderer2D`). Component: **Light 2D**, namespace `UnityEngine.Rendering.Universal`.

### Light types

| Type | Use |
|---|---|
| **Global** | Lights the whole scene evenly (ambient). **Always add one.** |
| **Spot** (was *Point* in older versions) | Circle or cone of light: bullets, torches, lamps |
| **Freeform** | Light shaped by a polygon you edit |
| **Sprite** | Light shaped by a sprite texture |

### Setup checklist
1. Add a **Global Light 2D** to the scene (intensity ~0.5–1). Without it, everything not near a light goes black.
2. On every Light 2D, set **Target Sorting Layers** to *Everything* (or the layers you want lit). Lights added via *Add Component* can start with **Nothing**.
3. Sprites must use the **Sprite-Lit-Default** material. *Sprite-Unlit-Default* ignores lights.

### Key properties
- **Color**, **Intensity**
- **Radius Inner / Outer** (Spot): full brightness inside Inner, fades to 0 at Outer
- **Inner / Outer Spot Angle**: 360 = full circle, less = cone
- **Falloff Strength**: how soft the edge is
- **Shadows**: tick on the light, then add a **Shadow Caster 2D** component to objects that should cast shadows

### Code

```csharp
using UnityEngine.Rendering.Universal;

[SerializeField] private Light2D _light;

_light.color = Color.cyan;
_light.intensity = 2f;
_light.pointLightOuterRadius = 3f;
_light.pointLightInnerRadius = 0.5f;
```

```csharp
// Flicker / pulse with a coroutine
private IEnumerator Flicker() {
    while (true) {
        _light.intensity = Random.Range(0.6f, 1.4f);
        yield return new WaitForSeconds(0.05f);
    }
}
```

### Gotchas
- **No effect at all**: Target Sorting Layers = Nothing, or sprites use the Unlit material.
- **Scene goes dark after adding the first light**: add a Global Light 2D.
- **A black light adds nothing.** For "dark" coloured things, use a dark but visible colour (purple, deep red).

---

## 4. Particle System (Shuriken)

A **component** configured in the Inspector, runs on the **CPU**. Create via **Effects → Particle System**.

### Modules you'll actually use

| Module | Setting | Notes |
|---|---|---|
| **Main** | Duration, Looping | One-shot effect: Looping off, Duration ≈ 0.5 |
| | Start Lifetime / Speed / Size / Color | Use *Random Between Two Constants* (small arrow) for variety |
| | Simulation Space | **World** = particles stay behind when the object moves (trails, exhaust) |
| | Play On Awake | On = plays as soon as it's spawned |
| | **Stop Action** | **Destroy** = object deletes itself when finished |
| **Emission** | Rate over Time | 0 for explosions |
| | **Bursts** | + → Count 30 = everything at once |
| **Shape** | Shape | **Sphere** or **Circle** for explosions; Cone for jets |
| **Color over Lifetime** | Gradient | Fade alpha to 0 |
| **Size over Lifetime** | Curve | Shrink to 0 |
| **Renderer** | Material | Pink squares → `Default-ParticleSystem` or `Sprites-Default` |
| | Order in Layer | Raise it if particles are hidden behind sprites |

### Code

```csharp
// One-shot: spawn and forget (needs Stop Action = Destroy, Play On Awake on)
Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
```

```csharp
// Reusable effect on the object itself
_particles.Play();
_particles.Stop();
_particles.Emit(20); // instant burst without changing settings
```

```csharp
// Change settings: modules are handles, set fields directly (no copy-back needed)
var main = _particles.main;
main.startColor = Color.red;
main.startSpeed = 5f;

var emission = _particles.emission;
emission.rateOverTime = 50f;
```

### Gotchas
- **Rotation**: a new Particle System comes rotated −90° on X. Set it to 0,0,0 for 2D and use a Sphere/Circle shape.
- **Invisible**: behind the background (Order in Layer) or the Z position is behind the camera.
- Particles follow the moving ship when they shouldn't: Simulation Space → **World**.

---

## 5. VFX Graph

A **node-graph asset** that runs on the **GPU**. Needs the **Visual Effect Graph** package (Package Manager). Component: **Visual Effect**, namespace `UnityEngine.VFX`.

### Particle System vs VFX Graph

| | Particle System | VFX Graph |
|---|---|---|
| Runs on | CPU | GPU |
| Edited in | Inspector modules | Node graph |
| Particle count | Hundreds–thousands | Up to millions |
| Physics collisions / triggers | Yes (Collision, Trigger modules) | Limited (depth buffer, shapes) |
| Component | `ParticleSystem` | `VisualEffect` |
| If the exam says "VFX Graph" | ❌ doesn't count | ✅ |

### Setup
1. **Package Manager → Visual Effect Graph** → Install.
2. **Create → Visual Effects → Visual Effect Graph**. Double-click to open it.
3. Add the **Visual Effect** component to a GameObject and assign the asset (or drag the asset into the scene).

### The 4 contexts (top to bottom)

| Context | Equivalent in Particle System | Common blocks |
|---|---|---|
| **Spawn** | Emission | Constant Spawn Rate, **Single Burst** (for explosions) |
| **Initialize Particle** | Main (start values) + Shape | Set Lifetime Random, Set Velocity Random, Set Position (Sphere/Circle), **Capacity** |
| **Update Particle** | over-lifetime modules | Gravity, Linear Drag, Turbulence |
| **Output** | Renderer | Set Size over Life, Set Color over Life, texture, blend mode |

### Exposed properties (control from code)
1. In the **Blackboard** (left panel) press **+** and add a property (e.g. Float `Intensity`, Color `Tint`).
2. Tick **Exposed**.
3. Drag it into the graph and connect it to a block input.

```csharp
using UnityEngine.VFX;

[SerializeField] private VisualEffect _vfx;

_vfx.SetFloat("Intensity", 5f);              // name must match the Blackboard exactly
_vfx.SetVector4("Tint", new Vector4(1, 0, 0, 1));
_vfx.Play();                                  // sends the default "OnPlay" event
_vfx.Stop();                                  // sends "OnStop"
_vfx.SendEvent("OnPlay");
```

```csharp
// One-shot explosion: VFX has no Stop Action, so destroy it yourself
private const float VFX_LIFETIME = 2f;

var explosion = Instantiate(_explosionVfxPrefab, transform.position, Quaternion.identity);
Destroy(explosion.gameObject, VFX_LIFETIME);
```

### Gotchas
- **Nothing shows up**:
  - the particles may be outside the effect's **Bounds** (Initialize context → Bounds; set them larger or use automatic bounds);
  - the output may be sorted behind your sprites (check the Output context's sorting settings);
  - 2D Renderer support depends on the Unity version. **Test this in your project before the exam.**
- **Explosion loops forever**: the Spawn context still has *Constant Spawn Rate*. Replace it with **Single Burst**.
- Property name typo in `SetFloat` = silently does nothing.

---

## 6. Things that broke today (don't repeat them)

| Symptom | Cause | Fix |
|---|---|---|
| Collision matrix ignored | Edited **Physics** (3D) instead of **Physics 2D** | Project Settings → **Physics 2D** → Layer Collision Matrix |
| Kinematic player doesn't detect kinematic bullets | Kinematic–kinematic contacts are off by default | Rigidbody2D → **Use Full Kinematic Contacts** |
| Effector / impulse does nothing | Target is Kinematic | Make it **Dynamic**, Gravity Scale 0, Linear Damping ~2 |
| `StopCoroutine(Shoot())` doesn't stop it | Creates a *new* coroutine | Store `Coroutine c = StartCoroutine(...)`, then `StopCoroutine(c)` |
| `Destroy(component, t)` leaves objects behind | Destroys only the component | `Destroy(component.gameObject, t)` |
| Editor freezes on Game Over | `LoadScene` from inside `OnTriggerEnter2D` | Load the scene one frame later in a coroutine (`yield return null;`) |
| Can't `Invoke` another class's event | Only the declaring class can invoke | Put the event in the class where the thing happens (`PlayerShip.OnPlayerDied`) |
| Prefab rotation ignored on spawn | `Instantiate(..., Quaternion.identity)` overrides it | Pass `prefab.transform.rotation` |
| Pooled object reused with wrong colour | `OnSpawn` ran before the colour was set | Set colour/tag in an `Initialize` called after `Spawn` |
