# Sketchpad Reimplementation Specification (Avalonia UI + SkiaSharp, C#, .NET)

This document specifies a faithful, professional grade reimplementation of
Sketchpad as described in Sketchpad_A_Man-Machine_Graphical_Communication_System_Jan63.pdf.
It includes detailed system requirements, data model, algorithms, and a staged
implementation plan. The goal is functional and behavioral fidelity rather than
historical hardware emulation.

## 1. Scope and Fidelity

### 1.1 Primary goals
- Reproduce all user visible behaviors described in the paper, including drawing,
  constraints, instances, copy/merge semantics, and interactive editing.
- Recreate the internal conceptual architecture (ring structure, generic blocks,
  constraints as error functions, one-pass maze solving, relaxation fallback).
- Preserve the original interaction model (light pen, push buttons, toggle
  registers, and knobs), mapped onto modern input devices and UI controls.
- Provide cross-platform desktop implementation using Avalonia UI and SkiaSharp.

### 1.2 Non-goals
- Do not emulate TX-2 instruction set or hardware timing.
- Do not attempt to reproduce CRT phosphor effects; provide equivalent visual
  modes (interlace, twinkle) as per the described behavior.
- Do not add new geometry primitives beyond lines, circle arcs, text, digits,
  instances, and constraints described in the paper.

### 1.3 Fidelity requirements
- Every constraint type described in Appendix A must be implemented with the
  same semantics and auto-generation rules.
- The copy, merge, delete, and instance behaviors must preserve topology as
  described in Chapters VI and VII.
- The system must maintain distinct page and scope coordinate systems with
  magnification and centering behavior per Chapter V.
- The display system must maintain a spot-based "display file" (even if rendered
  via Skia), including tagging spots with owning object for demonstrative input.

## 2. System Architecture

### 2.1 Subsystems
- UI Layer (Avalonia)
  - Canvas view (Skia-backed) for drawing, selection, and overlays.
  - Control panel for push buttons, toggles, and knob equivalents.
- Input Layer
  - Light pen analog (mouse or stylus) with pseudo pen location.
  - Knob analogs (mouse wheel + modifier keys or on-screen rotary controls).
- Core Model
  - Ring structure storage for all entities (topology and relationships).
  - Generic structure blocks for type dispatch.
- Constraint Engine
  - Error-function definitions for constraint types.
  - Linearization, SOLVE (least mean squares), relaxation, and one-pass solver.
- Display Pipeline
  - Display file generation with tagged spots.
  - Twinkle and interlace modes.
- Persistence and Library
  - Library storage for pictures (definition and object drawings).
  - Import/export and plotter-style outputs.

## 3. Terminology

- Page coordinates: Internal, high precision drawing space. Dimensionless,
  interpreted such that 1 unit corresponds to 0.001 inch for full size plotting.
- Scope coordinates: Display coordinate system, 10-bit per axis in the TX-2
  model. Represented as a square view window over page coordinates.
- N-component element: Fixed layout block of fields representing an entity.
- Ring structure: Circular doubly-linked list linking related references.
- Hen/Chicken: The hen is the ring head in the depended-upon block; chickens are
  references in dependent blocks.
- Generic block: Type descriptor block holding callbacks and metadata.
- Instance: A reference to a picture (master) with its own position/size/rotation.
- Attacher: Designated part of a definition used for connecting instances or
  copies to other drawings.
- Demonstrative input: Selecting objects by pointing at them (light pen logic).

## 4. Coordinate Systems and Transformations

### 4.1 Page coordinates
- 36-bit fixed-point signed fractions in the original system. In reimplementation:
  use double precision but clamp to a representable range equivalent to 36 bits.
- The page is treated as a large, dimensionless square; scale is applied only at
  output time.
- Maximum displayed portion of the page is limited to 1/256 of the page width,
  preserving 29-30 bits of effective precision and preventing overflow.

### 4.2 Scope coordinates
- Scope is a square window over the page.
- Stored as:
  - SCSZ: half-size of the scope square (page units).
  - SCCTR: page coordinates of the scope center.
- The transformation from page to scope:
  - scope = (page - SCCTR) / SCSZ

### 4.3 Knob behavior
- Knobs adjust SCCTR and SCSZ.
- Translation knobs operate as "moving the drawing beneath the window":
  turning right moves picture right/up.
- Scale knob produces exponential change in SCSZ (smooth at all magnifications).

## 5. Display Generation

### 5.1 Display file
- Maintain an ordered list of display spots. Each spot has:
  - Scope coordinates (x,y).
  - Owner tag: ID of the n-component element that generated the spot.
- Tagging enables demonstrative input by mapping pen hits to objects.
- Default capacity mirrors the original display file (about 32,000 spots), with
  dynamic growth allowed in the modern implementation.
- Moving objects are rendered at the end of the display file and flagged so the
  demonstrative input ignores them.

### 5.2 Interlace and twinkle
- Interlace: display every Nth spot in successive frames to reduce flicker.
- Twinkle: scramble display order by swapping each entry with a random entry
  until each entry has been exchanged at least once.
- Both modes are toggled by UI switches, matching the original behavior.

### 5.3 Edge detection
- Lines and arcs are clipped to the scope window; only visible portions are
  generated.
- Avoid per-spot transform and clipping by computing visible segment endpoints.

### 5.4 Line generation
Use incremental difference equations (5-1):
```
x_i = x_(i-1) + dx
y_i = y_(i-1) + dy
```
dx, dy are per-step increments in scope coordinates.

### 5.5 Circle generation
Use the stable incremental method described in Chapter V. Two acceptable
implementations (both supported):
```
// Equation set (5-5), using updated x to compute y:
x_i = x_(i-1) + (y_(i-1) - y_c) / R
y_i = y_(i-1) - (x_i - x_c) / R
```
or the symmetric closure-preserving variant described by (5-2) with tuned
coefficients. Implementation should ensure closure and avoid spiral divergence.

### 5.6 Text and digits
- Text is drawn using line/circle segments from a fixed vector font.
- Maximum text length: 36 characters.
- Digits display a scalar value (up to 5 digits + sign, leading zeros suppressed).
- Size of text and digits is half the character height; positioning is at the
  center of the first character.

## 6. Light Pen and Demonstrative Input

### 6.1 Input mapping
- Mouse or stylus acts as the light pen.
- A tracking cross is drawn at the raw input location.
- A bright dot indicates the pseudo pen location (locked to an object).

### 6.2 Demonstrative selection algorithm
1. Consider all display spots within the pen field of view (configurable radius).
2. Reject objects farther than a stricter inner radius (for aiming).
3. Add related unseen objects (endpoints, centers, instance attachers).
4. If exactly one object remains, select it.
5. If two objects remain and intersection is near the pen, select intersection.
6. If more than two remain, select nearest meaningful object, else none.

### 6.3 Pseudo pen location
- If an object is selected, compute nearest point on the object or the
  intersection point and set that as the pseudo pen location.
- Drawing, moving, and constraint application use the pseudo pen location.

## 7. Data Model (Ring Structure)

### 7.1 Storage model
- Entities are stored as n-component elements (blocks).
- Each block is addressed by an integer ID; all references are relative to a
  base (LIST) for compact relocation.
- Numeric values are stored at the end of the block; pointers are at fixed
  offsets earlier in the block.
- New blocks are allocated at the end of storage; free blocks accumulate in the
  FREES ring until compaction.

### 7.2 Ring structure
- Each ring is a circular doubly-linked list.
- Each ring entry consists of two links: left and right.
- Hen: ring head stored in depended-upon block.
- Chicken: ring entry stored in dependent block.
- Chickens of a hen represent all references to the hen's block.
- Compaction removes free blocks and relocates higher blocks; all relative
  pointers are updated to the new block IDs.

### 7.3 Ring operations (Appendix D)
Define the following operations:
- LTAKE: remove a ring entry from its ring.
- PUTL/PUTR: insert a ring entry left/right of a ring member.
- MOVEL/MOVER: remove and reinsert within same ring.
- CHGRL/CHGRR: move between rings (LTAKE + PUTL/PUTR).
- LGORR/LGORL: iterate around a ring, permitting deletion of current member.
- LGORRI/LGORLI: iterate around a ring, permitting insertion near current member.
- COMBHR/COMBHL: move all chickens from one ring into another.

### 7.4 Generic structure (Chapter III, Appendix C)
- Universe
  - Top of generic hierarchy.
- Generic-generic blocks:
  - Variables, Topos, Constraints, Holders.
- Each specific type is a generic block connected via TYPE/SPECB rings.

### 7.5 Block types and fields (Appendix C)
All blocks use a consistent layout: TYPE (chicken), SPECB (hen), NAME, plus
type-specific fields.

Generic blocks (abbreviated):
- TYPE (chicken to higher level)
- SPECB (hen for lower level)
- NAME (four-letter code)
- DISPLAY (subroutine)
- HOWBIG (subroutine)
- MOVIT (subroutine)
- SIZE (block length)
- KIND, TUPLE, VARLOC (type metadata)

Picture block (specific):
- PICBLKS: abstractions in picture
- PPART: picture parts (lines, circles, instances, text, digits)
- PWHOS: picture owning ring
- PPARTM: moving parts
- PATAP: attachers
- PINS: instances of this picture
- PSIZE: overall size (bounding box)
- PNAME: 36-bit name
- PSAVE: saved transformation during recursive instance expansion

Line block:
- ATATAP: attacher ring entry
- BWHOS: picture owner
- VORD: order ring
- LSP: start point
- LEP: end point

Circle block:
- ATATAP, BWHOS, VORD
- CSP: start point
- CEP: end point
- CIRCEN: center point
- CVAL: arc angle (avoid ambiguity)
- CRAD: radius (cached)

Point block:
- ATATAP, BWHOS
- VORD: order ring, used for FREEDOMS during one-pass solving
- VFLW: constraints to satisfy (one-pass)
- VCON: constraints applied to this variable
- PLS: lines and circles on this point
- IPCOTP: instance-point constraints using this point for reference
- PVAL: X, Y coordinates

Instance block:
- ATATAP, BWHOS, VORD, VFLW, VCON
- LWHAT: picture instance points to (master)
- ISCOS: size * cos(rotation)
- ISSIN: size * sin(rotation)
- IX, IY: position

Text block:
- ATATAP, BWHOS, VORD, VFLW, VCON
- TSCOS, TSSIN: size * cos/sin
- TX, TY: position
- TXTS: text storage

Digits block:
- ATATAP, BWHOS, VORD, VFLW, VCON
- NTOSHOW: scalar to display
- DSCOS, DSSIN: size * cos/sin
- DX, DY: position

Scalar block:
- ATATAP, BWHOS, VORD
- VFINI: ring of variables using this scalar
- VCON: constraints on scalar
- SSHOW: digits showing this scalar
- SVAL: value

Dummy block:
- ATATAP, BWHOS, VORD, VFLW, VCON
- DVAL: X, Y coordinates

Constraint block:
- ATATAP, BWHOS
- CVTS, VORD: variable used to satisfy in one-pass
- VAR1..VAR4: constrained variables
- VARIATION: variation code for this constraint type

## 8. Core Operations

### 8.1 Draw line
- Create a line block and two point blocks unless pen is aimed at an existing
  point; reuse existing point when appropriate.
- Leave one end point moving with the pen (pseudo pen location).
- On termination, merge with existing point if pen is aimed at one.
- If the pen is on a line or circle, auto-generate the appropriate point-on-line
  or point-on-circle constraint unless it already exists.

### 8.2 Draw circle arc
- Use current circle center (from "circle center" operation).
- Create circle block and start/end points.
- Auto-create equal-distance constraint for start/end vs center.
- Leave arc endpoint moving with the pen.

### 8.3 Move
- The object under the pen becomes the moving object (first in MOVINGS ring).
- Moving applies transformations to dependent variables as needed.
- Moving objects are redrawn separately and made invisible to selection.
- Recompute the display file once at move start to remove old static traces.

### 8.4 Delete
- Delete object under pen.
- If deleting a depended-upon object, recursively delete dependents.
- Provide "delete unattached points" and "delete constraints" under meta.

### 8.5 Merge
- Termination flick or "Stop" merges moving object with object of like type
  under the pen.
- Merge is recursive: dependent objects are merged pairwise.

### 8.6 Fix/Unfix
- Fixed objects do not move during constraint satisfaction.
- Moving an object unfixes it.
- Unfix clears all fixed and designated states.

### 8.7 Hold
- Ignore termination flick. Used when pen is set aside for typing.

### 8.8 Garbage
- If pen tracking: recenter scope so pen location is centered.
- If pen not tracking: compact ring structure by removing free blocks.

## 9. Copy Function

### 9.1 Definition pictures
- A definition picture contains:
  - Picture parts (lines, circles, instances, text, digits).
  - Constraints.
  - Designated attachers in a specific order.
- The order of designation determines merge order at copy time.

### 9.2 Copying steps
1. Allocate new blocks for every element in the definition picture.
2. Insert new blocks into generic rings adjacent to the originals.
3. Scale and position copied variables (default: scaled to fit ~1/16 of scope).
4. Rewire references:
   - If a reference points to a copied element, point to its copy.
   - Otherwise, keep the original reference (e.g., instance master).
5. Recursively merge designated attachers (except the last) with designated
   object parts of like type.
6. Attach the last designated attacher to the pen (moving).

## 10. Recursive Functions

### 10.1 Instance expansion
- Expand instances recursively by applying transformation chains.
- Save previous transform in picture block (PSAVE).
- Prevent infinite recursion by tracking pictures on a pushdown list.

### 10.2 Recursive deletion
- Use DEADS ring as pushdown list.
- When a block is declared dead, traverse its dependent rings to mark dependents.
- Convert dead blocks to free blocks after processing.

### 10.3 Recursive merging
- Merging dependent objects forces merging of their dependencies.
- Example: merging lines merges their endpoints, which merges constraints.

### 10.4 Recursive moving
- Moving a non-variable object moves its dependent variables.
- MOVINGS ring stores all moving objects; first is the directly attached object.

## 11. Instances and Attachers

### 11.1 Instance representation
- Instance value is a 4-component vector:
  - ISCOS = size * cos(theta)
  - ISSIN = size * sin(theta)
  - IX, IY = position
- This keeps components of similar magnitude for stable minimization.

### 11.2 Instance-point constraints
- Each attacher in the master picture generates:
  - A point in the object picture.
  - An instance-point constraint tying the point to the instance.
- These constraints are satisfied by moving the instance, never the master.

### 11.3 Frame and expansion control
- Instances can be displayed as frames only (no internal expansion).
- Bounding frame is the smallest upright square around the master picture.
- When a picture is filed away and no instances exist, recenter the master so
  the frame is centered at the page origin and cache the frame size.
- Skip expansion if the instance center is more than 1.5 times the frame size
  from the scope edge (crude edge detection as described in Chapter V).
- When expansion is disabled, frames are still selectable.

## 12. Constraint System

### 12.1 Constraint definition
- Each constraint type has:
  - Number of variables.
  - Number of degrees of freedom removed.
  - Changeable variable count.
  - Display letter.
  - Error computation subroutine(s).
- Error subroutines produce a scalar error with partial derivatives < 2.

### 12.2 Linearization
For a constraint with error E(x), linearize:
```
sum( (1/2) * dE/dx_i * (x_i - x_i0) ) = -E0
```
Use finite differences on each variable component to estimate derivatives.

### 12.3 SOLVE (least mean squares)
- Convert linearized equations into a square system using normal equations.
- Solve for minimum mean squared error (Appendix F).
- If underdetermined, choose solution minimizing change from current value.

### 12.4 Relaxation
- Iterate variables; for each variable, recompute value to reduce total error
  of constraints that apply to it.
- Use the latest variable values each step.
- Guarantees monotonic error decrease.

### 12.5 One-pass (maze solving)
- Build FREEDOMS ring by repeatedly finding "free" variables whose constraints
  can be fully satisfied given the current system.
- Remove those constraints from consideration and continue until no more free
  variables are found.
- Re-evaluate variables in reverse order of discovery using their associated
  constraints.

### 12.6 Constraint types (Appendix A)
Each constraint type is identified by code and display letter.

Format:
- Code: numeric value used in toggle register selection.
- Letter: drawn inside the constraint display circle.
- Variable types: p thing = point or 2D variable; 4 thing = 4-component variable.

| Code | Letter | Variables | Description | Auto-generation |
| --- | --- | --- | --- | --- |
| 43 | T | point, instance, (point) | Point bears same relation to instance that (point) bears to its picture. | Generated with instances |
| 33 | L | p thing, p thing, p thing | Three things are collinear. | Generated when points are created on lines |
| 22 | C | p thing, p thing, p thing | Distance from first to second equals distance from first to third (first is circle center). | Generated when points are created on circles |
| 24 | E | 4 thing | Thing is erect or on its side. | Manual |
| 27 | H | p thing, p thing | First thing is directly above/below or directly beside second (horizontal or vertical). | Generated for any line by Horv button |
| 27 (variant) | H | 4 thing, p thing, p thing | 4 thing is parallel to line between p things (used to set angle of text). | Manual |
| 34 | M | p thing, p thing, p thing, p thing | Distance from first to second is 1/3, 1/2, 1, 2, or 3 times distance from third to fourth. | Manual |
| 42 | s | 4 thing, 4 thing | First thing is 1/3, 1/2, 1, 2, or 3 times size of second thing. | Manual |
| 23 | D | scalar, p thing, p thing | Scalar equals distance between things (inches). | Manual |
| 21 | B | scalar, 4 thing | Scalar equals size of thing (inches). | Manual |
| 25 | F | instance | Instance is full size (same size as master). | Manual |
| 47 | X | p thing, p thing, p thing | First thing is at midpoint of other two. | Manual |
| 00 | 6 | 4 thing | Thing is 1/32, 1/16, 1/8, 1/4, 1/2, or 1 inch in overall size. | Manual |
| 37 | p | p thing, p thing, p thing, p thing | Line from first to second parallel or perpendicular to line from third to fourth. | Manual |
| 36 | 0 | 4 thing, p thing | P thing will be next to 4 thing with enough space for 5-digit number (dimension line spacing). | Manual |
| 46 | W | p thing, p thing | Distance between things maintained at value when meta of toggle 22 was down. | Manual |
| 50 | y | scalar, p thing, p thing | Scalar equals change in distance between p things since meta of toggle 22 was down (signed). | Manual |

Notes:
- The paper shows the 4-thing parallel-to-line constraint as a variant under
  the H entry; implement as an H-variant for fidelity.
- Toggle register 25 selects the constraint code for creation.

### 12.7 Constraint display (Chapter V)
- Constraint symbol: circle with letter at average location of constrained vars.
- Arms connect to each variable (up to four).
- Symbol size fixed in scope coordinates (not scaled with drawing).
- Display of constraints is individually toggled.

### 12.8 Scalar display (Chapter V)
- Scalars are shown as a star at average location of digits that display them.
- One line per digits set, typically one line.

## 13. UI Controls (Appendix B)

### 13.1 Push buttons
Implement UI buttons with the same names and effects:

| Button | Function |
| --- | --- |
| Draw | Create new line segment or circle arc; end left attached to pen. |
| Circle center | Create center for next circle arc. |
| Move | Move object pointed at with pen. |
| Delete | Remove object pointed at. |
| Instance | Create instance of picture number in toggle 25. |
| Copy 20-23 | Copy definition picture indicated by toggle 20-23. |
| Stop | Leave moving object, merge if aiming at like type (termination). |
| Text | Create line of text (initially "X"); typing appends while moving. |
| Number | Create digits and scalar; digits left moving. |
| Hold | Ignore termination flick; used to set pen aside for typing. |
| Garbage | If tracking, recenter picture to pen. Otherwise compact rings. |
| Constraint | Create constraint of type in toggle 25; dummy vars created. |
| Horv | Apply horizontal/vertical constraint to aimed line (45-degree cutoff). |
| Designate | Designate object for copying with 3+ ties. |
| Tie | Mark object as attacher of current picture. |
| Fix | Prevent object from moving during constraint satisfaction. |
| Unfix | Clear all fixed and designated objects. |
| Change instance | Change moving or pointed instance to type in toggle 25. |
| Dismember | Reduce instance one level (expose internal structure). |
| Order | Improve line order for plotting. |
| Disorder | Worst order for plotting. |
| Punch | Punch plotter tape for object picture (export). |
| Plot | Plot object picture (export). |
| Delete constraints (meta) | Delete all constraints in object picture. |
| Delete points (meta) | Delete all unattached points in object picture. |
| Delete picture (meta) | Delete entire object picture. |

### 13.2 Toggle registers
Provide numeric selectors:
- 20-23: definition picture indices for Copy buttons.
- 25: constraint type selection and instance type selection.
- 26: IBM record number (emulated file index).
- 27: library record number (emulated file index).
- 22: meta toggle used by constraints 46 and 50.

### 13.3 Knobs
Provide four controls:
- Scale (SCSZ adjustment).
- X translation (SCCTR.x adjustment).
- Y translation (SCCTR.y adjustment).
- Rotation or secondary control used during moving text/instances.

## 14. Persistence and Library

### 14.1 Picture storage
- Store the ring structure as a serialized list of blocks using relative IDs.
- Preserve generic structure rings and per-picture state (current picture, etc).
- Include metadata for scope position, scale, and UI state.

### 14.2 Library
- Emulate library tape with a directory of records indexed by integer ID.
- Provide read/write operations corresponding to "Library read" and "Library write".

### 14.3 Export
- Plot: export to vector (SVG/PDF) preserving page coordinates and line styles.
- Punch: export a plotter instruction stream (optional or stub).

## 15. Implementation Plan

### Phase 0: Project setup
- Create solution with Avalonia UI and SkiaSharp.
- Define core libraries: Model, Solver, Rendering, UI.

### Phase 1: Core data model
- Implement block storage with IDs and ring structure utilities.
- Implement generic blocks and specific blocks (Appendix C).
- Implement ring operations (Appendix D).
- Provide unit tests for ring integrity.

### Phase 2: Display pipeline
- Implement page-to-scope transformation, SCSZ and SCCTR.
- Implement display file (spots + tags).
- Implement line and circle DDA generators.
- Implement twinkle and interlace modes.
- Implement moving objects overlay and tag filtering.

### Phase 3: Input and UI controls
- Implement pen tracking, pseudo pen location, and demonstrative selection.
- Implement push buttons, toggles, and knobs UI.
- Implement screen overlays (tracking cross, bright dot).

### Phase 4: Basic operations
- Implement draw line, circle center, draw circle arc.
- Implement move, stop (merge on termination), delete.
- Implement attachers, designate, fix/unfix, hold, garbage.

### Phase 5: Instances and recursion
- Implement instance blocks and instance-point constraints.
- Implement instance expansion with recursion guard.
- Implement instance frame and expansion toggles.

### Phase 6: Copy and merge
- Implement copy of definition picture with attacher ordering.
- Implement recursive merge rules.
- Implement recursive delete and garbage compaction.

### Phase 7: Constraints and solver
- Implement constraint types and error subroutines (Appendix A).
- Implement linearization, SOLVE, and relaxation.
- Implement one-pass (maze) solver and FREEDOMS ring.
- Implement constraint display.

### Phase 8: Persistence and library
- Implement save/load of pictures and library records.
- Implement export to SVG/PDF and optional plotter output.

### Phase 9: Validation and optimization
- Recreate example drawings (hexagon, linkages, dimension lines).
- Validate behaviors against the paper.
- Optimize display regeneration and constraint solving performance.

## 16. Testing and Validation

### 16.1 Unit tests
- Ring operations (insert/remove/iterate).
- Constraint error computations and linearization.
- SOLVE and relaxation convergence for known systems.
- Instance transformations and recursion guards.

### 16.2 Integration tests
- Draw and move simple shapes with constraints.
- Copy definition pictures and verify merge behavior.
- Instance attachment and dismember behavior.
- One-pass solver on linkages; relaxation fallback on trusses.

### 16.3 Visual tests
- Twinkle and interlace display modes.
- Constraint and scalar displays.
- Text and digits rendering across scale and rotation.

## 17. Performance Requirements

- Display file generation should sustain interactive updates for moderately
  complex drawings (thousands of spots).
- Constraint solving should complete in <100 ms for typical drawings; longer
  for complex systems but remain responsive with incremental updates.

## 18. Deliverables

- Full source code (C#/.NET) with Avalonia UI and SkiaSharp rendering.
- Comprehensive test suite and sample drawings.
- User documentation mirroring original controls and workflows.
