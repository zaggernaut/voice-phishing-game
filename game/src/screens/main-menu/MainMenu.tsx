import imgEnvironmentSharedPlate from "../../assets/figma/room.png"
import type { Screen } from "../../state/screens"

export default function MainMenu({ navigate }: { navigate: (screen: Screen) => void }) {
  return (
    <div className="f0 f1 f2" data-node-id="2:78" data-name="01 / 메인">
      <div className="f3 f4 f5 f6 f7" data-node-id="2:79" data-name="Environment / shared plate">
        <img alt="" className="f3 f8 f9 f10 f11 f2" src={imgEnvironmentSharedPlate} />
      </div>
      <div className="f3 f12 f4 f5 f6 f7" data-node-id="32:854" data-name="Readability scrim" />
      <p className="f13 f3 f14 f15 f16 f17 f18 f19 f20 f21" data-node-id="32:860">
        일상의 한 장면 · AI 음성 시뮬레이션
      </p>
      <p className="f13 f3 f14 f15 f16 f17 f22 f23 f24 f21" data-node-id="32:861">
        평범한 오후
      </p>
      <p className="f13 f3 f14 f15 f16 f25 f26 f27 f28 f21" data-node-id="32:862">
        익숙한 공간에서, 나의 판단으로 이어지는 이야기
      </p>
      <p className="f13 f3 f14 f15 f16 f25 f29 f30 f31 f21" data-node-id="32:863">
        임시 제목 · 제목 텍스트 레이어에서 변경 가능
      </p>
      <button onClick={() => navigate("stage-select")} type="button" className="f3 f32 f33 f34 f35 f36 f37 f38 f25 f39 f40 f41 f42 f43 f44" data-node-id="32:864" data-name="Button / 게임 시작">
        <p className="f13 f14 f15 f16 f1 f45 f46 f47 f48 f21" data-node-id="32:865">
          게임 시작
        </p>
      </button>
      <button disabled className="f3 f49 f33 f35 f36 f37 f38 f25 f39 f40 f41 f42 f50 f44" data-node-id="32:867" data-name="Button / 이어하기 · 저장된 기록 없음 / disabled">
        <p className="f13 f14 f15 f16 f1 f45 f51 f47 f21" data-node-id="32:868">
          이어하기 · 저장된 기록 없음
        </p>
      </button>
      <button disabled title="이번 데모에서는 지원하지 않습니다" className="f3 f52 f33 f34 f35 f36 f37 f38 f25 f39 f40 f41 f42 f53 f44" data-node-id="32:869" data-name="Button / 설정">
        <p className="f13 f14 f15 f16 f1 f45 f22 f47 f48 f21" data-node-id="32:870">
          설정
        </p>
      </button>
      <button disabled title="이번 데모에서는 지원하지 않습니다" type="button" className="f3 f52 f33 f34 f35 f36 f37 f38 f25 f39 f40 f41 f42 f54 f44" data-node-id="32:872" data-name="Button / 종료">
        <p className="f13 f14 f15 f16 f1 f45 f22 f47 f48 f21" data-node-id="32:873">
          종료
        </p>
      </button>
    </div>
  );
}