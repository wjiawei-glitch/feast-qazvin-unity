# Qazvin Unity technical update — questions for the professional team

I have been developing the Qazvin street in a separate working scene, including building materials, doors and windows, market props, a courtyard dwelling study, and an initial palace layout. These remain work in progress.

The technical questions I would appreciate the game planning team's help with are:

1. **Project version and rendering pipeline:** The project currently uses Unity 6000.6.3f1 and URP 17.6. Which exact Unity version and render pipeline should the whole team use? Some free assets target the older Built-in pipeline and need material conversion. We should agree on a common setup before combining everyone's work.
2. **Preparing scanned/printable models for the game:** The downloaded palace is about 240,000 triangles, the ram sculpture about 447,000, and the mountain about 81,000. They lack game-ready textures and LODs, and the palace shows visible surface defects. Could someone advise or help with mesh repair, decimation, UVs, texture baking, and appropriate collision meshes?
3. **Performance targets:** What platform, minimum hardware, target frame rate, and geometry/texture budgets should we design for? We have not yet measured play-mode performance or confirmed a final optimization budget.
4. **Scene integration and collaboration:** How should we deliver our work to the main game project—separate scenes, prefabs, additive scenes, or a shared Git repository? Can the team set up Unity scene merging and decide whether Git LFS is needed for future large assets?
5. **Playable navigation and scale:** The current result is mainly an environment layout. It has not been verified with the team's player controller, full collision setup, navigation, or gameplay interactions. What controller, camera height, doorway clearance, and movement rules should we test against?

I can continue visual refinement, but I would benefit from the team's guidance on these integration and asset-preparation decisions. I would also like confirmation of the historical reference and approved asset list so that technical improvements are applied to the correct buildings.

Latest verification note: Unity was not connected during the October 5 packaging check. Earlier edit checks reported no Console errors; printable-model import produced warnings that Unity recalculated missing normals. This does not establish that the game has passed performance or gameplay testing.
