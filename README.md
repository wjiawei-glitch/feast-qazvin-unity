# Feast — Qazvin street working scene

Work in progress for a sixteenth-century Qazvin street environment. This is an editable Unity project, not a packaged game. Historical accuracy and gameplay integration still require team review.

## December 7 update: street blocks and palace garden

The street now has a stronger urban layout: residential and merchant blocks, an entrance square, side lanes, a sculpture pocket square and courtyard edges. The palace garden has enclosing walls, two arched entrances, an axial basin, four planting beds, a pavilion court and a timber pergola. The covered bazaar and its furnished stalls remain connected to the street. The palace models were preserved.

The full local scene uses 22 newly placed complete house prefabs. **This public download uses simpler, textured substitutes for those licensed buildings and other restricted pack models.** It preserves their placement and the new garden/side-lane layout, but will look less detailed than the full local reference renders below. Restricted source models, materials and textures are not included.

| View | Public downloadable project | Full local scene: reference image only |
| --- | --- | --- |
| Main street | [Public street](Preview/december-public-street.png) | [Full street](Preview/december-local-street.png) |
| Palace garden | [Public garden](Preview/december-public-garden.png) | [Full garden](Preview/december-local-garden.png) |
| Overview | [Public overview](Preview/december-public-overview.png) | [Full overview](Preview/december-local-overview.png) |

Before/after reference images of the full local version: [street](Preview/december-compare-street.png), [garden](Preview/december-compare-garden.png).

The public export was reopened and rendered in Unity. Its new scene dependencies were checked before publication. The local full scene also passed sampled checks for blocked walking space on the main street and garden entrance; this is not a complete player-controller or performance test.

## Covered bazaar and historical layout

The updated layout follows the instructor's sketch and includes a green square, palace garden, covered bazaar, cross street and landmark sites. From the street, enter the brick-vaulted market passage with stalls on either side, then continue to the open court. The bazaar is an interpretive design, not a reconstruction of the later Sa'd al-Saltaneh complex.

This public Unity project uses shareable substitutes for buildings and props from third-party packs whose source files are not included. The full local version retains its licensed models and materials. The public scene was opened and rendered in Unity; player movement and gameplay have not been tested.

- [Public project: bazaar interior](Preview/bazaar-public.png)
- [Full local scene: reference render only](Preview/bazaar-local-reference.png)
- [Licensed architectural pack](https://assetstore.unity.com/packages/3d/environments/historic/the-middle-east-an-arabic-persian-environment-building-kit-309118)

## Open the project

1. Install Unity **6000.6.3f1** through Unity Hub. The project uses **URP 17.6**.
2. Download the repository ZIP and extract it, or clone the repository.
3. In Unity Hub, choose Add project from disk and select this folder. Allow package restoration and asset import to finish.
4. Open `Assets/FEAST/Qazvin/Qazvin_Street_WorkingCopy.unity`.

The original blockout scene is retained. Make changes in the working copy or a separate personal scene. Keep all `.meta` files alongside their assets. Avoid simultaneous edits to the same Unity scene.

The embedded CoplayDev MCP editor package is optional for ordinary scene viewing. Local MCP setup helpers and Python environments are omitted; classmates do not need Python or uv merely to open the scene.

## Current limitations

Palace/sculpture/terrain meshes came from printable models and have high triangle counts. Palace surfaces need repair. Performance, player collisions, navigation, and gameplay have not been verified. See `TECHNICAL_QUESTIONS.md` for questions to the professional team. This copy has not yet passed a fresh-machine import test.

## Asset terms

See `THIRD_PARTY_NOTICES.md`. Free download does not mean every asset is public domain. No blanket license is granted over third-party assets or the team's original work.
