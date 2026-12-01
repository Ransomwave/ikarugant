# Game Math for Programmers Who Don't Like Math

A practical companion to *DAMVI-C042 Matemàtiques per Videojocs*. Same 12 sections, same order, but:

- every formula is explained in plain words first,
- every symbol is decoded,
- every idea comes with Unity C# you can paste,
- and it tells you when **Unity already does it for you** (most of the time).

> **The big secret:** you almost never write the formulas yourself. Unity has a function for nearly everything below. What you need is to know **which tool exists** and **what number to feed it**.

---

## 0. Symbol decoder

The "squiggly lines and funny zeros", translated into code.

### Greek letters (they're just variable names)

| Symbol | Name | Usually means | In code |
|---|---|---|---|
| **θ** | theta (the "zero with a line") | an **angle** | `angle` |
| **φ** | phi | a **phase**, i.e. an offset so things don't move in sync | `phaseOffset` |
| **ω** | omega | **angular speed** (how fast something spins/oscillates) | `angularSpeed` |
| **π** | pi | 3.14159…, half a turn in radians | `Mathf.PI` |
| **ε** | epsilon | a **tiny number**, used as "close enough" | `0.00001f` or `Mathf.Epsilon` |
| **Σ** | sigma | **sum** of a list → a `foreach` with `+=` | see below |
| **Δ** | delta | **change** in something (`Δt` = time that passed) | `Time.deltaTime` |

### Operators and brackets

| Symbol | Read as | In code |
|---|---|---|
| `a · b` | a times b (between numbers) | `a * b` |
| `a · b` | **dot product** (between two **vectors**) | `Vector2.Dot(a, b)` |
| `a × b` | **cross product** (between two vectors) | `Vector3.Cross(a, b)` |
| `x²`, `x³` | x squared, x cubed | `x * x`, `x * x * x` |
| `bⁿ` | b to the power of n | `Mathf.Pow(b, n)` |
| `√x` | square root | `Mathf.Sqrt(x)` |
| `\|x\|` | absolute value (number) | `Mathf.Abs(x)` |
| `\|v\|` | **length** (vector) | `v.magnitude` |
| `v̂`, `n̂` (hat on top) | the vector **normalized**, length 1 | `v.normalized` |
| `⌊x⌋` | floor, round down | `Mathf.Floor(x)` / `Mathf.FloorToInt(x)` |
| `⌈x⌉` | ceiling, round up | `Mathf.Ceil(x)` / `Mathf.CeilToInt(x)` |
| `≈` | approximately | `Mathf.Approximately(a, b)` |
| `≠` | not equal | `!=` |
| `≤`, `≥` | less/greater or equal | `<=`, `>=` |
| `½` | one half | `0.5f` |
| `1e-5` | 1 × 10⁻⁵ = 0.00001 | `1e-5f` (valid C#) |
| `ln(x)` | natural logarithm | `Mathf.Log(x)` |
| `log_b(x)` | logarithm in base b | `Mathf.Log(x, b)` |
| `x₀`, `v0`, `p0` | the **starting** value of x, v, p | `startPosition` |
| `xᵢ` | the i-th item of a list | `items[i]` |

### Ranges and sets

| Notation | Means | In code |
|---|---|---|
| `[0, 1]` | 0 to 1, **both included** | `value >= 0 && value <= 1` |
| `[0, total)` | 0 included, total **excluded** | `Random.Range(0f, total)`-ish |
| `(−π, π]` | −π excluded, π included | |
| `t ∈ [0, 1]` | "t **is in** the range 0 to 1" | `Mathf.Clamp01(t)` guarantees it |

### Functions

| Notation | Means | In code |
|---|---|---|
| `f(x)` | a function `f` that takes `x` | `float F(float x) { ... }` |
| `f⁻¹` | the **inverse** of f: undoes it | |
| `(f ∘ g)(x)` | "f after g" = `f(g(x))` | `F(G(x))` |

### Σ (sum) is a loop

```
E = Σ pᵢ · vᵢ        ← "add up p times v for every item i"
```

```csharp
var expected = 0f;
foreach (var outcome in outcomes) {
    expected += outcome.probability * outcome.value;
}
```

---

## 1. Numbers, proportions and percentages

### Ratio

`a / b` = how many times `b` fits in `a`.

```csharp
var aspectRatio = (float)Screen.width / Screen.height; // 1920/1080 ≈ 1.78 (16:9)
```

### Rule of three

"If `a` is worth `b`, how much is `c` worth?" → `c * b / a`.

```csharp
const float PIXELS_PER_UNIT = 100f;
var worldUnits = 350f / PIXELS_PER_UNIT; // 3.5 units
```

### Normalized value `[0, 1]`: the base of every bar

"How full is it?" = `current / max`. Health bars, charge meters, progress bars.

```csharp
_healthBar.fillAmount = (float)_hp / _maxHp;
```

> ⚠️ **Integer division trap:** if `_hp` and `_maxHp` are both `int`, then `3 / 5` is `0`, not `0.6`. Cast one of them to `float` first.

### Percentages

| Want | Multiply by |
|---|---|
| +20% | `1.20f` |
| −20% | `0.80f` |
| 15% of x | `x * 0.15f` |

−20% then +20% does **not** get you back: `0.8 * 1.2 = 0.96`.

### Stacking bonuses (a design decision)

```csharp
// Additive: bonuses add up, then apply once → predictable, linear growth
var damage = baseDamage * (1f + 0.2f + 0.3f);  // ×1.5

// Multiplicative: each bonus multiplies the previous → grows faster (exponential)
var damage = baseDamage * 1.2f * 1.3f;         // ×1.56
```

### Useful Mathf tools

| Code | Does | Typical use |
|---|---|---|
| `Mathf.Abs(x)` | removes the minus sign | "how far from 0" |
| `Mathf.Sign(x)` | −1 if negative, otherwise 1 (including 0) | which direction |
| `Mathf.Clamp(x, min, max)` | keeps x inside the range | HP, speed, zoom |
| `Mathf.Clamp01(x)` | same, for 0..1 | percentages, `t` values |
| `Mathf.Min(a, b)` / `Mathf.Max(a, b)` | smaller / bigger | caps and floors |
| `Mathf.Floor` / `Ceil` / `Round` | round down / up / nearest | grids, pixel snapping |
| `Mathf.FloorToInt` etc. | same, returns `int` | array indices |
| `a % b` | **remainder** of a ÷ b | wrapping around |

```csharp
// Wrap around a menu or animation frames: 0, 1, 2, 0, 1, 2…
_selectedIndex = (_selectedIndex + 1) % _menuItems.Length;

// Going backwards: % can be negative in C#, this version never is
_selectedIndex = ((_selectedIndex - 1) % count + count) % count;
```

### Float precision

Floats aren't exact: `0.1f + 0.2f` is not exactly `0.3f`. **Never compare floats with `==`.**

```csharp
if (Mathf.Approximately(a, b)) { ... }          // Unity's built-in
if (Mathf.Abs(a - b) < 0.0001f) { ... }         // the ε version from the notes
```

Very far from (0, 0, 0) (like 100 000 units away), precision gets worse and objects jitter. That's why huge open worlds move the world back to the origin ("floating origin"). Not a concern for small 2D games.

---

## 2. Functions: shaping curves

A function is just **input → output**. In games you use them to decide **how something grows**: XP needed per level, damage over distance, difficulty over time.

The fastest way to *use* a curve in Unity without math is an **AnimationCurve**:

```csharp
[SerializeField] private AnimationCurve _damageByDistance; // draw the shape in the Inspector

var damage = MAX_DAMAGE * _damageByDistance.Evaluate(distance / MAX_RANGE);
```

The formulas below are for when you want it in code or need to explain it.

### Linear: `f(x) = m·x + b`

Grows by the same amount every step. `m` = how much per step, `b` = starting value.

```csharp
var damage = DAMAGE_PER_LEVEL * level + BASE_DAMAGE;  // +5 every level, starts at 10
```

### Quadratic: `f(x) = a·x² + b·x + c`

Grows faster and faster (or slows down, if `a` is negative). The shape is a **parabola**, like a thrown ball. Used for jumps, projectile arcs, ease-in (`t * t`), anything that accelerates.

### Exponential: `f(x) = a · bˣ`

Each step **multiplies** instead of adds. `b > 1` = explosive growth; `0 < b < 1` = decay.

```csharp
const float BASE_XP = 100f;
const float XP_GROWTH = 1.15f; // +15% more XP needed per level

var xpNeeded = Mathf.RoundToInt(BASE_XP * Mathf.Pow(XP_GROWTH, level));
```

### Logarithmic: `f(x) = log_b(x)`

The **inverse** of exponential: grows fast at first, then slower and slower. Used for diminishing returns, and for turning XP back into a level:

```csharp
var level = Mathf.FloorToInt(Mathf.Log(totalXp / BASE_XP, XP_GROWTH));
```

Human hearing is logarithmic, so a volume slider should be too:

```csharp
// slider goes 0.0001 → 1; mixer wants decibels
_audioMixer.SetFloat("MasterVolume", Mathf.Log10(sliderValue) * 20f);
```

### Sine wave: `f(t) = A · sin(ω·t + φ) + D`

A smooth up-and-down forever.

| Letter | Means | In code |
|---|---|---|
| `A` | amplitude: how far up/down | `BOB_HEIGHT` |
| `ω` | speed of the wave (`2π × cycles per second`) | `BOB_SPEED * 2 * Mathf.PI` |
| `φ` | phase: offset so objects don't move in sync | `_phaseOffset` |
| `D` | the centre value | `_startPosition` |

```csharp
private const float BOB_HEIGHT = 0.25f;
private const float BOBS_PER_SECOND = 0.5f;

private Vector3 _startPosition;
private float _phaseOffset;

private void Start() {
    _startPosition = transform.position;
    _phaseOffset = Random.Range(0f, 2f * Mathf.PI); // every pickup bobs differently
}

private void Update() {
    var wave = Mathf.Sin(Time.time * BOBS_PER_SECOND * 2f * Mathf.PI + _phaseOffset);
    transform.position = _startPosition + Vector3.up * (wave * BOB_HEIGHT);
}
```

Uses: floating pickups, blinking, camera head-bob, **zig-zag bullets** (add a sine to the sideways position).

### Division of functions: `x / (x + k)`

Approaches 1 but **never reaches it**. The classic armour formula:

```csharp
const float ARMOR_CONSTANT = 100f;
var damageReduction = armor / (armor + ARMOR_CONSTANT); // 100 armor = 50%, 300 = 75%, never 100%
var damageTaken = rawDamage * (1f - damageReduction);
```

Falloff over distance (light, sound): `1 / (1 + d²)`. The `1 +` avoids dividing by zero when `d = 0`.

### Composition and piecewise functions

- **Composition** `f(g(x))`: run one function, feed the result into the next. Easing (section 7) is exactly this.
- **Piecewise**: different rules for different ranges. That's just an `if`:

```csharp
float DamageAtDistance(float distance) {
    if (distance <= 5f) return MAX_DAMAGE;
    if (distance >= 20f) return 0f;
    return MAX_DAMAGE * (1f - Mathf.InverseLerp(5f, 20f, distance)); // fades from 5 m to 20 m
}
```

---

## 3. Geometry

### Points and axes

A point is a position `(x, y)`. In **Unity, +Y is up**. In **screen space** (mouse position, UI), **(0, 0) is the bottom-left** in Unity, but top-left in many other frameworks.

### Degrees vs radians

Two units for the same angle, like metres vs feet.

| | Full turn | Half turn |
|---|---|---|
| Degrees | 360 | 180 |
| Radians | 2π ≈ 6.28 | π ≈ 3.14 |

**Rule:** `Mathf.Sin`, `Cos`, `Atan2` use **radians**. Unity's Inspector, `Quaternion.Euler`, `transform.eulerAngles` and `Vector2.Angle` use **degrees**.

```csharp
var radians = degrees * Mathf.Deg2Rad;
var degrees = radians * Mathf.Rad2Deg;
```

Positive angle = **counter-clockwise** (anti-clockwise).

### Sine and cosine: angle → direction

Picture a circle of radius 1. The point at angle θ is `(cos θ, sin θ)`. **cos = X, sin = Y.**

```csharp
Vector2 DirectionFromAngle(float degrees) {
    var radians = degrees * Mathf.Deg2Rad;
    return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
}
```

### Atan2: direction → angle

The reverse. **Always use `Atan2(y, x)`**, never `Atan(y / x)` (that one breaks when `x = 0` and can't tell left from right).

```csharp
// Rotate a sprite to face the mouse (sprite drawn facing up)
var mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
var toMouse = (Vector2)(mouseWorld - transform.position);
var angle = Mathf.Atan2(toMouse.y, toMouse.x) * Mathf.Rad2Deg;
transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f); // −90 because the sprite faces up, not right
```

> **Shortcut:** `transform.up = toMouse;` does the same in one line for a sprite that faces up.

### Pythagoras: `h² = x² + y²`

The distance formula. You'll never type it: `Vector2.Distance(a, b)` and `.magnitude` do it for you.

### Circle: "is P inside?"

Inside if the distance to the centre is `≤ radius`.

```csharp
var isInside = Vector2.Distance(point, center) <= radius;

// Point on the circle at an angle (spawn enemies in a ring around the player)
var spawnPosition = center + DirectionFromAngle(angle) * radius;
```

### Boxes

- **AABB** (axis-aligned box, not rotated): cheap overlap checks. Unity: `Bounds`, `Rect`, `BoxCollider2D` without rotation.
- **OBB** (rotated box): expensive. Let the physics engine handle it.

```csharp
var overlap = rectA.Overlaps(rectB);
var inside = bounds.Contains(point);
```

### Convex vs concave

- **Convex**: no "dents" (circle, square, triangle). Physics loves these.
- **Concave**: has dents (a star, an L shape). Physics engines split them into convex pieces (`PolygonCollider2D` does it for you).

---

## 4. Vectors

### What a vector is

An **arrow**: a direction + a length. It has **no position**. "3 right, 2 up" is the same arrow wherever you draw it.

Unity uses the same type (`Vector2` / `Vector3`) for both **positions** and **arrows**. The difference is in your head:

| Operation | Gives | Example |
|---|---|---|
| `positionB - positionA` | **arrow from A to B** | `target.position - transform.position` |
| `position + arrow` | **new position** | `transform.position + velocity * dt` |
| `arrow + arrow` | **combined arrow** | `gravity + wind + jumpForce` |
| `(A + B) / 2` | **midpoint** | camera between two players |

### Multiply by a number

Changes the length. A negative number flips it.

```csharp
var fleeDirection = -(player.position - transform.position); // the opposite way
```

> Flip the **arrow** (`target - me`), never a position. `-transform.position` is meaningless.

### Length (magnitude)

`|v| = √(x² + y²)` is Pythagoras.

```csharp
var length = velocity.magnitude;
var distance = Vector2.Distance(a, b);           // same as (b - a).magnitude
```

**`sqrMagnitude`** skips the square root, so it's cheaper. Use it for **comparisons only**, and square the other side too:

```csharp
const float DETECTION_RANGE = 5f;

if ((player.position - transform.position).sqrMagnitude < DETECTION_RANGE * DETECTION_RANGE) {
    // player in range
}
```

Don't use it when you need the real distance (displaying it, falloff, normalizing).

### Normalize: keep the direction, length 1

```csharp
var direction = (target - transform.position).normalized;
_rigidbody.linearVelocity = direction * SPEED;      // direction × speed = velocity
```

If the vector is `(0, 0)`, normalizing gives `(0, 0)` in Unity (no crash, but no direction either).

**Classic bug: diagonal movement is faster.** `(1, 1)` has length 1.41, so you move 41% faster diagonally. Fix:

```csharp
var input = Vector2.ClampMagnitude(_moveInput, 1f);
```

The Input System's 2D Vector composite does this already when its mode is **Digital Normalized** (the default).

### Perpendicular (2D): rotate 90°

```csharp
var left = Vector2.Perpendicular(forward);   // (−y, x), counter-clockwise
var right = -Vector2.Perpendicular(forward); // (y, −x), clockwise
```

### Normal and tangent

- **Normal**: arrow sticking **straight out** of a surface (length 1). Tells you which way a wall faces.
- **Tangent**: arrow running **along** the surface (perpendicular to the normal). Which way to slide/walk.

```csharp
private void OnCollisionEnter2D(Collision2D collision) {
    var normal = collision.GetContact(0).normal;

    var isGround = normal.y > 0.7f;                  // surface faces mostly up
    var alongSurface = new Vector2(normal.y, -normal.x); // tangent
}
```

### Dot product: "how much do two directions agree?"

With two **normalized** vectors, `Vector2.Dot(a, b)` gives:

| Result | Meaning |
|---|---|
| 1 | same direction |
| > 0 | roughly the same way (less than 90° apart): **in front** |
| 0 | perpendicular |
| < 0 | roughly opposite (more than 90°): **behind** |
| −1 | exactly opposite |

```csharp
var toPlayer = (player.position - transform.position).normalized;

// Is the player in front of me?
var isInFront = Vector2.Dot(transform.up, toPlayer) > 0f;

// Field of view cone (90° total = 45° each side)
const float FOV_DEGREES = 90f;
var canSee = Vector2.Dot(transform.up, toPlayer) > Mathf.Cos(FOV_DEGREES * 0.5f * Mathf.Deg2Rad);

// Same thing without dot, easier to read:
var canSeeToo = Vector2.Angle(transform.up, toPlayer) < FOV_DEGREES * 0.5f;

// Backstab: victim and attacker face the same way
var isBackstab = Vector2.Dot(victim.up, attacker.up) > 0.7f;
```

Other uses: how steep a slope is (`Dot(normal, Vector2.up)`), how much of your speed goes toward a target, lighting.

### Cross product: "left or right?"

In **3D**, `Vector3.Cross(a, b)` gives an arrow perpendicular to both. In **2D**, you only need its sign:

```csharp
/// <summary>Positive = b is to the LEFT of a (counter-clockwise). Negative = to the RIGHT.</summary>
static float Cross2D(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

// Turret: turn the short way toward the target
var turnDirection = Mathf.Sign(Cross2D(transform.up, toTarget)); // +1 = turn left, −1 = turn right
transform.Rotate(0f, 0f, turnDirection * TURN_SPEED * Time.deltaTime);
```

> **Shortcut:** `Vector2.SignedAngle(transform.up, toTarget)` gives the signed angle in degrees. Its sign is the same answer.

Other uses: which side of a line the player is on, triangle area (`Mathf.Abs(Cross2D(B - A, C - A)) / 2`).

---

## 5. Polar coordinates and rotations

### Polar = distance + angle

Instead of "3 right, 4 up", say "5 away, at 53°". Anything **circular** is easier this way.

| From → to | Code |
|---|---|
| angle + distance → position | `center + DirectionFromAngle(angle) * distance` |
| position → angle + distance | `Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg`, `v.magnitude` |

### Bullet patterns

In Unity 2D, a bullet that moves along `transform.up` only needs a **rotation**:

```csharp
// Ring of bullets (bullet hell)
for (var i = 0; i < bulletCount; i++) {
    var angle = i * 360f / bulletCount;
    PoolManager.Spawn(_projectilePrefab, transform.position, Quaternion.Euler(0f, 0f, angle));
}

// Random spread of ±15° around the muzzle direction (the "Angle 30" from the exam)
var spreadAngle = Random.Range(-SPREAD_DEGREES / 2f, SPREAD_DEGREES / 2f);
var rotation = muzzle.rotation * Quaternion.Euler(0f, 0f, spreadAngle);

// Even fan of N bullets across SPREAD_DEGREES
for (var i = 0; i < bulletCount; i++) {
    var t = bulletCount == 1 ? 0.5f : (float)i / (bulletCount - 1); // 0 → 1
    var angle = Mathf.Lerp(-SPREAD_DEGREES / 2f, SPREAD_DEGREES / 2f, t);
    PoolManager.Spawn(_projectilePrefab, muzzle.position, muzzle.rotation * Quaternion.Euler(0f, 0f, angle));
}
```

### Orbits and spirals

```csharp
_orbitAngle += ORBIT_SPEED_DEGREES * Time.deltaTime;
transform.position = _center.position + (Vector3)DirectionFromAngle(_orbitAngle) * ORBIT_RADIUS;

// Spiral: make the radius grow with the angle
var radius = START_RADIUS + _orbitAngle * SPIRAL_GROWTH;
```

### Joystick dead zone

```csharp
if (stickInput.magnitude < 0.2f) stickInput = Vector2.zero; // ignore tiny drift
```

### Rotating a vector

The notes show a rotation matrix. **In Unity, multiply by a Quaternion instead:**

```csharp
var rotated = Quaternion.Euler(0f, 0f, 45f) * direction;            // rotate 45° counter-clockwise

// Rotate a point around a pivot: move pivot to origin, rotate, move back
var rotatedPoint = pivot + Quaternion.Euler(0f, 0f, 45f) * (point - pivot);

// Or rotate a GameObject around a point directly
transform.RotateAround(pivot, Vector3.forward, 45f);
```

In 2D, rotations just add up (`30° + 15° = 45°`), and order doesn't matter. In 3D order matters, which is why Quaternions exist.

### Interpolating angles

`Mathf.Lerp(350, 10, t)` goes the **long way** (−340°). Use the angle versions:

```csharp
var angle = Mathf.LerpAngle(current, target, t);                     // takes the short way (+20°)
var angle = Mathf.MoveTowardsAngle(current, target, SPEED * Time.deltaTime); // constant speed
var difference = Mathf.DeltaAngle(current, target);                  // shortest difference, −180..180
```

---

## 6. Projection, rejection and reflection

Split one arrow into "the part along a direction" + "the part across it".

```
velocity = projection (along the wall's normal) + rejection (along the wall)
```

### Projection: "how much of A goes in B's direction?"

```csharp
var amount = Vector2.Dot(a, b.normalized);           // a number
var projection = (Vector2)Vector3.Project(a, b);     // an arrow along b
```

### Rejection: "what's left over"

```csharp
var rejection = a - projection;

// Unity shortcut: remove the part going INTO the surface
var slideVelocity = (Vector2)Vector3.ProjectOnPlane(velocity, wallNormal);
```

**Uses:**
- **Sliding along a wall:** keep only the rejection (the part along the wall).
- **Car drifting:** projection on `transform.up` is useful speed, the rejection is the sideways skid. Reduce the rejection to add grip.

### Reflection: bouncing like a mirror

```csharp
var bounced = Vector2.Reflect(velocity, normal); // Pong, Breakout, ricochets, lasers
```

The normal **must be normalized** (contact normals from Unity already are).

**Bounce that loses energy:**

```csharp
const float RESTITUTION = 0.8f; // 0 = no bounce, 1 = perfect bounce
const float FRICTION = 0.1f;    // 0 = ice, 1 = stops sliding

var normalPart = Vector2.Dot(velocity, normal) * normal; // into the surface
var tangentPart = velocity - normalPart;                 // along the surface
var bounced = tangentPart * (1f - FRICTION) - normalPart * RESTITUTION;
```

> For physics objects, a **Physics Material 2D** (Bounciness, Friction) on the collider does this without code.

---

## 7. Interpolation and smoothing

### Lerp: "go X% of the way from A to B"

`lerp(a, b, t) = a + (b − a) · t`

| `t` | Result |
|---|---|
| 0 | a |
| 0.5 | halfway |
| 1 | b |

Works with numbers, vectors and colours:

```csharp
Mathf.Lerp(0f, 100f, 0.25f);                  // 25
Vector2.Lerp(start, end, t);
Color.Lerp(Color.white, Color.red, damageRatio);
```

### Inverse lerp: "what % of the way is this value?"

```csharp
var t = Mathf.InverseLerp(5f, 20f, distance); // 5 → 0, 12.5 → 0.5, 20 → 1 (clamped)

// Remap a value from one range to another
var volume = Mathf.Lerp(1f, 0f, Mathf.InverseLerp(MIN_DISTANCE, MAX_DISTANCE, distance));
```

### Animating something over time

```csharp
private IEnumerator MoveOverTime(Vector3 from, Vector3 to, float duration) {
    var elapsed = 0f;
    while (elapsed < duration) {
        elapsed += Time.deltaTime;
        var t = Mathf.Clamp01(elapsed / duration);
        transform.position = Vector3.Lerp(from, to, t);
        yield return null;
    }
}
```

### Following something smoothly

```csharp
// Constant speed, stops exactly on the target
transform.position = Vector3.MoveTowards(transform.position, target, SPEED * Time.deltaTime);

// Smooth camera follow that eases in (frame-rate independent)
transform.position = Vector3.Lerp(transform.position, target, 1f - Mathf.Exp(-SHARPNESS * Time.deltaTime));

// Unity's built-in smooth follow
transform.position = Vector3.SmoothDamp(transform.position, target, ref _followVelocity, SMOOTH_TIME);
```

> The common `Lerp(current, target, speed * Time.deltaTime)` works, but feels different at different frame rates. The `Exp` version fixes that.

### Easing: bend `t` before lerping

Easing = apply a curve to `t` first. Same lerp, different feel.

| Curve | Formula | Feels like | Code |
|---|---|---|---|
| Ease-in | `t²` | slow start | `t * t` |
| Ease-out | `1 − (1−t)²` | soft stop | `1f - (1f - t) * (1f - t)` |
| Smoothstep | `t²·(3 − 2t)` | soft at both ends | `Mathf.SmoothStep(0f, 1f, t)` |
| Anything | draw it | whatever you want | `_curve.Evaluate(t)` |

```csharp
var easedT = t * t;                                   // or _easeCurve.Evaluate(t)
transform.position = Vector3.Lerp(from, to, easedT);
```

Bounce/elastic curves exist (they mix sine and exponential), but an **AnimationCurve** in the Inspector is easier than typing them.

### Bézier curves: smooth paths

A curve from `P0` to `P2` that bends toward `P1` (a control point it doesn't touch). It's literally **lerps of lerps**:

```csharp
Vector2 QuadraticBezier(Vector2 start, Vector2 control, Vector2 end, float t) {
    var startToControl = Vector2.Lerp(start, control, t);
    var controlToEnd = Vector2.Lerp(control, end, t);
    return Vector2.Lerp(startToControl, controlToEnd, t);
}

Vector2 CubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t) {
    var first = QuadraticBezier(p0, p1, p2, t);
    var second = QuadraticBezier(p1, p2, p3, t);
    return Vector2.Lerp(first, second, t);
}
```

Uses: homing missiles, enemy flight paths, cards flying into your hand.

---

## 8. Transforms and coordinate spaces

### TRS = Translation, Rotation, Scale

Every `Transform` is position + rotation + scale. The notes show the 3×3 matrix that combines them. **Unity does all of this for you.** You only need to know which space you're in.

### Parent and child

A child's position is **relative to its parent**. Move the parent, the child follows.

| Code | Space |
|---|---|
| `transform.position` | **world** (the whole scene) |
| `transform.localPosition` | **local** (relative to the parent) |
| `transform.TransformPoint(localPoint)` | local → world |
| `transform.InverseTransformPoint(worldPoint)` | world → local ("where is the player from my point of view?") |
| `transform.TransformDirection(localDir)` | local direction → world direction |

```csharp
// Is the player on my left or right, from my own point of view?
var playerInMySpace = transform.InverseTransformPoint(player.position);
var isOnMyRight = playerInMySpace.x > 0f;
```

### Common spaces

| Space | Units | Get there with |
|---|---|---|
| Local | relative to the object | `localPosition` |
| World | scene units | `position` |
| Screen | pixels, (0,0) bottom-left | `Mouse.current.position.ReadValue()` |
| Viewport | 0..1 across the screen | `Camera.main.WorldToViewportPoint(...)` |

```csharp
var mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

// Spawn at the top of the screen at a random x, whatever the resolution
var topOfScreen = Camera.main.ViewportToWorldPoint(new Vector3(Random.Range(0.1f, 0.9f), 0.9f, 0f));
topOfScreen.z = 0f;

// Is this enemy off screen?
var viewport = Camera.main.WorldToViewportPoint(transform.position);
var isOffScreen = viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f;
```

---

## 9. Lines, segments and distances

### The parametric line: `P(t) = A + t·d`

"Start at A, walk `t` steps in direction d."

| `t` allowed | Shape | Game use |
|---|---|---|
| any value | infinite **line** | |
| `t ≥ 0` | **ray** (start point + direction) | raycasts, line of sight, hitscan bullets |
| `0 ≤ t ≤ 1`, `d = B − A` | **segment** A to B | lasers, walls |

In Unity, rays are raycasts:

```csharp
var hit = Physics2D.Raycast(origin, direction, MAX_DISTANCE, _obstacleMask);
if (hit.collider != null) {
    // hit.point, hit.normal, hit.distance
}

// Line of sight between two points
var blocked = Physics2D.Linecast(transform.position, player.position, _wallMask);
```

### Signed distance: which side of a line?

`n̂ · P − c` (normal dotted with point, minus an offset) gives the distance from the line. The **sign** says which side you're on. Or use `Cross2D` from section 4.

### Closest point on a segment

```csharp
Vector2 ClosestPointOnSegment(Vector2 point, Vector2 segmentStart, Vector2 segmentEnd) {
    var segment = segmentEnd - segmentStart;
    var t = Mathf.Clamp01(Vector2.Dot(point - segmentStart, segment) / segment.sqrMagnitude);
    return segmentStart + segment * t;
}
```

Use: distance from the player to a laser beam, or snapping to a rail.

> For colliders: `collider.ClosestPoint(point)` does this for any shape.

### Distance from a point to a line

```csharp
float DistanceToLine(Vector2 point, Vector2 lineA, Vector2 lineB) {
    return Mathf.Abs(Cross2D(lineB - lineA, point - lineA)) / (lineB - lineA).magnitude;
}
```

### Do two segments cross?

```csharp
bool SegmentsIntersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d, out Vector2 intersection) {
    var ab = b - a;
    var cd = d - c;
    intersection = default;

    var denominator = Cross2D(ab, cd);
    if (Mathf.Abs(denominator) < 1e-6f) return false; // parallel

    var tAlongAB = Cross2D(c - a, cd) / denominator;
    var tAlongCD = Cross2D(c - a, ab) / denominator;
    if (tAlongAB < 0f || tAlongAB > 1f || tAlongCD < 0f || tAlongCD > 1f) return false;

    intersection = a + ab * tAlongAB;
    return true;
}
```

---

## 10. Kinematics and basic physics

### The three words

| Word | Means | Unity |
|---|---|---|
| **Position** | where | `transform.position` |
| **Velocity** | how position changes per second | `_rigidbody.linearVelocity` |
| **Acceleration** | how velocity changes per second | forces / gravity |

**Newton:** `F = m·a`. Same force, heavier object = less acceleration. That's what `Rigidbody2D.mass` does with `AddForce`.

### Moving things by hand (Euler integration)

Update velocity first, then position:

```csharp
_velocity += _acceleration * Time.deltaTime;
transform.position += (Vector3)(_velocity * Time.deltaTime);
```

### Frame-rate independence

**Anything that changes over time gets multiplied by `Time.deltaTime`.** Without it, the game runs faster on faster PCs.

```csharp
transform.position += direction * SPEED;                    // ❌ speed per frame
transform.position += direction * SPEED * Time.deltaTime;   // ✅ speed per second
```

- `Update` runs once per frame (variable timing): input, visuals.
- `FixedUpdate` runs at a fixed rate (default 50/s): physics. Inside it, `Time.deltaTime` automatically returns the fixed step.
- With a Rigidbody2D, setting `linearVelocity` or using `AddForce` already handles time. **Don't multiply those by deltaTime.**

### Constant acceleration: `p(t) = p0 + v0·t + ½·a·t²`

"Where will it be after `t` seconds?" Start position + start speed × time + half the acceleration × time². Useful to **predict** where a falling thing lands (aiming, trajectory previews):

```csharp
Vector2 PredictPosition(Vector2 startPosition, Vector2 startVelocity, Vector2 acceleration, float time) {
    return startPosition + startVelocity * time + 0.5f * acceleration * time * time;
}
```

### Projectiles

For something launched at speed `v0` and angle θ, with gravity `g`:

| Question | Formula | In words |
|---|---|---|
| Time to the top | `v0y / g` | upward speed ÷ gravity |
| Max height | `v0y² / (2g)` | |
| Distance on flat ground | `v0² · sin(2θ) / g` | furthest at 45° |

`v0y` = the vertical part of the launch speed = `v0 * Mathf.Sin(angle)`.

### Designing a jump (the useful one)

Don't tweak forces until it feels right. Pick **how high** (`h`) and **how long to reach the top** (`tₐ`), and compute the rest:

```csharp
[SerializeField] private float _jumpHeight = 3f;      // h
[SerializeField] private float _timeToApex = 0.4f;    // tₐ

private void Awake() {
    var gravity = 2f * _jumpHeight / (_timeToApex * _timeToApex);
    _jumpVelocity = 2f * _jumpHeight / _timeToApex;
    _rigidbody.gravityScale = gravity / Mathf.Abs(Physics2D.gravity.y);
}

private void Jump() {
    _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpVelocity);
}
```

**Jump polish:**

```csharp
// Heavier when falling: feels snappier
_rigidbody.gravityScale = _rigidbody.linearVelocity.y < 0f ? _baseGravityScale * FALL_MULTIPLIER : _baseGravityScale;

// Variable height: release the button early = cut the jump
private void OnJumpReleased(InputAction.CallbackContext context) {
    if (_rigidbody.linearVelocity.y > 0f) {
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _rigidbody.linearVelocity.y * 0.5f);
    }
}

// Coyote time: can still jump shortly after walking off a ledge
// Jump buffer: pressing jump just before landing still counts
private const float COYOTE_TIME = 0.1f;
private const float JUMP_BUFFER_TIME = 0.1f;
private float _timeSinceGrounded;
private float _timeSinceJumpPressed = float.MaxValue;

private void Update() {
    _timeSinceGrounded = _isGrounded ? 0f : _timeSinceGrounded + Time.deltaTime;
    _timeSinceJumpPressed += Time.deltaTime;

    if (_timeSinceJumpPressed <= JUMP_BUFFER_TIME && _timeSinceGrounded <= COYOTE_TIME) {
        Jump();
        _timeSinceJumpPressed = float.MaxValue;
        _timeSinceGrounded = float.MaxValue;
    }
}

private void OnJumpPressed(InputAction.CallbackContext context) {
    _timeSinceJumpPressed = 0f;
}
```

---

## 11. Probability

### Basics

A probability is a number from **0** (never) to **1** (always). 15% = `0.15f`.

```csharp
var isCritical = Random.value < CRIT_CHANCE; // Random.value is 0..1
```

> ⚠️ `Random.Range(0, 10)` with **ints** returns 0 to **9** (the max is excluded). With **floats**, `Random.Range(0f, 10f)` can return 10.

| Question | Formula | Example |
|---|---|---|
| Both A **and** B happen (independent) | `pA * pB` | two crits in a row at 20%: `0.2 * 0.2 = 4%` |
| It does **not** happen | `1 - p` | |
| At least once in `n` tries | `1 - (1 - p)ⁿ` | a 1% drop in 100 kills: only 63%, not 100% |

```csharp
var chanceAtLeastOnce = 1f - Mathf.Pow(1f - dropChance, attempts);
```

**Gambler's fallacy:** failing 10 times doesn't make the 11th more likely. Each roll is independent. Players *feel* otherwise, which is why pity systems exist.

### Weighted loot tables

Each item gets a **weight**. Chance = its weight ÷ the total. Adding an item doesn't force you to rebalance the rest to sum to 100.

```csharp
[System.Serializable]
public struct LootEntry {
    public GameObject item;
    public float weight;
}

[SerializeField] private LootEntry[] _lootTable; // Common 70, Rare 25, Legendary 5

GameObject RollLoot() {
    var totalWeight = 0f;
    foreach (var entry in _lootTable) totalWeight += entry.weight;

    var roll = Random.Range(0f, totalWeight);
    var runningTotal = 0f;
    foreach (var entry in _lootTable) {
        runningTotal += entry.weight;
        if (roll < runningTotal) return entry.item;
    }
    return _lootTable[^1].item; // float rounding safety net
}
```

**Nested tables:** roll the rarity first, then roll an item inside that rarity.

### Expected value: "what do I get on average?"

`E = Σ pᵢ · vᵢ`: for each outcome, chance × value, all added up.

A chest costs 100 coins:

| Outcome | Chance | Value | Chance × value |
|---|---|---|---|
| Nothing | 0.5 | 0 | 0 |
| Small | 0.4 | 150 | 60 |
| Big | 0.1 | 500 | 50 |
| **Total** | | | **110** |

On average you get 110 for 100 coins, so opening chests is profitable in the long run.

**Balancing uses:**

```csharp
// Average damage with crits: 25% chance of ×2 → ×1.25 on average
var averageDamage = damage * (1f + critChance * (critMultiplier - 1f));

// Average tries to get something: a 2% drop takes 50 tries on average
var averageTries = 1f / dropChance;
```

**Same average ≠ same experience.** "Always 10 gold" and "1% chance of 1000 gold" both average 10. The second one is much swingier (higher variance) and far more frustrating.

### Pity systems: protect against long bad-luck streaks

| Type | How it works |
|---|---|
| Linear increase | +X% chance per failure, resets on success |
| Hard pity | guaranteed on try N (gacha: 90) |
| Soft pity | chance jumps up after N failures |
| PRD (Dota/Warcraft III crits) | chance = `C × tries since last success`, with `C` chosen so the average stays the same (25% nominal → `C ≈ 0.085`) |

```csharp
private int _failedRolls;

bool RollWithPity(float baseChance, float increasePerFail, int guaranteedOnRoll) {
    var chance = Mathf.Min(1f, baseChance + increasePerFail * _failedRolls);
    var success = _failedRolls + 1 >= guaranteedOnRoll || Random.value < chance;
    _failedRolls = success ? 0 : _failedRolls + 1;
    return success;
}
```

Pity **raises the real average chance**. If the advertised rate must be exact, lower the base chance to compensate.

### Shuffle bag: guaranteed fair distribution

Put exactly the results you want in a bag (e.g. 3 misses + 1 hit), shuffle, draw one at a time, refill when empty. Modern Tetris does this with its 7 pieces.

```csharp
private readonly List<bool> _bag = new();

bool DrawFromBag() {
    if (_bag.Count == 0) RefillBag();
    var result = _bag[^1];
    _bag.RemoveAt(_bag.Count - 1);
    return result;
}

void RefillBag() {
    _bag.AddRange(new[] { true, false, false, false });
    // Fisher–Yates shuffle
    for (var i = _bag.Count - 1; i > 0; i--) {
        var swapIndex = Random.Range(0, i + 1);
        (_bag[i], _bag[swapIndex]) = (_bag[swapIndex], _bag[i]);
    }
}
```

---

## 12. Grids and tiles

### World position ↔ cell

With square cells of size `cellSize` and the grid starting at `gridOrigin`:

```csharp
Vector2Int WorldToCell(Vector2 worldPosition) {
    var local = (worldPosition - _gridOrigin) / _cellSize;
    return new Vector2Int(Mathf.FloorToInt(local.x), Mathf.FloorToInt(local.y));
}

Vector2 CellToWorldCenter(Vector2Int cell) {
    return _gridOrigin + ((Vector2)cell + Vector2.one * 0.5f) * _cellSize;
}

// Snap to the grid
var snapped = new Vector2(Mathf.Round(position.x / _cellSize), Mathf.Round(position.y / _cellSize)) * _cellSize;
```

> ⚠️ **Use `FloorToInt`, not `(int)`.** `(int)(-0.5f)` is `0` (it chops toward zero), but the cell should be `-1`. With `(int)` you get a doubled row/column at 0.

> **With a Tilemap, Unity does this for you:**
> ```csharp
> var cell = _tilemap.WorldToCell(worldPosition);
> var center = _tilemap.GetCellCenterWorld(cell);
> var tile = _tilemap.GetTile(cell);
> ```

### Storing a 2D grid in a 1D array

```csharp
var index = y * width + x;      // cell → index
var x = index % width;          // index → cell
var y = index / width;          // integer division
```

### Neighbours

```csharp
static readonly Vector2Int[] FOUR_NEIGHBOURS = {
    Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
};

static readonly Vector2Int[] EIGHT_NEIGHBOURS = {
    Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right,
    new(1, 1), new(1, -1), new(-1, 1), new(-1, -1)
};

foreach (var offset in FOUR_NEIGHBOURS) {
    var neighbour = cell + offset;
}
```

### Grid distances

`dx` and `dy` = how many cells apart horizontally and vertically.

| Name | Code | Matches movement… | Range shape |
|---|---|---|---|
| Manhattan | `Mathf.Abs(dx) + Mathf.Abs(dy)` | 4 directions (rook-ish) | diamond |
| Chebyshev | `Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy))` | 8 directions, diagonal costs 1 (king) | square |
| Euclidean | `Mathf.Sqrt(dx * dx + dy * dy)` | straight line | circle |
| Octile | `max + (√2 − 1) · min` | 8 directions, diagonal costs 1.41 | octagon |

For **A\* pathfinding**, pick the one that matches how your units actually move.

### Isometric and hexagonal grids

The notes give the conversion formulas. **In Unity, you don't need them**: set the **Grid** component's **Cell Layout** to **Isometric** or **Hexagon**, and `WorldToCell` / `GetCellCenterWorld` handle the conversion.

Things worth knowing anyway:

- **Isometric draw order:** things with a bigger `x + y` cell sum are closer to the camera and must draw on top. Set the Tilemap Renderer's **Mode** to *Individual* and the project's **Transparency Sort Axis** to `(0, 1, 0)`.
- **Hex grids:** all 6 neighbours are the same distance away (no diagonal ambiguity), which is why strategy games love them.
- **Hex distance** (axial coordinates `q, r`): `(|dq| + |dr| + |dq + dr|) / 2`.
- For anything deeper, the classic reference is **Red Blob Games: Hexagonal Grids**.

---

## Cheat table: "I want to…" → Unity

| I want to… | Use |
|---|---|
| Direction from A to B | `(b - a).normalized` |
| Distance | `Vector2.Distance(a, b)` |
| Is it in range? (fast) | `(b - a).sqrMagnitude < range * range` |
| Angle of a direction | `Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg` |
| Direction from an angle | `new Vector2(Mathf.Cos(rad), Mathf.Sin(rad))` |
| Point something at a target (2D, faces up) | `transform.up = target - transform.position` |
| Rotate a vector | `Quaternion.Euler(0, 0, degrees) * v` |
| Angle between two directions | `Vector2.Angle(a, b)` / `Vector2.SignedAngle(a, b)` |
| In front / behind? | `Vector2.Dot(forward, toTarget) > 0` |
| Left / right? | `Vector2.SignedAngle(forward, toTarget) > 0` = left |
| Bounce | `Vector2.Reflect(velocity, normal)` |
| Slide along a wall | `Vector3.ProjectOnPlane(velocity, normal)` |
| Blend between values | `Mathf.Lerp` / `Vector2.Lerp` / `Color.Lerp` |
| Value → 0..1 within a range | `Mathf.InverseLerp(min, max, value)` |
| Move at constant speed | `Vector2.MoveTowards` |
| Smooth follow | `Vector3.SmoothDamp` |
| Custom curve | `AnimationCurve.Evaluate(t)` |
| Angle that wraps (350° → 10°) | `Mathf.LerpAngle` / `Mathf.DeltaAngle` |
| Keep in range | `Mathf.Clamp` / `Mathf.Clamp01` |
| Wrap an index | `(i % count + count) % count` |
| Compare floats | `Mathf.Approximately(a, b)` |
| Random chance | `Random.value < chance` |
| Mouse in world | `Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue())` |
| World ↔ grid cell | `Mathf.FloorToInt` / `Tilemap.WorldToCell` |
