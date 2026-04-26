using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using ShatteredLight.CameraSystem;
using ShatteredLight.Combat;
using ShatteredLight.Core;
using ShatteredLight.Player;

namespace ShatteredLight.Bootstrap
{
    public class RuntimeSceneBootstrap : MonoBehaviour
    {
        private const string DemoRootName = "GameplayRoot";
        private const string ArtRoot = "OpenSourceArt";
        /// <summary>Wide horizontal strip — open exploration toward the Luma / Whispering Forest doc arc.</summary>
        private const int GroundTiles = 220;
        private static bool _isInitialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrap()
        {
            if (_isInitialized) return;

            var scene = SceneManager.GetActiveScene();
            if (scene.name != "SampleScene") return;
            if (GameObject.Find(DemoRootName) != null) return;

            var host = new GameObject(nameof(RuntimeSceneBootstrap));
            host.AddComponent<RuntimeSceneBootstrap>();
            _isInitialized = true;
        }

        private void Start()
        {
            BuildSampleScene();
            Destroy(gameObject);
        }

        private void BuildSampleScene()
        {
            SaveSystem.Instance?.EnsureSessionSaveForActiveScene();

            var root = new GameObject(DemoRootName);
            root.AddComponent<RuntimeSessionGameFlow>();
            CreatePrologueEndZone(root.transform);

            Camera cam = EnsureCamera();
            CreateParallax(root.transform, cam.transform);
            CreateGroundAndPlatforms(root.transform);
            CreateEnvironmentDecor(root.transform);
            GameObject player = CreatePlayer(root.transform);
            CreateEnemies(root.transform);
            CreateCollectibles(root.transform);

            var follow = cam.GetComponent<CameraFollow>() ?? cam.gameObject.AddComponent<CameraFollow>();
            follow.SetTarget(player.transform);
            // Large open bounds — document calls for a journey across villages, forest, and kingdoms; this strip is the playable open-world prologue.
            follow.SetBounds(new Vector2(-8f, -8f), new Vector2(300f, 32f));

            if (cam.GetComponent<CameraShake>() == null)
                cam.gameObject.AddComponent<CameraShake>();

            var stats = player.GetComponent<PlayerStats>();
            if (stats != null)
                RuntimeHUD.Create(stats);

            var gm = GameManager.Instance;
            if (gm != null)
                gm.ChangeState(GameState.Playing);
        }

        private static Camera EnsureCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                cam = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
            }

            cam.orthographic = true;
            cam.orthographicSize = 5.2f;
            cam.backgroundColor = new Color(0.08f, 0.12f, 0.22f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.position = new Vector3(0f, 2f, -10f);
            return cam;
        }

        private void CreateParallax(Transform parent, Transform cameraTransform)
        {
            var parallaxRoot = new GameObject("Parallax").transform;
            parallaxRoot.SetParent(parent);

            // Far sky gradient (seaview sky makes a softer horizon than platformer packs)
            CreateParallaxLayer(
                parallaxRoot,
                "Sky",
                "SeaView/seaview_background/seaview_sky.png",
                new Vector3(20f, 6f, 18f),
                0.02f,
                cameraTransform,
                280f,
                new Color(1f, 1f, 1f, 1f)
            );

            // Soft distant clouds (adds painterly depth)
            CreateParallaxLayer(
                parallaxRoot,
                "FarClouds",
                "SeaView/seaview_background/seaview_clouds.png",
                new Vector3(20f, 5.5f, 16f),
                0.05f,
                cameraTransform,
                260f,
                new Color(1f, 1f, 1f, 0.85f)
            );

            // Distant mountain silhouette
            CreateParallaxLayer(
                parallaxRoot,
                "FarMountains",
                "CloudsMountains/Background_Clouds_And_Mountains_Parallax_/Layers/BackgroundMountain_01.png",
                new Vector3(20f, 2.5f, 13f),
                0.1f,
                cameraTransform,
                220f,
                new Color(0.75f, 0.8f, 0.95f, 1f)
            );

            // Near mountains / hills
            CreateParallaxLayer(
                parallaxRoot,
                "NearMountains",
                "CloudsMountains/Background_Clouds_And_Mountains_Parallax_/Layers/BackgroundMuntain02.png",
                new Vector3(20f, 1.2f, 10f),
                0.16f,
                cameraTransform,
                180f,
                new Color(0.85f, 0.9f, 1f, 1f)
            );

            // Foreground hills from seaview pack
            CreateParallaxLayer(
                parallaxRoot,
                "SeaHills",
                "SeaView/seaview_background/seaview_hills.png",
                new Vector3(20f, -0.2f, 7f),
                0.25f,
                cameraTransform,
                160f,
                new Color(1f, 1f, 1f, 1f)
            );

            // Drifting foreground cloud wisps
            CreateParallaxLayer(
                parallaxRoot,
                "DriftingClouds",
                "CloudsMountains/Background_Clouds_And_Mountains_Parallax_/Layers/Cloud03.png",
                new Vector3(18f, 4.4f, 9f),
                0.35f,
                cameraTransform,
                180f,
                new Color(1f, 1f, 1f, 0.75f)
            );
        }

        private void CreateParallaxLayer(
            Transform parent,
            string layerName,
            string relativePath,
            Vector3 position,
            float parallaxFactor,
            Transform cameraTransform,
            float widthWorldUnits,
            Color tint)
        {
            Sprite sprite = LoadSprite(relativePath, 128f);
            if (sprite == null) return;

            var go = new GameObject(layerName);
            go.transform.SetParent(parent);
            go.transform.position = position;

            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = tint;
            renderer.sortingOrder = -40 + Mathf.RoundToInt(parallaxFactor * 50f);

            float spriteWidth = sprite.bounds.size.x;
            float scale = spriteWidth > 0.01f ? widthWorldUnits / spriteWidth : 1f;
            go.transform.localScale = new Vector3(scale, scale, 1f);

            var parallax = go.AddComponent<RuntimeParallaxLayer>();
            parallax.SetTarget(cameraTransform, parallaxFactor);
        }

        private void CreateGroundAndPlatforms(Transform parent)
        {
            Sprite grassTop = LoadSprite("PlatformerPackRedux/PNG/Ground/Grass/grassMid.png", 128f);
            Sprite grassFill = LoadSprite("PlatformerPackRedux/PNG/Ground/Dirt/dirtCenter.png", 128f);
            Sprite grassLeft = LoadSprite("PlatformerPackRedux/PNG/Ground/Grass/grassLeft.png", 128f);
            Sprite grassRight = LoadSprite("PlatformerPackRedux/PNG/Ground/Grass/grassRight.png", 128f);
            Sprite platformMid = LoadSprite("PlatformerPackRedux/PNG/Ground/Grass/grassHalf_mid.png", 128f);
            Sprite platformLeft = LoadSprite("PlatformerPackRedux/PNG/Ground/Grass/grassHalf_left.png", 128f);
            Sprite platformRight = LoadSprite("PlatformerPackRedux/PNG/Ground/Grass/grassHalf_right.png", 128f);
            Sprite stoneTop = LoadSprite("PlatformerPackRedux/PNG/Ground/Stone/stoneMid.png", 128f);

            if (grassTop == null) return;

            var groundRoot = new GameObject("Ground").transform;
            groundRoot.SetParent(parent);

            // Main ground strip with edges and fill layer beneath top grass
            const float groundY = -2.6f;
            for (int i = 0; i < GroundTiles; i++)
            {
                float x = i - 2f;
                Sprite topSprite = grassTop;
                if (i == 0 && grassLeft != null) topSprite = grassLeft;
                else if (i == GroundTiles - 1 && grassRight != null) topSprite = grassRight;

                CreateSolidTile(groundRoot, topSprite, new Vector3(x, groundY, 0f), "GroundTop", -5);

                if (grassFill != null)
                {
                    for (int k = 1; k <= 4; k++)
                    {
                        var fillTile = new GameObject("GroundFill");
                        fillTile.transform.SetParent(groundRoot);
                        fillTile.transform.position = new Vector3(x, groundY - k, 0f);
                        var fillSr = fillTile.AddComponent<SpriteRenderer>();
                        fillSr.sprite = grassFill;
                        fillSr.sortingOrder = -6;
                    }
                }
            }

            // Scattered route platforms (open path — GDD: exploration between story beats)
            CreateFloatingPlatform(groundRoot, 8f, 0.8f, 6, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 18f, 2.2f, 4, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 25f, 3.4f, 5, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 34f, 1.6f, 3, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 55f, 1.2f, 5, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 72f, 2.5f, 4, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 95f, 0.9f, 6, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 118f, 3.0f, 3, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 140f, 1.4f, 5, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 165f, 2.8f, 4, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 190f, 0.6f, 7, platformMid, platformLeft, platformRight);
            CreateFloatingPlatform(groundRoot, 210f, 3.1f, 3, platformMid, platformLeft, platformRight);

            if (stoneTop != null)
            {
                CreateFloatingPlatform(groundRoot, 42f, 3.2f, 5, stoneTop, stoneTop, stoneTop);
                CreateFloatingPlatform(groundRoot, 130f, 4.0f, 4, stoneTop, stoneTop, stoneTop);
                CreateFloatingPlatform(groundRoot, 230f, 3.5f, 6, stoneTop, stoneTop, stoneTop);
            }

            // Left / right world barriers (funnel without invisible walls mid-map)
            var leftWall = new GameObject("LeftWall");
            leftWall.transform.SetParent(groundRoot);
            leftWall.transform.position = new Vector3(-4f, 0f, 0f);
            var lwc = leftWall.AddComponent<BoxCollider2D>();
            lwc.size = new Vector2(0.5f, 50f);

            var rightWall = new GameObject("RightWall");
            rightWall.transform.SetParent(groundRoot);
            rightWall.transform.position = new Vector3(GroundTiles + 2f, 0f, 0f);
            var rwc = rightWall.AddComponent<BoxCollider2D>();
            rwc.size = new Vector2(0.5f, 50f);
        }

        private static void CreateFloatingPlatform(Transform parent, float startX, float y, int length,
            Sprite mid, Sprite left, Sprite right)
        {
            if (mid == null) return;
            for (int i = 0; i < length; i++)
            {
                Sprite s = mid;
                if (i == 0 && left != null) s = left;
                else if (i == length - 1 && right != null) s = right;
                CreateSolidTile(parent, s, new Vector3(startX + i, y, 0f), "Platform", -3);
            }
        }

        private static void CreateSolidTile(Transform parent, Sprite sprite, Vector3 position, string name, int sortingOrder)
        {
            var tile = new GameObject(name);
            tile.transform.SetParent(parent);
            tile.transform.position = position;

            var sr = tile.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;

            var collider = tile.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(1f, 1f);
        }

        private void CreateEnvironmentDecor(Transform parent)
        {
            var decorRoot = new GameObject("Decor").transform;
            decorRoot.SetParent(parent);

            string[] decorPaths =
            {
                "PlatformerPackRedux/PNG/Tiles/bush.png",
                "PlatformerPackRedux/PNG/Tiles/mushroomRed.png",
                "PlatformerPackRedux/PNG/Tiles/mushroomBrown.png",
                "PlatformerPackRedux/PNG/Tiles/plantPurple.png",
                "PlatformerPackRedux/PNG/Tiles/rock.png",
                "PlatformerPackRedux/PNG/Tiles/cactus.png",
                "PlatformerPackRedux/PNG/Tiles/sign.png",
                "PlatformerPackRedux/PNG/Tiles/fence.png"
            };

            Sprite[] decorSprites = new Sprite[decorPaths.Length];
            int validDecor = 0;
            for (int i = 0; i < decorPaths.Length; i++)
            {
                decorSprites[i] = LoadSprite(decorPaths[i], 128f);
                if (decorSprites[i] != null) validDecor++;
            }
            if (validDecor == 0) return;

            // Place decor across the ground with a seeded pseudo-random pattern
            Random.State oldState = Random.state;
            Random.InitState(42);
            float decorY = -2.05f;
            for (int i = 0; i < GroundTiles; i += 2)
            {
                if (Random.value < 0.45f) continue;
                Sprite s = null;
                for (int tries = 0; tries < 6 && s == null; tries++)
                    s = decorSprites[Random.Range(0, decorSprites.Length)];
                if (s == null) continue;
                float x = i - 2f + Random.Range(-0.3f, 0.3f);
                CreateDecor(decorRoot, s, new Vector3(x, decorY, 0f), -2);
            }
            Random.state = oldState;

            // Torches for atmosphere on high stone platform
            Sprite torch1 = LoadSprite("PlatformerPackRedux/PNG/Tiles/torch1.png", 128f);
            if (torch1 != null)
            {
                CreateDecor(decorRoot, torch1, new Vector3(42.5f, 4.2f, 0f), 2);
                CreateDecor(decorRoot, torch1, new Vector3(45.5f, 4.2f, 0f), 2);
            }
        }

        private static void CreateDecor(Transform parent, Sprite sprite, Vector3 pos, int sortingOrder)
        {
            var go = new GameObject("Decor");
            go.transform.SetParent(parent);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
        }

        private void CreatePrologueEndZone(Transform parent)
        {
            var go = new GameObject("PrologueEndZone");
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(GroundTiles - 8f, -0.5f, 0f);
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(4f, 14f);
            go.AddComponent<RuntimePrologueEndZone>();
        }

        private void CreateCollectibles(Transform parent)
        {
            Sprite coin = LoadSprite("PlatformerPackRedux/PNG/Items/coinGold.png", 128f);
            Sprite gem = LoadSprite("PlatformerPackRedux/PNG/Items/gemBlue.png", 128f);
            if (coin == null && gem == null) return;

            var root = new GameObject("Collectibles").transform;
            root.SetParent(parent);

            // Ground route — walkable lumen; Y sits above grass line (ground top ≈ -2.1)
            float coinY = -0.9f;
            for (int x = 3; x < GroundTiles - 2; x += 3)
            {
                if (coin == null) break;
                if (Random.value < 0.2f) continue; // not every cell — open exploration pacing
                CreatePickup(root, coin, new Vector3(x - 2f, coinY, 0f), 0.32f, 1.1f, 4, 10, null, 0, 0.35f);
            }

            // Denser reward clusters near platforms / landmarks
            float[] extraXs =
            {
                6f, 9f, 12f, 20f, 28f, 40f, 55f, 70f, 90f, 110f, 130f, 150f, 170f, 200f, 220f
            };
            foreach (var x in extraXs)
            {
                if (coin == null) break;
                CreatePickup(root, coin, new Vector3(x, coinY, 0f), 0.3f, 1.2f, 4, 15, null, 0, 0.4f);
            }

            if (gem != null)
            {
                // GDD: Memory fragments (secret ending route) + skill points for the tree
                CreatePickup(root, gem, new Vector3(18f, 2.4f, 0f), 0.3f, 1.3f, 5, 50, "luma_ridge_fragment_1", 1, 0.45f);
                CreatePickup(root, gem, new Vector3(58f, 1.4f, 0f), 0.3f, 1.3f, 5, 50, "luma_ridge_fragment_2", 1, 0.45f);
                CreatePickup(root, gem, new Vector3(95f, 1.0f, 0f), 0.3f, 1.3f, 5, 50, "luma_ridge_fragment_3", 1, 0.45f);
                CreatePickup(root, gem, new Vector3(130f, 4.1f, 0f), 0.3f, 1.3f, 5, 50, "luma_ridge_fragment_4", 1, 0.45f);
                CreatePickup(root, gem, new Vector3(200f, 0.2f, 0f), 0.3f, 1.3f, 5, 50, "luma_ridge_fragment_5", 1, 0.45f);
            }
        }

        private static void CreatePickup(Transform parent, Sprite sprite, Vector3 pos,
            float amp, float freq, int sortingOrder, int lumen, string memoryId, int skillBonus, float triggerRadius)
        {
            var go = new GameObject("Pickup");
            go.transform.SetParent(parent);
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = sortingOrder;
            var bob = go.AddComponent<RuntimeBobbing>();
            bob.Configure(amp, freq, pos.y);

            var trigger = go.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            trigger.radius = triggerRadius;

            var pickup = go.AddComponent<RuntimeWorldPickup>();
            pickup.Configure(lumen, memoryId, skillBonus);
        }

        private GameObject CreatePlayer(Transform parent)
        {
            var player = new GameObject("Player");
            player.transform.SetParent(parent);
            player.transform.position = new Vector3(1f, -1.1f, 0f);
            player.tag = "Player";

            Sprite standSprite = LoadSprite("PlatformerPackRedux/PNG/Players/128x256/Blue/alienBlue_stand.png", 128f);
            Sprite walk1Sprite = LoadSprite("PlatformerPackRedux/PNG/Players/128x256/Blue/alienBlue_walk1.png", 128f);
            Sprite walk2Sprite = LoadSprite("PlatformerPackRedux/PNG/Players/128x256/Blue/alienBlue_walk2.png", 128f);
            Sprite jumpSprite = LoadSprite("PlatformerPackRedux/PNG/Players/128x256/Blue/alienBlue_jump.png", 128f);
            Sprite duckSprite = LoadSprite("PlatformerPackRedux/PNG/Players/128x256/Blue/alienBlue_duck.png", 128f);
            Sprite hitSprite = LoadSprite("PlatformerPackRedux/PNG/Players/128x256/Blue/alienBlue_hit.png", 128f);

            var sr = player.AddComponent<SpriteRenderer>();
            sr.sprite = standSprite;
            sr.sortingOrder = 10;

            var rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            var col = player.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.55f, 1.75f);
            col.offset = new Vector2(0f, -0.1f);
            col.direction = CapsuleDirection2D.Vertical;

            // Small friction material to avoid sliding on slopes / stopping smoothly
            var material = new PhysicsMaterial2D("PlayerMat") { friction = 0.4f, bounciness = 0f };
            col.sharedMaterial = material;

            var input = player.AddComponent<PlayerInput>();
            input.actions = LoadInputActionsWithFallback();
            input.defaultActionMap = "Player";
            input.neverAutoSwitchControlSchemes = false;

            player.AddComponent<PlayerController>();
            player.AddComponent<PlayerStats>();
            player.AddComponent<PlayerCombat>();
            player.AddComponent<InputController>();
            // HP + death: PlayerStats (fires PlayerDiedEvent). No HealthSystem on the player to avoid
            // a second invisible HP bar that was dying without ever firing game-over.
            player.AddComponent<KnockbackHandler>();

            var spriteAnimator = player.AddComponent<PlayerSpriteAnimator>();
            spriteAnimator.Configure(standSprite, walk1Sprite, walk2Sprite, jumpSprite, duckSprite, hitSprite);

            var attackFX = player.AddComponent<AttackFlashFX>();
            Sprite slash = LoadSprite("PlatformerPackRedux/PNG/Tiles/switchMid.png", 128f);
            if (slash == null) slash = hitSprite;
            attackFX.Configure(slash);

            // Force action map activation to avoid inactive controls on runtime-created PlayerInput.
            input.ActivateInput();
            input.SwitchCurrentActionMap("Player");
            if (input.actions != null)
                input.actions.Enable();

            return player;
        }

        private static InputActionAsset LoadInputActionsWithFallback()
        {
            var loaded = Resources.Load<InputActionAsset>("InputSystem_Actions");
            if (loaded != null) return loaded;

            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            var playerMap = new InputActionMap("Player");
            var uiMap = new InputActionMap("UI");

            var move = playerMap.AddAction("Move", InputActionType.Value);
            move.expectedControlType = "Vector2";
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            var jump = playerMap.AddAction("Jump", InputActionType.Button);
            jump.AddBinding("<Keyboard>/space");
            jump.AddBinding("<Gamepad>/buttonSouth");

            var attack = playerMap.AddAction("Attack", InputActionType.Button);
            attack.AddBinding("<Mouse>/leftButton");
            attack.AddBinding("<Keyboard>/j");
            attack.AddBinding("<Gamepad>/buttonWest");

            var sprint = playerMap.AddAction("Sprint", InputActionType.Button);
            sprint.AddBinding("<Keyboard>/leftShift");
            sprint.AddBinding("<Gamepad>/leftStickPress");

            var crouch = playerMap.AddAction("Crouch", InputActionType.Button);
            crouch.AddBinding("<Keyboard>/leftCtrl");
            crouch.AddBinding("<Keyboard>/c");
            crouch.AddBinding("<Gamepad>/rightShoulder");

            // Keep a minimal UI map so InputController can switch states safely.
            var navigate = uiMap.AddAction("Navigate", InputActionType.PassThrough);
            navigate.expectedControlType = "Vector2";
            navigate.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            uiMap.AddAction("Submit", InputActionType.Button).AddBinding("<Keyboard>/enter");
            uiMap.AddAction("Cancel", InputActionType.Button).AddBinding("<Keyboard>/escape");

            asset.AddActionMap(playerMap);
            asset.AddActionMap(uiMap);
            return asset;
        }

        private void CreateEnemies(Transform parent)
        {
            var enemiesRoot = new GameObject("Enemies").transform;
            enemiesRoot.SetParent(parent);

            SpawnPatrolEnemy(enemiesRoot, new Vector3(12f, -1.1f, 0f),
                "Slime", "PlatformerPackRedux/PNG/Enemies/slimePurple.png",
                "PlatformerPackRedux/PNG/Enemies/slimePurple_move.png",
                "PlatformerPackRedux/PNG/Enemies/slimePurple_dead.png",
                new Vector2(0.9f, 0.7f));

            SpawnPatrolEnemy(enemiesRoot, new Vector3(21f, 3.5f, 0f),
                "Fly", "PlatformerPackRedux/PNG/Enemies/fly.png",
                "PlatformerPackRedux/PNG/Enemies/fly_move.png",
                "PlatformerPackRedux/PNG/Enemies/fly_dead.png",
                new Vector2(0.9f, 0.7f));

            SpawnPatrolEnemy(enemiesRoot, new Vector3(30f, -1.1f, 0f),
                "Bee", "PlatformerPackRedux/PNG/Enemies/bee.png",
                "PlatformerPackRedux/PNG/Enemies/bee_move.png",
                "PlatformerPackRedux/PNG/Enemies/bee_dead.png",
                new Vector2(0.85f, 0.75f));

            SpawnPatrolEnemy(enemiesRoot, new Vector3(44f, 4.0f, 0f),
                "SlimeGreen", "PlatformerPackRedux/PNG/Enemies/slimeGreen.png",
                "PlatformerPackRedux/PNG/Enemies/slimeGreen_move.png",
                "PlatformerPackRedux/PNG/Enemies/slimeGreen_dead.png",
                new Vector2(0.9f, 0.7f));

            SpawnPatrolEnemy(enemiesRoot, new Vector3(78f, -1.1f, 0f),
                "Slime2", "PlatformerPackRedux/PNG/Enemies/slimeBlue.png",
                "PlatformerPackRedux/PNG/Enemies/slimeBlue_move.png",
                "PlatformerPackRedux/PNG/Enemies/slimeBlue_dead.png",
                new Vector2(0.9f, 0.7f));

            SpawnPatrolEnemy(enemiesRoot, new Vector3(115f, 3.2f, 0f),
                "Fly2", "PlatformerPackRedux/PNG/Enemies/fly.png",
                "PlatformerPackRedux/PNG/Enemies/fly_move.png",
                "PlatformerPackRedux/PNG/Enemies/fly_dead.png",
                new Vector2(0.9f, 0.7f));

            SpawnPatrolEnemy(enemiesRoot, new Vector3(160f, -1.1f, 0f),
                "Worm", "PlatformerPackRedux/PNG/Enemies/wormGreen.png",
                "PlatformerPackRedux/PNG/Enemies/wormGreen_move.png",
                "PlatformerPackRedux/PNG/Enemies/wormGreen_dead.png",
                new Vector2(0.85f, 0.5f));

            SpawnPatrolEnemy(enemiesRoot, new Vector3(213f, 1.15f, 0f),
                "Frog", "PlatformerPackRedux/PNG/Enemies/frog.png",
                "PlatformerPackRedux/PNG/Enemies/frog_move.png",
                "PlatformerPackRedux/PNG/Enemies/frog_dead.png",
                new Vector2(0.9f, 0.65f));
        }

        private void SpawnPatrolEnemy(Transform parent, Vector3 position, string name,
            string idlePath, string movePath, string hitPath, Vector2 colliderSize)
        {
            Sprite idle = LoadSprite(idlePath, 128f);
            if (idle == null) return;
            Sprite move = LoadSprite(movePath, 128f);
            Sprite hit = LoadSprite(hitPath, 128f);

            var enemy = new GameObject(name);
            enemy.transform.SetParent(parent);
            enemy.transform.position = position;

            var sr = enemy.AddComponent<SpriteRenderer>();
            sr.sprite = idle;
            sr.sortingOrder = 8;

            var rb = enemy.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.freezeRotation = true;

            var col = enemy.AddComponent<BoxCollider2D>();
            col.size = colliderSize;

            enemy.AddComponent<HealthSystem>();
            enemy.AddComponent<KnockbackHandler>();
            enemy.AddComponent<SimpleEnemyPatrol>();

            var anim = enemy.AddComponent<EnemySpriteAnimator>();
            anim.Configure(idle, move, hit);
        }

        private static Sprite LoadSprite(string relativePath, float pixelsPerUnit)
        {
            string fullPath = Path.Combine(Application.streamingAssetsPath, ArtRoot, relativePath);
            if (!File.Exists(fullPath))
                return null;

            byte[] bytes = File.ReadAllBytes(fullPath);
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!tex.LoadImage(bytes))
                return null;

            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }
    }

    public class RuntimeParallaxLayer : MonoBehaviour
    {
        private Transform _target;
        private float _factor;
        private Vector3 _startPos;
        private float _startTargetX;

        public void SetTarget(Transform target, float factor)
        {
            _target = target;
            _factor = Mathf.Clamp01(factor);
            _startPos = transform.position;
            _startTargetX = target != null ? target.position.x : 0f;
        }

        private void LateUpdate()
        {
            if (_target == null) return;
            float offset = (_target.position.x - _startTargetX) * _factor;
            transform.position = new Vector3(_startPos.x + offset, _startPos.y, _startPos.z);
        }
    }

    public class SimpleEnemyPatrol : MonoBehaviour
    {
        [SerializeField] private float moveRange = 2f;
        [SerializeField] private float moveSpeed = 1.2f;
        [SerializeField] private float contactDamage = 7f;
        [SerializeField] private float damageInterval = 0.45f;

        private float _startX;
        private Rigidbody2D _rb;
        private float _damageCooldown;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _startX = transform.position.x;
        }

        private void FixedUpdate()
        {
            if (_rb == null) return;
            float offset = Mathf.Sin(Time.time * moveSpeed) * moveRange;
            Vector2 target = new Vector2(_startX + offset, _rb.position.y);
            _rb.MovePosition(target);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!collision.gameObject.CompareTag("Player")) return;
            _damageCooldown -= Time.deltaTime;
            if (_damageCooldown > 0f) return;
            _damageCooldown = damageInterval;
            DamageSystem.ApplyDamageToGameObject(collision.gameObject, contactDamage, gameObject);
        }
    }
}
