import imgEnvironmentSharedPlate from "../../assets/figma/room.png"
import imgIconMic from "../../assets/figma/imgIconMic.svg"
import imgIconSpeaker from "../../assets/figma/imgIconSpeaker.svg"
import imgIconPlus from "../../assets/figma/imgIconPlus.svg"
import imgIconMessage from "../../assets/figma/imgIconMessage.svg"
import imgIconPerson from "../../assets/figma/imgIconPerson.svg"
import imgIconPhone from "../../assets/figma/imgIconPhone.svg"
import imgStatusWiFi from "../../assets/figma/imgStatusWiFi.svg"
import imgEllipse from "../../assets/figma/imgEllipse.svg"
import type { Screen } from "../../state/screens"

export default function LivingRoom({ navigate }: { navigate: (screen: Screen) => void }) {
  return (
    <div className="f0 f1 f2" data-node-id="2:93" data-name="04 / 거실 기본">
      <div className="f3 f4 f5 f6 f7" data-node-id="2:94" data-name="Environment / shared plate">
        <img alt="" className="f3 f8 f9 f10 f11 f2" src={imgEnvironmentSharedPlate} />
      </div>
      <div className="f3 f35 f122 f37 f38 f123 f124 f125" data-node-id="3:116">
        <div className="f126 f127">
          <div className="f128 f129 f1 f130 f131" data-name="Phone / 통화">
            <div className="f3 f132 f133 f134 f135 f136 f137" data-node-id="I3:116;8:88" data-name="Display" />
            <div className="f3 f138 f139 f140 f141 f142 f143" data-node-id="I3:116;8:89" data-name="Dynamic Island" />
            <p className="f13 f3 f144 f15 f16 f145 f146 f147 f148 f149 f21" data-node-id="I3:116;8:90">
              14:32
            </p>
            <div className="f3 f0 f150 f151 f152 f153 f154" data-node-id="I3:116;8:91" data-name="Cellular / 0" />
            <div className="f3 f0 f155 f156 f152 f157 f154" data-node-id="I3:116;8:92" data-name="Cellular / 1" />
            <div className="f3 f0 f158 f159 f152 f160 f154" data-node-id="I3:116;8:93" data-name="Cellular / 2" />
            <div className="f3 f0 f161 f162 f152 f163 f154" data-node-id="I3:116;8:94" data-name="Cellular / 3" />
            <div className="f3 f0 f164 f165 f166 f167 f168" data-node-id="I3:116;8:97" data-name="Battery" />
            <div className="f3 f0 f150 f169 f152 f170 f171" data-node-id="I3:116;8:98" data-name="Battery tip" />
            <div className="f3 f0 f172 f173 f166 f174 f175" data-node-id="I3:116;8:99" data-name="Home indicator" />
            <p className="f13 f3 f144 f15 f16 f176 f146 f177 f148 f178 f21" data-node-id="I3:116;8:100">
              010-0000-4821
            </p>
            <p className="f13 f3 f144 f15 f16 f179 f146 f180 f181 f182 f21" data-node-id="I3:116;8:101">
              00:42
            </p>
            <div className="f3 f183 f184 f185 f186 f187" data-node-id="I3:116;8:102" data-name="Hit / 음소거" />
            <div className="f3 f188 f189 f190" data-node-id="I3:116;8:103" data-name="Icon / mic">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgIconMic} />
            </div>
            <p className="f13 f3 f14 f15 f16 f192 f193 f148 f194 f21" data-node-id="I3:116;8:105">
              음소거
            </p>
            <div className="f3 f183 f195 f185 f186 f187" data-node-id="I3:116;8:106" data-name="Hit / 키패드" />
            <p className="f13 f3 f14 f15 f16 f196 f193 f148 f194 f21" data-node-id="I3:116;8:109">
              키패드
            </p>
            <div className="f3 f183 f197 f185 f186 f187" data-node-id="I3:116;8:110" data-name="Hit / 스피커" />
            <div className="f3 f198 f189 f190" data-node-id="I3:116;8:111" data-name="Icon / speaker">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgIconSpeaker} />
            </div>
            <p className="f13 f3 f14 f15 f16 f199 f193 f148 f194 f21" data-node-id="I3:116;8:113">
              스피커
            </p>
            <div className="f3 f183 f184 f185 f186 f200" data-node-id="I3:116;8:114" data-name="Hit / 통화 추가" />
            <div className="f3 f188 f189 f201" data-node-id="I3:116;8:115" data-name="Icon / plus">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgIconPlus} />
            </div>
            <p className="f13 f3 f14 f15 f16 f192 f193 f148 f202 f21" data-node-id="I3:116;8:117">
              통화 추가
            </p>
            <div className="f3 f183 f195 f185 f186 f200" data-node-id="I3:116;8:118" data-name="Hit / FaceTime" />
            <div className="f3 f203 f189 f201" data-node-id="I3:116;8:119" data-name="Icon / message">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgIconMessage} />
            </div>
            <p className="f13 f3 f144 f15 f16 f196 f146 f193 f148 f202 f21" data-node-id="I3:116;8:121">
              FaceTime
            </p>
            <div className="f3 f183 f197 f185 f186 f200" data-node-id="I3:116;8:122" data-name="Hit / 연락처" />
            <div className="f3 f198 f189 f201" data-node-id="I3:116;8:123" data-name="Icon / person">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgIconPerson} />
            </div>
            <p className="f13 f3 f14 f15 f16 f199 f193 f148 f202 f21" data-node-id="I3:116;8:125">
              연락처
            </p>
            <div className="f3 f204 f205 f206 f207 f208" data-node-id="I3:116;8:126" data-name="Hit / end" />
            <div className="f3 f209 f210 f211" data-node-id="I3:116;8:127" data-name="Icon / phone">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgIconPhone} />
            </div>
            <div className="f3 f212 f213 f214" data-node-id="I3:116;10:8" data-name="Status / Wi-Fi">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgStatusWiFi} />
            </div>
            <div className="f3 f203 f215 f190" data-node-id="I3:116;10:41" data-name="Ellipse">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgEllipse} />
            </div>
            <div className="f3 f216 f215 f190" data-node-id="I3:116;10:42" data-name="Ellipse">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgEllipse} />
            </div>
            <div className="f3 f217 f215 f190" data-node-id="I3:116;10:43" data-name="Ellipse">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgEllipse} />
            </div>
            <div className="f3 f203 f215 f218" data-node-id="I3:116;10:44" data-name="Ellipse">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgEllipse} />
            </div>
            <div className="f3 f216 f215 f218" data-node-id="I3:116;10:45" data-name="Ellipse">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgEllipse} />
            </div>
            <div className="f3 f217 f215 f218" data-node-id="I3:116;10:46" data-name="Ellipse">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgEllipse} />
            </div>
            <div className="f3 f203 f215 f219" data-node-id="I3:116;10:47" data-name="Ellipse">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgEllipse} />
            </div>
            <div className="f3 f216 f215 f219" data-node-id="I3:116;10:48" data-name="Ellipse">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgEllipse} />
            </div>
            <div className="f3 f217 f215 f219" data-node-id="I3:116;10:49" data-name="Ellipse">
              <img alt="" className="f3 f191 f8 f9 f2" src={imgEllipse} />
            </div>
          </div>
        </div>
      </div>
      <button aria-label="퀘스트 안내로 돌아가기" onClick={() => navigate("quest-intro")} className="f3 f52 f33 f34 f35 f36 f37 f38 f220 f39 f40 f41 f42 f221 f222" data-node-id="32:1051" data-name="Button / Ⅱ">
        <p className="f13 f14 f15 f16 f1 f45 f22 f47 f48 f21" data-node-id="32:1052">
          Ⅱ
        </p>
      </button>
    </div>
  );
}