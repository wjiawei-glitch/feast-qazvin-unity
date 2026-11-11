# Feast — Qazvin street working scene

Work in progress for a sixteenth-century Qazvin street environment. This is an editable Unity project, not a packaged game. Historical accuracy and gameplay integration still require team review.

## November update: covered bazaar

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
