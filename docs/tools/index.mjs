// Run from the repository root with node docs/tools/index.mjs
import fs from 'node:fs';
import path from 'node:path';
import {execFileSync} from 'node:child_process';
const read=p=>fs.readFileSync(p,'utf8').replace(/\r/g,'');
const files=execFileSync('git',['ls-files','-z'],{encoding:'utf8'}).split('\0').filter(f=>f&&!f.startsWith('docs/'));
for(const f of execFileSync('git',['ls-files','--others','--exclude-standard','-z','--','Assets/Scripts','monster-wars-api/src','monster-wars-api/prisma'],{encoding:'utf8'}).split('\0'))
 if(/\.(cs|js|cs\.meta)$/.test(f)&&!files.includes(f))files.push(f);
const base=f=>path.basename(f,path.extname(f));
const dict=s=>Object.fromEntries(s.split('\n').map(l=>l.split('|')));
const scripts=dict("ArenaConnection|Kết nối WebSocket có xác thực, gửi thao tác, đọc trạng thái mới nhất và đo độ trễ.\nDragonCast|Đồng bộ khung hình, hướng đòn, âm thanh và thời điểm gây sát thương cho bốn chiêu Rồng.\nArenaPanel|Cho phép tạo phòng hoặc nhập mã, ghép trận và xem lịch sử cùng bảng xếp hạng theo tháng.\nProgressionPanel|Lựa chọn độ khó, skin, danh hiệu, hào quang và xác nhận cường hóa.\nPetDetails|Hiện thuộc tính, chuyển chiêu và so sánh chỉ số trước và sau khi nâng.\nApiSessionTools|Xóa phiên API cục bộ trong Editor để thử lại đăng nhập. Không xóa tài khoản trên MySQL.\nBiomeMapBuilder|Dựng địa hình sa mạc và tuyết theo chiều rộng rừng. Kiểm tra prefab, vị trí platform và collider sau khi chạy.\nForestMapBuilder|Tách mảnh ảnh rừng, bố trí nền, nền đất và vật trang trí. Có thể ghi lại tài nguyên đã chỉnh tay.\nForestMapIntegration|Ghép rừng thiết kế với GamePlayMap1 đang có. Đối chiếu camera và điểm xuất phát sau khi ghép.\nGamePlayMap1GameplaySetup|Thiết lập đối tượng gameplay cho bản đồ đầu. Kiểm tra thay đổi YAML trước khi giữ kết quả.\nMainMenuMapHitAreaSetup|Lưu vùng nhận click cho ba thẻ map. Dùng khi thay đổi kích thước hoặc vị trí thẻ.\nPetPrefabGenerator|Sinh prefab trưng bày thú. Dùng riêng với đối tượng chiến đấu có điều khiển và vật lý.\nWindowsRelease|Lấy scene bật trong Build Settings, kiểm tra scene mở đầu rồi build Windows x64. Đọc Logs/WindowsRelease.txt nếu lỗi.\nBeamEffect|Điều khiển hiệu ứng dạng tia theo hướng tung chiêu. Trong BattleSession, script trên bản sao hiệu ứng bị tắt khi tái sử dụng hình ảnh.\nPlayerSkills|Bộ Skill cũ chứa effectPrefab, spawnPoint, Animator và hồi chiêu. Khi sửa phím H J K L của bản build, xem SkillManager và BattleHud.\nSkillEffect|Hành vi gốc của prefab kỹ năng. BattleSession.Release tự xử lý trúng đòn, tránh tính sát thương lần thứ hai ở prefab.\nSkillManager|Đọc hotkey từng SkillSlot. Trong GamePlayMap, Awake thêm BattleSession, thao tác cast chuyển sang BattleSession.Cast.\nApiSceneController|Theo dõi sceneLoaded, lấy hồ sơ, thú, túi đồ, nhiệm vụ và thành tựu. Tìm nhiều node bằng tên. Khi đổi tên UI phải sửa cả hàm tìm.\nFieldGuide|Phần của ApiSceneController tạo Sổ tay, liên kết hai chế độ mới, shop, trang bị và hộp tiến hóa. revision bỏ kết quả của trang đã đóng.\nMonsterWarsApiClient|Đối tượng dùng lại giữa scene. Ghép URL, đính kèm token, xử lý 401, làm mới phiên và cache GET theo đường dẫn.\nPetSpriteCatalog|Bảng liên kết mã thú với sprite. Kiểm tra asset MonsterWarsPetSpriteCatalog khi ảnh thú cơ bản bị thiếu.\nShop|Phần của ApiSceneController dựng lưới hàng, chọn số lượng, xem tổng tiền, gửi đơn và cập nhật ví. Giá thực do API trả về.\nBiomeBackdrop|Điều khiển phông nền của biome. Đối chiếu tham chiếu camera và renderer trong prefab bản đồ.\nCameraFollow2D|Camera bám mục tiêu 2D. Kiểm tra script thực sự gắn trên Main Camera trước khi thay đổi giới hạn.\nForestAmbient|Tạo chuyển động môi trường rừng. Kiểm tra khi cảnh nền thay đổi theo thời gian.\nForestCameraFollow|Giới hạn camera theo biên bản đồ. BattleRoute còn dùng mapMax.x để đặt đích cuối.\nBattleBag|Phần BattleHud tải túi, chọn loại và số lượng, trừ vật phẩm qua zones/consume. PvE dừng thời gian khi mở, PvP vẫn chạy.\nBattleCatalog|ScriptableObject cung cấp bộ sprite, icon, âm thanh, hiệu ứng và prefab địch. Mã của kit phải khớp API.\nBattleHud|Tạo HUD bằng code, liên kết thanh HP/MP, phím kỹ năng, trạng thái boss và bảng tạm dừng. Tìm Battle HUD khi đang Play.\nBattleRoute|Xác định mặt đất, vùng di chuyển, bẫy, mốc chặn và điểm spawn. Khi kẹt ở một tọa độ, kiểm tra Left và Right trước.\nBattleSession|Điều phối vòng đời PvE và chế độ đặc biệt. Nhận dữ liệu trận, chuẩn bị thú, phát chiêu, chạy đợt quái và gửi kết quả.\nBattleSkin|Phần BattleHud tạo viền, thông báo, hộp hồi sinh và kết quả. Arrange đặt lại vị trí và callback của nút.\nBattleSpellArt|Phần BattleSession tạo texture phép và hào quang theo biome, dọn tài nguyên khi hủy trận.\nBattleSupplies|Phần BattleSession quản lý rương dọc đường, trái dùng nhanh, combo, âm thanh, checkpoint và hồi sinh.\nBattleZones|Phần BattleSession xử lý rương có quái canh và PvP. Duel gửi lệnh, ShowRound dựng trạng thái trả về, DuelFx hiển thị chiêu.\nCrystalField|Ghi tên chế độ rồi chuyển sang GamePlayMap1. TakeMode lấy tên đúng một lần để tránh áp dụng sang trận thường.\nDamagePopup|Hiện số sát thương, hồi máu và chữ nổi tại tọa độ thế giới. Số hiển thị xuất phát từ lời gọi Spawn.\nEnemyAI|Khởi tạo địch từ Spawn, nhận Strike, xử lý choáng, chậm và sát thương theo thời gian. Địch chết được ẩn để tái sử dụng.\nEnemyPatterns|Phần EnemyAI chọn đòn theo loài, báo vùng nguy hiểm, tấn công rồi nghỉ. Kiểm tra Pattern và TickPattern khi sửa boss.\nEnemySpawner|Bộ sinh địch độc lập. BattleSession.Awake vô hiệu hóa bộ này để tránh sinh trùng với Waves.\nGameManager|Luồng quản lý thắng thua cũ. Trong trận dùng BattleSession, component này bị vô hiệu hóa khi khởi tạo.\nGameplayDoctor|Tiện ích chẩn đoán trong debug build. Kiểm tra tag Player, collider và ghi trạng thái ra Console.\nHealth|Giữ HP hiện tại và tối đa. TakeDamage phát sự kiện sát thương và chết, Heal cộng máu, Sync nhận HP từ PvP.\nMana|Quản lý MP, hồi theo thời gian và TrySpend. Trong PvP giá trị hiển thị lấy từ máy chủ.\nPetForms|Chọn sprite và mô tả nội tại theo mã thú và bậc tiến hóa. Đối chiếu PetForms.png khi thay hình.\nUIBar|Hiển thị chỉ số trên thanh UI. HUD tạo từ BattleHud có đường cập nhật riêng trong Refresh.\nWorldBar|Tạo thanh máu trong thế giới phía trên nhân vật, bù tỉ lệ cha. Kiểm tra sorting và độ lệch khi thanh bị che.\nPauseMenu|Điều khiển menu tạm dừng riêng. Kiểm tra BattleHud.Pause khi sửa giao diện chiến đấu chính.\nForestPlayerController|Điều khiển nhân vật thử nghiệm trong rừng. Phân biệt với PlayerController2D trên Player của trận chính.\nPlayerController2D|Nhận WASD, mũi tên, Space. FixedUpdate đặt vận tốc, Sweep quét bậc Ground_ và chặn cả khi Dash.\nLoadSceneButton|Chuyển scene qua nút. Kiểm tra tên đích trong Inspector và danh sách scene build.\nLoadingScreen|Điểm vào xác thực, biểu mẫu đăng nhập hoặc đăng ký, tiến độ tải và chuyển đến đích do SceneLoader lưu.\nMainMenuMapSelector|Đọc danh sách bản đồ, khôi phục lựa chọn, nhận click và chọn scene tải. Kiểm tra mã GamePlayMap và trạng thái mở khóa.\nMainMenuSettingsPanel|Khởi tạo bảng cài đặt menu lúc chạy. Quản lý âm thanh, thông tin người chơi và thao tác tài khoản.\nSceneLoader|Giữ TargetScene trong lúc chuyển qua scene loading. ConsumeTargetScene lấy rồi xóa đích, dùng fallback nếu trống.\nScreenButton|Ánh xạ ScreenId của Button sang scene. Kiểm tra target khi nút điều hướng sai.\nUIScreen|Đại diện một màn hình UI để trình quản lý điều khiển hiện và ẩn.\nUIScreenManager|Quản lý màn hình ban đầu và chuyển UI. ApiSceneController đợi một khung hình trước khi nối dữ liệu vào các node.");
const scenes=dict("LoadingScene|Cổng vào game và màn tải dùng chung. Bắt đầu Play ở đây để tạo phiên, sau đó đi MainMenu hoặc đích đã lưu.\nMainMenu|Chọn một trong ba map, xem ví và thú. Sổ tay, SHOP, Khai thác và Đấu hạng do MountBook thêm khi có phiên.\nPlayerScene|Chọn thú, xem kỹ năng, nâng cấp và tiến hóa. Bấm icon để đổi kỹ năng, đối chiếu skillPage với slotIndex.\nProfileScene|Hồ sơ tài khoản và ảnh thú. Cấp tài khoản và cấp thú thuộc hai bản ghi khác nhau.\nInventoryScene|Mở ở tab tất cả. Lọc category, dùng tinh thể hoặc đổi trang bị. Đọc RenderInventory và SelectItem.\nQuestScene|Danh sách nhiệm vụ theo kỳ. Khi không thể nhận, so sánh progress, target và status từ /api/quests.\nAchievementScene|Danh sách thành tựu dài hạn. Phân biệt trạng thái đã mở với đã nhận thưởng.\nCrystalArena|Điểm vào PvP. CrystalField chuyển sang GamePlayMap1, sau đó BattleZones.Duel đồng bộ phòng. Sân và đối thủ được dựng lúc chạy.\nCrystalMine|Điểm vào hang tài nguyên. Sau khi chuyển sang GamePlayMap1, Vaults dựng rương và quái canh theo phản hồi /api/zones/join.\nGamePlayMap1|Rừng nguyên sinh. Nấm tinh, Cóc độc và Cổ thụ. Cũng là scene nền dùng chung của hang và đấu trường.\nGamePlayMap2|Sa mạc tử địa. Bọ cạp, Hổ mang và Hoàng đế cát. Kiểm tra mở khóa sau khi thắng rừng.\nGamePlayMap3|Băng nguyên. Thú băng, Hồn tuyết và Khổng lồ băng. Kiểm tra hiệu ứng đóng băng và trạng thái sau trận cuối.\nGameLogicTest|Scene thử nghiệm gameplay, dùng để xem các đối tượng và hành vi riêng lẻ.\nGamePlayMap1_BeforeForest|Bản sao trước khi tích hợp rừng. Chỉ dùng để đối chiếu với map 1 hiện tại.\nSampleScene|Scene mẫu Unity. Xem hierarchy để so sánh với các scene đã cấu hình.\nURP2DSceneTemplate|Mẫu tạo scene URP 2D trong Settings. Dùng để kiểm tra thành phần mặc định của mẫu.");
const models=dict("RewardReceipt|Biên nhận điểm danh, boss tuần và PvP theo tài khoản, loại và kỳ hoặc mã phòng.\nUser|Tài khoản, email, mật khẩu đã băm, vai trò và trạng thái cấm.\nRefreshToken|Phiên làm mới gắn tài khoản, theo dõi hạn dùng và thu hồi.\nPlayerProfile|Ví, tên hiển thị, thú đang chọn, map cuối, điểm hạng và tổng chỉ số.\nItem|Định nghĩa vật phẩm, công dụng, độ hiếm và giới hạn xếp chồng. Giá bán trong SHOP do routes/shop.js định nghĩa.\nPet|Loài thú với chỉ số cơ bản và hệ số theo cấp.\nPetEvolution|Điều kiện lên bậc, chi phí và hệ số chỉ số theo từng loài.\nGameMap|Danh mục PvE, mã scene, phần thưởng và quan hệ mở khóa.\nMonster|Dữ liệu gốc của quái. Máu và sát thương canh rương được tính thêm ở zones.\nMapMonster|Liên kết map với loài, số lượng và nhịp sinh.\nMonsterDrop|Xác suất và số lượng rơi theo loài và vật phẩm.\nSkill|Thông số kỹ năng, mana, thời gian hồi và thông tin hiệu ứng.\nPetSkill|Gắn kỹ năng vào loài theo vị trí và bậc mở.\nUserPet|Một cá thể thuộc tài khoản, có cấp, EXP và bậc riêng.\nUserPetSkill|Cấp kỹ năng trên cá thể đã sở hữu.\nUserItem|Số lượng mỗi món trong túi và cờ equipped.\nUserMap|Tiến độ mở khóa, số lượt, số thắng và kỷ lục map của người chơi.\nGameSession|Lượt PvE với thời điểm, trạng thái và phần thưởng.\nGameSessionDrop|Vật phẩm đã nhận gắn với một lượt PvE.\nQuest|Mục tiêu, chu kỳ và phần thưởng nhiệm vụ.\nUserQuest|Tiến độ nhiệm vụ của tài khoản theo periodKey.\nAchievement|Ngưỡng tích lũy và phần thưởng thành tựu.\nUserAchievement|Trạng thái thành tựu của từng người.\nUserMonsterKill|Số lần tiêu diệt từng loài cho sổ quái.\nCurrencyLedger|Mỗi biến động coin hoặc gem, nguyên nhân, số dư sau giao dịch và mã tham chiếu.");
const routes="auth|Đăng ký và quản lý phiên|Tạo tài khoản và dữ liệu khởi đầu|Xác thực login và password, cấp cặp token|Đổi refreshToken lấy phiên mới|Thu hồi refresh token\ncatalog|Danh mục chung của game|Danh mục thú|Danh mục vật phẩm|Danh mục kỹ năng|Danh mục quái\nme|Hồ sơ người đang đăng nhập|Ví, hồ sơ và thống kê|Đổi thông tin hiển thị|Lịch sử thay đổi tiền\nachievements|Thành tựu dài hạn|Đọc tiến độ và trạng thái nhận|Nhận thưởng thành tựu theo id\nbestiary|Sổ quái|Các loài, số lần hạ, nơi xuất hiện và vật phẩm\ninventory|Quản lý đồ sở hữu|Túi đồ, có thể lọc category|Đeo hoặc tháo theo itemCode và equipped|Dùng vật phẩm cấp EXP cho userPetId|Cường hóa một trang bị đang sở hữu\nmaps|Mở khóa và bảng xếp hạng|Danh sách map cùng progress|Top 20 mùa, điểm cá nhân và 100 trận gần nhất của mùa. offset=0 là tháng hiện tại|Top điểm hạng tài khoản|Thành tích theo map\npets|Thú sở hữu và kỹ năng|Danh sách thú, chỉ số và selectedUserPetId|Chi tiết một thú sở hữu|Chọn userPetId cho trận sau|Đổi nickname|Tiêu vàng và đá tiến hóa để lên bậc|Tiêu vàng và đá cường hóa để tăng cấp kỹ năng|Lưu skin, danh hiệu và hào quang\nquests|Nhiệm vụ theo kỳ|Đọc tiến độ kỳ hiện tại|Nhận quà điểm danh hoặc boss tuần|Nhận thưởng nhiệm vụ theo id\nsessions|Trận cày cấp|Mở trận với mapId và userPetId tùy chọn|Chốt result và kills, tính thưởng, mở khóa|Lịch sử trận\nshop|Cửa hàng|Lấy profile, offers và version|Mua bằng gold hoặc gems, kiểm tra đơn và ghi sổ\nzones|Hang và đấu trường|Chọn chế độ, ghép phòng công khai, tạo hoặc nhập mã phòng riêng|Nhận rương theo room, index và defeated|Chủ động rời phòng hoặc đồng bộ HTTP cho game cũ|Tiêu vật phẩm trong room hoặc sessionId".split('\n').map(s=>s.split('|'));
const esc=s=>String(s).replaceAll('|','\\|').replaceAll('<','&lt;');
const link=(f,txt=f,n=1)=>'['+esc(txt)+']('+'../'.repeat(n)+f.split('/').map(x=>encodeURIComponent(x).replaceAll('(','%28').replaceAll(')','%29')).join('/')+')';
const code=s=>'`'+esc(s)+'`';
const table=(h,rows)=>'| '+h.join(' | ')+' |\n|'+h.map(()=>' --- ').join('|')+'|\n'+rows.map(r=>'| '+r.join(' | ')+' |').join('\n')+'\n';
const write=(file,title,body)=>{
 fs.mkdirSync(path.dirname('docs/'+file),{recursive:true});
 fs.writeFileSync('docs/'+file,'# '+title+'\n\n[← Mục lục]('+(file.includes('/')?'../':'')+'README.md)\n\n'+body.trim()+'\n');
};
const owners=new Map();
for(const f of files.filter(f=>f.endsWith('.meta'))){
 const id=read(f).match(/^guid: (\w+)/m)?.[1];
 if(id)owners.set(id,f.slice(0,-5));
}
const built=[...read('ProjectSettings/EditorBuildSettings.asset').matchAll(/enabled: 1\s+path: (.+)/g)].map(m=>m[1]);
const scriptRefs=new Map(),sceneIndex=[],prefabs=[];
const prop=(s,k)=>s.match(new RegExp('^  '+k+': *(.*)$','m'))?.[1]??'';
const ref=(s,k)=>prop(s,k).match(/fileID: (-?\d+)/)?.[1];
const getName=s=>s.match(/m_EditorClassIdentifier: (?:.*::)?([\w.]+)/)?.[1]?.split('.').pop();
const native={'073797afb82c5a1438f328866b10b3f0':'Light2D','a79441f348de89743a2939f4d699eac1':'UniversalAdditionalCameraData','fe87c0e1cc204ed48ad3b37840f39efc':'Image','4e29b1a8efbd4b44bb3f3716e73f07ff':'Button','f4688fdb7df04437aeb418b961361dc5':'TextMeshProUGUI','0cd44c1031e13a943bb63640046fad76':'CanvasScaler','dc42784cf147c0c48a680349fa168899':'GraphicRaycaster'};
function inspect(f){
 const text=read(f),objects=new Map(),trs=new Map(),byId=new Map(),refs=new Set(),own=[],instances=new Map();
 for(const piece of text.split(/^--- !u!/m).slice(1)){
   const match=piece.match(/^\d+ &(-?\d+)( stripped)?\n(\w+):/);
   if(!match)continue;
   const [,id,stripped,type]=match;
   if(type==='PrefabInstance'){
      const src=owners.get(prop(piece,'m_SourcePrefab').match(/guid: (\w+)/)?.[1]);
      if(src)instances.set(src,(instances.get(src)||0)+1);
   }
   if(stripped)continue;
   if(type==='GameObject'){
      objects.set(id,{name:prop(piece,'m_Name')||id,components:[],off:prop(piece,'m_IsActive')==='0'});
   }
   if(type==='Transform'||type==='RectTransform')trs.set(id,ref(piece,'m_GameObject'));
   byId.set(id,{piece,type,go:ref(piece,'m_GameObject')});
 }
 for(const [id,{piece,type,go}] of byId){
    const obj=objects.get(go);
    if(!obj)continue;
    if(trs.has(id)){obj.parent=trs.get(ref(piece,'m_Father'));obj.transform=type;continue;}
    let label=type;
    if(type==='MonoBehaviour'){
       const guid=prop(piece,'m_Script').match(/guid: (\w+)/)?.[1],src=owners.get(guid);
       label=src?base(src):getName(piece)||native[guid]||'MonoBehaviour ('+(guid||'?').slice(0,8)+')';
       if(src?.startsWith('Assets/Scripts/')){
          refs.add(label);
          if(!scriptRefs.has(label))scriptRefs.set(label,new Set());
          scriptRefs.get(label).add(f);
          own.push({go,piece,src});
       }
    }
    obj.components.push(label+(prop(piece,'m_Enabled')==='0'?' (tắt)':''));
 }
 function hierarchy(id,seen=new Set()){
   const obj=objects.get(id);
   if(!obj||seen.has(id))return '';
   seen.add(id);
   return (obj.parent?hierarchy(obj.parent,seen)+'/':'')+obj.name;
 }
 const nodes=[...objects].map(([id,o])=>[code(hierarchy(id))+(o.off?' · ẩn':''),[o.transform,...o.components].filter(Boolean).map(esc).join(', ')]).sort((a,b)=>a[0].localeCompare(b[0]));
 const bindings=own.map(({go,piece,src})=>{
   const props=[];
   for(const [,key,raw] of piece.matchAll(/^  (\w+): *(.*)$/gm)){
     if(key.startsWith('m_')||/password|secret|token/i.test(key))continue;
     const guid=raw.match(/guid: (\w+)/)?.[1],id=raw.match(/fileID: (-?\d+)/)?.[1];
     let value=guid?(owners.get(guid)||guid):id==='0'?'chưa gán':id?hierarchy(byId.get(id)?.go||id)||'fileID '+id:raw||'xem YAML';
     props.push(code(key+' = '+value.slice(0,130)));
   }
   return [code(hierarchy(go)),link(src,base(src),2),props.join('<br>')||'—'];
 });
 return {nodes,bindings,instances:[...instances],refs:[...refs],components:[...new Set([...objects.values()].flatMap(o=>o.components))]};
}
for(const f of files.filter(x=>x.endsWith('.unity')||x.endsWith('.prefab'))){
 const name=base(f),info=inspect(f),{nodes,bindings,refs,instances}=info;
 if(f.endsWith('.prefab')){
   prefabs.push([link(f),nodes.length,info.components.join(', ')||'—',instances.map(([p,n])=>base(p)+' ×'+n).join(', ')||'—']);
   continue;
 }
 const file='scenes/'+name.replace(/[^\w-]/g,'_')+'.md';
 const idx=built.indexOf(f),status=idx<0?'Ngoài build':'Build '+idx;
 const purpose=scenes[name]||(/LoadingMap/.test(name)?'Màn tải trung gian cho GamePlayMap'+name.match(/\d/)[0]+'. Kiểm tra đích từ SceneLoader và fallbackScene trên LoadingScreen.':'Bản phục hồi trong _Recovery. Dùng để đối chiếu trước khi khôi phục.');
 sceneIndex.push([status,'['+name+']('+file+')',purpose,refs.join(', ')||'—']);
 let body=link(f,f,2)+' · **'+status+'**\n\n'+purpose+'\n\n';
 body+='## Script của project gắn trực tiếp\n\n'+(bindings.length?table(['GameObject','Script','Giá trị cấp đầu trong scene'],bindings):'Không thấy script nội bộ gắn trực tiếp. Xem các prefab và mã khởi tạo.')+'\n\n';
 if(instances.length)body+='## Prefab tham chiếu\n\n'+table(['Nguồn','Số instance'],instances.map(([p,n])=>[link(p,p,2),n]))+'\n';
 body+='## Hierarchy lưu trong scene\n\nĐường dẫn theo Transform. “Ẩn” là m_IsActive bằng 0 tại chính node. Bảng không trải các con kế thừa từ prefab hay UI tạo lúc chạy. Xem [prefab](../prefabs.md) và [vòng đời](../kien-truc.md).\n\n'+table(['Đường dẫn','Component'],nodes);
 write(file,name,body);
}
sceneIndex.sort((a,b)=>a[0].localeCompare(b[0],'en',{numeric:true}));
write('scenes.md','Tra cứu scene', 'Đọc theo cột Build để đối chiếu [EditorBuildSettings](../ProjectSettings/EditorBuildSettings.asset). Thứ tự trong danh sách khác thứ tự người chơi đi qua. Bấm tên để xem cây GameObject và cấu hình.\n\n'+table(['Trạng thái','Scene','Vai trò','Script nội bộ trực tiếp'],sceneIndex));
write('prefabs.md','Prefab và thành phần', 'Mỗi hàng là một prefab gốc. Số node chỉ tính GameObject lưu trực tiếp. Cột cuối liệt kê các prefab con nhận diện qua m_SourcePrefab. Một loại component chỉ được liệt kê một lần trên mỗi hàng.\n\n'+table(['Tệp','Node','Component','Prefab con'],prefabs));


const cs=files.filter(f=>f.endsWith('.cs'));
let cdoc='Tìm theo tên file. Bấm tên file để mở mã. Danh sách phương thức chỉ trích khai báo nhận diện được, có thể thiếu hàm lồng hoặc chữ ký nhiều dòng. Trường SerializeField cho biết chỗ cần kiểm tra trong Inspector. Giá trị đã lưu xem theo scene.\n\n';
for(const group of [...new Set(cs.map(f=>path.dirname(f)))]){
 cdoc+='## '+group+'\n\n';
 for(const f of cs.filter(f=>path.dirname(f)===group)){
   const name=base(f),s=read(f);
   const description=scripts[name]|| (name.startsWith('DOTweenModule')?'Module DOTween của Demigiant cho '+name.slice(13)+'. Đọc khi cần đối chiếu extension tween và điều kiện biên dịch của thư viện.':null);
   if(!description)throw Error('Thiếu mô tả '+f);
   const methods=[...s.matchAll(/^\s*(?:(?:public|private|protected|internal|override|virtual|static|async|sealed|partial|new)\s+)*(?!return\b|new\b|yield\b|else\b|throw\b)[\w<>.,?\[\]]+\s+(\w+)\s*\(/gm)].map(m=>m[1]);
   const fields=[...s.matchAll(/\[SerializeField\]\s*(?:private\s+)?[\w<>\[\]]+\s+(\w+)/g)].map(m=>m[1]);
   const menu=[...s.matchAll(/\[MenuItem\("([^"]+)/g)].map(m=>m[1]);
   const refs=[...(scriptRefs.get(name)||[])];
   const type=s.match(/^public (?:sealed )?(?:partial )?class (\w+)\s*:\s*(?:MonoBehaviour|ScriptableObject)/m)?.[1]||s.match(/partial class (\w+)/)?.[1];
   cdoc+='### '+name+'\n\n'+link(f,path.basename(f))+(type?' · '+code(type):'')+'\n\n'+description+'\n\n';
   for(const [key,list] of [['Menu Editor',menu],['Trường riêng có SerializeField',fields],['Phương thức',methods]]){
      if(list.length)cdoc+='- '+key+' — '+[...new Set(list)].map(code).join(', ')+'\n';
   }
   if(refs.length)cdoc+='- Tham chiếu trực tiếp — '+refs.map(p=>link(p,base(p))).join(', ')+'\n';
   cdoc+='\n';
 }
}
write('csharp.md','C# theo từng tệp',cdoc);
const backend=dict("src/arenaSocket|Xác thực WebSocket và gửi trạng thái trận đấu mỗi 40 ms.\nsrc/services/arena|Xác định mùa, tạo mã phòng, đếm ngược và điều khiển boss co-op.\nprisma/depth|Đồng bộ thú băng, bốn kỹ năng, độ hiếm và mở khóa cho tài khoản đã thắng map 3.\nsrc/services/depth|Hệ số độ khó, tương khắc và điều kiện đổi ngoại hình.\nprisma/seed|Nạp danh mục ban đầu, nhiệm vụ và thành tựu. Cuối hàm gọi combat và progression, có thể ghi lại giá trị đang dùng.\nprisma/combat|Khai báo bộ kỹ năng theo thứ tự ô, dữ liệu quái và phân bố đợt. Thay đổi file cần áp dụng vào DB mới tác động đến bản ghi cũ.\nprisma/progression|Thiết lập dữ liệu tiến hóa và trang bị. Đối chiếu gear.js và PetForms khi thêm một bậc hay món đồ.\nsrc/server|Tạo HTTP server, lắng nghe port và ngắt Prisma khi nhận tín hiệu dừng.\nsrc/app|Lắp middleware, /health và tiền tố các router. Định dạng JSON cho BigInt và đặt handler lỗi ở cuối.\nsrc/config|Chuyển biến môi trường thành cấu hình dùng trong tiến trình. Đọc lại sau khi khởi động lại.\nsrc/db|Cung cấp Prisma Client dùng chung cho truy vấn và transaction.\nsrc/middleware/auth|Kiểm tra Bearer token, gắn id và role lên req.user. requireAdmin kiểm tra vai trò.\nsrc/middleware/error|Chuyển lỗi thành HTTP và JSON. Xem khi Unity báo lỗi kiểm tra đầu vào hoặc đường dẫn.\nsrc/middleware/validate|Chạy schema Zod trên dữ liệu yêu cầu và dùng kết quả đã parse.\nsrc/services/achievements|Đối chiếu chỉ số thực tế với mục tiêu và cập nhật thành tựu người chơi.\nsrc/services/auth|Cấp token, tiêu thụ refresh token khi làm mới và thu hồi phiên.\nsrc/services/currency|Đổi số dư có điều kiện và ghi CurrencyLedger trong cùng giao dịch.\nsrc/services/fighter|Tính stats từ loài, cấp, tiến hóa và trang bị. fighter trả bộ kỹ năng dùng khi mở trận.\nsrc/services/gear|Bảng mã trang bị, ô và hiệu ứng. bonuses cộng một món hợp lệ mỗi ô.\nsrc/services/inventory|Cộng có giới hạn maxStack, trừ khi đủ hàng và xóa dòng về 0.\nsrc/services/pets|Cấp thú, khởi tạo kỹ năng và áp EXP qua nhiều mốc.\nsrc/services/player|Tạo người chơi gồm hồ sơ, thú khởi đầu, map đầu và vật phẩm ban đầu.\nprisma/retention|Đồng bộ nhiệm vụ, thành tựu cho cơ sở dữ liệu hiện có.\nsrc/services/activities|Điểm danh, boss tuần, luân phiên nhiệm vụ và giảm giá.\nsrc/services/quests|Ghi tiến độ theo objective, refId và kỳ. grantReward xử lý tiền và vật phẩm.\nsrc/utils/asyncHandler|Đưa lỗi bất đồng bộ từ router về middleware xử lý lỗi.\nsrc/utils/httpError|Định nghĩa HttpError cùng các hàm tạo lỗi có mã HTTP.\nsrc/utils/ids|Parse và kiểm tra id kiểu số nguyên hoặc BigInt trước truy vấn.\nsrc/utils/leveling|Giới hạn cấp thú và kỹ năng, công thức EXP và tên bậc hạng.\nsrc/utils/period|Tạo khóa kỳ nhiệm vụ theo mốc ngày hoặc tuần và độ lệch múi giờ.");
const api='monster-wars-api/',app=read(api+'src/app.js');
let adoc='Các đường dẫn dưới đây tính từ địa chỉ API. GET /health là phép thử ngoài router. Dấu hai chấm trong đường dẫn biểu thị tham số phải thay bằng giá trị thật.\n\n';
for(const [name,role,...notes] of routes){
 const file=api+'src/routes/'+name+'.js',s=read(file),prefix='/api/'+name;
 if(!app.includes("'"+prefix+"'"))throw Error(prefix);
 const paths=[...s.matchAll(/router\.(get|post|patch|put|delete)\('([^']*)'/g)];
 if(paths.length!==notes.length)throw Error(name);
 backend['src/routes/'+name]=role;
 adoc+='## '+role+'\n\n'+link(file,name+'.js')+' · '+(s.includes('router.use(requireAuth)')?'Yêu cầu Bearer token':'Không áp dụng requireAuth toàn router')+'\n\n';
 adoc+=table(['HTTP','Đường dẫn','Tác dụng'],paths.map(([,m,p],i)=>[m.toUpperCase(),code(prefix+(p==='/'?'':p)),notes[i]]))+'\n';
}
adoc+='## Mã nguồn máy chủ\n\n'+table(['File','Vai trò','Hàm hoặc biến export'],files.filter(f=>f.startsWith(api)&&f.endsWith('.js')).map(f=>{
 const role=backend[f.slice(api.length,-3)];if(!role)throw Error(f);
 return [link(f,f.slice(api.length)),role,[...read(f).matchAll(/^export (?:async )?(?:const|class|function) (\w+)/gm)].map(m=>code(m[1])).join(', ')||'—'];
}));
write('api.md','HTTP và từng file JavaScript',adoc+'\n## WebSocket\n\nGET /api/zones/ws nâng cấp kết nối cho PvP và co-op. Xem [đồng bộ phòng](dau-truong.md).\n');
const schema=api+'prisma/schema.prisma',prisma=read(schema);
let dbdoc='[Schema Prisma](../monster-wars-api/prisma/schema.prisma) · [Cách dữ liệu thay đổi](nghiep-vu.md)\n\nMỗi dòng giữ tên trường Prisma, kiểu và thuộc tính. Dấu ? cho phép null, [] là tập quan hệ. @map đổi tên cột vật lý. @@id và @@unique có thể dùng nhiều trường làm một khóa. Trường quan hệ không nhất thiết là cột lưu trong SQL.\n\n';
for(const [,name,body] of prisma.matchAll(/model (\w+) \{([^]*?)\n\}/g)){
 if(!models[name])throw Error(name);
 const lines=body.split('\n').map(l=>l.replace(/\/\/.*/,'').trim()).filter(Boolean);
 dbdoc+='## '+name+'\n\n'+models[name]+'\n\n'+table(['Trường','Kiểu','Ràng buộc và ánh xạ'],lines.filter(l=>!l.startsWith('@@')).map(l=>{
 const [field,type,...rest]=l.split(/\s+/);return [code(field),code(type),rest.length?code(rest.join(' ')):'—'];
 }))+'\n'+lines.filter(l=>l.startsWith('@@')).map(code).join(' · ')+'\n\n';
}
dbdoc+='## Enum\n\n'+table(['Tên','Giá trị'],[...prisma.matchAll(/enum (\w+) \{([^]*?)\n\}/g)].map(([,n,s])=>[n,s.replace(/\/\/.*/g,'').trim().split(/\s+/).map(code).join(', ')]));
write('database.md','Từ điển dữ liệu MySQL',dbdoc);


const roles=dict("AudioManager|Âm lượng và cấu hình âm thanh toàn project\nClusterInputManager|Thiết lập đầu vào cụm máy\nDynamicsManager|Vật lý 3D\nEditorBuildSettings|Danh sách và thứ tự scene build, liên kết cấu hình đầu vào\nEditorSettings|Tùy chọn Unity Editor và cách lưu tài sản\nGraphicsSettings|Pipeline đồ họa, shader và thiết lập render chung\nInputManager|Trục điều khiển của hệ input cũ\nMemorySettings|Thiết lập phân bổ bộ nhớ native\nMultiplayerManager|Cấu hình multiplayer thuộc Unity. Phòng PvP của game chạy bằng Express\nNavMeshAreas|Khu vực và chi phí NavMesh\nNetworkManager|Cấu hình mạng Unity. Địa chỉ API lấy từ MonsterWarsApiClient\nPackageManagerSettings|Tùy chọn trình quản lý package\nSettings|Cấu hình gói AI Assistant trong Editor\nPhysics2DSettings|Ma trận layer, va chạm và tham số mô phỏng 2D\nPhysicsCoreProjectSettings2D|Cấu hình lõi vật lý 2D\nPresetManager|Preset mặc định của Editor\nProjectAuditorSettings|Thiết lập kiểm tra project\nProjectSettings|Player Settings, tên sản phẩm, nền tảng, cấu hình nhập liệu\nProjectVersion|Phiên bản Unity và revision dùng để mở project\nQualitySettings|Mức chất lượng, pipeline theo mức\nSceneTemplateSettings|Thiết lập tạo scene từ mẫu\nShaderGraphSettings|Cấu hình Shader Graph\nTagManager|Tag, layer và sorting layer. Quan trọng với Player và thứ tự vẽ\nTimeManager|Bước thời gian cố định của FixedUpdate và mô phỏng\nURPProjectSettings|Thiết lập URP trong Editor\nUnityConnectSettings|Liên kết dịch vụ Unity\nVFXManager|Thiết lập Visual Effect Graph\nVersionControlSettings|Cách Unity tích hợp kiểm soát phiên bản\nXRSettings|Cấu hình thực tế mở rộng\nBattleCatalog|Bảng kit thú, hình quái, âm thanh và biểu tượng cho HUD\nMonsterWarsPetSpriteCatalog|Ánh xạ mã loài tới ảnh thú cơ bản\nZoneFields|Nửa trên là hang, nửa dưới là sân PvP. BattleZones.Backdrop cắt khi chạy\nGearIcons|Atlas biểu tượng trang bị đọc qua BattleCatalog.Icon\nPetForms|Atlas ba cột theo loài, hai hàng bậc 2 và 3\nClaimButtonBackground|Nền nút trong sổ tay, shop và HUD\nRenderer2D|Renderer URP dành cho 2D\nUniversalRP|Asset cấu hình Universal Render Pipeline\nUniversalRenderPipelineGlobalSettings|Tài nguyên và tùy chọn URP dùng chung\nDefaultVolumeProfile|Cấu hình volume mặc định\nDOTweenSettings|Cấu hình tween toàn cục\nmanifest|Khai báo các package Unity cần cài\npackages-lock|Các phiên bản và phụ thuộc Unity đã giải quyết\npackage|Lệnh npm và thư viện máy chủ\npackage-lock|Khóa phiên bản dùng bởi npm ci\ndocker-compose|Cấu hình dịch vụ database trong Docker\n.env|Mẫu biến môi trường để thiết lập máy cục bộ\n.gitignore|Quy tắc bỏ qua file Git\nGAMEPLAY|Cách chơi, điều khiển, build, LAN và shop\nHANDOFF|Ghi chú bàn giao API. Đối chiếu với mã hiện tại\nREADME|Hướng dẫn riêng của API\nFinal_Project|Danh sách project C# cho IDE");
const types={mjs:'Kiểm thử tích hợp API, tiến độ và đấu trường',anim:'Clip animation',controller:'Đồ thị trạng thái Animator',dll:'Thư viện biên dịch sẵn',mdb:'Ký hiệu gỡ lỗi thư viện',xml:'Tài liệu API thư viện',ttf:'Font nguồn',mat:'Vật liệu render',asset:'Dữ liệu Unity đã serialize',inputactions:'Action map và ánh xạ thiết bị đầu vào',physicsmaterial2d:'Ma sát và độ nảy của collider 2D',scenetemplate:'Mẫu tạo scene',json:'Thông tin gói hoặc nguồn tài nguyên',docx:'Kịch bản dự án',txt:'Tài liệu hoặc giấy phép đi kèm',prisma:'Model, enum, quan hệ và ràng buộc SQL',shader:'Shader vẽ hình hoặc chữ',cginc:'Hàm shader dùng chung',hlsl:'Mã shader dùng chung',shadergraph:'Đồ thị shader',wav:'Âm thanh',png:'Ảnh',jpg:'Ảnh'};
const uses=new Map();
for(const f of files.filter(f=>/\.(prefab|unity|asset|mat|anim|controller)$/.test(f))){
 for(const [,id] of read(f).matchAll(/guid: ([a-f0-9]{32})/g)){
  const src=owners.get(id);
  if(src){if(!uses.has(src))uses.set(src,new Set());uses.get(src).add(f);}
 }
}
function purpose(f){
 const n=base(f),ext=path.extname(f).slice(1).toLowerCase();
 if(ext==='cs')return scripts[n]||'Module DOTween '+n.slice(13);
 if(ext==='js')return backend[f.slice(api.length,-3)];
 if(ext==='unity')return scenes[n]||(/LoadingMap/.test(n)?'Chuyển tới bản đồ tương ứng':'Scene phục hồi');
 if(ext==='prefab')return (f.includes('/Ground')?'Địa hình':f.includes('Map_Designed')?'Bố cục bản đồ':f.includes('/Effects/')?'Hiệu ứng kỹ năng':f.includes('/Environment/')?'Mảnh môi trường':f.includes('/Players/')?'Mẫu nhân vật':f.includes('/Items/')?'Mẫu vật phẩm':f.includes('/Enemies/')?'Mẫu địch':'Mẫu UI')+' · '+n;
 if(f.startsWith('Captures/'))return 'Ảnh chụp kiểm tra · '+n;
 if(f.startsWith('Art/'))return 'Tư liệu nguồn ngoài Assets · '+n;
 if(roles[n])return roles[n];
 if(ext==='png'&&f.includes('/Sprites/'))return (n.includes('Icons')?'Biểu tượng chiêu':n.includes('Skills')?'Khung tung chiêu':f.includes('/Effects/')?'Ảnh hiệu ứng':f.includes('/Items/')?'Ảnh vật phẩm':f.includes('/Environment/')?'Hình nền hoặc atlas địa hình':'Hình nhân vật hoặc giao diện')+' · '+n;
 if(!types[ext])throw Error('Chưa phân loại '+f);
 return types[ext]+' · '+n;
}
let inv='Mỗi tệp Git ngoài docs có một liên kết. Tệp .meta đứng cạnh tài nguyên tương ứng, các .meta thư mục được gom ở cuối. Cột tham chiếu chỉ đếm GUID trong scene, prefab, asset, material, clip và controller. Dấu — vẫn có thể là tải bằng Resources.Load hoặc được gọi từ code.\n\n';
const primary=files.filter(f=>!f.endsWith('.meta')),all=new Set(files),dirs=files.filter(f=>f.endsWith('.meta')&&!all.has(f.slice(0,-5)));
const group=f=>f.startsWith('Assets/')?'Assets/'+f.split('/')[1]:f.includes('/')?f.split('/')[0]:'Gốc';
for(const key of [...new Set(primary.map(group))]){
 const rows=primary.filter(f=>group(f)===key).map(f=>{
  const used=[...(uses.get(f)||[])];
  return [link(f),esc(purpose(f)),all.has(f+'.meta')?link(f+'.meta','meta'):'—',used.slice(0,2).map(p=>link(p,base(p))).join(', ')+(used.length>2?' +'+(used.length-2):'')||'—'];
 });
 inv+='## '+key+' ('+rows.length+')\n\n'+table(['File','Vai trò','Import','Được tham chiếu bởi'],rows)+'\n';
}
inv+='## Metadata còn lại\n\nCác tệp dưới đây lưu định danh thư mục hoặc không có tệp gốc cùng tên trong Git.\n\n'+dirs.map(f=>'- '+link(f)).join('\n');
write('files.md','Chỉ mục '+files.length+' tệp trong Git',inv);
console.log({files:files.length,cs:cs.length,scenes:sceneIndex.length,build:built.length,prefabs:prefabs.length,models:Object.keys(models).length});
