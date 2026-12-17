using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Loads backend data into the text and hit areas already placed in each scene.</summary>
public sealed partial class ApiSceneController : MonoBehaviour
{
    static ApiSceneController active;
    MonsterWarsApiClient api;
    string scene;
    string category = "";
    string status = "";
    readonly List<Quest> quests = new List<Quest>();
    readonly List<Achievement> achievements = new List<Achievement>();
    readonly List<Item> items = new List<Item>();
    readonly List<Pet> pets = new List<Pet>();
    PetSpriteCatalog petSprites;
    Sprite claimButtonBackground;
    long selectedPetId;
    int selectedIndex;
    int page;

    [Serializable] class PetList { public Look appearance; public long selectedUserPetId; public Pet[] pets; }
    [Serializable] class Pet { public int expToNext; public string stageName; public long id; public string code; public string nameVi; public string nickname; public int level; public int exp; public int evolutionStage; public string element; public PetStats stats; public PetSkill[] skills; public NextEvolution nextEvolution; }
    [Serializable] class PetStats { public float damageMultiplier,passiveHeal,crit; public int maxHp; public int maxMana; public float manaRegen; public float moveSpeed; }
    [Serializable] class PetSkill { public int learned; public float cooldown,speed; public int manaCost; public int baseDamage; public string code; public int skillId; public string nameVi; public string description; public bool unlocked; public int level; public Upgrade nextUpgradeCost; }
    [Serializable] class Upgrade { public int gold; public int stones; }
    int skillPage;
    bool upgrading;
    [Serializable] class NextEvolution { public PetStats stats; public int stage; public string nameVi; public int requiredLevel; public int goldCost; public int stoneQty; }
    [Serializable] class QuestList { public Activity activity; public Quest[] quests; }
    [Serializable] class Quest { public string period; public int id; public string title; public string description; public int progress; public int target; public string status; public Reward reward; }
    [Serializable] class AchievementList { public int unlocked; public int total; public Achievement[] achievements; }
    [Serializable] class Achievement { public int id; public string nameVi; public string description; public int progress; public int target; public bool unlocked; public bool claimed; public Reward reward; }
    [Serializable] class Reward { public int gold; public int gems; public int exp; }
    [Serializable] class ItemList { public Item[] items; }
    [Serializable] class Item { public string quality; public int enhancement; public bool equipped; public string slot; public string code; public string nameVi; public string description; public int quantity; public string category; public string effectType; }
    [Serializable] class ProfileResult { public User user; public Profile profile; public Stats stats; }
    [Serializable] class User { public string username; }
    [Serializable] class Profile { public string displayName; public string rank; public int level; public string totalExp; public string gold; public int gems; public int lastMapId = 0; }
    [Serializable] class Stats
    {
        public int petsOwned; public int achievementsUnlocked; public int achievementsTotal;
        public int totalKills; public int totalWins; public int totalMatches; public int totalPlaytimeSec;
        public string bestMapName; public int bestTimeSec; public string currentMapName;
    }
    [Serializable] class UseItem { public string itemCode; public int quantity; public long userPetId; }
    [Serializable] class SelectPet { public long userPetId; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (active != null) return;
        var go = new GameObject("ApiSceneController");
        active = go.AddComponent<ApiSceneController>();
        DontDestroyOnLoad(go);
    }

    void OnEnable() => SceneManager.sceneLoaded += OnScene;
    void OnDisable() => SceneManager.sceneLoaded -= OnScene;
    // Bind after UIScreenManager.Start, but before the first visible frame.
    int sceneEpoch;
    bool bindPending;
    readonly HashSet<string> waitingFor=new();
    GameObject loadingCover;
    Text loadingLabel;
    void Start() => OnScene(SceneManager.GetActiveScene(),LoadSceneMode.Single);
    void OnScene(Scene loaded, LoadSceneMode mode)
    {
        sceneEpoch++;
        waitingFor.Clear();
        bindPending=true;
    }
    void LateUpdate()
    {
        if(!bindPending)return;
        bindPending=false;
        LoadScene(SceneManager.GetActiveScene().name);
        if(waitingFor.Count>0)ShowLoadingCover();
    }

    void ShowLoadingCover()
    {
        loadingCover=new GameObject("Account loading",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=loadingCover.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=32000;
        var scaler=loadingCover.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1280,720);
        var screen=new GameObject("Backdrop",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        screen.rectTransform.SetParent(canvas.transform,false);
        screen.rectTransform.anchorMin=Vector2.zero;
        screen.rectTransform.anchorMax=Vector2.one;
        screen.rectTransform.offsetMin=screen.rectTransform.offsetMax=Vector2.zero;
        screen.color=new Color(.025f,.085f,.16f);
        loadingLabel=new GameObject("Progress",typeof(RectTransform),typeof(Text)).GetComponent<Text>();
        loadingLabel.rectTransform.SetParent(screen.transform,false);
        loadingLabel.rectTransform.sizeDelta=new Vector2(900,150);
        loadingLabel.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        loadingLabel.fontSize=25;
        loadingLabel.alignment=TextAnchor.MiddleCenter;
        loadingLabel.text="Đang tải dữ liệu…";
        var retry=screen.gameObject.AddComponent<Button>();
        retry.transition=Selectable.Transition.None;
        retry.onClick.AddListener(()=>SceneManager.LoadScene(scene));
        retry.interactable=false;
    }

    void LoadScene(string name)
    {
        scene = name;
        status = "";
        selectedIndex = 0;
        page = 0;
        revision++;
        api = MonsterWarsApiClient.Ensure();
        petSprites = Resources.Load<PetSpriteCatalog>("MonsterWarsPetSpriteCatalog");
        if (scene == "MainMenu")
        {
            if (!api.IsAuthenticated)
            {
                SetWalletDisplay("--", "--");
                return;
            }

            MountBook(true);
            if (!ApplyWalletCache()) SetWalletDisplay("--", "--");
            StartCoroutine(Fetch("/api/me",raw=>ApplyMainMenuProfile(raw)));
            StartCoroutine(LoadPets());
            api.Prefetch("/api/inventory","/api/achievements");
            return;
        }
        if (!api.IsAuthenticated) { ShowStatus("Hãy đăng nhập để tải dữ liệu."); return; }

        if (scene == "ProfileScene") StartCoroutine(LoadProfile());
        else if (scene == "PlayerScene") { MountBook(false); StartCoroutine(LoadPets()); }
        else if (scene == "QuestScene") { BindPager(); BindClaimButton(); StartCoroutine(LoadQuests()); }
        else if (scene == "AchievementScene") { BindPager(); BindClaimButton(); StartCoroutine(LoadAchievements()); }
        else if (scene == "InventoryScene") { category=""; StartCoroutine(LoadPets()); BindInventoryCategories(); StartCoroutine(LoadItems()); StartCoroutine(LoadInventoryWallet()); }
    }

    IEnumerator Fetch(string path, Action<string> success, bool optional=false)
    {
        int epoch=sceneEpoch;
        bool cached=api.TryGetCachedResponse(path,out var previous);
        if(cached)success(previous);
        else if(!optional && !path.Contains("?"))waitingFor.Add(path);
        return api.Request("GET",path,null,raw=>{
            if(epoch!=sceneEpoch)return;
            if(!cached || previous!=raw)success(raw);
            if(waitingFor.Remove(path) && waitingFor.Count==0 && loadingCover){
                loadingCover.SetActive(false);
                Destroy(loadingCover);
            }
        },error=>{
            if(epoch!=sceneEpoch)return;
            if(error.StartsWith("401:")){HandleApiError(error);return;}
            if(waitingFor.Contains(path) && loadingCover){
                loadingLabel.text="Không tải được dữ liệu. Nhấn để thử lại.";
                loadingCover.GetComponentInChildren<Button>().interactable=true;
            }else if(!optional && !cached)HandleApiError(error);
        });
    }

    IEnumerator LoadProfile()
    {
        StartCoroutine(LoadPets());
        yield return Fetch("/api/me", raw =>
        {
            var x = JsonUtility.FromJson<ProfileResult>(raw);
            if (x?.profile == null) { ShowStatus("Không đọc được hồ sơ."); return; }
            long.TryParse(x.profile.totalExp, out var totalExp);
            SetText("NameText", string.IsNullOrEmpty(x.profile.displayName) ? x.user?.username : x.profile.displayName);
            SetText("CharName", string.IsNullOrEmpty(x.profile.displayName) ? x.user?.username : x.profile.displayName);
            SetText("LevelText", "Lv." + x.profile.level);
            ApplyWallet(x.profile);
            SetText("StatRank", "Hạng: " + (x.profile.rank ?? "Đồng III"));
            SetText("StatPets", $"Thú sở hữu: {x.stats?.petsOwned ?? 0}");
            SetText("StatAchievement", $"Thành tựu: {x.stats?.achievementsUnlocked ?? 0} / {x.stats?.achievementsTotal ?? 0}");
            SetText("StatWins", $"Trận thắng: {x.stats?.totalWins ?? 0}");
            SetText("StatKills", $"Quái đã hạ: {x.stats?.totalKills ?? 0}");
            SetText("StatScore", $"Tổng EXP: {totalExp:N0}");
            SetText("StatPlayTime", $"Thời gian chơi: {FormatPlayTime(x.stats?.totalPlaytimeSec ?? 0)}");
            SetText("StatBestMap", "Map cao nhất: " + (x.stats?.bestMapName ?? "Chưa có"));
            SetText("StatBestTime", (x.stats?.bestTimeSec ?? 0) > 0
                ? "Kỷ lục: " + TimeSpan.FromSeconds(x.stats.bestTimeSec).ToString(@"mm\:ss")
                : "Kỷ lục: --:--");
            SetText("StatMap", "Khu vực: " + (x.stats?.currentMapName ?? "Chưa có"));
        });
    }

    bool ApplyMainMenuProfile(string raw)
    {
        if (!TryParseProfile(raw, out var x)) return false;
        string displayName = string.IsNullOrEmpty(x.profile.displayName) ? x.user?.username : x.profile.displayName;
        SetText("NameText", displayName);
        ApplyWallet(x.profile);

        MainMenuMapSelector.RestoreServerSelection(x.profile.lastMapId);
        return true;
    }

    IEnumerator RefreshWallet()
    {
        yield return Fetch("/api/me", raw =>
        {
            var x = JsonUtility.FromJson<ProfileResult>(raw);
            if (x?.profile != null) ApplyWallet(x.profile);
        });
    }

    IEnumerator LoadPets()
    {
        yield return Fetch("/api/pets", raw =>
        {
            var x = JsonUtility.FromJson<PetList>(raw);
            look=x?.appearance??new Look();
            pets.Clear();
            if (x?.pets != null) pets.AddRange(x.pets);
            selectedPetId=x?.selectedUserPetId ?? 0;
            if (scene == "PlayerScene") RenderPetList();
            else if(scene=="InventoryScene"){if(itemPreview && itemPreview.enabled && items.Count>selectedIndex && selectedIndex>=0)SelectItem(selectedIndex);}
            else ApplySelectedPet();
        });
    }

    IEnumerator LoadQuests()
    {
        yield return Fetch("/api/quests", raw =>
        {
            var x = JsonUtility.FromJson<QuestList>(raw);
            quests.Clear();
            if (x?.quests != null) quests.AddRange(x.quests);
            RenderQuestPage();
        });
    }

    IEnumerator LoadAchievements()
    {
        yield return Fetch("/api/achievements", raw =>
        {
            var x = JsonUtility.FromJson<AchievementList>(raw);
            achievements.Clear();
            if (x?.achievements != null) achievements.AddRange(x.achievements);
            RenderAchievementPage();
        });
    }

    IEnumerator LoadItems()
    {
        string tabAtRequest=category;
        yield return Fetch(category==""?"/api/inventory":"/api/inventory?category=" + category, raw =>
        {
            if(tabAtRequest!=category || scene!="InventoryScene")return;
            var x = JsonUtility.FromJson<ItemList>(raw);
            items.Clear();
            if (x?.items != null) items.AddRange(x.items);
            RenderInventory();
        });
    }

    IEnumerator LoadInventoryWallet()
    {
        yield return Fetch("/api/me", raw =>
        {
            var x = JsonUtility.FromJson<ProfileResult>(raw);
            if (x?.profile == null) return;
            ApplyWallet(x.profile);
        });
    }

    bool ApplyWalletCache()
    {
        if (!PlayerPrefs.HasKey("mw.wallet.gold") || !PlayerPrefs.HasKey("mw.wallet.gems"))
            return ApplyWalletFromCachedProfile();
        string cachedGold = PlayerPrefs.GetString("mw.wallet.gold", "");
        if (string.IsNullOrEmpty(cachedGold))
            cachedGold = PlayerPrefs.GetInt("mw.wallet.gold").ToString(CultureInfo.InvariantCulture);
        if (!ulong.TryParse(cachedGold, NumberStyles.Integer, CultureInfo.InvariantCulture, out var goldValue))
        {
            Debug.LogWarning("Cached wallet gold could not be parsed; trying the cached /api/me profile.");
            return ApplyWalletFromCachedProfile();
        }
        string gold = goldValue.ToString("N0");
        string gems = PlayerPrefs.GetInt("mw.wallet.gems").ToString("N0");
        SetWalletDisplay(gold, gems);
        return true;
    }

    void ApplyWallet(Profile profile)
    {
        if (profile == null) return;
        if (!ulong.TryParse(profile.gold, NumberStyles.Integer, CultureInfo.InvariantCulture, out var gold))
        {
            Debug.LogWarning("/api/me returned a missing or invalid profile.gold value; keeping the last valid wallet cache.");
            return;
        }
        string value=gold.ToString(CultureInfo.InvariantCulture);
        if(PlayerPrefs.GetString("mw.wallet.gold","")!=value || PlayerPrefs.GetInt("mw.wallet.gems",-1)!=profile.gems){
            PlayerPrefs.SetString("mw.wallet.gold",value);
            PlayerPrefs.SetInt("mw.wallet.gems",profile.gems);
            PlayerPrefs.Save();
        }
        SetWalletDisplay(gold.ToString("N0"), profile.gems.ToString("N0"));
    }

    bool ApplyWalletFromCachedProfile()
    {
        if (!api.TryGetCachedResponse("/api/me", out var raw) || !TryParseProfile(raw, out var cached) || cached.profile == null)
            return false;
        ApplyWallet(cached.profile);
        return PlayerPrefs.HasKey("mw.wallet.gold") && PlayerPrefs.HasKey("mw.wallet.gems");
    }

    static bool TryParseProfile(string raw, out ProfileResult result)
    {
        result = null;
        try { result = JsonUtility.FromJson<ProfileResult>(raw); }
        catch (Exception e) { Debug.LogWarning("Could not parse cached/API /api/me response: " + e.Message); }
        return result?.profile != null;
    }

    void SetWalletDisplay(string gold, string gems)
    {
        TMP_Text coin = FindText("CoinText") ?? FindText("CoinText ");
        TMP_Text gem = FindText("GemText");
        if (coin != null) coin.text = gold;
        if (gem != null) gem.text = gems;
    }

    void RenderPetList()
    {
        var oldGeneratedRoot = FindRect("ProfileBG");
        if (oldGeneratedRoot != null) ClearGenerated(oldGeneratedRoot, "ApiPet_");
        var group = FindRect("ListGroup");
        if (group != null)
        {
            int slotCount = group.childCount;
            int previewIndex = pets.Exists(p => p.code == "FrostCub") ? -1 : pets.Count;
            for (int i = 0; i < slotCount; i++)
            {
                var slot = group.GetChild(i);
                bool owned = i < pets.Count;
                bool locked = i == previewIndex;
                var avatar = slot.Find("AvatarMask/AvatarImage")?.GetComponent<Image>();
                var name = slot.Find("NameText")?.GetComponent<TMP_Text>();
                var level = slot.Find("LevelText")?.GetComponent<TMP_Text>();
                var button = slot.GetComponent<Button>();

                if (avatar != null)
                {
                    avatar.enabled = owned || locked;
                    avatar.sprite = owned ? PetForms.Get(pets[i].code, pets[i].evolutionStage)
                        : locked ? PetForms.Get("FrostCub", 1) : null;
                    avatar.color = locked ? new Color(.78f, .87f, 1f, .65f) : PetForms.Tint(look.skin);
                }
                if (name != null)
                {
                    name.text = owned ? DisplayPetName(pets[i]) : locked ? "Bạch Hổ Băng" : "";
                    name.color = owned && pets[i].id == selectedPetId ? goldInk : locked ? new Color(.67f,.82f,1f) : Color.white;
                }
                if (level != null) level.text = owned ? $"Lv.{pets[i].level}   EXP {pets[i].exp}"
                    : locked ? "Mở khi thắng Băng nguyên" : "";

                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                    button.interactable = owned;
                    if (owned)
                    {
                        int index = i;
                        button.onClick.AddListener(() => SelectPetAt(index));
                    }
                }

            }
        }
        Pet selected = pets.Find(p => p.id == selectedPetId) ?? (pets.Count > 0 ? pets[0] : null);
        if (selected != null)
        {
            if (selectedPetId == 0) selectedPetId=selected.id;
            SetText("CharName","");
            SetText("CharLevel","");
            SetText("TitleText", "THÚ CỦA TÔI");
            var skill = selected.skills != null && selected.skills.Length > 0 ? selected.skills[skillPage % selected.skills.Length] : null;
            ApplyPetSprite(FindRect("Image"), selected);
            if(skill!=null)RenderPetDetails(selected,skill);
            Button equip = FindButton("EquipButton");
            if (equip != null) { equip.onClick.RemoveAllListeners(); equip.onClick.AddListener(() => SelectPetAt(pets.IndexOf(selected))); }
            Button evolve = FindButton("EvolveButton");
            if (evolve != null)
            {
                evolve.onClick.RemoveAllListeners();
                evolve.interactable = true;
                evolve.onClick.AddListener(() => PreviewForm(selected));
            }
        }
        else ShowStatus("Tài khoản chưa có thú.");
    }

    IEnumerator UpgradeSkill(Pet pet,PetSkill skill)
    {
        if(upgrading)yield break;
        upgrading=true;
        bool ok=false;
        yield return api.Request("POST",$"/api/pets/{pet.id}/skills/{skill.skillId}/upgrade","{}",_=>ok=true,
            message=>{if(overlay && scene=="PlayerScene")ErrorPage(message);else HandleApiError(message);});
        upgrading=false;
        if(ok){yield return LoadPets();yield return RefreshWallet();}
    }

    void ApplySelectedPet()
    {
        Pet selected = pets.Find(p => p.id == selectedPetId) ?? (pets.Count > 0 ? pets[0] : null);
        if (selected == null) return;
        if (selectedPetId == 0) selectedPetId=selected.id;
        if (scene == "MainMenu")
        {
            SetText("CharName", DisplayPetName(selected));
            SetText("CharLevel", "Lv." + selected.level);
            var level=FindText("LevelText");
            if(level){
                string exp=selected.expToNext>0?$"{selected.exp}/{selected.expToNext}":"MAX";
                level.text=$"Lv.{selected.level} · EXP {exp} · Tiến hóa {selected.evolutionStage}";
                level.enableAutoSizing=true;
                level.fontSizeMin=11;
                level.fontSizeMax=22;
                level.rectTransform.anchoredPosition=new Vector2(351,-101);
                level.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,269);
                var name=FindText("NameText");
                if(name){
                    name.rectTransform.anchoredPosition=new Vector2(351,-60);
                    name.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,269);
                    name.textWrappingMode=TextWrappingModes.NoWrap;
                    name.overflowMode=TextOverflowModes.Ellipsis;
                }
                level.textWrappingMode=TextWrappingModes.NoWrap;
            }
            ApplyPetSprite(FindRect("CharacterGroup"), selected);
            ApplyPetSprite(FindRect("ImageAvatar"), selected);
        }
        else if (scene == "ProfileScene")
        {
            ApplyPetSprite(FindRect("CharacterGroup"), selected);
            SetImageSprite(FindRect("AvatarImage"), selected);
        }
        else if (scene.StartsWith("GamePlayMap", StringComparison.Ordinal))
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            var renderer = player != null ? player.GetComponent<SpriteRenderer>() : null;
            if (renderer != null && petSprites != null) renderer.sprite = PetForms.Get(selected.code,selected.evolutionStage);
        }
    }

    void ApplyPetSprite(Transform root, Pet pet)
    {
        if (root == null || pet == null || petSprites == null) return;
        Sprite sprite = PetForms.Get(pet.code,pet.evolutionStage);
        if (sprite == null) return;
        var images = root.GetComponentsInChildren<Image>(true);
        foreach (var image in images)
        {
            if ((image.sprite && image.sprite.name.StartsWith("Form_")) || image.sprite == petSprites.dragon || image.sprite == petSprites.wolf || image.sprite == petSprites.carnivorousPlant)
                {image.sprite = sprite;image.color=PetForms.Tint(look.skin);image.preserveAspect=true;}
        }
    }

    void SetImageSprite(Transform root, Pet pet)
    {
        if (root == null || pet == null || petSprites == null) return;
        var image = root.GetComponent<Image>() ?? root.GetComponentInChildren<Image>(true);
        var sprite = PetForms.Get(pet.code,pet.evolutionStage);
        if (image != null && sprite != null)
        {
            image.sprite = sprite;
            image.color=PetForms.Tint(look.skin);
            image.preserveAspect = true;
        }
    }

    void SelectPetAt(int index)
    {
        if (index < 0 || index >= pets.Count) return;
        long id=pets[index].id;
        StartCoroutine(api.Request("PUT", "/api/pets/selected", JsonUtility.ToJson(new SelectPet { userPetId = id }),
            _ => { selectedPetId = id; RenderPetList(); }, HandleApiError));
    }

    void RenderQuestPage()
    {
        RenderRows("AchRow", quests.Count, i =>
        {
            var q = quests[i];
            return ($"{q.title}\n{q.progress}/{q.target}", () => SelectQuest(i));
        });
        if (quests.Count == 0) { ClearDetail("Chưa có nhiệm vụ."); return; }
        selectedIndex = Mathf.Clamp(selectedIndex, 0, quests.Count - 1);
        SelectQuest(selectedIndex);
        SetText("TitleText", "NHIỆM VỤ");
        SetText("PageText", $"{page + 1}/{Mathf.Max(1, Mathf.CeilToInt(quests.Count / 5f))}");
    }

    void SelectQuest(int index)
    {
        if (index < 0 || index >= quests.Count) return;
        selectedIndex = index;
        var q = quests[index];
        SetText("DetailName", q.title);
        SetText("DetailDesc", q.description);
        SetText("DetailProgress", $"{q.progress}/{q.target}");
        SetText("DetailReward", $"Thưởng: {q.reward?.gold ?? 0} vàng  •  {q.reward?.gems ?? 0} gem");
        SetProgress("DetailBar", q.target <= 0 ? 0 : (float)q.progress / q.target);
        bool claimed = q.status == "claimed";
        ConfigureClaim(q.status == "completed", claimed ? "Đã nhận" : q.status == "in_progress" ? "Chưa hoàn thành" : "Nhận thưởng",
            () => StartCoroutine(ClaimQuest(q.id)));
    }

    void RenderAchievementPage()
    {
        RenderRows("AchRow", achievements.Count, i =>
        {
            var a = achievements[i];
            return ($"{a.nameVi}\n{a.progress}/{a.target}", () => SelectAchievement(i));
        });
        if (achievements.Count == 0) { ClearDetail("Chưa có thành tựu."); return; }
        selectedIndex = Mathf.Clamp(selectedIndex, 0, achievements.Count - 1);
        SelectAchievement(selectedIndex);
        SetText("TitleText", "THÀNH TỰU");
        SetText("PageText", $"{page + 1}/{Mathf.Max(1, Mathf.CeilToInt(achievements.Count / 5f))}");
    }

    void SelectAchievement(int index)
    {
        if (index < 0 || index >= achievements.Count) return;
        selectedIndex = index;
        var a = achievements[index];
        SetText("DetailName", a.nameVi);
        SetText("DetailDesc", a.description);
        SetText("DetailProgress", $"{a.progress}/{a.target}");
        SetText("DetailReward", $"Thưởng: {a.reward?.gold ?? 0} vàng  •  {a.reward?.gems ?? 0} gem");
        SetProgress("DetailBar", a.target <= 0 ? 0 : (float)a.progress / a.target);
        ConfigureClaim(a.unlocked && !a.claimed, a.claimed ? "Đã nhận" : "Nhận thưởng", () => StartCoroutine(ClaimAchievement(a.id)));
    }

    void RenderRows(string prefix, int count, Func<int, (string label, Action click)> get)
    {
        int start = page * 5;
        for (int slot = 0; slot < 5; slot++)
        {
            var row = GameObject.Find(prefix + (slot + 1));
            if (row == null) continue;
            var button = row.GetComponent<Button>();
            if (button == null) continue;
            button.onClick.RemoveAllListeners();
            int index = start + slot;
            if (index >= count)
            {
                SetRowText(row, "");
                button.interactable = false;
                continue;
            }
            button.interactable = true;
            var data = get(index);
            SetRowText(row, data.label);
            button.onClick.AddListener(() => data.click());
        }
    }

    void SetRowText(GameObject row, string value)
    {
        var label = row.GetComponentInChildren<TMP_Text>(true);
        if (label == null)
        {
            var rect = row.GetComponent<RectTransform>();
            var labelObject = new GameObject("ApiRowText", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(row.transform, false);
            var r = labelObject.GetComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(24, 8); r.offsetMax = new Vector2(-24, -8);
            label = labelObject.GetComponent<TMP_Text>();
            label.font = TMP_Settings.defaultFontAsset; label.fontSize = 28; label.color = Color.white;
            label.alignment = TextAlignmentOptions.MidlineLeft; label.textWrappingMode = TextWrappingModes.NoWrap;
            label.enableAutoSizing = true; label.fontSizeMin = 18; label.fontSizeMax = 28;
        }
        label.text = value;
    }

    void BindClaimButton()
    {
        var button = FindButton("DetailClaimButton");
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            var colors = button.colors;
            colors.normalColor = new Color(0.02f, 0.38f, 0.88f, 0.96f);
            colors.highlightedColor = new Color(0.07f, 0.62f, 1f, 1f);
            colors.pressedColor = new Color(0.03f, 0.22f, 0.62f, 1f);
            colors.selectedColor = colors.normalColor;
            colors.disabledColor = Color.white;
            button.colors = colors;
            var image = button.GetComponent<Image>();
            if (claimButtonBackground == null) claimButtonBackground = Resources.Load<Sprite>("ClaimButtonBackground");
            if (image != null)
            {
                if (claimButtonBackground != null)
                {
                    image.sprite = claimButtonBackground;
                    image.type = Image.Type.Simple;
                    image.preserveAspect = false;
                }
                image.color = Color.white;
            }
            var label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.color = Color.white;
        }
    }

    void ConfigureClaim(bool enabled, string label, Action action)
    {
        var button = FindButton("DetailClaimButton");
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.interactable = enabled;
        var image = button.GetComponent<Image>();
        if (image != null) image.color = Color.white;
        var text = button.GetComponentInChildren<TMP_Text>(true);
        if (text != null) { text.text = label; text.color = Color.white; }
        if (enabled) button.onClick.AddListener(() => action());
    }

    void BindPager()
    {
        var prev = FindButton("PrePage");
        var next = FindButton("NextPage");
        if (prev != null) { prev.onClick.RemoveAllListeners(); prev.onClick.AddListener(() => ChangePage(-1)); }
        if (next != null) { next.onClick.RemoveAllListeners(); next.onClick.AddListener(() => ChangePage(1)); }
    }

    void ChangePage(int delta)
    {
        int count = scene == "QuestScene" ? quests.Count : achievements.Count;
        int pages = Mathf.Max(1, Mathf.CeilToInt(count / 5f));
        page = (page + delta + pages) % pages;
        selectedIndex = page * 5;
        if (scene == "QuestScene") RenderQuestPage(); else RenderAchievementPage();
    }

    IEnumerator ClaimQuest(int id)
    {
        yield return api.Request("POST", "/api/quests/" + id + "/claim", "{}", _ =>
        {
            status = "Đã nhận thưởng";
            StartCoroutine(LoadQuests());
            StartCoroutine(RefreshWallet());
        }, HandleApiError);
    }

    IEnumerator ClaimAchievement(int id)
    {
        yield return api.Request("POST", "/api/achievements/" + id + "/claim", "{}", _ =>
        {
            status = "Đã nhận thưởng";
            StartCoroutine(LoadAchievements());
            StartCoroutine(RefreshWallet());
        }, HandleApiError);
    }

    void BindInventoryCategories()
    {
        BindCategory("CatAll", "");
        BindCategory("CatConsume", "consumable");
        BindCategory("CatEquip", "equipment");
        BindCategory("CatStone", "evolution_stone");
        BindCategory("CatMaterial", "material");
    }

    void BindCategory(string buttonName, string value)
    {
        var button = FindButton(buttonName);
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => { category = value; StartCoroutine(LoadItems()); });
    }

    Image itemPreview;
    void RenderInventory()
    {
        var background = FindRect("InventoryBG");
        if (background == null) return;
        SetOverlayText("ApiItemDetailName", "Chọn vật phẩm");
        SetOverlayText("ApiItemDetailDesc", "Thông tin vật phẩm");
        var use = FindButton("UseButton");
        if (use != null)
        {
            use.onClick.RemoveAllListeners();
            use.interactable = false;
            var label = use.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.text = "DÙNG";
        }
        if(!itemPreview){
            var go=new GameObject("ItemPreview",typeof(RectTransform),typeof(Image));
            go.transform.SetParent(background,false);
            itemPreview=go.GetComponent<Image>();
            itemPreview.preserveAspect=true;
            itemPreview.raycastTarget=false;
            itemPreview.rectTransform.anchorMin=new Vector2(.79f,.565f);
            itemPreview.rectTransform.anchorMax=new Vector2(.95f,.75f);
            itemPreview.rectTransform.offsetMin=itemPreview.rectTransform.offsetMax=Vector2.zero;
        }
        itemPreview.enabled=false;
        Transform root = background.Find("ApiItemSlots");
        if (root == null)
        {
            var holder = new GameObject("ApiItemSlots", typeof(RectTransform));
            holder.transform.SetParent(background, false); root = holder.transform;
            var holderRect = holder.GetComponent<RectTransform>();
            holderRect.anchorMin = Vector2.zero; holderRect.anchorMax = Vector2.one; holderRect.offsetMin = Vector2.zero; holderRect.offsetMax = Vector2.zero;
        }
        for (int i = root.childCount - 1; i >= 0; i--){root.GetChild(i).gameObject.SetActive(false);Destroy(root.GetChild(i).gameObject);}
        int count = Mathf.Min(items.Count, 24);
        for (int i = 0; i < count; i++)
        {
            var item = items[i];
            int index = i;
            int col = i % 6, row = i / 6;
            // Coordinates match the six-by-four slots drawn in BGBag.png.
            var center=new Vector2(.277f+.083f*col,.675f-.142f*row);
            var slot=CreateTextHitArea(root,"ApiItem_"+i,item.equipped?"Đang đeo":"×"+item.quantity,
                center-new Vector2(.036f,.059f),center+new Vector2(.036f,.059f),18);
            var icon=new GameObject("Icon",typeof(RectTransform),typeof(Image)).GetComponent<Image>();
            icon.transform.SetParent(slot.transform,false);
            icon.sprite=Resources.Load<BattleCatalog>("BattleCatalog").Icon(item.code);
            icon.enabled=icon.sprite!=null;icon.preserveAspect=true;icon.raycastTarget=false;
            icon.rectTransform.anchorMin=new Vector2(.05f,.24f);icon.rectTransform.anchorMax=new Vector2(.95f,1);
            icon.rectTransform.offsetMin=icon.rectTransform.offsetMax=Vector2.zero;
            var caption=slot.GetComponentInChildren<TMP_Text>();
            caption.rectTransform.anchorMax=new Vector2(1,.28f);
            if(item.equipped)caption.color=goldInk;
            slot.onClick.AddListener(() => SelectItem(index));
        }
        OverlayText(background, "ApiItemDetailName", new Vector2(0.77f, 0.48f), new Vector2(0.97f, 0.55f), "Chọn vật phẩm", 22);
        OverlayText(background, "ApiItemDetailDesc", new Vector2(0.77f, 0.31f), new Vector2(0.97f, 0.45f), "Thông tin vật phẩm", 18);
        var useButton = FindButton("UseButton");
        if (useButton == null)
        {
            var createdUseButton = CreateTextHitArea(background, "UseButton", "DÙNG", new Vector2(0.775f, 0.17f), new Vector2(0.96f, 0.24f), 23);
            var bg=createdUseButton.GetComponent<Image>();
            bg.sprite=Resources.Load<Sprite>("ClaimButtonBackground");bg.color=Color.white;
            createdUseButton.interactable=false;
        }
    }

    void SelectItem(int index)
    {
        if (index < 0 || index >= items.Count) return;
        selectedIndex = index;
        var item = items[index];
        itemPreview.sprite=Resources.Load<BattleCatalog>("BattleCatalog").Icon(item.code);
        itemPreview.enabled=itemPreview.sprite!=null;
        SetOverlayText("ApiItemDetailName", item.nameVi);
        SetOverlayText("ApiItemDetailDesc", item.description);
        var use = FindButton("UseButton");
        if (use != null)
        {
            use.onClick.RemoveAllListeners();
            bool maxed=pets.Find(p=>p.id==selectedPetId)?.level>=100;
            use.interactable = (item.effectType == "grant_exp" && !maxed) || item.category=="equipment";
            var label = use.GetComponentInChildren<TMP_Text>(true);
            if(item.category=="equipment"){
                SetOverlayText("ApiItemDetailDesc",item.slot+" • "+item.description);
                if(label)label.text=item.equipped?"THÁO":"TRANG BỊ";
                use.onClick.AddListener(()=>{use.interactable=false;StartCoroutine(EquipItem(item,false));});
                return;
            }
            if (label != null) label.text = item.effectType == "grant_exp" ? (maxed?"TỐI ĐA":"DÙNG") : "TRONG TRẬN";
            use.onClick.AddListener(() => StartCoroutine(UseItemAt(index)));
        }
    }

    IEnumerator UseItemAt(int index)
    {
        if (index < 0 || index >= items.Count) yield break;
        var item = items[index];
        if (item.effectType != "grant_exp") { ShowStatus("Vật phẩm này chỉ dùng được trong trận."); yield break; }
        if (pets.Count == 0) yield return LoadPets();
        long petId = selectedPetId;
        if (petId == 0 && pets.Count > 0) petId=pets[0].id;
        if (petId == 0) { ShowStatus("Cần có thú để dùng vật phẩm."); yield break; }
        yield return api.Request("POST", "/api/inventory/use", JsonUtility.ToJson(new UseItem { itemCode = item.code, quantity = 1, userPetId = petId }),
            _ => { StartCoroutine(LoadItems());StartCoroutine(LoadPets()); }, HandleApiError);
    }

    Button CreateTextHitArea(Transform parent, string objectName, string value, Vector2 anchorMin, Vector2 anchorMax, float fontSize, Vector2? size = null)
    {
        var go = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        if (size.HasValue && anchorMin == anchorMax) rect.sizeDelta = size.Value;
        var image = go.GetComponent<Image>(); image.color = new Color(1, 1, 1, 0); image.raycastTarget = true;
        var labelObject = new GameObject("Content", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(go.transform, false);
        var textRect = labelObject.GetComponent<RectTransform>(); textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(3, 3); textRect.offsetMax = new Vector2(-3, -3);
        var text = labelObject.GetComponent<TMP_Text>(); text.font = TMP_Settings.defaultFontAsset; text.text = value;
        text.fontSize = fontSize; text.color = Color.white; text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.Normal; text.enableAutoSizing = true; text.fontSizeMin = 12; text.fontSizeMax = fontSize;
        var button = go.GetComponent<Button>(); button.transition = Selectable.Transition.None; button.targetGraphic = image;
        return button;
    }

    void OverlayText(RectTransform parent, string objectName, Vector2 min, Vector2 max, string value, float fontSize)
    {
        var existing = parent.Find(objectName);
        if (existing != null)
        {
            var existingText = existing.GetComponent<TMP_Text>();
            if (existingText != null) { existingText.text = value; return; }
        }
        var go = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>(); rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        var text = go.GetComponent<TMP_Text>(); text.font = TMP_Settings.defaultFontAsset; text.text = value;
        text.fontSize = fontSize; text.color = Color.white; text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.Normal; text.enableAutoSizing = true; text.fontSizeMin = 12; text.fontSizeMax = fontSize;
    }

    void SetOverlayText(string objectName, string value)
    {
        var go = GameObject.Find(objectName);
        var text = go != null ? go.GetComponent<TMP_Text>() : null;
        if (text != null) text.text = value ?? "";
    }

    void ClearGenerated(Transform parent, string prefix)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
            if (parent.GetChild(i).name.StartsWith(prefix, StringComparison.Ordinal)) Destroy(parent.GetChild(i).gameObject);
    }

    void ClearDetail(string message)
    {
        SetText("DetailName", message); SetText("DetailDesc", ""); SetText("DetailProgress", ""); SetText("DetailReward", "");
        ConfigureClaim(false, "Nhận thưởng", null);
    }

    void SetProgress(string name, float progress)
    {
        var go = GameObject.Find(name);
        var image = go != null ? go.GetComponent<Image>() : null;
        if (image != null && image.type == Image.Type.Filled) image.fillAmount = Mathf.Clamp01(progress);
    }

    void ShowStatus(string message)
    {
        status = message ?? "";
        if (!string.IsNullOrEmpty(status))
        {
            var description = FindText("DetailDesc");
            if (description != null) description.text = string.IsNullOrEmpty(description.text) ? status : description.text + "\n" + status;
            else SetText("TitleText", status);
        }
    }

    void HandleApiError(string message)
    {
        ShowStatus(message);
        if (!string.IsNullOrEmpty(message) && message.StartsWith("401:", StringComparison.Ordinal))
        {
            api.Logout();
            SceneManager.LoadScene("LoadingScene");
        }
    }

    static string DisplayPetName(Pet pet) => string.IsNullOrEmpty(pet.nickname) ? (pet.stageName ?? pet.nameVi ?? pet.code) : pet.nickname;
    static string FormatPlayTime(int seconds) => seconds < 3600
        ? TimeSpan.FromSeconds(seconds).ToString(@"m\m\ ss\s")
        : TimeSpan.FromSeconds(seconds).ToString(@"h\h\ mm\m");
    static GameObject FindObject(string name) => GameObject.Find(name);
    static RectTransform FindRect(string name) { var go = FindObject(name); return go != null ? go.GetComponent<RectTransform>() : null; }
    static Button FindButton(string name) { var go = FindObject(name); return go != null ? go.GetComponent<Button>() : null; }
    static TMP_Text FindText(string name) { var go = FindObject(name); return go != null ? go.GetComponent<TMP_Text>() ?? go.GetComponentInChildren<TMP_Text>(true) : null; }
    static void SetText(string name, string value) { var text = FindText(name); if (text != null && value != null) text.text = value; }
}
