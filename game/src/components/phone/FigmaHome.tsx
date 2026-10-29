import imgIconPhone from "../../assets/figma/phone-imgIconPhone.svg"
import imgIconMessage from "../../assets/figma/phone-imgIconMessage.svg"
import imgIconPerson from "../../assets/figma/phone-imgIconPerson.svg"
import imgIconGlobe from "../../assets/figma/phone-imgIconGlobe.svg"
import imgIconNote from "../../assets/figma/phone-imgIconNote.svg"
import imgStatusWiFi from "../../assets/figma/phone-imgStatusWiFi.svg"

function HomeIconYouTube({ className }: { className?: string }) {
  return (
    <div className={className || "pf110 pf111 pf54 pf55"} data-node-id="24:660" data-name="Home icon / YouTube / 권리확인 전 임시">
      <p className="pf0 pf1 pf2 pf3 pf4 pf5 pf6 pf7 pf8 pf9" data-node-id="24:661">
        영상
      </p>
    </div>
  );
}

function HomeIcon({ className }: { className?: string }) {
  return (
    <div className={className || "pf109 pf111 pf54 pf55"} data-node-id="24:655" data-name="Home icon / 인스타그램 / 권리확인 전 임시">
      <p className="pf0 pf1 pf2 pf3 pf4 pf5 pf6 pf7 pf8 pf9" data-node-id="24:656">
        사진
      </p>
    </div>
  );
}

function HomeIcon1({ className }: { className?: string }) {
  return (
    <div className={className || "pf108 pf111 pf54 pf55"} data-node-id="24:650" data-name="Home icon / 카카오톡 / 권리확인 전 임시">
      <p className="pf0 pf1 pf2 pf3 pf4 pf5 pf6 pf7 pf8 pf9" data-node-id="24:651">
        대화
      </p>
    </div>
  );
}

function HomeIcon2({ className }: { className?: string }) {
  return (
    <div className={className || "pf104 pf111 pf54 pf55"} data-node-id="24:645" data-name="Home icon / 온담금융">
      <p className="pf0 pf1 pf2 pf3 pf4 pf5 pf6 pf7 pf8 pf9" data-node-id="24:646">
        온
      </p>
    </div>
  );
}

export default function FigmaHome({ open }: { open: (app: string) => void }) {
  return (
    <div className={"pf112 pf113 pf111 pf114 pf115"} data-node-id="2:35" data-name="Phone / 홈">
      <div className="pf1 pf10 pf5 pf11 pf12 pf13" data-node-id="8:2" style={{ backgroundImage: "linear-gradient(114.18146908005056deg, rgb(96, 142, 174) 0%, rgb(54, 90, 128) 41.667%, rgb(213, 175, 161) 83.333%)" }} data-name="Display" />
      <div className="pf1 pf14 pf15 pf16 pf17 pf18 pf19" data-node-id="8:3" data-name="Dynamic Island" />
      <p className="pf0 pf1 pf20 pf3 pf4 pf21 pf22 pf23 pf7 pf24 pf9" data-node-id="8:4">
        14:32
      </p>
      <div className="pf1 pf25 pf26 pf27 pf28 pf29 pf30" data-node-id="8:5" data-name="Cellular / 0" />
      <div className="pf1 pf25 pf31 pf32 pf28 pf33 pf30" data-node-id="8:6" data-name="Cellular / 1" />
      <div className="pf1 pf25 pf34 pf35 pf28 pf36 pf30" data-node-id="8:7" data-name="Cellular / 2" />
      <div className="pf1 pf25 pf37 pf38 pf28 pf39 pf30" data-node-id="8:8" data-name="Cellular / 3" />
      <div className="pf1 pf25 pf40 pf41 pf42 pf43 pf44" data-node-id="8:11" data-name="Battery" />
      <div className="pf1 pf25 pf26 pf45 pf28 pf46 pf47" data-node-id="8:12" data-name="Battery tip" />
      <div className="pf1 pf25 pf48 pf49 pf42 pf50 pf51" data-node-id="8:13" data-name="Home indicator" />
      <div className="pf1 pf52 pf53 pf54 pf55 pf56" data-node-id="8:14" data-name="App / 전화" />
      <div className="pf1 pf57 pf58 pf59" data-node-id="8:15" data-name="Icon / phone">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconPhone} />
      </div>
      <p className="pf0 pf1 pf2 pf3 pf4 pf64 pf65 pf7 pf66 pf9" data-node-id="8:17">
        전화
      </p>
      <div className="pf1 pf52 pf67 pf54 pf55 pf56" data-node-id="8:18" data-name="App / 메시지" />
      <div className="pf1 pf68 pf58 pf59" data-node-id="8:19" data-name="Icon / message">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconMessage} />
      </div>
      <p className="pf0 pf1 pf2 pf3 pf4 pf69 pf65 pf7 pf66 pf9" data-node-id="8:21">
        메시지
      </p>
      <div className="pf1 pf70 pf71 pf54 pf55 pf56" data-node-id="8:22" data-name="App / 연락처" />
      <div className="pf1 pf72 pf58 pf59" data-node-id="8:23" data-name="Icon / person">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconPerson} />
      </div>
      <p className="pf0 pf1 pf2 pf3 pf4 pf73 pf65 pf7 pf66 pf9" data-node-id="8:25">
        연락처
      </p>
      <div className="pf1 pf74 pf75 pf54 pf55 pf56" data-node-id="8:26" data-name="App / 브라우저" />
      <div className="pf1 pf76 pf58 pf59" data-node-id="8:27" data-name="Icon / globe">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconGlobe} />
      </div>
      <p className="pf0 pf1 pf2 pf3 pf4 pf77 pf65 pf7 pf66 pf9" data-node-id="8:29">
        브라우저
      </p>
      <div className="pf1 pf78 pf53 pf54 pf55 pf79" data-node-id="8:30" data-name="App / 메모" />
      <div className="pf1 pf57 pf58 pf80" data-node-id="8:31" data-name="Icon / note">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconNote} />
      </div>
      <p className="pf0 pf1 pf2 pf3 pf4 pf64 pf65 pf7 pf81 pf9" data-node-id="8:33">
        메모
      </p>
      <div className="pf1 pf82 pf67 pf54 pf55 pf79" data-node-id="8:34" data-name="App / 사진" />
      <div className="pf1 pf68 pf58 pf80" data-node-id="8:35" data-name="Icon / globe">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconGlobe} />
      </div>
      <p className="pf0 pf1 pf2 pf3 pf4 pf69 pf65 pf7 pf81 pf9" data-node-id="8:37">
        사진
      </p>
      <div className="pf1 pf83 pf71 pf54 pf55 pf79" data-node-id="8:38" data-name="App / 카메라" />
      <div className="pf1 pf72 pf58 pf80" data-node-id="8:39" data-name="Icon / note">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconNote} />
      </div>
      <p className="pf0 pf1 pf2 pf3 pf4 pf73 pf65 pf7 pf81 pf9" data-node-id="8:41">
        카메라
      </p>
      <div className="pf1 pf84 pf75 pf54 pf55 pf79" data-node-id="8:42" data-name="App / 설정" />
      <div className="pf1 pf76 pf58 pf80" data-node-id="8:43" data-name="Icon / globe">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconGlobe} />
      </div>
      <p className="pf0 pf1 pf2 pf3 pf4 pf77 pf65 pf7 pf81 pf9" data-node-id="8:45">
        설정
      </p>
      <div className="pf1 pf85 pf86 pf87 pf88 pf89 pf90" data-node-id="8:46" data-name="Dock / translucent" />
      <div className="pf1 pf52 pf91 pf54 pf55 pf92" data-node-id="8:47" data-name="Dock app" />
      <div className="pf1 pf93 pf58 pf94" data-node-id="8:48" data-name="Icon / phone">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconPhone} />
      </div>
      <div className="pf1 pf52 pf95 pf54 pf55 pf92" data-node-id="8:50" data-name="Dock app" />
      <div className="pf1 pf16 pf58 pf94" data-node-id="8:51" data-name="Icon / message">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconMessage} />
      </div>
      <div className="pf1 pf70 pf71 pf54 pf55 pf92" data-node-id="8:53" data-name="Dock app" />
      <div className="pf1 pf72 pf58 pf94" data-node-id="8:54" data-name="Icon / person">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconPerson} />
      </div>
      <div className="pf1 pf74 pf35 pf54 pf55 pf92" data-node-id="8:56" data-name="Dock app" />
      <div className="pf1 pf96 pf58 pf94" data-node-id="8:57" data-name="Icon / globe">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgIconGlobe} />
      </div>
      <p className="pf0 pf1 pf20 pf3 pf4 pf97 pf22 pf98 pf7 pf99 pf100" data-node-id="8:59">{`•  •`}</p>
      <div className="pf1 pf101 pf102 pf103" data-node-id="10:11" data-name="Status / Wi-Fi">
        <img alt="" className="pf1 pf60 pf61 pf62 pf63" src={imgStatusWiFi} />
      </div>
      <HomeIcon2 className="pf1 pf104 pf53 pf54 pf55 pf105" />
      <p className="pf0 pf1 pf2 pf3 pf4 pf53 pf106 pf7 pf107 pf9" data-node-id="24:649">
        온담금융
      </p>
      <HomeIcon1 className="pf1 pf108 pf67 pf54 pf55 pf105" />
      <p className="pf0 pf1 pf2 pf3 pf4 pf67 pf106 pf7 pf107 pf9" data-node-id="24:654">
        카카오톡
      </p>
      <HomeIcon className="pf1 pf109 pf71 pf54 pf55 pf105" />
      <p className="pf0 pf1 pf2 pf3 pf4 pf71 pf106 pf7 pf107 pf9" data-node-id="24:659">
        인스타그램
      </p>
      <HomeIconYouTube className="pf1 pf110 pf75 pf54 pf55 pf105" />
      <p className="pf0 pf1 pf2 pf3 pf4 pf75 pf106 pf7 pf107 pf9" data-node-id="24:664">
        YouTube
      </p>
<button className="home-hit" aria-label="전화" style={{left:35,top:105}} onClick={()=>open("phone")} /><button className="home-hit" aria-label="메시지" style={{left:120,top:105}} onClick={()=>open("messages")} /><button className="home-hit" aria-label="연락처" style={{left:205,top:105}} onClick={()=>open("contacts")} /><button className="home-hit" aria-label="브라우저" style={{left:290,top:105}} onClick={()=>open("search")} /><button className="home-hit" aria-label="온담금융" style={{left:35,top:321}} onClick={()=>open("bank")} /><button className="home-hit" aria-label="전화" style={{left:39,top:729}} onClick={()=>open("phone")} /><button className="home-hit" aria-label="메시지" style={{left:122,top:729}} onClick={()=>open("messages")} /><button className="home-hit" aria-label="연락처" style={{left:205,top:729}} onClick={()=>open("contacts")} /><button className="home-hit" aria-label="브라우저" style={{left:288,top:729}} onClick={()=>open("search")} />    </div>
  );
}