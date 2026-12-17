using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public sealed partial class ApiSceneController
{
    [Serializable] class ArenaRequest {
        public bool rank=true,create;
        public string mode,invite;
    }
    [Serializable] class SeasonView {
        public string season;
        public int myPoints;
        public Leader[] entries;
        public GameRecord[] history;
    }
    [Serializable] class GameRecord {
        public string at,kind;
        public int points,place,kills,damage;
        public bool won;
    }

    void ArenaMenu()
    {
        if(processing)return;
        Header("ĐẤU TRƯỜNG",false);
        Note("2–6 người  •  Cấp thú, tiến hóa và chiêu về 1  •  Không cộng trang bị",0,192,936,44,21,aqua);
        void Mode(int x,string title,string detail,string mode,string button){
            Card(sheet,"Mode",x,38,450,213,panelBlue);
            Note(title,x,116,412,42,24,goldInk);
            Note(detail,x,60,414,61,19,Color.white);
            Chip("Queue"+mode,button,x,-17,318,60,()=>JoinArena(mode),true);
        }
        Mode(-235,"Đấu hạng","Mùa mới mỗi tháng. Hạ đối thủ để ghi điểm.\nCần hai người cùng gây sát thương.","ranked","Tìm trận hạng");
        Mode(235,"Co-op  •  Cổ thụ","Cùng đánh boss, né vùng đỏ. Cần hai người\ngây sát thương để nhận 2 đá cường hóa.","coop","Tìm đồng đội");
        Chip("Private","Tạo phòng PvP",-315,-128,289,58,()=>JoinArena("private",true));
        Chip("PrivateBoss","Tạo phòng boss",0,-128,289,58,()=>JoinArena("coop",true));
        Chip("EnterCode","Nhập mã phòng",315,-128,289,58,()=>InvitePage(""));
        Note("Chia sẻ mã 6 số trong lúc chờ. Phòng riêng và co-op không tính điểm hạng.",0,-184,945,38,18,aqua);
        Chip("Season","Xếp hạng mùa",-163,-249,304,56,()=>SeasonPage(0,false),true);
        Chip("Matches","Lịch sử đấu",163,-249,304,56,()=>SeasonPage(0,true),true);
    }

    void InvitePage(string digits)
    {
        Header("NHẬP MÃ PHÒNG",false);
        Note(digits.PadRight(6,'–'),0,172,524,69,41,goldInk);
        for(int i=1;i<=10;i++){
            string digit=(i%10).ToString();
            Chip("Digit"+digit,digit,((i-1)%5-2)*126,60-((i-1)/5)*90,110,75,()=>{
                if(digits.Length<6)InvitePage(digits+digit);
            });
        }
        Chip("Back","Quay lại",-221,-142,173,55,ArenaMenu);
        Chip("Erase","Xóa",0,-142,174,55,()=>InvitePage(digits.Length>0?digits[..^1]:""));
        Chip("Join","Vào phòng",221,-142,174,55,()=>JoinArena("private",false,digits),true).interactable=digits.Length==6;
        Chip("Paste","Dán mã",0,-231,213,55,()=>{
            string value=(GUIUtility.systemCopyBuffer??"").Trim();
            if(value.Length==6 && System.Text.RegularExpressions.Regex.IsMatch(value,"^[1-9][0-9]{5}$"))InvitePage(value);
            else Note("Cần mã 6 chữ số",237,-231,240,41,19,goldInk);
        });
    }

    void JoinArena(string mode,bool create=false,string invite="")
    {
        if(processing)return;
        StartCoroutine(EnterArena(new ArenaRequest{mode=mode,create=create,invite=invite}));
    }

    IEnumerator EnterArena(ArenaRequest request)
    {
        processing=true;
        Header("ĐANG VÀO PHÒNG",false);
        string error=null;
        BattleSession.Match match=null;
        yield return api.Request("POST","/api/zones/join",JsonUtility.ToJson(request),
            raw=>match=JsonUtility.FromJson<BattleSession.Match>(raw),e=>error=e);
        processing=false;
        if(match==null){
            Header("CHƯA VÀO ĐƯỢC PHÒNG",false);
            Note(error??"Hãy thử lại",0,24,840,95,23,aqua);
            Chip("Return","Trở lại",0,-116,224,58,ArenaMenu);
            yield break;
        }
        BattleSession.PendingRoom=match;
        SceneManager.LoadScene("CrystalArena");
    }

    void SeasonPage(int offset,bool history)
    {
        Header("ĐANG TẢI MÙA ĐẤU",false);
        ReadPage("/api/maps/pvp?offset="+offset,raw=>RenderSeason(JsonUtility.FromJson<SeasonView>(raw),offset,history,0));
    }
    void RenderSeason(SeasonView data,int offset,bool history,int first)
    {
        Header(history?"LỊCH SỬ ĐẤU":"XẾP HẠNG MÙA",false);
        Chip("ArenaHome","Đấu trường",-388,260,187,52,ArenaMenu);
        Chip("Older","Mùa trước",-342,174,211,55,()=>SeasonPage(offset+1,history)).interactable=offset<119;
        Chip("Newer","Mùa sau",342,174,211,55,()=>SeasonPage(offset-1,history)).interactable=offset>0;
        Note($"{data.season}   •   Bạn có {data.myPoints} điểm",0,174,454,55,23,goldInk);
        int count=history?data.history.Length:data.entries.Length;
        if(count==0)Note("Chưa có kết quả mùa này",0,0,800,80,24,aqua);
        for(int i=first;i<Math.Min(first+6,count);i++){
            int y=99-53*(i-first);
            Card(sheet,"Row",0,y,925,48,panelBlue);
            if(history){
                var m=data.history[i];
                string when=DateTimeOffset.Parse(m.at).ToOffset(TimeSpan.FromHours(7)).ToString("dd/MM  HH:mm");
                string mode=m.kind=="coop"?"Boss":m.kind=="private"?"Phòng riêng":"Đấu hạng";
                string result=m.kind=="coop"?(m.won?"Thắng":"Thua"):"Hạng "+m.place;
                Note(when,-352,y,185,42,19,aqua);
                Note(mode,-156,y,187,42,19,Color.white);
                Note(result,33,y,142,42,20,goldInk);
                Note($"{m.damage} DMG    •    +{m.points} điểm",271,y,327,42,19,Color.white);
            }else{
                var player=data.entries[i];
                Note("#"+player.rank,-376,y,107,44,21,goldInk);
                Note(player.displayName,-90,y,438,44,20,Color.white);
                Note(player.rankPoints+" điểm",291,y,283,44,21,aqua);
            }
        }
        if(first>0)Chip("PrevSeasonRows","Trước",-350,-243,166,51,()=>RenderSeason(data,offset,history,first-6));
        Chip("SwitchSeason",history?"Bảng xếp hạng":"Lịch sử đấu",0,-243,279,54,()=>RenderSeason(data,offset,!history,0),true);
        if(first+6<count)Chip("MoreSeasonRows","Sau",350,-243,166,51,()=>RenderSeason(data,offset,history,first+6));
    }
}
