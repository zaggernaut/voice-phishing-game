import imgEnvironmentSharedPlate from "../../assets/figma/room.png"
import type { Screen } from "../../state/screens"

export default function QuestIntro({ navigate }: { navigate: (screen: Screen) => void }) {
  return (
    <div className="f0 f1 f2" data-node-id="2:88" data-name="03 / 상황 안내">
      <div className="f3 f4 f5 f6 f7" data-node-id="2:89" data-name="Environment / shared plate">
        <img alt="" className="f3 f8 f9 f10 f11 f2" src={imgEnvironmentSharedPlate} />
      </div>
      <div className="f3 f12 f4 f5 f6 f7" data-node-id="32:856" data-name="Readability scrim" />
      <p className="f13 f3 f14 f15 f16 f17 f101 f19 f102 f21" data-node-id="32:915">
        STAGE 01
      </p>
      <p className="f13 f3 f14 f15 f16 f17 f22 f103 f104 f21" data-node-id="32:916">
        평범한 오후
      </p>
      <p className="f13 f3 f14 f15 f16 f71 f22 f27 f105 f21" data-node-id="32:917">
        장소 · 집 안 거실
      </p>
      <div className="f13 f3 f14 f15 f106 f107 f71 f108 f75 f109 f110" data-node-id="32:918">
        <p className="f16 f111">당신은 집에서 오후를 보내고 있습니다.</p>
        <p className="f16">성인 자녀가 방문해 함께 시간을 보내는 중입니다.</p>
      </div>
      <p className="f13 f3 f14 f15 f16 f71 f112 f19 f113 f21" data-node-id="32:919">
        당신의 역할
      </p>
      <p className="f13 f3 f14 f15 f16 f71 f22 f114 f115 f21" data-node-id="32:920">
        테이블 앞에 앉아 있는 부모 세대의 인물
      </p>
      <div className="f13 f3 f14 f15 f106 f107 f71 f22 f75 f116 f117" data-node-id="32:921">
        <p className="f16 f111">전화의 내용을 듣고 상황을 판단하세요.</p>
        <p className="f16">주변의 정보와 도구를 활용하여 안전하게 문제를 해결하세요.</p>
      </div>
      <button onClick={() => navigate("living-room")} type="button" className="f3 f32 f33 f34 f35 f36 f37 f38 f71 f39 f40 f41 f42 f118 f119" data-node-id="32:922" data-name="Button / 시작하기">
        <p className="f13 f14 f15 f16 f1 f45 f46 f47 f48 f21" data-node-id="32:923">
          시작하기
        </p>
      </button>
      <button onClick={() => navigate("stage-select")} type="button" className="f3 f52 f33 f34 f35 f36 f37 f38 f120 f39 f40 f41 f42 f118 f121" data-node-id="32:925" data-name="Button / 스테이지 선택">
        <p className="f13 f14 f15 f16 f1 f45 f22 f47 f48 f21" data-node-id="32:926">
          스테이지 선택
        </p>
      </button>
    </div>
  );
}